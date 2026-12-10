using System;
using System.Linq;
// A1: numerical sanity of the two cited standard facts and of Theorem A with explicit constants.
static class P {
  static readonly double LOG23 = Math.Log(3, 2), AL = 1 / Math.Log(3, 2), TH = Math.Log(1.5, 2);
  static void Main() {
    int NMAX = 6000;
    // persistence of the walk S_k (+TH w.p. AL, -1 else): P(max_{1<=k<=n} S_k <= h); and of its negative ("reflected": P(min >= -h)) 
    double c1max = 0, c1maxRefl = 0;
    foreach (double h in new[] { 0.0, 0.3, 0.6, 1.0, 2.0, 3.0, 5.0, 10.0 }) {
      // state: number of ones a after t steps; S = a*LOG23 - t
      double[] cur = new double[NMAX + 2], nxt = new double[NMAX + 2]; cur[0] = 1;
      double[] curR = new double[NMAX + 2], nxtR = new double[NMAX + 2]; curR[0] = 1;
      double worst = 0, worstR = 0; int wn = 0, wnR = 0;
      for (int t = 0; t < NMAX; t++) {
        Array.Clear(nxt, 0, nxt.Length); Array.Clear(nxtR, 0, nxtR.Length);
        for (int a = 0; a <= t; a++) {
          double v = cur[a]; if (v > 0) { // letter 0: S decreases (allowed for max<=h); letter 1
            nxt[a] += v * (1 - AL);
            if ((a + 1) * LOG23 - (t + 1) <= h + 1e-12) nxt[a + 1] += v * AL; }
          double u = curR[a]; if (u > 0) { // reflected event: min over k of S_k >= -h
            if (a * LOG23 - (t + 1) >= -h - 1e-12) nxtR[a] += u * (1 - AL);
            nxtR[a + 1] += u * AL; }
        }
        var tmp = cur; cur = nxt; nxt = tmp; tmp = curR; curR = nxtR; nxtR = tmp;
        int n = t + 1; double p = 0, pr = 0; for (int a = 0; a <= n; a++) { p += cur[a]; pr += curR[a]; }
        double r = p * Math.Sqrt(n) / (1 + h), rr = pr * Math.Sqrt(n) / (1 + h);
        if (r > worst) { worst = r; wn = n; } if (rr > worstR) { worstR = rr; wnR = n; }
      }
      c1max = Math.Max(c1max, worst); c1maxRefl = Math.Max(c1maxRefl, worstR);
      Console.WriteLine($"h={h}: sup_n P(max<=h) sqrt(n)/(1+h) = {worst:F4} (n={wn});  reflected: {worstR:F4} (n={wnR})");
    }
    Console.WriteLine($"empirical C1 (n<=6000, these h): open {c1max:F4}, reflected {c1maxRefl:F4}");
    // binomial facts
    double supPoint = 0, minLow = 9;
    for (int n = 10; n <= 4000; n += 1) {
      double lg0 = LG(n + 1);
      double best = 0; double lo = 9;
      int jc = (int)Math.Round(AL * n);
      for (int j = Math.Max(0, jc - 3); j <= Math.Min(n, jc + 3); j++) { double p = Math.Exp(lg0 - LG(j + 1) - LG(n - j + 1) + j * Math.Log(AL) + (n - j) * Math.Log(1 - AL)); best = Math.Max(best, p); }
      supPoint = Math.Max(supPoint, best * Math.Sqrt(n));
      for (int j = (int)Math.Ceiling(AL * n - AL * Math.Sqrt(n)); j <= (int)Math.Floor(AL * n + AL * Math.Sqrt(n)); j++) { if (j < 0 || j > n) continue; double p = Math.Exp(lg0 - LG(j + 1) - LG(n - j + 1) + j * Math.Log(AL) + (n - j) * Math.Log(1 - AL)); lo = Math.Min(lo, p * Math.Sqrt(n)); }
      minLow = Math.Min(minLow, lo);
    }
    Console.WriteLine($"binomial: sup_j P(Bin(n,alpha)=j) sqrt(n) <= {supPoint:F4} (10<=n<=4000); min over |A-alpha n|<=alpha sqrt n of P sqrt(n) = {minLow:F4} (c3 candidate)");
    // Theorem A by Monte Carlo with its explicit constants: E #{n<=N : S_n >= max S - delta} <= 2 + C1^2 (1+d)^2 (pi)   (C1 = measured sup)
    var rng = new Random(12345); int N = 1500, reps = 20000; double C1 = Math.Max(c1max, c1maxRefl);
    foreach (double d in new[] { 0.0, 0.5, 1.0, 2.0, 4.0 }) {
      double tot = 0;
      for (int r = 0; r < reps; r++) {
        double s = 0; var S = new double[N + 1]; double mx = 0;
        for (int i = 1; i <= N; i++) { s += rng.NextDouble() < AL ? TH : -1; S[i] = s; if (s > mx) mx = s; }
        int cnt = 0; for (int i = 0; i <= N; i++) if (S[i] >= mx - d) cnt++; tot += cnt;
      }
      Console.WriteLine($"Theorem A, N={N}, delta={d}: Monte Carlo mean {tot / reps:F3}   bound with measured C1: {2 + C1 * C1 * (1 + d) * (1 + d) * (Math.PI + 2):F2}");
    }
  }
  static double LG(double x) { double s = 0; if (x < 40) { for (int i = 2; i < (int)x; i++) s += Math.Log(i); return s; } return (x - 0.5) * Math.Log(x) - x + 0.5 * Math.Log(2 * Math.PI) + 1 / (12 * x) - 1 / (360 * x * x * x); }
}
