// Own checks: K566 inactivity numbers, return-window table, compulsory-demand table, and an independent port of the cross-offset census (data only).
// Compile: csc /r:System.Numerics.dll twelve_crossoffset_check.cs.txt   (C# 5)
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class P {
  static BigInteger FloorDiv(BigInteger a, BigInteger b) { BigInteger q = BigInteger.Divide(a, b); if ((a % b != 0) && ((a < 0) != (b < 0))) q -= 1; return q; }
  static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = a % m; if (r < 0) r += m; return r; }
  static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger r0 = Mod(a, m), r1 = m, s0 = 1, s1 = 0; while (r1 != 0) { BigInteger q = r0 / r1; BigInteger t = r0 - q * r1; r0 = r1; r1 = t; t = s0 - q * s1; s0 = s1; s1 = t; } return Mod(s0, m); }
  static double L2(double x) { return Math.Log(x) / Math.Log(2); }

  // ---- cross-offset census: records (offset i, exponent e, residue r mod 2^e, ternary residue t mod 81, lo, hi)
  class Rec { public int i, e, t; public long r, a, b; }
  class Node { public long mask; public Node[] ch = new Node[2]; }
  static Dictionary<int, long> Census(List<Rec> recs) {
    Dictionary<int, long> outc = new Dictionary<int, long>();
    SortedSet<long> eps = new SortedSet<long>(); foreach (Rec x in recs) { eps.Add(x.a); eps.Add(x.b + 1); }
    List<long> ep = new List<long>(eps);
    for (int q = 0; q + 1 < ep.Count; q++) { long l = ep[q], h = ep[q + 1];
      Dictionary<int, Node> roots = new Dictionary<int, Node>();
      foreach (Rec x in recs) { if (!(x.a <= l && l <= x.b)) continue; Node nd; if (!roots.TryGetValue(x.t, out nd)) { nd = new Node(); roots[x.t] = nd; }
        for (int j = 0; j < x.e; j++) { int bit = (int)((x.r >> j) & 1); if (nd.ch[bit] == null) nd.ch[bit] = new Node(); nd = nd.ch[bit]; } nd.mask |= 1L << x.i; }
      foreach (KeyValuePair<int, Node> kv in roots) Walk(kv.Value, 0, 0, 0, kv.Key, l, h, outc); }
    return outc; }
  static void Walk(Node nd, int e, long r, long mask, int t, long l, long h, Dictionary<int, long> outc) {
    mask |= nd.mask;
    if (nd.ch[0] == null && nd.ch[1] == null) { if (mask != 0) { long mod = 1L << e; long z = t; if (mod > 1) z = t + 81 * (long)Mod(((BigInteger)(r - t)) * Inv(81, mod), mod); long step = 81 * mod;
          long cnt = (long)(FloorDiv(h - 1 - z, step) - FloorDiv(l - 1 - z, step)); int pc = 0; long mm = mask; while (mm != 0) { pc += (int)(mm & 1); mm >>= 1; } long c0; outc.TryGetValue(pc, out c0); outc[pc] = c0 + cnt; } return; }
    for (int bit = 0; bit < 2; bit++) { Node c = nd.ch[bit] ?? new Node(); Walk(c, e + 1, r + ((long)bit << e), mask, t, l, h, outc); } }
  static Dictionary<int, long> Brute(List<Rec> recs) {
    Dictionary<int, long> outc = new Dictionary<int, long>(); long lo = long.MaxValue, hi = long.MinValue; foreach (Rec x in recs) { lo = Math.Min(lo, x.a); hi = Math.Max(hi, x.b); }
    for (long v = lo; v <= hi; v++) { long m = 0; foreach (Rec x in recs) if (x.a <= v && v <= x.b && v % 81 == x.t && v % (1L << x.e) == x.r) m |= 1L << x.i; if (m != 0) { int pc = 0; long mm = m; while (mm != 0) { pc += (int)(mm & 1); mm >>= 1; } long c0; outc.TryGetValue(pc, out c0); outc[pc] = c0 + 1; } }
    return outc; }
  static bool Same(Dictionary<int, long> a, Dictionary<int, long> b) { foreach (KeyValuePair<int, long> kv in a) { long v; if (kv.Value != 0 && (!b.TryGetValue(kv.Key, out v) || v != kv.Value)) return false; } foreach (KeyValuePair<int, long> kv in b) { long v; if (kv.Value != 0 && (!a.TryGetValue(kv.Key, out v) || v != kv.Value)) return false; } return true; }

  static void Main() {
    // ---- K566 inactivity
    double g = 0.949955527; Func<double, double> B = delegate(double D) { return 12 * Math.Pow(D, g) / Math.Sqrt(L2(2 * D)); };
    double minRatio = 1e9; double Dmin = 0; for (int k = 1; k <= 26 * 4; k++) { double D = Math.Pow(2, k / 4.0); if (D < 2) continue; double r = B(D) / D; if (r < minRatio) { minRatio = r; Dmin = D; } }
    Console.WriteLine("K566: min over 2<=D<=2^26 (grid) of B(D)/D = " + minRatio.ToString("F6") + " at D=" + Dmin + "; bound 12*2^(-39/25)/sqrt27 = " + (12 * Math.Pow(2, -39.0 / 25) / Math.Sqrt(27)).ToString("F6") + " > 0.75; 2^39<3^25: " + (BigInteger.Pow(2, 39) < BigInteger.Pow(3, 25)) + "; 2.25*2^(-39/25) > 3/4 iff 2^(39/25)<3: " + (Math.Pow(2, 39.0 / 25) < 3));
    Console.WriteLine("  B(2^26) = " + B(Math.Pow(2, 26)).ToString("F0") + " > 3*2^24 = " + (3 * (1 << 24)) + ": " + (B(Math.Pow(2, 26)) > 3 * (1 << 24)) + "; B increasing for D>=2^26 (grid): " + (B(Math.Pow(2, 27)) > B(Math.Pow(2, 26)) && B(Math.Pow(2, 40)) > B(Math.Pow(2, 27))) + "; derivative of log B wrt log D at 2^26: " + (g - 1 / (2 * Math.Log(2 * Math.Pow(2, 26)))).ToString("F6"));
    bool ceilOk = true; for (int D = 2; D < 100000; D++) if ((D + 1) / 2 > 0.75 * D) ceilOk = false; Console.WriteLine("  ceil(D/2) <= 3D/4 for 2<=D<10^5: " + ceilOk);
    // ---- return windows: L=1001,H=10,R=10^6
    { double Lv = 1001, H = 10, R = 1e6; double h = Math.Log(1 + H / Lv); int ex = 0; double dmin = 9; for (int r = 1; r <= 20; r++) { double y = r * L2(3); double d = Math.Abs(y - Math.Round(y)); double b = (h + 1 / (3 * Lv) + (r - 1) / (3 * R)) / Math.Log(2); if (d > b) ex++; if (d < dmin) dmin = d; if (r == 1 || r == 12 || r == 20) Console.WriteLine("  return window r=" + r + ": d=" + d.ToString("R") + " b=" + b.ToString("R") + " excluded " + (d > b)); }
      Console.WriteLine("return windows L=1001,H=10,R=1e6: lengths r=1..20 excluded: " + ex + " of 20; smallest d = " + dmin.ToString("F6") + " (r=12)"); }
    // ---- compulsory demands: L=101, U=105, R=1000
    { int L = 101, U = 105, R = 1000; double h = Math.Log((double)U / L); double ln2 = Math.Log(2), ln3 = Math.Log(3); double wL = Math.Log(1 + 1.0 / (3 * L)), wR = Math.Log(1 + 1.0 / (3 * R));
      List<int> b6 = new List<int>(); for (int n = L; n < R; n++) if (n % 2 != 0 && n % 3 != 0) b6.Add(n); Console.WriteLine("integers coprime to 6 in [101,1000): " + b6.Count + " (printed 300)");
      Func<int, double> CL = delegate(int r) { double s = 0; for (int j = 0; j < r; j++) s += Math.Log(1 + 1.0 / (3 * b6[j])); return s; };
      int[] rs = { 5, 22, 34, 39, 44, 51, 56, 61 }; StringBuilder sb = new StringBuilder();
      foreach (int r in rs) { double ra = r * L2(3) - h / ln2; int a = Math.Max(r, (int)Math.Floor(ra) + 1); double D = Math.Max(0, a * ln2 - r * ln3 - h); int mv = (int)Math.Max(0, Math.Ceiling((D - wL - (r - 1) * wR) / (wL - wR))); double C = CL(r);
        // exact certification of a: 2^(a-1)*U <= 3^r*L < 2^a*U
        bool aok = BigInteger.Pow(2, a - 1) * U <= BigInteger.Pow(3, r) * L && BigInteger.Pow(3, r) * L < BigInteger.Pow(2, a) * U;
        BigInteger lhs = BigInteger.Pow(2, a) * L, rhs = BigInteger.Pow(3, r) * U; for (int j = 0; j < r; j++) { lhs *= 3 * b6[j]; rhs *= 3 * b6[j] + 1; } bool exact = lhs > rhs;
        sb.Append("(" + r + "," + a + "," + D.ToString("F10") + "," + mv + "," + C.ToString("F10") + "," + (D > C) + ",exact " + exact + ",a-cert " + aok + ") "); }
      Console.WriteLine("rows (r,a,D,min visits,C_L(r),excluded by D>C, exact BigInt, exact a): " + sb);
      { int r = 22; double ra = r * L2(3) - h / ln2; int a = Math.Max(r, (int)Math.Floor(ra) + 1); double D = Math.Max(0, a * ln2 - r * ln3 - h); double joint = 2 * D, cap = CL(44);
        BigInteger lhs = BigInteger.Pow(2, 70) * L * L, rhs = BigInteger.Pow(3, 44) * U * U; for (int j = 0; j < 44; j++) { lhs *= 3 * b6[j]; rhs *= 3 * b6[j] + 1; }
        Console.WriteLine("two segments of length 22: a=" + a + " (2a=" + (2 * a) + "), joint demand " + joint.ToString("R") + " vs capacity C_L(44) = " + cap.ToString("R") + "; single D(22)=" + D.ToString("R") + " vs C_L(22) = " + CL(22).ToString("R") + "; exact 2^70*101^2*prod(3b_j) > 3^44*105^2*prod(3b_j+1): " + (lhs > rhs)); } }
    // ---- cross-offset: illustrative example and independent port
    { int[] C = { 200, 120, 70, 30, 10 }; int H = 100; int s1 = 0, s2 = 0; foreach (int c in C) { s1 += Math.Min(H, c); s2 += c; } Console.WriteLine("layer cake example C=(200,120,70,30,10), H=100: sum min(H,C_r) = " + s1 + " vs sum C_r = " + s2); }
    { Random rnd = new Random(20261206); bool ok = true; int trials = 500;
      for (int tr = 0; tr < trials; tr++) { List<Rec> recs = new List<Rec>(); int nrec = rnd.Next(1, 81); int[] tcho = { 1, 2, 4, 5, 7, 8 };
        for (int j = 0; j < nrec; j++) { Rec x = new Rec(); x.i = rnd.Next(48); x.e = rnd.Next(0, 9); x.r = rnd.Next(1 << x.e); x.t = tcho[rnd.Next(tcho.Length)]; x.a = rnd.Next(500); x.b = x.a + rnd.Next(1000); recs.Add(x); }
        if (!Same(Census(recs), Brute(recs))) { ok = false; Console.WriteLine("mismatch at trial " + tr); break; } }
      Console.WriteLine("cross-offset census (own port, binary trie sweep with CRT) vs direct integer enumeration: " + (ok ? "PASS" : "FAIL") + " in " + trials + " randomized trials"); }
  }
}
