// Own check of the midpoint CRT, Fourier/support, entropy and logarithmic-budget notes of 6 December (data only).
// Compile: csc /r:System.Numerics.dll twelve_midpoint_check.cs.txt   (C# 5)
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class P {
  static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = a % m; if (r < 0) r += m; return r; }
  static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger r0 = Mod(a, m), r1 = m, s0 = 1, s1 = 0; while (r1 != 0) { BigInteger q = r0 / r1; BigInteger t = r0 - q * r1; r0 = r1; r1 = t; t = s0 - q * s1; s0 = s1; s1 = t; } return Mod(s0, m); }
  static double F(double a) { return a * Math.Log(a) - (a - 1) * Math.Log(a - 1); }
  static double Fp(double a) { return Math.Log(a / (a - 1)); }
  static void Main() {
    // (1) capacity chart for width 10^6
    int[][] rA = { new[] {2,3}, new[] {4,6}, new[] {6,10}, new[] {8,13}, new[] {10,16}, new[] {12,19} };
    StringBuilder sb = new StringBuilder();
    foreach (int[] ra in rA) { long w = 1000000; long a = 1 + w / (1L << (ra[1] + 1)); long b = 1 + w / (2 * (long)Math.Pow(3, ra[0])); sb.Append("(" + ra[0] + "," + ra[1] + "," + Math.Min(a, b) + ") "); }
    Console.WriteLine("capacities (r,A,cap): " + sb + " (printed (2,3,55556),(4,6,6173),(6,10,489),(8,13,62),(10,16,8),(12,19,1)); 3^8*2^14=" + (BigInteger.Pow(3, 8) * BigInteger.Pow(2, 14)));
    // (2) midpoint relations on actual trajectories
    bool okm = true; int tested = 0; Random rnd = new Random(12345);
    for (int trial = 0; trial < 3000; trial++) {
      BigInteger x = 3 + 4 * (BigInteger)rnd.Next(1, 1000000) + 2 * 0; if (x.IsEven) x += 1;
      // accelerated odd trajectory: x_{j+1} = (3 x_j + 1)/2^{a_j}
      int steps = 9; BigInteger[] xs = new BigInteger[steps + 1]; int[] av = new int[steps]; xs[0] = x; bool good = true;
      for (int j = 0; j < steps; j++) { BigInteger y = 3 * xs[j] + 1; int a = 0; while (y.IsEven) { y /= 2; a++; } av[j] = a; xs[j + 1] = y; }
      int p = 4, q = 5; // split at the odd midpoint after p steps
      // c_u = sum_{j=0}^{p-1} 3^{p-1-j} 2^{A_j}, A_j = a_0+..+a_{j-1}
      int[] A = new int[steps + 1]; for (int j = 0; j < steps; j++) A[j + 1] = A[j] + av[j];
      BigInteger cu = 0; for (int j = 0; j < p; j++) cu += BigInteger.Pow(3, p - 1 - j) * BigInteger.Pow(2, A[j]);
      BigInteger cv = 0; for (int j = 0; j < q; j++) cv += BigInteger.Pow(3, q - 1 - j) * BigInteger.Pow(2, A[p + j] - A[p]);
      BigInteger Ap = A[p], B = A[p + q] - A[p]; BigInteger m = xs[p], y2 = xs[p + q];
      if (BigInteger.Pow(2, A[p]) * m != BigInteger.Pow(3, p) * x + cu) okm = false;
      if (BigInteger.Pow(2, (int)B) * y2 != BigInteger.Pow(3, q) * m + cv) okm = false;
      BigInteger P3 = BigInteger.Pow(3, p); BigInteger H = BigInteger.Pow(2, (int)B + 1);
      if (Mod(m, P3) != Mod(Inv(BigInteger.Pow(2, A[p]), P3) * cu, P3)) okm = false;
      if (Mod(m, H) != Mod(Inv(BigInteger.Pow(3, q), H) * (BigInteger.Pow(2, (int)B) - cv), H)) okm = false;
      tested++; }
    Console.WriteLine("midpoint relations 2^A m = 3^p x + c_u, 2^B y = 3^q m + c_v, m = 2^-A c_u mod 3^p, m = 3^-q (2^B - c_v) mod 2^(B+1): " + okm + " (" + tested + " trajectories, p=4, q=5)");
    // (3) Fourier note: endpoint residue sets; exponents in {1,2}
    foreach (int p in new int[] { 2, 3, 4 }) {
      BigInteger P3 = BigInteger.Pow(3, p); HashSet<BigInteger> s12 = new HashSet<BigInteger>(), sAll = new HashSet<BigInteger>();
      int amax = 2 * p + 24;
      Action<int[], HashSet<BigInteger>> add = null;
      // enumerate words with exponents in [1,amax] for sAll (limit p<=3 for size), in {1,2} for s12
      int total12 = 1 << p; for (int w = 0; w < total12; w++) { int[] ex = new int[p]; for (int j = 0; j < p; j++) ex[j] = 1 + ((w >> j) & 1); BigInteger c = 0; int Aj = 0; for (int j = 0; j < p; j++) { c += BigInteger.Pow(3, p - 1 - j) * BigInteger.Pow(2, Aj); Aj += ex[j]; } s12.Add(Mod(Inv(BigInteger.Pow(2, Aj), P3) * c, P3)); }
      if (p <= 3) { int[] ex = new int[p]; Action<int> rec = null; rec = delegate(int j) { if (j == p) { BigInteger c = 0; int Aj = 0; for (int i = 0; i < p; i++) { c += BigInteger.Pow(3, p - 1 - i) * BigInteger.Pow(2, Aj); Aj += ex[i]; } sAll.Add(Mod(Inv(BigInteger.Pow(2, Aj), P3) * c, P3)); return; } for (int a = 1; a <= amax; a++) { ex[j] = a; rec(j + 1); } }; rec(0); }
      bool noMult3 = true; foreach (BigInteger r in s12) if (r % 3 == 0) noMult3 = false; foreach (BigInteger r in sAll) if (r % 3 == 0) noMult3 = false;
      Console.WriteLine("p=" + p + ": distinct endpoint residues with exponents in {1,2}: " + s12.Count + " (units " + (2 * (int)BigInteger.Pow(3, p - 1)) + ")" + (p <= 3 ? "; unrestricted exponents <= " + amax + ": " + sAll.Count : "") + "; no multiple of 3 occurs: " + noMult3);
    }
    // (4) entropy
    double al = Math.Log(3, 2); double fa = F(al); double delta = Math.Log(3) - fa;
    Console.WriteLine("f(log2 3) = " + fa.ToString("R") + " (printed 1.0436328158572925); delta = " + delta.ToString("R") + " (printed 0.054979472810817276)");
    double lo = 1.01, hi = 3; for (int i = 0; i < 200; i++) { double mid = (lo + hi) / 2; if (F(mid) < Math.Log(3)) lo = mid; else hi = mid; }
    Console.WriteLine("threshold alpha with f(alpha)=ln 3: " + lo.ToString("R") + " (printed 1.6417941207721238); log2(28/9) = " + Math.Log(28.0 / 9, 2) + " < threshold: " + (Math.Log(28.0 / 9, 2) < lo));
    StringBuilder sb2 = new StringBuilder(); foreach (int p in new int[] { 0, 10, 25, 50, 100, 200 }) sb2.Append((100 * Math.Exp(-delta * p)).ToString("R") + " "); Console.WriteLine("100 exp(-delta p), p=0,10,25,50,100,200: " + sb2);
    // S_{p,A} recurrence vs binomial
    { bool okb = true; int pmax = 6, Amax = 14; BigInteger[,] bin = new BigInteger[40, 40]; for (int n = 0; n < 40; n++) { bin[n, 0] = 1; for (int k = 1; k <= n; k++) bin[n, k] = bin[n - 1, k - 1] + (k <= n - 1 ? bin[n - 1, k] : 0); }
      List<BigInteger>[,] S = new List<BigInteger>[pmax + 2, Amax + 1]; // residues mod 3^p as sets
      HashSet<BigInteger>[,] Sset = new HashSet<BigInteger>[pmax + 2, Amax + 1];
      for (int p = 0; p <= pmax; p++) for (int A = 0; A <= Amax; A++) Sset[p, A] = new HashSet<BigInteger>();
      Sset[0, 0].Add(0);
      for (int p = 0; p < pmax; p++) for (int A = 0; A <= Amax; A++) { if (Sset[p, A].Count == 0) continue; BigInteger P3n = BigInteger.Pow(3, p + 1); for (int a = 1; A + a <= Amax; a++) foreach (BigInteger s in Sset[p, A]) { BigInteger v = Mod(Inv(BigInteger.Pow(2, a), P3n) * (3 * s + 1), P3n); Sset[p + 1, A + a].Add(v); } }
      for (int p = 1; p <= pmax; p++) for (int A = p; A <= Amax; A++) { if (Sset[p, A].Count > bin[A - 1, p - 1]) okb = false; }
      Console.WriteLine("|S_{p,A}| <= binom(A-1,p-1) for p<=6, A<=14 (recurrence by exact residues): " + okb + "; e.g. |S_{4,9}| = " + Sset[4, 9].Count + " vs " + bin[8, 3]); }
    // concavity inequality
    { bool okc = true; double a0 = Math.Log(3, 2); for (int p = 5; p <= 400; p += 7) for (int K = p; K <= 3 * p; K += 3) { double lhs = p * F((double)K / p); double rhs = p * F(a0) + Fp(a0) * Math.Max(0, K - p * a0); if (lhs > rhs + 1e-9) okc = false; } Console.WriteLine("p f(K/p) <= p f(alpha*) + f'(alpha*) max(0,K - p alpha*) (grid p<=400): " + okc + "; f'(alpha*) = " + Fp(a0)); }
    // (5) logarithmic budget
    foreach (double z in new double[] { 9, 101, 1e6 }) { bool okl = true; double maxratio = 0; double S0 = 0;
      for (int p = 2; p <= 20000; p++) { // E_p bound = 1/(3z) + (1/3) sum_{j=0}^{p-2} 1/(z+6 floor(j/2)) ; claimed <= 1/z + (1/9) ln(1+3p/z)
        int j = p - 2; S0 += 1.0 / (z + 6 * Math.Floor(j / 2.0)); double bnd = 1 / (3 * z) + S0 / 3; double cl = 1 / z + Math.Log(1 + 3 * p / z) / 9; if (bnd > cl + 1e-15) okl = false; if (bnd / cl > maxratio) maxratio = bnd / cl; }
      Console.WriteLine("z=" + z + ": 1/(3z)+(1/3)sum <= 1/z+(1/9)ln(1+3p/z) for 2<=p<=20000: " + okl + "; max ratio " + maxratio.ToString("F4")); }
    { StringBuilder sb3 = new StringBuilder(); double z = 101; foreach (int p in new int[] { 100, 1000, 5000, 10000 }) sb3.Append("{p=" + p + ", old=" + ((double)p / (3 * z)).ToString("R") + ", new=" + (1 / z + Math.Log(1 + 3 * p / z) / 9).ToString("R") + "} "); Console.WriteLine("chart z=101: " + sb3); }
    // distinct coprime-to-6 ordering claim: j-th integer >= z coprime to 6 is >= z + 6 floor(j/2)
    { bool okc = true; for (int z = 5; z < 200; z++) { int j = 0; for (int n = z; n < z + 600 && j < 100; n++) if (n % 2 != 0 && n % 3 != 0) { if (n < z + 6 * (j / 2)) okc = false; j++; } } Console.WriteLine("j-th integer >= z coprime to 6 is >= z+6 floor(j/2) (z=5..199, j<100): " + okc); }
  }
}
