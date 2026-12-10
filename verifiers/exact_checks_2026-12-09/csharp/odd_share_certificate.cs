using System;
using System.Diagnostics;
// Odd inverse maps I_e(x) = (2^e x - 1)/3, e <= 6, between 3-adic units. Each unit x has exactly two legal e.
// A rule reads x mod 3^(M+1), takes its designated e with probability 999/1000 and the other with 1/1000.
// Certificate: integers h on units mod Q=3^M with, for every class a,
//   (1/3) sum_t [ sum_e p_e ( e + h(I_e(a+tQ) mod Q) ) ] - h(a) <= lambda.
// Then every stationary mean exponent is <= lambda. Checked in exact integer arithmetic.
class P {
  static void Main() {
    const long S = 1_000_000_000L; var sw = Stopwatch.StartNew();
    for (int M = 1; M <= 13 && sw.Elapsed.TotalSeconds < 120; M++) {
      long Q = 1; for (int i = 0; i < M; i++) Q *= 3; long Q1 = 3 * Q;
      var ea = new byte[Q1]; var eb = new byte[Q1]; var na = new int[Q1]; var nb = new int[Q1];
      for (long x = 1; x < Q1; x++) {
        if (x % 3 == 0) continue; int found = 0;
        for (int e = 1; e <= 6; e++) {
          long num = ((1L << e) * x - 1) % (3 * Q1); if (num < 0) num += 3 * Q1;
          if (num % 3 != 0) continue; long y = num / 3; if (y % 3 == 0) continue;
          if (found == 0) { ea[x] = (byte)e; na[x] = (int)(y % Q); } else { eb[x] = (byte)e; nb[x] = (int)(y % Q); }
          found++;
        }
        if (found != 2) throw new Exception($"legal count {found} at {x}");
      }
      var h = new double[Q]; var g = new double[Q]; double lo = 0, hi = 9; int it = 0;
      double p = 0.999, q = 0.001;
      while (it < 20000 && hi - lo > 2e-7 && sw.Elapsed.TotalSeconds < 120) {
        lo = 1e9; hi = -1e9;
        for (long a = 1; a < Q; a++) {
          if (a % 3 == 0) continue; double s = 0;
          for (int t = 0; t < 3; t++) { long x = a + t * Q; double va = ea[x] + h[na[x]], vb = eb[x] + h[nb[x]]; s += va <= vb ? p * va + q * vb : p * vb + q * va; }
          s /= 3; double d = s - h[a]; if (d < lo) lo = d; if (d > hi) hi = d; g[a] = 0.5 * h[a] + 0.5 * s;
        }
        double base0 = g[1]; for (long a = 1; a < Q; a++) if (a % 3 != 0) h[a] = g[a] - base0; it++;
      }
      // exact check with rounded integer bias and the rule chosen by those integers
      var H = new long[Q]; for (long a = 1; a < Q; a++) if (a % 3 != 0) H[a] = (long)Math.Round(h[a] * S);
      long worst = long.MinValue;
      for (long a = 1; a < Q; a++) {
        if (a % 3 == 0) continue; long tot = 0;
        for (int t = 0; t < 3; t++) { long x = a + t * Q; long va = ea[x] * S + H[na[x]], vb = eb[x] * S + H[nb[x]]; long best = Math.Min(va, vb), other = Math.Max(va, vb); tot += 999 * best + other; }
        long d = tot - 3000 * H[a]; if (d > worst) worst = d;
      }
      double lambda = worst / (3000.0 * S);
      Console.WriteLine($"M={M,2}: exact bound mean exponent <= {lambda:F6}  odd share >= {1 / lambda:F6}  2^lambda/3 = {Math.Pow(2, lambda) / 3:F6}  exactly below 2: {worst < 6000L * S}  (iter {it})");
    }
  }
}