// Own check: symbolic terminal-landing table (independent re-implementation of the affine-cylinder partition), K645 control,
// K217 replay, K220-K226 items, caps. Data only. Compile: csc /r:System.Numerics.dll twelve_symbolic_check.cs.txt   (C# 5)
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class P {
  static BigInteger T(BigInteger n) { return n.IsEven ? n / 2 : (3 * n + 1) / 2; }
  static BigInteger FloorDiv(BigInteger a, BigInteger b) { BigInteger q = BigInteger.Divide(a, b); if ((a % b != 0) && ((a < 0) != (b < 0))) q -= 1; return q; }
  static BigInteger CeilDiv(BigInteger a, BigInteger b) { return -FloorDiv(-a, b); }
  static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = a % m; if (r < 0) r += m; return r; }
  static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger r0 = Mod(a, m), r1 = m, s0 = 1, s1 = 0; while (r1 != 0) { BigInteger q = r0 / r1; BigInteger t = r0 - q * r1; r0 = r1; r1 = t; t = s0 - q * s1; s0 = s1; s1 = t; } return Mod(s0, m); }

  // ---- symbolic partition
  static BigInteger Y, X, Rr, Mm, Mod34, C0;
  static BigInteger rej, comp, unk; static long nodes; static int JJ;
  static BigInteger CountCong(BigInteger B, BigInteger A, BigInteger lo, BigInteger hi) { // t in [lo,hi], B t = C0 - A mod Mod34
    if (hi < lo) return 0; BigInteger rhs = Mod(C0 - A, Mod34); BigInteger g = BigInteger.GreatestCommonDivisor(Mod(B, Mod34) == 0 ? Mod34 : B, Mod34);
    if (rhs % g != 0) return 0; BigInteger m2 = Mod34 / g; BigInteger t0 = m2 == 1 ? 0 : Mod((rhs / g) * Inv(Mod(B / g, m2), m2), m2);
    // count t = t0 mod m2 in [lo,hi]
    return FloorDiv(hi - t0, m2) - FloorDiv(lo - 1 - t0, m2);
  }
  static void Node(BigInteger[] A, BigInteger[] B, BigInteger N, int j, bool[] par) {
    nodes++;
    BigInteger tstar = A[j] >= Y ? 0 : CeilDiv(Y - A[j], B[j]); if (tstar > N) tstar = N; if (tstar < 0) tstar = 0;
    if (tstar > 0) {
      bool lastTwoEven = j >= 2 && !par[j - 2] && !par[j - 1];
      if (!lastTwoEven) rej += tstar;
      else {
        BigInteger lo = 0, hi = tstar - 1;
        // 3Y+1 <= 4(A+Bt) <= 3X+1
        lo = BigInteger.Max(lo, CeilDiv(3 * Y + 1 - 4 * A[j], 4 * B[j])); hi = BigInteger.Min(hi, FloorDiv(3 * X + 1 - 4 * A[j], 4 * B[j]));
        for (int i = 0; i < j && lo <= hi; i++) { // 3(A_i+B_i t) >= 4(A+Bt)-1
          BigInteger c = 3 * B[i] - 4 * B[j]; BigInteger rhs = 4 * A[j] - 1 - 3 * A[i];
          if (c > 0) lo = BigInteger.Max(lo, CeilDiv(rhs, c)); else if (c < 0) hi = BigInteger.Min(hi, FloorDiv(rhs, c)); else if (rhs > 0) hi = lo - 1;
        }
        BigInteger cc = CountCong(B[j], A[j], lo, hi); comp += cc; rej += tstar - cc;
      }
    }
    BigInteger N2 = N - tstar; if (N2 <= 0) return;
    BigInteger[] A2 = new BigInteger[j + 1], B2 = new BigInteger[j + 1];
    for (int i = 0; i <= j; i++) { A2[i] = A[i] + B[i] * tstar; B2[i] = B[i]; }
    if (j == JJ) { unk += N2; return; }
    // parity split if B[j] odd
    List<BigInteger[]> pieces = new List<BigInteger[]>();
    if (B2[j].IsEven) { Advance(A2, B2, N2, j, par); }
    else {
      for (int c = 0; c < 2; c++) { BigInteger Nc = (N2 - c + 1) / 2; if (N2 - c <= 0) continue; BigInteger[] A3 = new BigInteger[j + 1], B3 = new BigInteger[j + 1];
        for (int i = 0; i <= j; i++) { A3[i] = A2[i] + B2[i] * c; B3[i] = B2[i] * 2; } Advance(A3, B3, Nc, j, par); }
    }
  }
  static void Advance(BigInteger[] A, BigInteger[] B, BigInteger N, int j, bool[] par) {
    bool odd = !A[j].IsEven; bool[] p2 = new bool[j + 1]; Array.Copy(par, p2, j); p2[j] = odd;
    BigInteger[] A4 = new BigInteger[j + 2], B4 = new BigInteger[j + 2]; Array.Copy(A, A4, j + 1); Array.Copy(B, B4, j + 1);
    if (odd) { A4[j + 1] = (3 * A[j] + 1) / 2; B4[j + 1] = 3 * B[j] / 2; } else { A4[j + 1] = A[j] / 2; B4[j + 1] = B[j] / 2; }
    // a singleton may use any slope: keep as is
    bool[] p3 = new bool[j + 2]; Array.Copy(p2, p3, j + 1);
    Node(A4, B4, N, j + 1, p3);
  }
  static void Sym(int J, BigInteger M0) {
    JJ = J; rej = 0; comp = 0; unk = 0; nodes = 0;
    BigInteger[] A = new BigInteger[] { M0 + 1 }, B = new BigInteger[] { 2 }; BigInteger N = M0 / 8;
    Node(A, B, N, 0, new bool[1]);
    Console.WriteLine("J=" + J + " rejected=" + rej + " compatible=" + comp + " unknown=" + unk + " nodes=" + nodes + " total=" + (rej + comp + unk) + " (population " + N + ")");
  }

  static BigInteger Cap(BigInteger Anum, BigInteger Aden, out bool strict, out BigInteger lo) {
    BigInteger L = 9600, W = 48, Q = 64, K = 290, b0 = 72057431978;
    BigInteger n1 = 721577528, d1 = 1000000000, n2 = (L - W + 1) * K, d2 = W * Q * L, n3 = Anum + L * W * Q * Aden, d3 = Aden * W * Q * b0;
    BigInteger num = n1 * d2 * d3 - n2 * d1 * d3 + n3 * d1 * d2, den = d1 * d2 * d3; num *= BigInteger.Pow(10, 17) + 1; den *= BigInteger.Pow(10, 17);
    lo = num * BigInteger.Pow(10, 15) / den; strict = num * BigInteger.Pow(10, 15) < (lo + 1) * den; return lo;
  }
  static string Par(BigInteger n, int k) { StringBuilder sb = new StringBuilder(); for (int i = 0; i < k; i++) { sb.Append(n.IsEven ? '0' : '1'); n = T(n); } return sb.ToString(); }
  static BigInteger Residue(string w) { // n mod 2^L with first L parities = w
    BigInteger r = 0; for (int k = 0; k < w.Length; k++) { BigInteger c0 = r, c1 = r + BigInteger.Pow(2, k); BigInteger x = c0; for (int i = 0; i < k; i++) x = T(x); bool p0 = !x.IsEven; if (p0 == (w[k] == '1')) r = c0; else r = c1; } return r;
  }
  static BigInteger CountIn(BigInteger r, BigInteger m, BigInteger lo, BigInteger hi) { return FloorDiv(hi - r, m) - FloorDiv(lo - 1 - r, m); }

  static void Main() {
    BigInteger M0 = 2075 * BigInteger.Pow(2, 60);
    Y = M0; X = 5 * M0 / 4; Rr = 8395937; Mm = BigInteger.Pow(2, 24); Mod34 = 3 * Mm / 4; C0 = (3 * Rr + 1) / 4;
    Console.WriteLine("r mod 8 = " + (Rr % 8) + "; 3X+1<4Y: " + (3 * X + 1 < 4 * Y) + "; (3r+1)/4=" + C0 + "; 3m/4=" + Mod34);
    foreach (int J in new int[] { 2, 4, 8, 12, 16 }) Sym(J, M0);
    // caps
    bool st; BigInteger lo;
    Cap(BigInteger.Parse("1343895013431"), 1, out st, out lo); Console.WriteLine("T=200 cap*1e15 floor " + lo + " strict " + st + "; A_old-A_new=" + (BigInteger.Parse("1344142444934") - BigInteger.Parse("1343895013431")) + " (printed 247431503); 247431503-149924458=" + (247431503 - 149924458));
    // K645 control
    { BigInteger x = BigInteger.Parse("2392312122059215871137"); BigInteger M = BigInteger.Parse("2392312122059207475200"); BigInteger v = (8 * x + 1) / 3; Console.WriteLine("K645 control: M=2075*2^60 " + (M == M0) + "; x mod 2^24=" + (x % Mm) + "; 8x+1 divisible by 3: " + ((8 * x + 1) % 3 == 0) + "; v odd " + (!v.IsEven) + " v mod 3=" + (v % 3));
      BigInteger y = v; StringBuilder sb = new StringBuilder(); for (int i = 0; i <= 6; i++) { sb.Append(y + (y < M ? "(<M) " : " ")); y = T(y); } Console.WriteLine("  path " + sb + "; q=3x+1=" + (3 * x + 1)); }
    // K217 replay
    { int pref = 0; long pass = 0, coarse = 0, cmp = 0, exactOnly = 0; int crossPref = 0;
      for (int n = 3; n <= 255; n += 4) { BigInteger x = n, C = 0; int a = 0; bool crossed = false;
        for (int j = 1; j <= 32; j++) { // state after j steps
          bool odd = !x.IsEven; // step j applied to current x (parity of input)
          if (odd) { C = 3 * C + BigInteger.Pow(2, j - 1); a++; } x = T(x);
          bool cross = BigInteger.Pow(3, a) < BigInteger.Pow(2, j); if (cross) { crossed = true; crossPref++; break; }
          pref++; int k = j - a;
          for (int E = 0; E <= 9; E++) { int delta = E - k; int K = 0; if (delta >= 0) { while (BigInteger.Pow(3, K) <= BigInteger.Pow(2, K + delta)) K++; }
            // rho = 2^delta (2/3)^K ; exact: rho (n + c) < n with c=C/3^a ; coarse: c<=a/3
            BigInteger rn = delta >= 0 ? BigInteger.Pow(2, delta) * BigInteger.Pow(2, K) : BigInteger.One, rd = delta >= 0 ? BigInteger.Pow(3, K) : BigInteger.One;
            if (delta < 0) { rd = BigInteger.Pow(2, -delta); rn = BigInteger.Pow(2, K); rd = rd * BigInteger.Pow(3, K); }
            // rho = rn/rd ; test rn*(n*3^a + C) < rd * n * 3^a
            BigInteger p3 = BigInteger.Pow(3, a); bool ex = rn * (n * p3 + C) < rd * n * p3; bool co = rn * (3 * n + a) * p3 < rd * n * 3 * p3 + 0; // coarse: rho (n + a/3) < n  <=> rn*(3n+a) < rd*3n
            co = rn * (3 * n + a) < rd * 3 * n; cmp++; if (ex) pass++; if (co) coarse++; if (ex && !co) exactOnly++; } } }
      Console.WriteLine("K217 replay: prefixes " + pref + " comparisons " + cmp + " exact " + pass + " coarse " + coarse + " exact-only " + exactOnly + "; crossing prefixes (first crossing found, j<=32) " + crossPref); }
    // K220 sample
    { BigInteger n = BigInteger.Parse("330279663"), m = BigInteger.Parse("274922623"); bool ok = true; for (int t = 0; t < 4; t++) { BigInteger nn = n + BigInteger.Parse("1289945088") * t, mm = m + BigInteger.Parse("1073741824") * t; BigInteger a = nn, b = mm; for (int i = 0; i < 6; i++) a = T(a); for (int i = 0; i < 20; i++) b = T(b); if (a != b) ok = false; }
      Console.WriteLine("K220 H=16 sample: T^6(n)=T^20(m) for t<4: " + ok + "; n mod 3 = " + (n % 3) + ", n mod 4 = " + (n % 4)); }
    // K222
    { bool ok = true; for (int h = 0; h < 2000; h++) { BigInteger n = 1007 + 1024 * h; BigInteger m = 717 + 729 * h; if (729 * n + 105 != 1024 * m) ok = false; BigInteger x = n; for (int i = 0; i < 10; i++) x = T(x); if (x != 3 * m + 2) ok = false; if (Par(n, 10) != "1111011100") ok = false; if (m >= n) ok = false; }
      Console.WriteLine("K222: m=(729n+105)/1024=717+729h, T^10(n)=3m+2, word 1111011100, m<n for h<2000: " + ok);
      // density 4097/2^24
      BigInteger d1 = 0; // root-relative: 2^-8 * (sum_{s>=3} 2^-(s+2)) + 2^-8 * (sum_{s>=9} 2^-(s+8))
      Console.WriteLine("  density check 2^-12 + 2^-24 = 4097/2^24: " + (BigInteger.Pow(2, 12) + 1 == 4097)); }
    // K223 counts
    { BigInteger N1 = 0; BigInteger hm = FloorDiv(M0 - 718, 729); BigInteger nmax = 1007 + 1024 * hm; Console.WriteLine("K223: largest family member with m<M0: " + nmax + " (printed N*=3360394530848598703161) " + (nmax == BigInteger.Parse("3360394530848598703161")));
      BigInteger Nstar = BigInteger.Parse("3360394530848598703161");
      foreach (int smin in new int[] { 3, 7 }) foreach (bool crt in new bool[] { false, true }) {
        BigInteger total = 0;
        for (int s = smin; s <= 71; s++) { string w = "1111011100" + new string('1', s) + "00"; BigInteger r = Residue(w); BigInteger mod = BigInteger.Pow(2, w.Length);
          if (crt) { BigInteger q = 19683; BigInteger k = Mod(-r * Inv(mod, q), q); r = r + mod * k; mod = mod * q; }
          total += CountIn(r, mod, M0, Nstar); }
        Console.WriteLine("  s>=" + smin + (crt ? " & n=0 mod 19683" : " none") + ": " + total); } }
    // K224
    { // 524288 = 2^19 ; use denominator 2^19
      BigInteger t = BigInteger.Pow(2, 19) - 339 * BigInteger.Pow(2, 10) - 256 - 1; BigInteger nn = 10449 * BigInteger.Pow(2, 19) - 9880 * t, dd = 10449 * BigInteger.Pow(2, 19); BigInteger g = BigInteger.GreatestCommonDivisor(nn, dd);
      Console.WriteLine("K224: 1-(9880/10449)(1-339/512-1/2048-1/524288) = " + (nn / g) + "/" + (dd / g) + " (printed 51813371/76087296)"); }
    // K225
    { foreach (BigInteger Mx in new BigInteger[] { M0, 2 * M0 }) { BigInteger umax = FloorDiv(2 * M0 - 1 - 159, 384); BigInteger Yv = 911 + 2187 * umax; StringBuilder sb = new StringBuilder();
        for (int E = 5; E <= 8; E++) { int B = 1; while (BigInteger.Pow(2, B + E) * Yv > BigInteger.Pow(3, B) * Mx) B++; sb.Append("(" + E + "," + B + ") "); }
        Console.WriteLine("K225 minimal (E,B) with 2^(B+E) Y <= 3^B M, M=" + (Mx == M0 ? "M0" : "2M0") + ", Y=" + Yv + ": " + sb); } }
    // K226
    { int tests = 0, smaller = 0;
      for (int j = 2; j <= 12; j++) { List<string> words = new List<string>(); words.Add(new string('1', j)); for (int p = 2; p < j; p++) { char[] c = new string('1', j).ToCharArray(); c[p] = '0'; words.Add(new string(c)); }
        foreach (string w in words) { BigInteger r = Residue(w); BigInteger md = BigInteger.Pow(2, j); for (int t = 0; t < 3; t++) { BigInteger n = r + md * t; if (n < 3) n += md; if (Par(n, j) != w) { Console.WriteLine("word mismatch " + w); } if (n % 4 != 3) continue; tests++;
            BigInteger y = n; for (int i = 0; i < j; i++) y = T(y);
            List<BigInteger> cur = new List<BigInteger>(); cur.Add(y);
            for (int d = 0; d < j; d++) { List<BigInteger> nx = new List<BigInteger>(); foreach (BigInteger u in cur) { nx.Add(2 * u); if (u % 3 == 2) { BigInteger o = (2 * u - 1) / 3; if (o >= 1 && !o.IsEven) nx.Add(o); } } cur = nx; }
            foreach (BigInteger o in cur) if (o < n && o >= 1) smaller++; } } }
      Console.WriteLine("K226: tests " + tests + " (expected 198), origins below n at depth j: " + smaller); }
  }
}
