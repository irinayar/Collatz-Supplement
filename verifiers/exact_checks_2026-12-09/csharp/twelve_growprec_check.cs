// Own check of the finite claims of the recovered "Growing ternary precision" development (data only).
// Compile: csc /r:System.Numerics.dll twelve_growprec_check.cs.txt   (C# 5)
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class P {
  static BigInteger Binom(int n, int k) { if (k < 0 || k > n) return 0; BigInteger r = 1; for (int i = 1; i <= k; i++) r = r * (n - k + i) / i; return r; }
  static BigInteger T(BigInteger n) { return n.IsEven ? n / 2 : (3 * n + 1) / 2; }
  // c_w for a composition (a_1..a_b)
  static BigInteger Cw(int[] a, out int s) { int b = a.Length; BigInteger c = 0; s = 0; int[] sj = new int[b + 1]; for (int j = 0; j < b; j++) sj[j + 1] = sj[j] + a[j]; s = sj[b]; for (int j = 0; j < b; j++) c += BigInteger.Pow(3, b - 1 - j) * BigInteger.Pow(2, sj[j]); return c; }
  static void Comps(int p, int r, List<int[]> outl) { int[] cur = new int[p]; Rec(0, r, p, cur, outl); }
  static void Rec(int i, int left, int p, int[] cur, List<int[]> outl) { if (i == p - 1) { if (left >= 1) { cur[i] = left; outl.Add((int[])cur.Clone()); } return; } for (int a = 1; a <= left - (p - 1 - i); a++) { cur[i] = a; Rec(i + 1, left - a, p, cur, outl); } }

  static void Main() {
    // (1) prefix counts: r = 2p
    StringBuilder sb = new StringBuilder();
    for (int p = 1; p <= 11; p++) {
      List<int[]> cs = new List<int[]>(); Comps(p, 2 * p, cs); BigInteger M = BigInteger.Pow(3, p); Dictionary<BigInteger, int> grp = new Dictionary<BigInteger, int>();
      foreach (int[] a in cs) { int s; BigInteger c = Cw(a, out s) % M; int v; grp.TryGetValue(c, out v); grp[c] = v + 1; }
      int mx = 0; foreach (int v in grp.Values) if (v > mx) mx = v;
      sb.Append(p + ":" + cs.Count + "/" + grp.Count + "/" + (2 * BigInteger.Pow(3, p - 1)) + "/" + mx + "  ");
    }
    Console.WriteLine("(p: words/groups/cap/largest group): " + sb);
    Console.WriteLine("  printed: 1:1/1/2/1 2:3/3/6/1 3:10/10/18/1 4:35/33/54/2 5:126/104/162/2 6:462/324/486/4 7:1716/1011/1458/5 8:6435/3157/4374/7 9:24310/9856/13122/11 10:92378/30732/39366/15 11:352716/95625/118098/21");
    // (2) compression ratios
    { bool ok1 = true, ok2 = true; for (int p = 1; p <= 300; p++) { double R = Math.Log(2) + (p - 1) * Math.Log(3), N = (double)Math.Log((double)1) ; /* log binom via lgamma */
        double lb = 0; for (int i = 1; i <= p - 1; i++) lb += Math.Log((double)(p + i) / i); // binom(2p-1,p-1) = prod_{i=1}^{p} (p-1+i)/i ... use direct
        // binom(2p-1,p-1) = binom(2p,p)/2 ; compute log binom(2p,p) = sum_{i=1}^p log((p+i)/i)
        double lbin = 0; for (int i = 1; i <= p; i++) lbin += Math.Log((double)(p + i) / i); lbin -= Math.Log(2);
        double ratio = Math.Exp(R - lbin); double b1 = (8.0 * p + 4) / 3 * Math.Pow(0.75, p), b2 = (4.0 * p + 2) / 3 * Math.Pow(0.75, p);
        if (ratio > b1 * (1 + 1e-12)) ok1 = false; if (p >= 3 && ratio > b2 * (1 + 1e-12)) ok2 = false; }
      Console.WriteLine("R_p/N_p <= ((8p+4)/3)(3/4)^p for 1<=p<=300: " + ok1 + "; <= ((4p+2)/3)(3/4)^p for 3<=p<=300: " + ok2);
      StringBuilder sv = new StringBuilder(); foreach (int p in new int[] { 10, 20, 30, 40, 60 }) { BigInteger num = 100000000 * 2 * BigInteger.Pow(3, p - 1) / Binom(2 * p - 1, p - 1); sv.Append(p + ":" + num + "e-8% "); } Console.WriteLine("chart data 100*2*3^(p-1)/binom(2p-1,p-1): " + sv + " (printed 42.61404230, 3.37262455, 0.23212487, 0.01507826, 0.00005850)"); }
    // (3) repeated pair counterexample
    { int[] Pa = { 1, 2, 5 }, Qa = { 4, 3, 1 }; int s1, s2; BigInteger cP = Cw(Pa, out s1), cQ = Cw(Qa, out s2); Console.WriteLine("c_P = " + cP + ", c_Q = " + cQ + " (printed 23, 185); totals " + s1 + ", " + s2 + "; 162 = 2*3^4: " + (162 == 2 * 81));
      bool okk = true; for (int k = 1; k <= 9; k++) { BigInteger M = BigInteger.Pow(3, 3 * k); Dictionary<BigInteger, int> cl = new Dictionary<BigInteger, int>();
        for (int mask = 0; mask < (1 << k); mask++) { // blocks in order 1..k; c = sum over blocks via c_{XY} = 3^q c_X + 2^r c_Y, all blocks length 3 total 8
          BigInteger c = 0; for (int i = 0; i < k; i++) { BigInteger ci = ((mask >> i) & 1) == 0 ? cP : cQ; c = c * 27 + BigInteger.Pow(2, 8 * i) * ci; } c %= M; int v; cl.TryGetValue(c, out v); cl[c] = v + 1; }
        int sz2 = 0; foreach (int v in cl.Values) if (v != 2) sz2++; if (cl.Count != (1 << (k - 1)) || sz2 != 0) okk = false; }
      Console.WriteLine("  k=1..9 blocks: exactly 2^(k-1) residue classes modulo 3^(3k), all of size 2: " + okk); }
    // (4) concatenation identity and affine image identity
    { Random rnd = new Random(7); bool ok = true; for (int t = 0; t < 500; t++) { int p = rnd.Next(1, 6), q = rnd.Next(1, 6); int[] a = new int[p], b = new int[q]; for (int i = 0; i < p; i++) a[i] = rnd.Next(1, 6); for (int i = 0; i < q; i++) b[i] = rnd.Next(1, 6);
        int sa, sb2; BigInteger ca = Cw(a, out sa), cb = Cw(b, out sb2); int[] ab = new int[p + q]; Array.Copy(a, ab, p); Array.Copy(b, 0, ab, p, q); int sab; BigInteger cab = Cw(ab, out sab);
        if (cab != BigInteger.Pow(3, q) * ca + BigInteger.Pow(2, sa) * cb) ok = false;
        if (cab % 3 == 0) ok = false; if (cab * BigInteger.Pow(2, 0) >= BigInteger.Pow(3, p + q) * BigInteger.Pow(2, sab - (p + q))) ok = false; }
      Console.WriteLine("c_PQ = 3^q c_P + 2^r c_Q, c_w unit mod 3, c_w/3^b < 2^(s-b) on 500 random words: " + ok);
      // actual trajectories: U^b(n) = (3^b n + c_w)/2^s
      bool ok3 = true; for (int t = 0; t < 2000; t++) { BigInteger n = 2 * (BigInteger)rnd.Next(1, 100000) + 1; int b = 7; List<int> a = new List<int>(); BigInteger x = n; for (int j = 0; j < b; j++) { BigInteger y = 3 * x + 1; int v = 0; while (y.IsEven) { y /= 2; v++; } a.Add(v); x = y; }
        int s; BigInteger c = Cw(a.ToArray(), out s); if (BigInteger.Pow(2, s) * x != BigInteger.Pow(3, b) * n + c) ok3 = false; if (Mod2(BigInteger.Pow(3, b) * n + c, s + 1) != BigInteger.Pow(2, s)) ok3 = false; }
      Console.WriteLine("U^b(n) = (3^b n + c_w)/2^s and 3^b n + c_w = 2^s mod 2^(s+1) on 2000 odd starts (b=7): " + ok3); }
    // (5) bridge constants
    { bool ok = true; double[] p0s = { 0.5, 0.55, 0.6, 0.65, 0.7, 0.75 }; foreach (double p0 in p0s) for (int i = 1; i <= 2000; i++) { double th = Math.PI * i / 2000; double phi2 = p0 * p0 / (p0 * p0 + 2 * (1 - p0) * (1 - Math.Cos(th))); double bound = Math.Exp(-16 * th * th / (25 * Math.PI * Math.PI)); if (phi2 > bound * (1 + 1e-12)) ok = false; }
      Console.WriteLine("|phi|^2 <= exp(-16 theta^2/(25 pi^2)) for p0 in [1/2,3/4], theta in (0,pi]: " + ok);
      bool okpm = true; foreach (double p0 in p0s) { for (int d = 1; d <= 60; d++) { double[] pr = new double[600]; pr[0] = 1; // distribution of sum of d geometric(p0) on {1,2,...}: P(X=k)=p0 (1-p0)^(k-1)
          double[] cur = new double[600]; for (int k = 1; k < 600; k++) cur[k] = p0 * Math.Pow(1 - p0, k - 1); double[] acc = (double[])cur.Clone(); for (int rep = 1; rep < d; rep++) { double[] nx = new double[600]; for (int i = 1; i < 600; i++) if (acc[i] > 0) for (int k = 1; i + k < 600; k++) nx[i + k] += acc[i] * cur[k]; acc = nx; }
          double mx = 0; foreach (double v in acc) if (v > mx) mx = v; if (mx >= 2 / Math.Sqrt(d)) okpm = false; } }
      Console.WriteLine("max point mass of a sum of d geometric variables < 2/sqrt(d), d<=60, p0 in {1/2..3/4}: " + okpm);
      bool oks = true; for (int k = 2; k <= 5; k++) for (int b = k; b <= 40; b++) { double tot = 0; int[] d = new int[k]; tot = SumInv(0, b, k, 1.0); if (tot > Math.Pow(2, k) * Math.Pow(b, k / 2.0 - 1) * (1 + 1e-12)) oks = false; }
      Console.WriteLine("sum over compositions of b into k parts of (d_1...d_k)^(-1/2) <= 2^k b^(k/2-1), 2<=k<=5, b<=40: " + oks); }
    // (6) good-word DP vs brute force
    { bool ok = true; foreach (int H in new int[] { 1, 2, 3 }) for (int b = 2; b <= 8; b++) { int Smax = 2 * b + 2; long[][] d = new long[b + 1][]; for (int j = 0; j <= b; j++) d[j] = new long[Smax + 1]; d[0][0] = 1;
          for (int j = 1; j <= b; j++) { int lim = H + (int)Math.Floor(j * Math.Log(3, 2)); for (int r = 1; r <= Smax; r++) { if (r > lim) continue; long sum = 0; for (int v = 0; v < r; v++) sum += d[j - 1][v]; d[j][r] = sum; } }
          // brute force: all compositions of s into b parts with partial sums r_j <= lim_j
          for (int s = b; s <= Smax; s++) { List<int[]> cs = new List<int[]>(); Comps(b, s, cs); long cnt = 0; foreach (int[] a in cs) { int r = 0; bool good = true; for (int j = 1; j <= b; j++) { r += a[j - 1]; if (r > H + Math.Floor(j * Math.Log(3, 2))) good = false; } if (good) cnt++; } if (cnt != d[b][s]) ok = false; } }
      Console.WriteLine("good-word recurrence (2) equals brute-force counts (H=1..3, b=2..8): " + ok); }
    { double al = Math.Log(2, 3); double g = -(al * Math.Log(al, 2) + (1 - al) * Math.Log(1 - al, 2)); Console.WriteLine("gamma = h2(log_3 2) = " + g.ToString("F9") + " (printed 0.949955527)"); }
  }
  static BigInteger Mod2(BigInteger a, int e) { return a % BigInteger.Pow(2, e); }
  static double SumInv(int i, int left, int k, double prod) { if (i == k - 1) { return left >= 1 ? 1 / Math.Sqrt(prod * left) : 0; } double s = 0; for (int d = 1; d <= left - (k - 1 - i); d++) s += SumInv(i + 1, left - d, k, prod * d); return s; }
}
