// Own check of explicit items of K213, K215, K218, K219 (data only, nothing taken from the report's program).
// Compile: csc /r:System.Numerics.dll twelve_k213_check.cs.txt   (C# 5)
using System;
using System.Numerics;
using System.Text;

class P {
  static BigInteger T(BigInteger n) { return n.IsEven ? n / 2 : (3 * n + 1) / 2; }
  static string Par(BigInteger n, int k) { StringBuilder sb = new StringBuilder(); for (int i = 0; i < k; i++) { sb.Append(n.IsEven ? '0' : '1'); n = T(n); } return sb.ToString(); }
  static int Meet(BigInteger a, BigInteger b, int lim) { for (int i = 0; i <= lim; i++) { if (a == b) return i; a = T(a); b = T(b); } return -1; }
  static int MeetAny(BigInteger a, BigInteger b, int lim, out BigInteger val, out int ia) { // first value of b's path that also lies on a's path
    BigInteger[] pa = new BigInteger[lim + 1]; BigInteger x = a; for (int i = 0; i <= lim; i++) { pa[i] = x; x = T(x); }
    BigInteger y = b; for (int j = 0; j <= lim; j++) { for (int i = 0; i <= lim; i++) if (pa[i] == y) { val = y; ia = i; return j; } y = T(y); }
    val = 0; ia = -1; return -1;
  }
  static void Main() {
    // ---- K213
    BigInteger num = 0, den = 1; // S = sum_{s=5}^{46} 3^-(s+r_s)
    int lastExp = 0;
    for (int s = 5; s <= 46; s++) { int r = 2; while (BigInteger.Pow(3, r + s) <= BigInteger.Pow(2, r + 2 * s + 1)) r++; int e = s + r; // 3^-e
      // add 1/3^e to num/den with den = 3^(e) growing
      BigInteger d3 = BigInteger.Pow(3, e); num = num * d3 + den; den = den * d3; BigInteger g = BigInteger.GreatestCommonDivisor(num, den); num /= g; den /= g; lastExp = e; }
    Console.WriteLine("K213: S(s=5..46) = " + num + " / " + den);
    Console.WriteLine("  matches printed: " + (num.ToString() == "3442126137756879465367893417111436" && den.ToString() == "443426488243037769948249630619149892803") + "; last exponent " + lastExp);
    { int s = 47; int r = 2; while (BigInteger.Pow(3, r + s) <= BigInteger.Pow(2, r + 2 * s + 1)) r++; Console.WriteLine("  s=47: r=" + r + " exponent s+r=" + (s + r)); }
    bool mono = true; { int prev = 0; for (int s = 5; s <= 200; s++) { int r = 2; while (BigInteger.Pow(3, r + s) <= BigInteger.Pow(2, r + 2 * s + 1)) r++; if (s + r <= prev) mono = false; prev = s + r; } }
    Console.WriteLine("  exponents s+r_s strictly increasing for s=5..200 (tail <= 3/(2*3^83) from s=47): " + mono);
    BigInteger Qn = 2519180, Qd = 4782969;
    BigInteger wN = BigInteger.Parse("37862700953518038405195") + BigInteger.Parse("12285050534914182515466"); BigInteger wD = BigInteger.Pow(2, 100);
    // 4 w (Q - 2S) = 4 * wN/wD * (Qn/Qd - 2 num/den)
    BigInteger inner = Qn * den - 2 * num * Qd; BigInteger innerD = Qd * den;
    BigInteger scale = BigInteger.Pow(10, 40);
    BigInteger val = 4 * wN * inner * scale / (wD * innerD);
    Console.WriteLine("  4w(Q-2S)*1e40 = " + val + "  (printed about 8.334138664040629e-8)");
    BigInteger lowSub = 4 * wN * 3 * scale / (wD * BigInteger.Pow(3, 83));
    Console.WriteLine("  width 4w*3/3^83 ~ " + lowSub + " e-40 (lower bound differs from upper by this)");
    // ---- K218: n=111 mod 128
    Console.WriteLine("K218: parities of 111 (6 steps): " + Par(111, 6) + " (printed 111101); 111 mod 128 = " + (111 % 128));
    // ---- K219
    BigInteger[,] pr = { {10479,7359},{13167,9247},{33135,23271},{40687,28575},{55279,38823},{58479,41071},{80623,56623} };
    string[] words = { "111111010011101","111110101111100","111011101111100","111110110011101","111011010111101","111101101111100","111101010111101" };
    bool ok219 = true;
    for (int i = 0; i < 7; i++) {
      BigInteger n0 = pr[i, 0], m0 = pr[i, 1]; bool good = (n0 % 4 == 3) && (m0 % 4 == 3);
      for (int t = 0; t < 4; t++) { BigInteger n = n0 + 93312 * t, m = m0 + 65536 * t; BigInteger val2; int ia; int j = MeetAny(n, m, 200, out val2, out ia); if (j < 0 || n <= m) good = false;
        if (t == 0) Console.WriteLine("K219 pair " + i + ": n=" + n + " m=" + m + " word(n)=" + Par(n, 15) + " word(m)=" + Par(m, 15) + " target=" + words[i] + "; m reaches value " + val2 + " after " + j + " steps, n after " + ia); }
      if (!good) ok219 = false;
    }
    Console.WriteLine("K219 seven pairs positive, 3 mod 4, n>m, paths meet for t<4: " + ok219 + "; raw root share 7*4/93312 = " + (7 * 4) + "/93312 = 7/23328: " + (7 * 4 * 23328 == 7 * 93312 * 1 ? "check " + (28 * 23328 == 7 * 93312) : "no"));
    // ---- K215
    BigInteger[][] ex = { new BigInteger[]{45567, 524288, 4}, new BigInteger[]{3387391, 4194304, 4} };
    for (int q = 0; q < 2; q++) {
      bool all = true; BigInteger vv = 0; int jj = 0, ii = 0;
      for (int t = 0; t < 6; t++) { BigInteger n = ex[q][0] + ex[q][1] * t, m = n - ex[q][2]; BigInteger val3; int ia; int j = MeetAny(n, m, 300, out val3, out ia); if (j < 0 || (t == 0 && false)) all = false; if (t == 0) { vv = val3; jj = j; ii = ia; Console.WriteLine("K215 e=" + (7 + q) + ": n=" + n + " m=" + m + " word(n)=" + Par(n, 19) + " word(m)=" + Par(m, 19)); } }
      Console.WriteLine("  meet for t<6: " + all + "; at t=0 common value " + vv + " (m after " + jj + " steps, n after " + ii + ")");
    }
  }
}
