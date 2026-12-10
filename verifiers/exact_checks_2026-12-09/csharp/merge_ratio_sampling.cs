using System;
using System.Diagnostics;
// Monte Carlo estimate of p_t = a_t / s_t : among x whose first t prefixes do not contract,
// the share with no smaller m whose orbit passes through y = T^t x. Large-x (3-adic) model.
class P {
  static readonly UInt128[] P3 = new UInt128[81];
  static double Tg, Tc, D; static int Tl, Tr; static long nodes;
  static readonly double LE = -Math.Log(2), LO = Math.Log(1.5);
  // true if some other inverse word from v gives a smaller origin
  static UInt128 TU; static bool Search(UInt128 v, int k, double g, UInt128 U, int len, int odd) {
    if (len > 0) {
      bool same = len == Tl && odd == Tr;
      if (same ? U > TU : g > Tg + 1e-12) return true;
    }
    if (++nodes > 4000000 || len >= 600) return false;
    if (k > 0 && v % 3 == 2) {
      double g2 = g + LO;
      if (g2 >= Tg - D && Search(((2 * v - 1) / 3) % P3[k - 1], k - 1, g2, 2 * U + P3[Math.Min(odd, 80)], len + 1, odd + 1)) return true;
    }
    double g1 = g + LE;
    if (g1 >= Tg - D && Search((2 * v) % P3[k], k, g1, 2 * U, len + 1, odd)) return true;
    return false;
  }
  static UInt128 Rand128(Random r, UInt128 m) { UInt128 a = ((UInt128)(ulong)r.NextInt64() << 64) ^ ((UInt128)(ulong)r.NextInt64() << 1) ^ (UInt128)(uint)r.Next(); return a % m; }
  static void Main() {
    P3[0] = 1; for (int i = 1; i <= 80; i++) P3[i] = P3[i - 1] * 3;
    double alpha = Math.Log(2) / Math.Log(3);
    var sw = Stopwatch.StartNew(); var rnd = new Random(20261128);
    foreach (int t in new[] { 0, 1, 5, 10, 20, 30, 40, 50, 60, 70 }) {
      // N[i,b] = number of survivor completions from i letters with b odd
      var N = new double[t + 2, t + 2];
      for (int b = 0; b <= t; b++) N[t, b] = 1;
      for (int i = t - 1; i >= 0; i--) for (int b = 0; b <= i; b++) {
        double s = 0;
        if (b + 1 > alpha * (i + 1)) s += N[i + 1, b + 1];
        if (b > alpha * (i + 1)) s += N[i + 1, b];
        N[i, b] = s;
      }
      double st = N[0, 0] / Math.Pow(2, t);
      foreach (double depth in new[] { 7.0 }) {
        D = depth; int trials = 0, good = 0, capped = 0; var r = new Random(1000 + t);
        var slot = Stopwatch.StartNew();
        while (trials < (t == 1 || t >= 60 ? 40000 : 4000) && slot.Elapsed.TotalSeconds < 25) {
          // uniform survivor word, spine value y and offset
          UInt128 mod = P3[80]; UInt128 v = 0; for (int q = 0; q < 80; q++) v = v * 3 + (uint)r.Next(3); int b = 0;
          var w = new int[t];
          for (int i = 0; i < t; i++) {
            double odd = (b + 1 > alpha * (i + 1)) ? N[i + 1, b + 1] : 0;
            w[i] = r.NextDouble() * N[i, b] < odd ? 1 : 0; b += w[i];
          }
          // forward: x -> (3x+1)/2 or x/2, 3-adically
          UInt128 half = (mod + 1) / 2;
          for (int i = 0; i < t; i++) {
            if (w[i] == 1) { UInt128 a3 = (v + v) % mod; a3 = (a3 + v) % mod; v = (a3 + 1) % mod; }
            v = (v % 2 == 0) ? v / 2 : (v - 1) / 2 + half;
          }
          // spine offset: m = y/gain - c, read the word backwards
          TU = 0; { int q = 0; for (int i = t - 1; i >= 0; i--) { if (w[i] == 1) { TU = 2 * TU + P3[q]; q++; } else TU = 2 * TU; } }
          Tg = b * Math.Log(3) - t * Math.Log(2); Tl = t; Tr = b; nodes = 0;
          bool beaten = false;
          // walk the known path backwards from y; search every side branch, and everything beyond x
          { UInt128 u = v; int k = 80, len = 0, od = 0; double g = 0; UInt128 cc = 0;
            for (int i = t - 1; i >= -1 && !beaten; i--) {
              int spine = i >= 0 ? w[i] : -1;
              if (spine != 1 && k > 0 && u % 3 == 2 && g + LO >= Tg - D)
                beaten = Search(((2 * u - 1) / 3) % P3[k - 1], k - 1, g + LO, 2 * cc + P3[od], len + 1, od + 1);
              if (!beaten && spine != 0 && g + LE >= Tg - D)
                beaten = Search((2 * u) % P3[k], k, g + LE, 2 * cc, len + 1, od);
              if (i < 0) break;
              if (spine == 1) { if (u % 3 != 2) throw new Exception("spine illegal"); u = ((2 * u - 1) / 3) % P3[k - 1]; k--; g += LO; cc = 2 * cc + P3[od]; od++; }
              else { u = (2 * u) % P3[k]; g += LE; cc = 2 * cc; }
              len++;
            }
          }
          trials++; if (!beaten) good++; if (nodes > 4000000) capped++;
        }
        double p = (double)good / trials, se = Math.Sqrt(p * (1 - p) / trials);
        Console.WriteLine($"t={t,3} D={depth}: p={p:F4} +- {se:F4}  trials={trials} capped={capped}  s_t={st:E3}  -log2(p*s_t)/t={(t > 0 ? -Math.Log2(p * st) / t : 0):F4}");
        if (sw.Elapsed.TotalSeconds > 200) return;
      }
    }
  }
}