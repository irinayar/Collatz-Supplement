// Inverse words from T^19(x(t)), length <= 56, at most 16 even letters, on progressions t = r + P h.
using System; using System.Collections.Generic; using System.Linq; using System.Numerics;
class P0 {
  static readonly BigInteger X0 = 35559780199, X = 278628139008;
  static void Main() {
    var first = new List<(BigInteger r, BigInteger P, int len)>(); foreach (bool stop in new[]{true,false}) {
      var acc = new SortedDictionary<int,int>(); long visited = 0; var cyl = new List<(BigInteger r, BigInteger P, int len)>();
      var st = new Stack<(BigInteger r, BigInteger P, BigInteger a, BigInteger b, int len, int ev)>();
      st.Push((0, 1, 8758918402310, 68630377364883, 0, 0));
      while (st.Count > 0) {
        var (r, P, a, b, len, ev) = st.Pop(); visited++;
        bool ok = len > 0 && a > 0 && b < X * P && a < X0 + X * r - 1;
        if (ok) { acc[len] = acc.GetValueOrDefault(len) + 1; cyl.Add((r, P, len)); if (stop) continue; }
        if (len == 56) continue;
        if (stop && b % 3 == 0 && a % 3 == 0) continue;   // no odd inverse can ever follow
        if (ev < 16) st.Push((r, P, 2*a, 2*b, len+1, ev+1));
        if (b % 3 == 0) { if (a % 3 == 2) st.Push((r, P, (2*a-1)/3, 2*b/3, len+1, ev)); }
        else for (int s = 0; s < 3; s++) if ((a + b*s) % 3 == 2) { st.Push((r + P*s, 3*P, (2*(a+b*s)-1)/3, 2*b, len+1, ev)); break; }
      }
      if (stop) first = cyl; else { int outside = cyl.Count(c => !first.Any(f => c.P % f.P == 0 && (c.r - f.r) % f.P == 0)); Console.WriteLine($"accepted cylinders not contained in a first-accepted one: {outside}"); }
      // union of cylinders modulo 3^11
      BigInteger M = BigInteger.Pow(3, 11); var cover = new HashSet<long>(); bool fits = cyl.All(c => c.P <= M);
      foreach (var c in cyl) for (long t = (long)(c.r % c.P); t < (long)M; t += (long)c.P) cover.Add(t);
      Console.WriteLine($"{(stop ? "stop at first accepted" : "continue through accepted")}: visited {visited}; accepted {acc.Values.Sum()} [{string.Join(" ", acc.Select(k => k.Key + ":" + k.Value))}]; union {cover.Count} of 3^11 (periods fit: {fits})");
    }
  }
}