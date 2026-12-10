using System;
using System.Numerics;
class P {
  static void Main() {
    foreach (int M in new[] { 3, 7, 10 }) {
      int Q = (int)Math.Pow(3, M), Q1 = 3 * Q;
      var ea = new int[Q1]; var eb = new int[Q1]; var na = new int[Q1]; var nb = new int[Q1];
      for (long x = 1; x < Q1; x++) { if (x % 3 == 0) continue; int f = 0; for (int e = 1; e <= 6; e++) { long num = ((1L << e) * x - 1) % (3L * Q1); if (num % 3 != 0) continue; long y = num / 3; if (y % 3 == 0) continue; if (f++ == 0) { ea[x] = e; na[x] = (int)(y % Q); } else { eb[x] = e; nb[x] = (int)(y % Q); } } }
      var h = new double[Q]; var g = new double[Q];
      for (int it = 0; it < 400; it++) { for (int a = 1; a < Q; a++) { if (a % 3 == 0) continue; double s = 0; for (int t = 0; t < 3; t++) { int x = a + t * Q; double va = ea[x] + h[na[x]], vb = eb[x] + h[nb[x]]; s += va <= vb ? 0.999 * va + 0.001 * vb : 0.999 * vb + 0.001 * va; } g[a] = 0.5 * h[a] + 0.5 * s / 3; } double b0 = g[1]; for (int a = 1; a < Q; a++) if (a % 3 != 0) h[a] = g[a] - b0; }
      foreach (int seed in new[] { 1, 2 }) {
        var r = new Random(seed); BigInteger X = 1; long sumE = 0; int n = 30000, laps = 0; bool left = false;
        for (int j = 0; j < n; j++) {
          int x = (int)(X % Q1); double va = ea[x] + h[na[x]], vb = eb[x] + h[nb[x]];
          bool designatedA = va <= vb; bool takeA = r.NextDouble() < 0.999 ? designatedA : !designatedA;
          int e = takeA ? ea[x] : eb[x];
          BigInteger num = (X << e) - 1; if (num % 3 != 0) throw new Exception("illegal");
          X = num / 3; if (X % 3 == 0) throw new Exception("non-unit"); sumE += e;
          if (!left && X == 1) laps += e; else left = true;
        }
        // forward check: shortcut steps from X to the first visit to 1
        BigInteger v = X; long steps = 0; while (v != 1) { v = v.IsEven ? v >> 1 : (3 * v + 1) >> 1; steps++; }
        double lnX = BigInteger.Log(X);
        Console.WriteLine($"M={M} seed={seed}: blocks {n}, mean exponent {(double)sumE / n:F4}, endpoint bits {(long)(lnX / Math.Log(2))}, forward steps to 1 = {steps} (path {sumE - laps}), steps/ln = {steps / lnX:F2}");
      }
    }
  }
}