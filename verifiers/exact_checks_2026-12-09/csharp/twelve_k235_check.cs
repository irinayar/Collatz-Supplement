// Own check: K235-K241 explicit items, the IX successor decimal, the layer-202 cap and the real-scale W=3 control. Data only.
// Compile: csc /r:System.Numerics.dll twelve_k235_check.cs.txt   (C# 5)
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class P {
  static BigInteger T(BigInteger n) { return n.IsEven ? n / 2 : (3 * n + 1) / 2; }
  static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = a % m; if (r < 0) r += m; return r; }
  static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger r0 = Mod(a, m), r1 = m, s0 = 1, s1 = 0; while (r1 != 0) { BigInteger q = r0 / r1; BigInteger t = r0 - q * r1; r0 = r1; r1 = t; t = s0 - q * s1; s0 = s1; s1 = t; } return Mod(s0, m); }
  static BigInteger Iter(BigInteger n, int k) { for (int i = 0; i < k; i++) n = T(n); return n; }
  static string Par(BigInteger n, int k) { StringBuilder sb = new StringBuilder(); for (int i = 0; i < k; i++) { sb.Append(n.IsEven ? '0' : '1'); n = T(n); } return sb.ToString(); }
  static BigInteger Cap(BigInteger Anum, BigInteger Aden, out bool strict) {
    BigInteger L = 9600, W = 48, Q = 64, K = 290, b0 = 72057431978;
    BigInteger n1 = 721577528, d1 = 1000000000, n2 = (L - W + 1) * K, d2 = W * Q * L, n3 = Anum + L * W * Q * Aden, d3 = Aden * W * Q * b0;
    BigInteger num = n1 * d2 * d3 - n2 * d1 * d3 + n3 * d1 * d2, den = d1 * d2 * d3; num *= BigInteger.Pow(10, 17) + 1; den *= BigInteger.Pow(10, 17);
    BigInteger lo = num * BigInteger.Pow(10, 15) / den; strict = num * BigInteger.Pow(10, 15) < (lo + 1) * den; return lo; }

  static void Main() {
    // K235
    foreach (int H in new int[] { 16, 20, 24, 32, 64, 100, 256 }) {
      BigInteger md = BigInteger.Pow(2, H - 12); BigInteger r = Mod(-46 * Inv(BigInteger.Pow(3, 14), md), md); bool ok = true;
      for (int h = 0; h < 3; h++) { BigInteger x = 27 + BigInteger.Pow(2, 12) * BigInteger.Pow(3, 6) * r + BigInteger.Pow(2, H) * BigInteger.Pow(3, 6) * h;
        string w = Par(x, H); string expect = "11011111010" + new string('1', H - 11); if (w != expect) ok = false;
        BigInteger y = Iter(x, 11) + 1; if (y % BigInteger.Pow(2, H - 11) != 0) ok = false; }
      Console.WriteLine("K235 H=" + H + ": word 11011111010 + ones, 2^(H-11) | T^11(x)+1 for h<3: " + ok + (H == 16 ? "; x(h=0)=" + (27 + BigInteger.Pow(2, 12) * BigInteger.Pow(3, 6) * r) + " (printed 5971995)" : "")); }
    // K237, K239 samples
    { BigInteger x0 = BigInteger.Parse("12783215949328231"), xs = BigInteger.Parse("49358138940850176"), m0 = BigInteger.Parse("9331062770414831"), ms = BigInteger.Parse("36028797018963968"); bool ok = true;
      for (int h = 0; h < 3; h++) { BigInteger x = x0 + xs * h, m = m0 + ms * h; if (m >= x || Iter(x, 19) != Iter(m, 55)) ok = false; } Console.WriteLine("K237 sample: m<x and T^19(x)=T^55(m) for h<3: " + ok); }
    { BigInteger x0 = BigInteger.Parse("24361051009527655"), xs = BigInteger.Parse("49358138940850176"), m0 = BigInteger.Parse("17782262071159465"), ms = BigInteger.Parse("36028797018963968"); bool ok = true; BigInteger ex = 0;
      for (int h = 0; h < 3; h++) { BigInteger x = x0 + xs * h, m = m0 + ms * h; if (m >= x) ok = false; BigInteger e = Iter(x, 19); int j = 0; BigInteger z = m; while (j < 200 && z != e) { z = T(z); j++; } if (z != e) ok = false; ex = j; } Console.WriteLine("K239 sample: m<x, T^19(x) on the path of m (after " + ex + " steps) for h<3: " + ok); }
    // K241 earliest meeting depth among root residues mod 2^16: x and x-2 (large generic lift)
    { int[] cnt = new int[20]; int total = 0; BigInteger lift = BigInteger.Parse("123456789012345678901234567890") * 65536;
      for (int r = 3; r < 65536; r += 4) { BigInteger x = lift + r; BigInteger a = x, b = x - 2; int found = -1; for (int j = 1; j <= 16; j++) { a = T(a); b = T(b); if (a == b) { found = j; break; } } if (found > 0) { cnt[found]++; total++; } }
      StringBuilder sb = new StringBuilder(); for (int j = 1; j <= 16; j++) if (cnt[j] > 0) sb.Append(j + ":" + cnt[j] + " "); Console.WriteLine("K241 (x vs x-2, residues mod 2^16, root only): earliest equal-time meeting counts " + sb + " total " + total + " (printed 7:512 8:256 9:256 10:192 11:224 12:224 13:200 14:196 15:180 16:161, total 2401)"); }
    // IX erratum fraction
    { BigInteger n = BigInteger.Parse("28434594797931500145"), d = BigInteger.Parse("18223574061758962004"); BigInteger v = n * BigInteger.Pow(10, 30) / d; Console.WriteLine("IX successor decimal: " + (v / BigInteger.Pow(10, 30)) + "." + (v % BigInteger.Pow(10, 30)).ToString().PadLeft(30, '0') + " (printed 1.560319326031644406...; typed 1.560319316 is wrong)"); }
    // caps
    bool st; BigInteger lo2;
    lo2 = Cap(BigInteger.Parse("1342463083610"), 1, out st); Console.WriteLine("layer-202 cap*1e15 floor " + lo2 + " strict " + st + " (printed [633703394098597, ...598]); A(K647)-A_new = " + (BigInteger.Parse("1343895013431") - BigInteger.Parse("1342463083610")) + " ; N201+N202 = " + (BigInteger.Parse("696713179") + BigInteger.Parse("735216642")));
    // W=3 real-scale control
    { BigInteger M = 2075 * BigInteger.Pow(2, 60), Mm = BigInteger.Pow(2, 24); BigInteger x = 0;
      for (BigInteger c = M + 8395937 - Mod(M, Mm) ; c < M + 5 * Mm; c += Mm) { if (c >= M && (Mod(c, 27) == 4 || Mod(c, 27) == 13) && Mod(c, Mm) == 8395937) { x = c; break; } }
      if (x == 0) { // CRT search by stepping through residues
        BigInteger c = M - Mod(M, Mm) + 8395937; while (c < M) c += Mm; for (int i = 0; i < 100; i++) { if (Mod(c, 27) == 4 || Mod(c, 27) == 13) { x = c; break; } c += Mm; } }
      BigInteger v = (16 * x - 1) / 9, y = (8 * x + 1) / 3, u = 4 * x + 1, q = 3 * x + 1;
      Console.WriteLine("W=3 control: x=" + x + " x mod 27=" + Mod(x, 27) + "; (16x-1)/9 integral " + ((16 * x - 1) % 9 == 0) + ", (8x+1)/3 integral " + ((8 * x + 1) % 3 == 0));
      BigInteger p = v; StringBuilder sb = new StringBuilder(); for (int i = 0; i < 7; i++) { sb.Append((p == v ? "v" : p == y ? "y" : p == u ? "u" : p == 2 * q ? "2q" : p == q ? "q" : p == q / 2 ? "q/2" : p == q / 4 ? "q/4" : "?") + " "); p = T(p); }
      Console.WriteLine("  path labels: " + sb + "; v,y,u odd " + (!v.IsEven && !y.IsEven && !u.IsEven) + "; v,y,u mod 3 nonzero " + (v % 3 != 0 && y % 3 != 0 && u % 3 != 0) + "; v,y,u >= x: " + (v >= x && y >= x && u >= x) + "; q/4<M: " + (q / 4 < M)); }
  }
}
