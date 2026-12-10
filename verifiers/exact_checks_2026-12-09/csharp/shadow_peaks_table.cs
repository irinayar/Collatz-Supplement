using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
class P {
  static void Main() {
    BigInteger C2n = BigInteger.Pow(2, 57), C3 = BigInteger.Pow(3, 28);
    BigInteger As = BigInteger.Pow(2, 44) * BigInteger.Pow(3, 9), Bs = 4040; BigInteger A2 = BigInteger.Pow(2, 25) * BigInteger.Pow(3, 21); int bad2 = 0;
    var st = new Stack<(long s, int j, int i, List<(long s, int j, int i)> path)>();
    st.Push((1, 0, 0, new List<(long, int, int)> { (1, 0, 0) }));
    int found = 0, bad = 0; bool win = false;
    while (st.Count > 0) {
      var (s, j, i, path) = st.Pop();
      for (int mv = 0; mv < 2; mv++) {
        long s2; int j2 = j + 1, i2 = i + mv;
        if (mv == 0) s2 = 2 * s; else { if (s % 3 != 2) continue; s2 = (2 * s - 1) / 3; }
        if (BigInteger.Pow(2, j2) * C3 > C2n * BigInteger.Pow(3, i2)) continue;
        var p2 = new List<(long s, int j, int i)>(path) { (s2, j2, i2) };
        if (i2 < 29) { st.Push((s2, j2, i2, p2)); continue; }
        found++;
        var states = p2.Select(t => (A: BigInteger.Pow(2, t.j) * BigInteger.Pow(3, 29 - t.i), B: (BigInteger)t.s)).ToList();
        if (s2 != 839 && !states.Any(q => q.A >= A2 && q.A + q.B >= A2 + 4616)) bad2++;
        if (s2 == 839) { win = states.All(q => q.A <= As && q.A + q.B <= As + Bs) && states.Any(q => q.A == As && q.B == Bs); }
        else if (!states.Any(q => q.A >= As && q.A + q.B >= As + Bs)) bad++;
      }
    }
    Console.WriteLine($"terminal paths {found}; winner (839) maximum is A u + 4040: {win}; other paths not above it: {bad}");
    Console.WriteLine($"outside the cap exceeds winner: {3 * BigInteger.Pow(2, 57) - As > Bs}");
    Console.WriteLine($"other eleven paths below the second peak: {bad2}; cap exit above it: {6 * BigInteger.Pow(4, 28) + 2 > A2 + 4616}");
    // gate table: allowed e mod 6 by w mod 9
    foreach (int w in new[] { 1, 2, 4, 5, 7, 8 }) { var a = new List<int>(); for (int e = 0; e < 6; e++) { int t = ((1 << (e + 1)) * w - 1) % 9; if (t % 3 == 0 && t != 0) a.Add(e); } Console.Write($" w={w}:{string.Join(",", a)}"); }
    Console.WriteLine();
    // two attaining progressions
    foreach (var (c0, u0) in new[] { (935, 655279135L), (940, 6718702715L) }) {
      bool ok = true;
      for (int t = 0; t < 4; t++) {
        BigInteger u = u0 + (BigInteger)6973568802L * t, x = BigInteger.Pow(3, 28) * u, q = 3 * x + 1;
        BigInteger num = BigInteger.Pow(2, 20) * (c0 + BigInteger.Pow(2, 56) * u); if (num % BigInteger.Pow(3, 20) != 0) ok = false;
        BigInteger z = num / BigInteger.Pow(3, 20) - 1, v = z, pk = z; int n = 0;
        ok &= !z.IsEven && z < x && 3 * z >= 2 * x - 1 && (u % 3 == 1 || u % 9 == 8);
        while (v != q && n < 300) { v = v.IsEven ? v / 2 : (3 * v + 1) / 2; n++; if (v < x) { ok = false; break; } if (v > pk) pk = v; }
        ok &= n == 76 && pk == 4616 + A2 * u;
      }
      Console.WriteLine($"progression c={c0}: {(ok ? "OK (76 steps, peak 4616+2^25*3^21*u)" : "FAIL")}, u0 mod 9 = {u0 % 9}");
    }
    // Codex whole-parent certificates
    foreach (var (A, m0, m1, w0, w1) in new[] { (1246554351L, 1066129951L, 2086760687L, "1", "111101111100"), (791440623L, 676888699L, 1722258591L, "1", "111110111100") }) {
      bool ok = true;
      for (long k = 0; k < 8; k++) {
        long n = A + 1358954496L * k, u = k / 2, m = (k % 2 == 0 ? m0 + 2324522934L * u : m1 + 2176782336L * u); string w = k % 2 == 0 ? w0 : w1;
        long a = n, b = m; for (int i = 0; i < 25; i++) a = a % 2 == 0 ? a / 2 : (3 * a + 1) / 2;
        foreach (char ch in w) { if (b % 2 != ch - '0') ok = false; b = b % 2 == 0 ? b / 2 : (3 * b + 1) / 2; }
        ok &= a == b && m > 0 && m < n;
      }
      Console.WriteLine($"Codex parent A={A}: {(ok ? "OK" : "FAIL")}");
    }
    foreach (long s in new long[] { 839, 91, 27, 3617 }) {
      var orbit = new List<long> { s }; long v = s; while (v != 1) { v = v % 2 == 0 ? v / 2 : (3 * v + 1) / 2; orbit.Add(v); }
      double r = 1, pk = 1; int odd = 0;
      for (int k = orbit.Count - 2; k >= 0; k--) { bool o = orbit[k] % 2 == 1; r *= o ? 2.0 / 3 : 2.0; if (o) odd++; pk = Math.Max(pk, r); }
      Console.WriteLine($"s={s}: odd {odd}, steps {orbit.Count - 1}, peak scale {pk:F1}, cycle value {2 * Math.Pow(4.0 / 3, odd - 1):E3}, ratio {pk / (2 * Math.Pow(4.0 / 3, odd - 1)):E3}");
    }
  }
}