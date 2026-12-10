// Own check of the periodic prefix mask and the one-sided supports of the minimum-support / directed-rank results. Data only.
// Compile: csc twelve_minrank_check.cs.txt  (C# 5)
using System;
using System.Collections.Generic;

class P {
  static long D(int t) { return (long)Math.Floor(t * Math.Log(3, 2) + 1e-12); }
  // does odd m satisfy A_t <= d(t) for all 1<=t<=J ?  (exact 64-bit arithmetic; m < 2^21, J<=12: values < 2^21 * 3^12 < 2^40)
  static bool Ok(long m, int J, out int words) {
    long x = m; long A = 0; words = 0;
    for (int t = 1; t <= J; t++) { long y = 3 * x + 1; int a = 0; while ((y & 1) == 0) { y >>= 1; a++; } A += a; if (A > D(t)) return false; x = y; }
    return true; }
  static void Main() {
    foreach (int J in new int[] { 1, 4, 8, 12 }) {
      long Pp = 1L << (int)(D(J) + 1); int w; long cnt = 0; List<long> R = new List<long>();
      for (long m = 1; m < Pp; m += 2) if (Ok(m, J, out w)) { cnt++; R.Add(m); }
      // check periodicity on another representative
      bool per = true; for (int i = 0; i < R.Count && i < 2000; i += 7) { if (!Ok(R[i] + Pp, J, out w) ) per = false; }
      long bad = 0; for (long m = 1; m < Pp && m < 6000; m += 2) { bool a1 = Ok(m, J, out w), a2 = Ok(m + 5 * Pp, J, out w); if (a1 != a2) bad++; }
      // DP count: C_0(0)=1; C_t(a)=sum_{b<a} C_{t-1}(b) for t<=a<=d(t)
      long[][] C = new long[J + 1][]; for (int t = 0; t <= J; t++) C[t] = new long[D(J) + 2]; C[0][0] = 1;
      for (int t = 1; t <= J; t++) for (long a = t; a <= D(t); a++) { long s = 0; for (long b = 0; b < a; b++) s += C[t - 1][b]; C[t][a] = s; }
      long dp = 0; for (long a = 0; a <= D(J); a++) dp += C[J][a] * (1L << (int)(D(J) - a));
      // R'_J modulo 3P: lifts r+iP, i=0,1,2 not divisible by 3
      List<long> R3 = new List<long>(); foreach (long r in R) for (int i = 0; i < 3; i++) { long v = r + i * Pp; if (v % 3 != 0) R3.Add(v); }
      R3.Sort(); long M3 = 3 * Pp; int n = R3.Count; long best = 0; int jp = 0; long[] ext = new long[2 * n]; for (int i = 0; i < n; i++) { ext[i] = R3[i]; ext[i + n] = R3[i] + M3; }
      long full = 2102 / M3, rem = 2102 % M3; for (int i = 0; i < n; i++) { while (jp < 2 * n && ext[jp] <= ext[i] + rem - 1) jp++; long c = jp - i; if (jp < i) c = 0; if (c > best) best = c; } best += full * n;
      Console.WriteLine("J=" + J + " P=" + Pp + " |R_J|=" + cnt + " (DP " + dp + ") |R'_J|=" + R3.Count + " max survivors in 2102 consecutive integers = " + best + "; periodic checks ok " + per + ", mismatches mod P " + bad);
    }
    // supports: U_T(k) = (sum_{t in J_k} f(t) - floor(|k|/48)*T/64)/3, f(t)=2^{-frac(t log2 3)}
    int Kmax = 9599; double[] f = new double[Kmax + 2]; double l23 = Math.Log(3, 2);
    for (int t = -Kmax; t <= Kmax; t++) { }
    double[] fp = new double[Kmax + 1]; double[] fn = new double[Kmax + 1]; // f(t) for t>=0 and f(-t)
    for (int t = 0; t <= Kmax; t++) { double y = t * l23; double fr = y - Math.Floor(y); fp[t] = Math.Pow(2, -fr); }
    for (int t = 1; t <= Kmax; t++) { double y = -t * l23; double fl = Math.Floor(y); double fr = y - fl; fn[t] = Math.Pow(2, -fr); }   // f(-t)=2^{floor(-t log2 3)}/3^{-t}
    foreach (int T in new int[] { 0, 200, 202 }) {
      double best = 0; int bk = 0; double[] cs = new double[Kmax + 2]; // prefix sums of fp over [0,k-1]
      double run = 0; for (int k = 1; k <= Kmax; k++) { run += fp[k - 1]; double U = (run - Math.Floor(k / 48.0) * T / 64.0) / 3; if (U > best) { best = U; bk = k; } }
      double run2 = 0; for (int k = 1; k <= Kmax; k++) { run2 += fn[k]; double U = (run2 - Math.Floor(k / 48.0) * T / 64.0) / 3; if (U > best) { best = U; bk = -k; } }
      Console.WriteLine("T=" + T + ": largest one-sided support length U_T(k) = " + best.ToString("F9") + " at k=" + bk);
    }
  }
}
