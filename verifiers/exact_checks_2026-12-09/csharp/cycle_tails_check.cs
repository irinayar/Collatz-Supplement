using System;
using System.Collections.Generic;
using System.Numerics;
class P {
  static BigInteger P2(int k) => BigInteger.Pow(2, k);
  static BigInteger P3(int k) => BigInteger.Pow(3, k);
  static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger b = m, x0 = 1, x1 = 0; a %= m; if (a < 0) a += m; while (b != 0) { var q = BigInteger.Divide(a, b); (a, b) = (b, a - q * b); (x0, x1) = (x1, x0 - q * x1); } return (x0 % m + m) % m; }
  static int V3(BigInteger n) { int v = 0; while (n % 3 == 0) { n /= 3; v++; } return v; }
  // replay: from z forward to q, all states >= x, return (steps, peak) or (-1,0)
  static (int, BigInteger) Replay(BigInteger z, BigInteger x) { BigInteger q = 3 * x + 1, v = z, pk = z; int n = 0; if (!(z > 0 && !z.IsEven && z < x && 3 * z >= 2 * x - 1)) return (-1, 0); while (v != q && n < 5000) { v = v.IsEven ? v / 2 : (3 * v + 1) / 2; n++; if (v < x) return (-1, 0); if (v > pk) pk = v; } return v == q ? (n, pk) : (-1, 0); }
  static BigInteger OddU(BigInteger rhsG, BigInteger mod) { // solve 1+2^57 u = rhsG mod mod, u odd positive
    var u = ((rhsG - 1) * Inv(P2(57), mod)) % mod; if (u < 0) u += mod; if (u.IsEven) u += mod; return u; }
  static void Main() {
    var C = P2(56);
    int ok = 0;
    for (int a = 7; a <= 22; a++) {
      var md = P3(27); var g = (P3(a + 1) * Inv(P2(a + 3), md)) % md; var u = OddU(g, md);
      bool good = true;
      for (int t = 0; t < 3; t++, u += 2 * md) {
        var G = 1 + P2(57) * u; var x = P3(28) * u; var num = P2(27 - a) * (P2(a + 3) * G - P3(a + 1)); if (num % md != 0) good = false;
        var z = num / md - 1; var (n, pk) = Replay(z, x); good &= n == 87 && pk == 2 + 6 * C * u && V3(G) == a + 1 && u % 6561 == 982;
      }
      if (good) ok++;
    }
    Console.WriteLine($"(1) families a=7..22 verified: {ok}/16");
    // (2) full backward search below Hc on u = 7543 + 2*3^15 t
    for (int t = 0; t < 4; t++) {
      BigInteger u = 7543 + 2 * P3(15) * t, x = P3(28) * u, q = 3 * x + 1, H = 2 + 6 * C * u;
      var st = new Stack<BigInteger>(); st.Push(q); long nodes = 0; int hit = 0;
      while (st.Count > 0 && nodes < 20000000) { var w = st.Pop(); nodes++; if (w % 3 == 0) continue; if (2 * w <= H) st.Push(2 * w); if (w % 3 == 2) { var o = (2 * w - 1) / 3; if (o < x) hit++; else if (o <= H) st.Push(o); } }
      Console.WriteLine($"(2) t={t}: states searched {nodes}, complete={st.Count == 0}, successes under cap {hit}");
    }
    // (3) gate table and attainment
    var N0 = (BigInteger)7543; var G0 = 1 + P2(57) * N0; Console.WriteLine($"(3) v3(g) on class: {V3(G0)}");
    var sb = "";
    for (int a = 0; a <= 8; a++) {
      var md = P3(15 - a); var Va = P2(a + 1) * G0 / P3(a) - 1; var per = 2 * P3(14 - a);
      long e = -1; BigInteger cur = 4 % md; for (long r = 1; r <= (long)(per / 2) ; r++) { if ((cur * (Va % md) + 1) % md == 0) { e = 2 * r; break; } cur = cur * 4 % md; }
      sb += $" a={a}:{e}";
    }
    Console.WriteLine("    least e:" + sb);
    var V9 = P2(10) * G0 / P3(9) - 1; Console.WriteLine($"    3 | V9: {V9 % 3 == 0}");
    var M = P3(892); var g8 = (P3(8) * (P2(508) - 1) % M) * Inv(P2(517), M) % M; var uu = OddU(g8, M);
    var gg = 1 + P2(57) * uu; var xx = P3(28) * uu; var nz = P2(884) * (P2(517) * gg - P3(8) * (P2(508) - 1)); var zz = nz / M - 1;
    var (len, peak) = Replay(zz, xx); var Hhat = P2(508) * (P2(9) * gg / P3(8) - 1);
    Console.WriteLine($"    witness: exact division {nz % M == 0}, steps {len}, peak = Hhat {peak == Hhat}, u mod 3^15 = {uu % P3(15)}");
    // b bounds on the class (worst case the smallest u)
    BigInteger x7 = P3(28) * N0; var W = 1 + P2(58) * N0; BigInteger o23 = P2(23) * (W + 1) / P3(23) - 1; var Hh = P2(508) * (P2(9) * G0 / P3(8) - 1);
    Console.WriteLine($"    O^23(W)>x: {P2(23) * (W + 1) > P3(23) * (x7 + 1)} ; O^883(Hhat)>x: {P2(883) * (Hh + 1) > P3(883) * (x7 + 1)}");
  }
}