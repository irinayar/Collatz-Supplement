// Own check of the supporting examples of K194-K202 (constant C_64, cell count, K195, K196 minimiser, K197 maxima, K202). Data only.
// Compile: csc /r:System.Numerics.dll twelve_stopped_check.cs.txt   (C# 5)
using System;
using System.Collections.Generic;
using System.Numerics;

class P {
  static void Main() {
    // K194: cell-count regression (n,W,M,r,c)=(7,1,4,0,1)
    { int n = 7; int H = (4 * n - 2) / 3; int W = H - n; int M = 4, r = 0; int c = 1 + (W - r) / M; Console.WriteLine("K194 tuple: H=" + H + " W=" + W + " c=" + c + " cM=" + (c * M) + " 2W=" + (2 * W) + " cM>2W: " + (c * M > 2 * W)); }
    bool cm = true; for (int W = 1; W < 60; W++) for (int M = 1; M < 130; M++) for (int r = 0; r < Math.Min(M, W + 1); r++) { int c = 1 + (W - r) / M; if (M <= 2 * W && c * M > 2 * W) cm = false; }
    Console.WriteLine("K194: cM<=2W whenever M<=2W, 0<=r<min(M,W+1), W<60, M<130: " + cm);
    // K194: C_64 recurrence
    int G = 64; int EM = 200;
    BigInteger[][] N = new BigInteger[G + 1][]; for (int g = 0; g <= G; g++) N[g] = new BigInteger[EM + 1];
    N[0][0] = 1;
    for (int g = 0; g < G; g++) for (int E = 0; E <= EM; E++) { BigInteger v = N[g][E]; if (v == 0) continue;
      for (int e = 1; E + e <= EM; e++) { if (1000 * BigInteger.Pow(2, E + e) <= 1001 * BigInteger.Pow(3, g + 1)) N[g + 1][E + e] += v; else break; } }
    // C = sum_{g<64,E} N/3^(g+1) + (1001/1000) sum_E N_64,E / 2^E ; common denominator 3^64 * 2^EM * 1000
    BigInteger den = BigInteger.Pow(3, G) * BigInteger.Pow(2, EM) * 1000, num = 0;
    for (int g = 0; g < G; g++) for (int E = 0; E <= EM; E++) if (N[g][E] != 0) num += N[g][E] * BigInteger.Pow(3, G - g - 1) * BigInteger.Pow(2, EM) * 1000;
    for (int E = 0; E <= EM; E++) if (N[G][E] != 0) num += 1001 * N[G][E] * BigInteger.Pow(3, G) * BigInteger.Pow(2, EM - E);
    BigInteger pn = BigInteger.Parse("80147532093873483207202441389202356216370417427993932413259609"), pd = BigInteger.Parse("116072302821007019464487645911519890966854661759054802751324160");
    Console.WriteLine("K194 C_64 equals the printed fraction: " + (num * pd == pn * den) + "; <1381/2000: " + (num * 2000 < 1381 * den) + "; value " + ((double)(num * 1000000000 / den) / 1e9));
    // K195
    double[] h = { 0, 2.0 / 7, 3.0 / 7, 5.0 / 7 }, rr = { 5.0 / 8, 1.0 / 2, 2.0 / 3, 9.0 / 10 }; double Acap = 3.0 / 7; double best = 0; int cnt = 0;
    for (int mask = 0; mask < 16; mask++) { double hs = 0, rs = 0; for (int i = 0; i < 4; i++) if ((mask >> i & 1) != 0) { hs += h[i]; rs += rr[i]; } if (hs <= Acap + 1e-12) { cnt++; if (rs > best) best = rs; } }
    double lam = 14.0 / 9; double dual = lam * Acap; for (int i = 0; i < 4; i++) dual += Math.Max(0, rr[i] - lam * h[i]);
    Console.WriteLine("K195: feasible subsets " + cnt + " (expected 6), max " + best + " vs 31/24=" + (31.0 / 24) + "; dual " + dual + " vs 97/72=" + (97.0 / 72));
    // K196: minimiser r
    int L = 256; double bestV = 1e300; int bestR = -1;
    for (int r2 = 0; r2 <= 256; r2++) { double V = (Math.Pow(3, r2) - 1) / Math.Pow(2, L) + (2000.0 / 77) * Math.Pow(1923.0 / 2000, r2 + 1) + (L + 1) / Math.Pow(2, L - 1); if (V < bestV) { bestV = V; bestR = r2; } }
    Console.WriteLine("K196: minimising r = " + bestR + " (V=" + bestV + ")");
    // K197
    int K = 255; BigInteger[][] cc = new BigInteger[K + 1][]; for (int k = 0; k <= K; k++) cc[k] = new BigInteger[K + 2];
    cc[2][2] = 1; BigInteger[] P3 = new BigInteger[K + 2], P2 = new BigInteger[K + 2]; P3[0] = 1; P2[0] = 1; for (int i = 1; i < K + 2; i++) { P3[i] = P3[i - 1] * 3; P2[i] = P2[i - 1] * 2; }
    for (int k = 3; k <= K; k++) for (int a = 0; a <= k; a++) { if (P3[a] > P2[k]) cc[k][a] = cc[k - 1][a] + (a >= 1 ? cc[k - 1][a - 1] : 0); }
    BigInteger bestRatioNum = 0, bestRatioDen = 1, bestPNum = 0, bestPDen = 1; int kb1 = -1, kb2 = -1, mb = 0; BigInteger Lb = 0;
    for (int k = 70; k <= K; k++) {
      BigInteger Lk = 0; for (int a = 0; a <= k; a++) Lk += cc[k][a];
      BigInteger t1 = BigInteger.Pow(2, 71) + 1, t2 = 3 * BigInteger.Pow(2, k - 1) + 3; BigInteger mx = t1 > t2 ? t1 : t2; int m = 0; BigInteger tt = mx; while (tt > 0) { tt >>= 1; m++; }
      BigInteger den2 = BigInteger.Pow(2, m);
      if (Lk * bestRatioDen > bestRatioNum * den2) { bestRatioNum = Lk; bestRatioDen = den2; kb1 = k; mb = m; Lb = Lk; }
      if (Lk * m * bestPDen > bestPNum * den2) { bestPNum = Lk * m; bestPDen = den2; kb2 = k; }
    }
    Console.WriteLine("K197: max of L_k/2^m at k=" + kb1 + " m=" + mb + " L=" + Lb + "; max of m L_k/2^m at k=" + kb2);
    BigInteger g1 = BigInteger.GreatestCommonDivisor(bestRatioNum, bestRatioDen), g2 = BigInteger.GreatestCommonDivisor(bestPNum, bestPDen);
    Console.WriteLine("  reduced values " + (bestRatioNum / g1) + "/" + (bestRatioDen / g1) + " and " + (bestPNum / g2) + "/" + (bestPDen / g2));
    // K202
    double V2 = 0.75; double[] z = { 0, 1.0 / 8, 1.0 / 2, 3.0 / 4, 7.0 / 8 }; double s = 0; foreach (double zi in z) s += Math.Max(0, V2 - zi);
    Console.WriteLine("K202: sum (V-z_i)_+ = " + s + " vs 13/8 = " + (13.0 / 8) + "; 2*(1923/2000)^8 = " + (2 * Math.Pow(1923.0 / 2000, 8)));
  }
}
