using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;

class W {
  public int[] r, d; public int L, A;
  public BigInteger D, U; public BigInteger[] N;
  public W(int[] r, int[] d) {
    this.r = r; this.d = d; L = r.Sum() + d.Sum(); A = r.Sum();
    D = BigInteger.Pow(2, L) - BigInteger.Pow(3, A);
    U = 0; int pos = 0;
    for (int i = 0; i < r.Length; i++) {
      for (int j = 0; j < r[i]; j++) { U = 3 * U + BigInteger.Pow(2, pos); pos++; }
      pos += d[i];
    }
  }
  public bool Orbit() {
    N = new BigInteger[L + 1]; N[0] = U;
    var bits = new List<int>();
    for (int i = 0; i < r.Length; i++) { for (int j = 0; j < r[i]; j++) bits.Add(1); for (int j = 0; j < d[i]; j++) bits.Add(0); }
    for (int j = 0; j < L; j++) {
      if (bits[j] == 1) { var t = 3 * N[j] + D; if (!t.IsEven) return false; N[j + 1] = t / 2; }
      else { if (!N[j].IsEven) return false; N[j + 1] = N[j] / 2; }
    }
    return N[L] == N[0];
  }
}

class P {
  static IEnumerable<int[]> Comp(int total, int parts, Func<int,bool> ok) {
    // compositions of total into 'parts' parts each satisfying ok
    var cur = new int[parts];
    IEnumerable<int[]> rec(int idx, int rem) {
      if (idx == parts - 1) { if (rem >= 1 && ok(rem)) { cur[idx] = rem; yield return (int[])cur.Clone(); } yield break; }
      for (int v = 1; v <= rem - (parts - idx - 1); v++) { if (!ok(v)) continue; cur[idx] = v; foreach (var x in rec(idx + 1, rem - v)) yield return x; }
    }
    return rec(0, total);
  }
  static void Run(string name, int L, int A, int k, Func<int,bool> rok, Func<int[],bool> rvec) {
    var rs = Comp(A, k, rok).Where(rvec).ToList();
    var ds = Comp(L - A, k, x => true).ToList();
    long total = 0, dpos = 0, pos = 0, flat = 0, flatNS = 0, pw1 = 0, pw2 = 0, posPw1 = 0, posPw2 = 0;
    long u25 = 0, u125 = 0, uD = 0, u25_pos=0, u25_posPw1=0, u25_posPw2=0, u25_flat=0, u125_flat=0, u25_pw1=0, u25_pw2=0;
    long bad = 0, pw3=0, pw4=0, u25_pw3=0, u25_pw4=0, pw3pos=0, pw4pos=0;
    BigInteger D = BigInteger.Pow(2, L) - BigInteger.Pow(3, A);
    foreach (var r in rs) foreach (var d in ds) {
      var w = new W(r, d); total++;
      if (D.Sign <= 0) continue; dpos++;
      if (!w.Orbit()) { bad++; continue; }
      BigInteger mn = w.N.Take(L).Min(), mx = w.N.Take(L).Max(), S = mn + mx;
      bool isPos = mn >= D;  // all values >= 1
      var starts = new List<int>(); int p0 = 0; for (int i = 0; i < k; i++) { starts.Add(p0); p0 += r[i] + d[i]; }
      bool flatS = true, flatN = true; BigInteger pmin = BigInteger.Zero, pmax = BigInteger.Zero; bool first = true;
      bool pw1ok = true;
      for (int i = 0; i < k; i++) {
        int s = starts[i]; var a = w.N[s + r[i] - 1]; var p = w.N[s + r[i]]; var m = w.N[(s + r[i] + d[i]) % L == 0 ? 0 : s + r[i] + d[i]];
        if (!(a + p > S)) flatS = false; if (!(a + p >= S)) flatN = false;
        if (!(3 * m < S)) flatS = false; if (!(3 * m <= S)) flatN = false;
        if (first) { pmin = pmax = p; first = false; } else { if (p < pmin) pmin = p; if (p > pmax) pmax = p; }
        if (!(5 * p >= 3 * S + D)) pw1ok = false;
      }
      bool pw2ok = 3 * pmax < 5 * pmin;
      BigInteger P3 = BigInteger.Pow(3, A), T2L = BigInteger.Pow(2, L);
      var G = new BigInteger[L]; int ac = 0; var bitsL = new List<int>(); for (int i = 0; i < k; i++) { for (int j = 0; j < r[i]; j++) bitsL.Add(1); for (int j = 0; j < d[i]; j++) bitsL.Add(0); }
      for (int j = 0; j < L; j++) { G[j] = BigInteger.Pow(3, ac) * BigInteger.Pow(2, L - j); if (bitsL[j] == 1) ac++; }
      BigInteger Gmax = G.Max();
      var Gp = new List<BigInteger>(); for (int i = 0; i < k; i++) Gp.Add(G[starts[i] + r[i]]);
      BigInteger Gpmax = Gp.Max(), Gpmin = Gp.Min();
      bool pw4ok = Gp.All(g => 5 * g * T2L >= 3 * Gmax * P3);
      bool pw3ok = 5 * Gpmin * T2L >= 3 * Gpmax * P3;
      var m25 = BigInteger.Remainder(w.U, 25) == 0; var m125 = BigInteger.Remainder(w.U, 125) == 0; var mD = BigInteger.Remainder(w.U, D) == 0;
      if (isPos) pos++; if (flatS && isPos) flat++; if (flatN && isPos) flatNS++; if (pw1ok) pw1++; if (pw2ok) pw2++; if (isPos && pw1ok) posPw1++; if (isPos && pw2ok) posPw2++;
      if (m25) { u25++; if (isPos) u25_pos++; if (isPos && pw1ok) u25_posPw1++; if (isPos&&pw2ok) u25_posPw2++; if (flatS && isPos) u25_flat++; if (pw1ok) u25_pw1++; if (pw2ok) u25_pw2++; }
      if (m125) { u125++; if (flatS && isPos) u125_flat++; }
      if (mD) uD++; if (pw3ok) { pw3++; if (isPos) pw3pos++; if (m25) u25_pw3++; } if (pw4ok) { pw4++; if (isPos) pw4pos++; if (m25) u25_pw4++; }
    }
    Console.WriteLine($"{name} (L,A,k)=({L},{A},{k}) total={total} D>0:{dpos} orbitFail={bad}");
    Console.WriteLine($"  pos(all>=1)={pos} flatStrict&pos={flat} flatNonStrict&pos={flatNS} PW1={pw1} PW2={pw2} pos&PW1={posPw1} pos&PW2={posPw2}");
    Console.WriteLine($"  PW3(span)={pw3} PW4(near max)={pw4} 25|U&PW3={u25_pw3} 25|U&PW4={u25_pw4} pos&PW3={pw3pos} pos&PW4={pw4pos}");
    Console.WriteLine($"  25|U={u25} (pos {u25_pos}, PW1 {u25_pw1}, PW2 {u25_pw2}, pos&PW1 {u25_posPw1}, pos&PW2 {u25_posPw2}, flat {u25_flat}) 125|U={u125} (flat {u125_flat}) D|U={uD}");
  }
  static void Main() {
    Run("sig(25,15,5,5)", 25, 15, 5, x => x >= 2, v => true);
    Run("sig(58,34,5,2) restricted", 58, 34, 5, x => x == 2 || x % 10 == 0, v => v.Count(x => x == 2) == 2);
    Run("sig(46,18,5,4) restricted", 46, 18, 5, x => x == 2 || x % 10 == 0, v => v.Count(x => x == 2) == 4);
    Run("sig(118,74,2,2) even", 118, 74, 2, x => x % 2 == 0, v => true);
  }
}
