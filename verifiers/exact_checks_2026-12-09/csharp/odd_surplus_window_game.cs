using System;
using System.Diagnostics;
// V_n(s) = best guaranteed value of (#O - #E) over n inverse moves from a 3-adic unit known mod 3^W;
// after a move O the new top ternary digit is chosen by an adversary.
class P {
  static void Main() {
    var sw = Stopwatch.StartNew();
    for (int W = 2; W <= 15; W++) {
      int M = (int)Math.Pow(3, W), T = M / 3;
      var E = new int[M]; var O = new int[M];
      for (int s = 0; s < M; s++) {
        if (s % 3 == 0) continue;
        E[s] = (int)(2L * s % M); O[s] = -1;
        if (s % 3 == 2) { int t = (int)((2L * s - 1) / 3 % T); if (t % 3 != 0 || T == 1) O[s] = t; }
      }
      var V = new int[M]; var U = new int[M]; int n = 0, found = -1; int lim = 4000; double rate = 0;
      while (n < lim && sw.Elapsed.TotalSeconds < 150) {
        int mn = int.MaxValue;
        for (int s = 1; s < M; s++) {
          if (s % 3 == 0) continue;
          int best = V[E[s]] - 1; int t = O[s];
          if (t >= 0) { int w = V[t]; if (V[t + T] < w) w = V[t + T]; if (V[t + 2 * T] < w) w = V[t + 2 * T]; if (w + 1 > best) best = w + 1; }
          U[s] = best; if (best < mn) mn = best;
        }
        var tmp = V; V = U; U = tmp; n++;
        if (mn >= 1) { found = n; break; }
        if (n % 200 == 0) { rate = (double)mn / n; if (rate < -0.005 && n >= 400) break; }
      }
      Console.WriteLine(found > 0 ? $"W={W}: every unit has a {found}-move strategy with surplus >= 1" : $"W={W}: none up to n={n} (min V_n/n = {rate:F4})");
      if (found > 0 || sw.Elapsed.TotalSeconds >= 150) break;
    }
  }
}