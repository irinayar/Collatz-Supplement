using System;
using System.Collections.Generic;
using System.Numerics;
class P {
  static void Main() {
    var C = BigInteger.Pow(4, 28);
    // all words from auxiliary 1 with scale <= C29, stopped at 29th odd move
    var roots = new List<(long s, int j)>();
    var st = new Stack<(long s, int j, int i)>(); st.Push((1, 0, 0));
    BigInteger num = 2 * C, den = BigInteger.Pow(3, 28);
    while (st.Count > 0) { var (s, j, i) = st.Pop(); for (int m = 0; m < 2; m++) { long s2; int j2 = j + 1, i2 = i + m; if (m == 0) s2 = 2 * s; else { if (s % 3 != 2) continue; s2 = (2 * s - 1) / 3; } if (BigInteger.Pow(2, j2) * den > num * BigInteger.Pow(3, i2)) continue; if (i2 == 29) roots.Add((s2, j2)); else st.Push((s2, j2, i2)); } }
    Console.WriteLine($"prefix words: {roots.Count}");
    long nodes = 0; int bad = 0, tested = 0;
    for (int t = 0; t < 200; t++) {
      BigInteger u = 7543 + (BigInteger)13122 * t, x = BigInteger.Pow(3, 28) * u, H = 2 + 6 * C * u;
      foreach (var (s, j) in roots) {
        // physical root state, and prefix peak must be below H to matter
        BigInteger w = s + BigInteger.Pow(2, j) * u;
        // roots whose prefix peak is not below H cannot give height below H
        BigInteger pk = 0, aux = 1; if (s == 1 || s >= 3357) continue;
        var q = new Stack<BigInteger>(); q.Push(w); tested++;
        while (q.Count > 0) {
          var v = q.Pop(); nodes++;
          if (v % 3 == 0) continue;            // only doublings remain, all >= x
          if (2 * v < H) q.Push(2 * v);
          if (v % 3 == 2) { var o = (2 * v - 1) / 3; if (o < x) { bad++; } else if (o < H) q.Push(o); }
        }
      }
    }
    Console.WriteLine($"u = 7543+13122t, t<200: root searches {tested}, states {nodes}, completions below the cycle height: {bad}");
    bool ok = true;
    for (int t = 0; t < 6; t++) {
      BigInteger u = BigInteger.Parse("471322236493") + BigInteger.Parse("564859072962") * t, x = BigInteger.Pow(3, 28) * u, qq = 3 * x + 1, H = 2 + 6 * C * u;
      BigInteger nz = BigInteger.Pow(2, 25) * (1 + BigInteger.Pow(2, 57) * u); if (nz % BigInteger.Pow(3, 24) != 0) ok = false;
      BigInteger z = nz / BigInteger.Pow(3, 24) - 1, v = z, peak = z; int n = 0;
      ok &= !z.IsEven && z < x && 3 * z >= 2 * x - 1 && u % 6561 == 982;
      while (v != qq && n < 200) { v = v.IsEven ? v / 2 : (3 * v + 1) / 2; n++; if (v < x) { ok = false; break; } if (v > peak) peak = v; }
      ok &= n == 82 && peak == H;
    }
    Console.WriteLine($"attaining family t=0..5: {(ok ? "OK (82 steps, peak 2+6*4^28*u)" : "FAIL")}");
  }
}