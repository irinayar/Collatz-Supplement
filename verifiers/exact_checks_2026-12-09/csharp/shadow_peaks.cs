using System;
using System.Collections.Generic;
using System.Numerics;
class P {
  static BigInteger P2(int k) => BigInteger.Pow(2, k);
  static BigInteger P3(int k) => BigInteger.Pow(3, k);
  // compare 2^j/3^i with 2^J/3^I
  static int Cmp(int j, int i, int J, int I) => (P2(j) * P3(I)).CompareTo(P2(J) * P3(i));
  static void Main() {
    // (1) inverse enumeration from auxiliary root 1: R_N for N<=29
    var ends = new List<(long s, int moves)>();
    for (int N = 1; N <= 29; N++) {
      int cj = 2 * N - 1, ci = N - 1;           // C_N = 2(4/3)^(N-1) = 2^(2N-1)/3^(N-1)
      int bj = cj, bi = ci; long nodes = 0;
      var st = new Stack<(long s, int j, int i, int pj, int pi)>(); st.Push((1, 0, 0, 0, 0));
      while (st.Count > 0) {
        var (s, j, i, pj, pi) = st.Pop(); nodes++;
        for (int mv = 0; mv < 2; mv++) {
          long s2; int j2 = j + 1, i2 = i + mv;
          if (mv == 0) s2 = 2 * s; else { if (s % 3 != 2) continue; s2 = (2 * s - 1) / 3; }
          if (Cmp(j2, i2, cj, ci) > 0) continue;
          int qj = pj, qi = pi; if (Cmp(j2, i2, pj, pi) > 0) { qj = j2; qi = i2; }
          if (i2 == N) { if (Cmp(qj, qi, bj, bi) < 0) { bj = qj; bi = qi; } if (N == 29) ends.Add((s2, j2)); continue; }
          st.Push((s2, j2, i2, qj, qi));
        }
      }
      if (bj != cj || bi != ci) Console.WriteLine($"N={N}: R_N = 2^{bj}/3^{bi} < cycle");
      if (N == 29) Console.WriteLine($"N=29 nodes {nodes}, terminal paths {ends.Count}");
    }
    // (2) the explicit progression
    BigInteger u0 = 45235971203, step = 62762119218;
    bool ok = true; BigInteger X0 = 0;
    for (int t = 0; t < 6; t++) {
      BigInteger u = u0 + step * t, x = P3(28) * u, q = 3 * x + 1;
      BigInteger num = P2(22) * (1679 + P2(57) * u); if (num % P3(22) != 0) ok = false;
      BigInteger z = num / P3(22) - 1; if (t == 0) X0 = z;
      if (!(z % 2 == 1 && z < x && 3 * z >= 2 * x - 1)) ok = false;
      BigInteger v = z, peak = z; int n = 0;
      while (v != q && n < 200) { v = v.IsEven ? v / 2 : (3 * v + 1) / 2; n++; if (v < x) { ok = false; break; } if (v > peak) peak = v; }
      if (n != 79 || peak != 4040 + P2(44) * P3(9) * u) ok = false;
    }
    Console.WriteLine($"progression replay t=0..5: {(ok ? "OK (79 steps, peak 4040+2^44*3^9*u)" : "FAIL")}; z(u0)={X0}");
    // (3) x = 81
    long best = long.MaxValue; int hits = 0;
    for (long z = 55; z < 81; z += 2) { long v = z, pk = z; for (int n = 0; n < 2000; n++) { v = v % 2 == 0 ? v / 2 : (3 * v + 1) / 2; if (v < 81) break; if (v > pk) pk = v; if (v == 244) { hits++; best = Math.Min(best, pk); break; } } }
    Console.WriteLine($"x=81: hits {hits}, minimum peak {best}");
    // (4) extension: Q_s = P_s (3/4)^(a_s-1)/2 over odd s, all s <= LIM
    const int LIM = 27000000;
    var lr = new double[LIM + 1]; var lp = new double[LIM + 1]; var odd = new short[LIM + 1]; var len = new short[LIM + 1];
    double E = Math.Log(2), O = Math.Log(2.0 / 3), L43 = Math.Log(4.0 / 3);
    var path = new List<long>(2000);
    lr[1] = 0; lp[1] = 0;
    var rec = new List<(double q, long s, int a, int l)>();
    // 2 is reached from 1 by one even inverse
    for (long s = 2; s <= LIM; s++) {
      path.Clear(); long v = s;
      while (v >= s) { path.Add(v); v = v % 2 == 0 ? v / 2 : (3 * v + 1) / 2; }
      double r = lr[v], pk = lp[v]; int a = odd[v], l = len[v];
      for (int k = path.Count - 1; k >= 0; k--) { bool isOdd = (path[k] & 1) == 1; r += isOdd ? O : E; if (isOdd) a++; l++; if (r > pk) pk = r; }
      lr[s] = r; lp[s] = pk; odd[s] = (short)a; len[s] = (short)l;
      if (s % 2 == 1) { double lq = pk + (a - 1) * -L43 - E; if (lq < -1e-9) rec.Add((lq, s, a, l)); }
    }
    // rho_N = min(1, min over s with a_s <= N of Q_s)
    rec.Sort((x, y) => x.a != y.a ? x.a.CompareTo(y.a) : x.q.CompareTo(y.q));
    double cur = 0; int maxN = 1 + (int)Math.Floor(Math.Log(LIM / 2.0) / L43); int k0 = 0; double prev = -1; int from = 29;
    for (int N = 29; N <= maxN; N++) {
      while (k0 < rec.Count && rec[k0].a <= N) { if (rec[k0].q < cur) cur = rec[k0].q; k0++; }
      double R = Math.Exp(cur) * 2 * Math.Pow(4.0 / 3, N - 1);
      if (prev >= 0 && Math.Abs(R - prev) > 1e-6) { Console.WriteLine($"R_N = {prev:F1} for {from} <= N <= {N - 1}"); from = N; }
      prev = R;
    }
    Console.WriteLine($"R_N = {prev:F1} for {from} <= N <= {maxN}");
    // check the structural inequality Q_s >= (2/3) s (3/4)^a on all improving s
    int viol = 0; foreach (var (q, s, a, l) in rec) if (q < Math.Log(2.0 / 3) + Math.Log(s) - a * L43 - 1e-9) viol++;
    Console.WriteLine($"improving odd s up to limit: {rec.Count}; inequality violations: {viol}");
  }
}