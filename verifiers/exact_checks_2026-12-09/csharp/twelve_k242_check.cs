// Own check of explicit items of K242-K249 (data only). Compile: csc /r:System.Numerics.dll twelve_k242_check.cs.txt (C# 5)
using System;
using System.Numerics;
using System.Text;

class P {
  static BigInteger T(BigInteger n) { return n.IsEven ? n / 2 : (3 * n + 1) / 2; }
  static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = a % m; if (r < 0) r += m; return r; }
  static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger r0 = Mod(a, m), r1 = m, s0 = 1, s1 = 0; while (r1 != 0) { BigInteger q = r0 / r1; BigInteger t = r0 - q * r1; r0 = r1; r1 = t; t = s0 - q * s1; s0 = s1; s1 = t; } return Mod(s0, m); }
  static BigInteger Iter(BigInteger n, int k) { for (int i = 0; i < k; i++) n = T(n); return n; }
  static int MeetAny(BigInteger a, BigInteger b, int lim, out BigInteger val, out int ia) {
    BigInteger[] pa = new BigInteger[lim + 1]; BigInteger x = a; for (int i = 0; i <= lim; i++) { pa[i] = x; x = T(x); }
    BigInteger y = b; for (int j = 0; j <= lim; j++) { for (int i = 0; i <= lim; i++) if (pa[i] == y) { val = y; ia = i; return j; } y = T(y); }
    val = 0; ia = -1; return -1; }
  static BigInteger CeilDiv(BigInteger a, BigInteger b) { return (a + b - 1) / b; }
  static void Main() {
    // K242
    bool ok = true; int cnt = 0;
    for (int q = 2; q <= 64; q++) {
      BigInteger md = BigInteger.Pow(2, q + 1); BigInteger sgn = (q % 2 == 0) ? 1 : -1; BigInteger u = Mod((sgn * BigInteger.Pow(2, q - 1) - 46) * Inv(243, md), md);
      if (u.IsZero || !u.IsEven) ok = false;
      for (int h = 0; h < 2; h++) { BigInteger uu = u + md * h; BigInteger x = 47 + 256 * uu; BigInteger w = x - 2; BigInteger z = Iter(x, 7);
        if (z != 91 + 486 * uu) ok = false; BigInteger V = (z + 1) / BigInteger.Pow(2, q); if ((z + 1) % BigInteger.Pow(2, q) != 0 || V.IsEven || Mod(V, 4) != Mod(sgn, 4)) ok = false;
        BigInteger m = 45 + 243 * uu; if (m.IsEven || m <= 0 || m >= w) ok = false; if (m != (z - 1) / 2) ok = false;
        BigInteger target = (BigInteger.Pow(3, q) * V - 1) / 4; BigInteger zz = Iter(z, q + 2); BigInteger mm = Iter(m, q + 1); if (zz != target || mm != target) ok = false; cnt++; }
    }
    Console.WriteLine("K242 q=2..64 (u mod 2^(q+1), h<2): z+1=2^q V with V=(-1)^q mod 4, m=(z-1)/2=45+243u odd, 0<m<w, T^(q+2)(z)=T^(q+1)(m)=(3^q V-1)/4: " + ok + " (" + cnt + " cases)");
    { bool ex = true; for (int h = 0; h < 4; h++) { BigInteger x = 1071 + 2048 * h, m = 1017 + 1944 * h; BigInteger v; int ia; int j = MeetAny(x, m, 300, out v, out ia); if (j < 0 || m >= x) ex = false; } Console.WriteLine("  example x=1071+2048h, m=1017+1944h meet, m<x for h<4: " + ex); }
    // K243 example
    { bool ex = true; for (int h = 0; h < 4; h++) { BigInteger x = 1275 + 1296 * h, m = 1007 + 1024 * h; if (Iter(x, 4) != Iter(m, 10) || Iter(x, 4) != 2153 + 2187 * h || m >= x) ex = false; } Console.WriteLine("K243 example x=1275+1296h, m=1007+1024h: T^4(x)=T^10(m)=2153+2187h, m<x (h<4): " + ex); }
    // K247 example
    { bool ex = true; for (int h = 0; h < 4; h++) { BigInteger x = 367 + 512 * h, m = 349 + 486 * h; if (Iter(x, 9) != T(m) || Iter(x, 9) != 524 + 729 * h || m >= x || x % 32 != 15) ex = false; } Console.WriteLine("K247 example x=367+512h, m=349+486h: T^9(x)=T(m)=524+729h, x=15 mod 32, m<x (h<4): " + ex); }
    // K245/K248 example x=15
    { BigInteger x = 15; StringBuilder sb = new StringBuilder(); BigInteger z = x; for (int i = 0; i < 9; i++) { sb.Append(z + " "); z = T(z); } Console.WriteLine("K245/K248 x=15 trajectory: " + sb);
      BigInteger a = 35, p17 = 17, p13 = 13; BigInteger va; int ia; int j = MeetAny(a, p13, 60, out va, out ia); Console.WriteLine("  partner 13 meets path of z=35 at value " + va + " after " + j + " steps of 13 and " + ia + " of 35; partner 17 meets? " + MeetAny(a, p17, 60, out va, out ia)); }
    // K244 arithmetic
    { BigInteger n = BigInteger.Parse("3841263800658965068504003134891881"), d = BigInteger.Parse("7509466514979724803946715958257547"); BigInteger S = BigInteger.Pow(10, 40);
      BigInteger head = n * S / d; BigInteger c1 = BigInteger.Parse("64651252") * S / BigInteger.Pow(10, 10); BigInteger c2 = 255 * S / (4 * BigInteger.Pow(3, 72)); BigInteger res = head - c1 - c2;
      Console.WriteLine("K244: head = " + (head * 1000000000 / S) + "e-9, minus 0.0064651252 minus 255/(4*3^72) = " + (res * 1000000000 / S) + "e-9 ; > 0.505057736: " + (res > BigInteger.Parse("505057736") * S / BigInteger.Pow(10, 9))); }
    // K249
    { int triples = 0; BigInteger best = 0; string bt = ""; BigInteger bn = 0, bd = 1;
      for (int t = 1; t <= 64; t++) foreach (int d in new int[] { 2, 4 }) { BigInteger p2 = BigInteger.Pow(2, t); for (int a = 1; a <= 200; a++) { BigInteger p3 = BigInteger.Pow(3, a); if (p3 <= p2) continue; if (p3 >= d * p2) break; triples++;
          BigInteger U = a * BigInteger.Pow(3, a - 1); BigInteger num = U + (2 * d - 1) * p2, den = d * p2 - p3; BigInteger c = CeilDiv(num, den); if (c > best) { best = c; bt = "(" + t + "," + a + "," + d + ")"; bn = num; bd = den; } } }
      Console.WriteLine("K249: triples " + triples + " (printed 122); largest ceiling " + best + " at " + bt + "; ratio " + bn + "/" + bd + "; 1339 mod 4 = " + (1339 % 4)); }
  }
}
