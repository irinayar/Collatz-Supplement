// Own check of K207-K212 explicit items (crossing horizon, weighted bound) and of the K640/magnitude/common-phase caps. Data only.
// Compile: csc /r:System.Numerics.dll twelve_k207_check.cs.txt   (C# 5)
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class P {
  static BigInteger S = BigInteger.Pow(10, 60);
  static BigInteger Ln(BigInteger p, BigInteger q) { // ln(p/q) fixed point, scale S
    BigInteger z = (p - q) * S / (p + q); BigInteger zz = z * z / S; BigInteger term = z, sum = 0; BigInteger i = 0;
    while (term != 0) { sum += term / (2 * i + 1); term = term * zz / S; i++; }
    return 2 * sum;
  }
  static BigInteger T(BigInteger n) { return n.IsEven ? n / 2 : (3 * n + 1) / 2; }
  static string Fx(BigInteger v, int dig) { // print fixed point v/S with dig decimals
    bool neg = v < 0; if (neg) v = -v; BigInteger ip = v / S; BigInteger fp = (v % S) * BigInteger.Pow(10, dig) / S;
    return (neg ? "-" : "") + ip + "." + fp.ToString().PadLeft(dig, '0');
  }
  static void Cap(string name, BigInteger Anum, BigInteger Aden) {
    // cap = rho*(721577528/1e9 - (L-W+1)K/(W Q L) + (A/(W Q)+L)/b0), rho=1+1e-17, L=9600, W=48, Q=64, K=290, b0=72057431978
    BigInteger L = 9600, W = 48, Q = 64, K = 290, b0 = 72057431978;
    // common denominator: build as fraction n/d
    BigInteger n1 = 721577528, d1 = 1000000000;
    BigInteger n2 = (L - W + 1) * K, d2 = W * Q * L;
    BigInteger n3 = Anum + L * W * Q * Aden, d3 = Aden * W * Q * b0;  // (A/(WQ)+L)/b0
    BigInteger num = n1 * d2 * d3 - n2 * d1 * d3 + n3 * d1 * d2; BigInteger den = d1 * d2 * d3;
    BigInteger rn = BigInteger.Pow(10, 17) + 1, rd = BigInteger.Pow(10, 17);
    num *= rn; den *= rd;
    BigInteger lo = num * BigInteger.Pow(10, 15) / den; // floor of cap*1e15
    bool exactInt = (num * BigInteger.Pow(10, 15)) % den == 0;
    Console.WriteLine(name + ": cap*1e15 in [" + lo + ", " + (lo + (exactInt ? 0 : 1)) + "]  strictly below " + ((lo + 1)) + "e-15: " + (num * BigInteger.Pow(10, 15) < (lo + 1) * den));
  }

  static void Main() {
    // ---- caps
    Cap("K640 A=1344143043690", BigInteger.Parse("1344143043690"), 1);
    Cap("magnitude A=1344142444934", BigInteger.Parse("1344142444934"), 1);
    Cap("common T=176 A=5505600724991073/4096", BigInteger.Parse("5505600724991073"), 4096);
    Cap("common T=160 A=5505605183117057/4096", BigInteger.Parse("5505605183117057"), 4096);
    Cap("terminal T=192 A=1343992520476", BigInteger.Parse("1343992520476"), 1);
    Cap("terminal T=176 alone A=1344088757838", BigInteger.Parse("1344088757838"), 1);
    Console.WriteLine("A_old - A_new(192) = " + (BigInteger.Parse("1344142444934") - BigInteger.Parse("1343992520476")) + " (printed 149924458)");
    Console.WriteLine("savings: 1344143043690-1344142444934 = " + (BigInteger.Parse("1344143043690") - BigInteger.Parse("1344142444934")) + "; 4096*Aold-Anew(176) numerators: " + (BigInteger.Parse("1344142444934") * 4096 - BigInteger.Parse("5505600724991073")) + "/4096 vs printed 6729458591/4096; (160): " + (BigInteger.Parse("1344142444934") * 4096 - BigInteger.Parse("5505605183117057")) + " vs 2271332607");
    // ---- K207
    BigInteger M = 2075 * BigInteger.Pow(2, 60), D = BigInteger.Parse("114208327600"), A = BigInteger.Parse("72057431989");
    BigInteger a = BigInteger.Parse("103768467013"), b = BigInteger.Parse("65470613321"), c = BigInteger.Parse("10439860591"), d = BigInteger.Parse("6586818670");
    BigInteger l2 = Ln(2, 1), l3 = Ln(3, 1);
    BigInteger r = l3 * S / l2;           // log_2 3
    BigInteger eps = S * S / (3 * M * l2); // 1/(3 M ln2)
    Console.WriteLine("log2 3 = " + Fx(r, 25) + "; eps = " + Fx(eps, 30));
    BigInteger lo = a * S / b, hi = c * S / d;
    Console.WriteLine("a/b=" + Fx(lo, 28) + " c/d=" + Fx(hi, 28));
    bool br = (a * S < r * b + 0) && ((r + eps) * d < c * S);
    Console.WriteLine("K207 interval (log2 3, log2 3 + 1/(3 M ln 2)) strictly between a/b and c/d: " + br);
    Console.WriteLine("determinant a*d-b*c = " + (a * d - b * c) + "; a+c = " + (a + c) + " (D+4=" + (D + 4) + "); b+d = " + (b + d));
    BigInteger dl = D * S * S / (l3) ; // D*ln2/ln3 : compute D*l2/l3
    BigInteger ratio = D * l2 * S / l3;
    Console.WriteLine("D ln2/ln3 = " + Fx(ratio, 6) + "; A-1<ratio<A: " + ((A - 1) * S < ratio && ratio < A * S));
    BigInteger Amin = 0; { BigInteger t = ratio / S; Amin = t + 1; }
    Console.WriteLine("least A with 3^A>=2^D (from exact bounds) = " + Amin);
    Console.WriteLine("3^5<2^8: " + (BigInteger.Pow(3, 5) < BigInteger.Pow(2, 8)) + "; D mod 8 = " + (D % 8) + "; B = D/8 = " + (D / 8));
    BigInteger B = D / 8;
    BigInteger l10 = Ln(10, 1);
    // log10 of U1=(25/16)(65536/84375)^B
    BigInteger lg1 = (Ln(25, 16) + B * Ln(65536, 84375)) * S / l10;
    Console.WriteLine("log10 U1 = " + Fx(lg1, 3) + "  < -1427604094: " + (lg1 < -BigInteger.Parse("1427604094") * S));
    Console.WriteLine("65536/84375<7/9: " + (65536 * 9 < 7 * 84375) + "; 10*7^10<9^10: " + (10 * BigInteger.Pow(7, 10) < BigInteger.Pow(9, 10)));
    // log10 of U2=(34/81)(17/10)^(2-A)(27/20)^(D-2)
    BigInteger lg2 = (Ln(34, 81) + (2 - A) * Ln(17, 10) + (D - 2) * Ln(27, 20)) * S / l10;
    Console.WriteLine("log10 U2 = " + Fx(lg2, 3) + "  < -1720355749: " + (lg2 < -BigInteger.Parse("1720355749") * S) + "; improvement over 1427604094: " + (BigInteger.Parse("1720355749") - BigInteger.Parse("1427604094")));
    // weighted complement identity, t=17/10, p=17/27, D=k small
    bool idok = true;
    for (int k = 3; k <= 14; k++) {
      BigInteger w2 = 0, tot = 0; // weights 17^a*10^(k-a); w2 = 2*weighted complement
      for (int v = 0; v < (1 << (k - 2)); v++) {
        string bits = "11" + Convert.ToString(v, 2).PadLeft(k - 2, '0');
        int ones = 0; foreach (char ch in bits) if (ch == '1') ones++;
        BigInteger wt = BigInteger.Pow(17, ones) * BigInteger.Pow(10, k - ones);
        int j = bits.IndexOf('0'); int f2 = (j == -1 || j == k - 1) ? 1 : (bits[j + 1] == '1' ? 2 : 0);
        w2 += wt * f2; tot += wt;
      }
      // claim: w/tot = p + (1-2p) p^(k-3)/2 with p=17/27 ; (1-2p)=-7/27
      BigInteger pn = 17, pd = 27;
      // right = (17/27) + (-7/27)*(17/27)^(k-3)/2 ; over denominator 2*27^(k-2)
      BigInteger rn = 2 * pn * BigInteger.Pow(pd, k - 3) * 1 * 1; // placeholder to keep types
      BigInteger rightNum = 17 * 2 * BigInteger.Pow(27, k - 3) - 7 * BigInteger.Pow(17, k - 3); BigInteger rightDen = 2 * BigInteger.Pow(27, k - 2);
      // left = w2/(2*tot)
      if (w2 * rightDen != rightNum * 2 * tot) idok = false;
    }
    Console.WriteLine("weighted complement identity for D=3..14 (exhaustive): " + idok);
    // ---- K209
    bool k209 = true;
    for (int v = 0; v < 3000; v++) {
      BigInteger n = 59 + 128 * v, m = 33 + 72 * v; BigInteger x = n; for (int i = 0; i < 3; i++) x = T(x);
      if (x != 67 + 144 * v) k209 = false; BigInteger y = x; for (int i = 0; i < 4; i++) y = T(y); if (y != 38 + 81 * v) k209 = false;
      BigInteger z = m; for (int i = 0; i < 3; i++) z = T(z); if (z != 38 + 81 * v) k209 = false;
      if (n - y != 21 + 47 * v) k209 = false;
      if (m != (x - 1) / 2) k209 = false;
    }
    StringBuilder wn = new StringBuilder(), wm = new StringBuilder(); { BigInteger x = 59; for (int i = 0; i < 7; i++) { wn.Append(x.IsEven ? '0' : '1'); x = T(x); } x = 33; for (int i = 0; i < 3; i++) { wm.Append(x.IsEven ? '0' : '1'); x = T(x); } }
    Console.WriteLine("K209 n=59+128v, y=T^3(n)=67+144v, m=33+72v, T^7(n)=T^3(m)=38+81v, n-T^7(n)=21+47v for v<3000: " + k209 + "; words " + wn + " and " + wm);
    // ---- K211: depth-5 origins of y=5+9t
    bool k211 = true; int fail5 = 0;
    for (int t = 0; t < 60; t++) {
      BigInteger y = 5 + 9 * t; List<BigInteger> cur = new List<BigInteger>(); cur.Add(y);
      for (int dep = 0; dep < 5; dep++) { List<BigInteger> nx = new List<BigInteger>(); foreach (BigInteger u in cur) { nx.Add(2 * u); if (u % 3 == 2) nx.Add((2 * u - 1) / 3); } cur = nx; }
      List<BigInteger> exp = new List<BigInteger>(new BigInteger[] { 17 + 32 * t, 48 + 96 * t, 52 + 96 * t, 53 + 96 * t, 160 + 288 * t });
      cur.Sort(); exp.Sort(); if (cur.Count != exp.Count) k211 = false; else for (int i = 0; i < cur.Count; i++) if (cur[i] != exp[i]) k211 = false;
    }
    Console.WriteLine("K211 depth-5 origins of y=5+9t equal {17+32t,48+96t,52+96t,53+96t,160+288t} for t<60: " + k211);
    // greedy residues: failures at depth j for y mod 3^j ... count residues y mod 3^5 where greedy (take predecessor divisible by 3 else double) misses smaller origin: reproduce 'y=5 mod 9' quickly for y<2000
    // ---- K212: n=2^j q-1, N=3^j q-1
    bool k212 = true; int checkedN0 = 0;
    for (int j = 2; j <= 8; j++) for (int q = 1; q < 400; q += 2) {
      BigInteger n = BigInteger.Pow(2, j) * q - 1; if (n < 3) continue; BigInteger N = BigInteger.Pow(3, j) * q - 1;
      if ((n % 4) != 3) continue;
      string w = ""; BigInteger x = n; for (int i = 0; i < j + 2; i++) { w += x.IsEven ? "0" : "1"; x = T(x); }
      string expect0 = new string('1', j) + "00", expect1 = new string('1', j) + "01";
      if (N % 4 == 0) { if (w != expect0) k212 = false; BigInteger a1 = n - 1, b1 = n; for (int i = 0; i < j + 2; i++) { a1 = T(a1); b1 = T(b1); } if (a1 != b1) k212 = false; checkedN0++; }
      else if (N % 4 == 2) { if (w != expect1) k212 = false; }
    }
    Console.WriteLine("K212 words 1^j00 (N=0 mod 4, n-1 meets at j+2) and 1^j01 (N=2 mod 4) for j=2..8, q<400: " + k212 + " (" + checkedN0 + " cases of the first kind)");
  }
}
