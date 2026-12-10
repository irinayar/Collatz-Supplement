using System;
using System.Collections.Generic;
using System.Linq;
// A1: numerical audit of seven:wind-typical: Theorem A sum, Theorem B steps (exact small L), exact DP for L*P(E) and ratio to (1+d)(1+d+eps)
static class P {
  static readonly double LOG23 = Math.Log(3, 2), ALPHA = 1.0 / Math.Log(3, 2);
  static void Main() {
    // (1) Theorem A: sum_{0<n<N} 1/sqrt(n(N-n)) <= pi+2
    double mx = 0; int arg = 0;
    for (int N = 2; N <= 20000; N++) { double s = 0; for (int n = 1; n < N; n++) s += 1.0 / Math.Sqrt((double)n * (N - n)); if (s > mx) { mx = s; arg = N; } if (N == 2 || N == 3 || N == 10 || N == 100 || N == 1000 || N == 20000) Console.WriteLine($"N={N}: sum={s:F6}"); }
    Console.WriteLine($"(1) max over 2<=N<=20000 of the sum = {mx:F6} at N={arg}; pi = {Math.PI:F6}, pi+2 = {Math.PI + 2:F6}");
    Console.WriteLine($"alpha=log_3 2 = {ALPHA:F6}; log2(3/2)={Math.Log(1.5,2):F6}; mean of walk = {ALPHA*Math.Log(1.5,2) - (1-ALPHA):E3}; sigma^2 = {ALPHA*(1-ALPHA)*LOG23*LOG23:F6}; log2(5/3)={Math.Log(5.0/3,2):F6}; 1/(2 log2 3)={1/(2*LOG23):F6}");

    // (2) exact enumeration of Theorem B ingredients for small L
    Console.WriteLine("(2) exact small-L checks: E N(d) <= L P(E);  inclusion E&{count=A} in E1&E2;  P_a(E,count=A) <= P(E1) sup_b P(E2,N2=b)");
    long incViol = 0, rotViol = 0, splitViol = 0, nTests = 0;
    for (int L = 10; L <= 24; L += 2) {
      int A0 = (int)Math.Floor(L / LOG23);
      foreach (int A in new[] { A0, A0 - 1, A0 - 2 }) {
        if (A < 1) continue;
        double eps = L - A * LOG23; if (eps <= 0) continue;
        int m = L / 2;
        foreach (double dl in new[] { 0.0, 0.5, Math.Log(5.0 / 3, 2) + eps, 1.5, 3.0 }) {
          long total = 0, inE = 0; double sumN = 0;
          // E1 and E2 probabilities by enumerating halves
          double p1 = 0; for (int w = 0; w < (1 << m); w++) { double s = 0; bool ok = true; for (int t = 0; t < m; t++) { s += ((w >> t) & 1) == 1 ? LOG23 - 1 : -1; if (s > dl + 1e-12) { ok = false; break; } } if (ok) p1 += Pw(w, m); }
          int m2 = L - m; var sup = new double[m2 + 1];
          for (int w = 0; w < (1 << m2); w++) { // letters of the last m2 positions, index 0 = first of them; sums of the last u letters
            double s = 0; bool ok = true; for (int u = 1; u <= m2; u++) { int idx = m2 - u; s += ((w >> idx) & 1) == 1 ? LOG23 - 1 : -1; if (s < -(dl + eps) - 1e-12) { ok = false; break; } }
            if (ok) { int b = System.Numerics.BitOperations.PopCount((uint)w); sup[b] += Pw(w, m2); }
          }
          double supb = sup.Max();
          double pE = 0; // P_alpha(E, count = A)
          for (long w = 0; w < (1L << L); w++) {
            if (System.Numerics.BitOperations.PopCount((ulong)w) != A) continue;
            total++;
            // g_j
            double[] g = new double[L]; double acc = 0; for (int j = 0; j < L; j++) { g[j] = acc; acc += ((w >> j) & 1) == 1 ? LOG23 - 1 : -1; }
            double gm = g.Max(); int Nd = 0; for (int j = 0; j < L; j++) if (g[j] >= gm - dl - 1e-12) Nd++;
            sumN += Nd;
            // E: all partial sums t=1..L <= dl
            bool inEw = true; double s2 = 0; for (int t = 0; t < L; t++) { s2 += ((w >> t) & 1) == 1 ? LOG23 - 1 : -1; if (s2 > dl + 1e-12) { inEw = false; break; } }
            if (inEw) {
              inE++;
              // check E1, E2 conditions
              double a1 = 0; for (int t = 0; t < m; t++) { a1 += ((w >> t) & 1) == 1 ? LOG23 - 1 : -1; if (a1 > dl + 1e-12) incViol++; }
              double a2 = 0; for (int u = 1; u <= m2; u++) { a2 += ((w >> (L - u)) & 1) == 1 ? LOG23 - 1 : -1; if (a2 < -(dl + eps) - 1e-12) incViol++; }
            }
          }
          pE = inE * Math.Pow(ALPHA, A) * Math.Pow(1 - ALPHA, L - A);
          double EN = sumN / total, LPE = L * (double)inE / total;
          nTests++;
          if (EN > LPE + 1e-9) rotViol++;
          if (pE > p1 * supb * (1 + 1e-12)) splitViol++;
          if (A == A0 && Math.Abs(dl - (Math.Log(5.0 / 3, 2) + eps)) < 1e-12) Console.WriteLine($"  L={L} A={A} eps={eps:F3} delta={dl:F3}: E N={EN:F3}  L P(E)={LPE:F3}  ratio to (1+d)(1+d+eps)={LPE / ((1 + dl) * (1 + dl + eps)):F3};  P_a(E,cnt=A)={pE:E3} <= P(E1)*sup={p1 * supb:E3}");
        }
      }
    }
    Console.WriteLine($"  tests {nTests}: violations of  E N <= L P(E): {rotViol};  inclusion E in E1&E2: {incViol};  splitting inequality: {splitViol}");

    // (3) exact DP: L * P_bridge(E) for large L
    Console.WriteLine("(3) exact DP for L*P_bridge(E)  (E: all partial sums <= delta), and ratio R = L P(E)/((1+d)(1+d+eps))");
    double worst = 0;
    foreach (int L in new[] { 100, 200, 400, 800, 1600, 3200 }) {
      foreach (double target in new[] { 0.0, 0.5, 1.0, 2.0, 4.0, 8.0 }) { // target eps (approx) -> choose A
        int A = (int)Math.Round((L - target) / LOG23); double eps = L - A * LOG23; if (eps <= 0 || eps > Math.Sqrt(L)) continue;
        foreach (double dl in new[] { 0.0, 1.0, Math.Log(5.0 / 3, 2) + eps, 3.0, 6.0 }) {
          double lpe = LP(L, A, dl); double R = lpe / ((1 + dl) * (1 + dl + eps)); worst = Math.Max(worst, R);
          if (L == 800 || target == 0.0 && dl == 0) Console.WriteLine($"  L={L} A={A} eps={eps:F3} delta={dl:F3}: L P(E)={lpe:F3} R={R:F3}");
        }
      }
    }
    Console.WriteLine($"  largest R over the grid: {worst:F3}");
    Console.WriteLine("(3b) reported Monte Carlo of 19 Nov (L P(E) with delta = 0.737+eps) against the exact DP:");
    foreach (var (L, A, rep) in new[] { (100, 63, 6.0), (200, 126, 7.2), (400, 252, 12.3), (800, 504, 24.2), (1600, 1009, 18.1), (3200, 2018, 39.0) }) {
      double eps = L - A * LOG23; double dl = Math.Log(5.0 / 3, 2) + eps; Console.WriteLine($"  L={L} A={A} eps={eps:F3}: exact L P(E) = {LP(L, A, dl):F2}   (reported {rep})");
    }
  }
  static double Pw(int w, int n) { int k = System.Numerics.BitOperations.PopCount((uint)w); return Math.Pow(ALPHA, k) * Math.Pow(1 - ALPHA, n - k); }
  // exact: L * P_uniform(words with A ones : all partial sums <= dl)
  static double LP(int L, int A, double dl) {
    // dp over t, a with probabilities under iid(alpha); allowed iff a*log23 - t <= dl
    double[] cur = new double[A + 2], nxt = new double[A + 2]; cur[0] = 1;
    double[] full = new double[A + 2]; full[0] = 1; double[] fn = new double[A + 2];
    for (int t = 0; t < L; t++) {
      Array.Clear(nxt, 0, nxt.Length);
      for (int a = 0; a <= Math.Min(t, A); a++) {
        double v = cur[a]; if (v == 0) continue;
        // letter 0
        { int a2 = a; if (a2 * LOG23 - (t + 1) <= dl + 1e-12) nxt[a2] += v * (1 - ALPHA); }
        if (a + 1 <= A) { int a2 = a + 1; if (a2 * LOG23 - (t + 1) <= dl + 1e-12) nxt[a2] += v * ALPHA; }
      }
      var tmp = cur; cur = nxt; nxt = tmp;
    }
    double pe = cur[A];
    // P_alpha(count = A) via log-gamma
    double lg = LGam(L + 1) - LGam(A + 1) - LGam(L - A + 1) + A * Math.Log(ALPHA) + (L - A) * Math.Log(1 - ALPHA);
    return L * pe / Math.Exp(lg);
  }
  static double LGam(double x) { // Stirling series for ln Gamma(x), x>=1; use exact sum for small
    if (x < 30) { double s = 0; for (int i = 2; i < (int)x; i++) s += Math.Log(i); return s; }
    return (x - 0.5) * Math.Log(x) - x + 0.5 * Math.Log(2 * Math.PI) + 1 / (12 * x) - 1 / (360 * x * x * x);
  }
}
