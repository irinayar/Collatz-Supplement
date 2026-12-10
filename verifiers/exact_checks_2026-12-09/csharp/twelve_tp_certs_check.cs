// Own check of the smaller-meeting certificates (depth 24, ternary depth 10) of the ThreePrimes chat. Data only.
// Row: n = rb mod B and n = rt mod H (H = 3^h); step j; partner steps l; partner m(u) = first + step*u, n(u) = n0 + B*H*u (n0 = least positive member).
// Check: T^j(n(u)) = T^l(m(u)), 0 < m(u) < n(u) for u = 0..3 and for u = 10^7. Compile: csc /r:System.Numerics.dll
using System;
using System.IO;
using System.Numerics;
using System.Collections.Generic;

class P {
  static BigInteger T(BigInteger n) { return n.IsEven ? n / 2 : (3 * n + 1) / 2; }
  static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = a % m; if (r < 0) r += m; return r; }
  static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger r0 = Mod(a, m), r1 = m, s0 = 1, s1 = 0; while (r1 != 0) { BigInteger q = r0 / r1; BigInteger t = r0 - q * r1; r0 = r1; r1 = t; t = s0 - q * s1; s0 = s1; s1 = t; } return Mod(s0, m); }
  static void Main(string[] args) {
    string[] lines = File.ReadAllLines(args[0]); int stride = args.Length > 1 ? int.Parse(args[1]) : 1;
    long rows = 0, bad = 0, notSmaller = 0; BigInteger sumInv = 0; int maxj = 0, maxl = 0, maxh = 0; Dictionary<int, long> byH = new Dictionary<int, long>();
    // disjointness is not tested here; the density sum is reported per ternary depth
    double dens = 0;
    for (int li = 1; li < lines.Length; li += stride) {
      string[] f = lines[li].Split(','); if (f.Length < 8) continue;
      BigInteger rb = BigInteger.Parse(f[0]), B = BigInteger.Parse(f[1]), H = BigInteger.Parse(f[2]), rt = BigInteger.Parse(f[3]);
      int j = int.Parse(f[4]), l = int.Parse(f[5]); BigInteger first = BigInteger.Parse(f[6]), step = BigInteger.Parse(f[7]);
      BigInteger M = B * H; BigInteger n0 = rb + B * Mod((rt - rb) * Inv(B, H), H); if (n0 <= 0) n0 += M;
      bool ok = true;
      foreach (BigInteger u in new BigInteger[] { 0, 1, 2, 3, 10000000 }) {
        BigInteger n = n0 + M * u, m = first + step * u; BigInteger a = n, b = m; for (int i = 0; i < j; i++) a = T(a); for (int i = 0; i < l; i++) b = T(b);
        if (a != b) ok = false; if (m <= 0 || m >= n) { ok = false; notSmaller++; } }
      rows++; if (!ok) bad++; if (j > maxj) maxj = j; if (l > maxl) maxl = l;
      int h = 0; BigInteger t3 = H; while (t3 > 1) { t3 /= 3; h++; } if (h > maxh) maxh = h; long c; byH.TryGetValue(h, out c); byH[h] = c + 1; dens += 1.0 / (double)M;
    }
    Console.WriteLine("rows checked " + rows + " (stride " + stride + "), failures " + bad + ", not-smaller " + notSmaller + "; max step j " + maxj + ", max partner steps l " + maxl + ", max ternary depth " + maxh);
    List<int> ks = new List<int>(byH.Keys); ks.Sort(); foreach (int k in ks) Console.WriteLine("  ternary depth " + k + ": " + byH[k] + " rows");
    Console.WriteLine("sum of box densities over checked rows (of all odd integers' 1/M, no overlap removal) = " + dens.ToString("E6"));
  }
}
