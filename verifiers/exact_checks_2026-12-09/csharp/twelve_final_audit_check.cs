// Final audit items A07 (effective lift), A08 (forced exit on every progression), A16 (original controls), A17 (second-key counterexample),
// A20 (eleven rejected landing branches), A21 (crossing census 72058). Exact integers.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class FinalAudit
{
    static BigInteger T(BigInteger n) { return n.IsEven ? n >> 1 : (3 * n + 1) >> 1; }
    static BigInteger FloorDiv(BigInteger a, BigInteger b) { BigInteger r; BigInteger q = BigInteger.DivRem(a, b, out r); if (r.Sign != 0 && ((r.Sign < 0) != (b.Sign < 0))) q -= 1; return q; }
    static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = a % m; if (r.Sign < 0) r += m; return r; }
    static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger r0 = Mod(a, m), r1 = m, s0 = 1, s1 = 0; while (r1 != 0) { BigInteger q = r0 / r1; BigInteger t = r0 - q * r1; r0 = r1; r1 = t; t = s0 - q * s1; s0 = s1; s1 = t; } return Mod(s0, m); }
    static string Fr(BigInteger n, BigInteger d) { BigInteger g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(n), d); return (n / g) + "/" + (d / g); }

    // ---- A07
    static bool Lift(BigInteger z, int h, BigInteger q, BigInteger H, int m, BigInteger r, bool simulate, out BigInteger nt, out BigInteger K, out int T0, out BigInteger p, out int tt, out string info)
    {
        info = ""; nt = 0; K = 0; T0 = 0; p = 0; tt = 0;
        BigInteger[] zj = new BigInteger[h + 1]; int[] aj = new int[h + 1]; zj[0] = z; for (int j = 1; j <= h; j++) { zj[j] = T(zj[j - 1]); aj[j] = aj[j - 1] + (zj[j - 1].IsEven ? 0 : 1); }
        int a = aj[h]; BigInteger v = zj[h];
        BigInteger best = BigInteger.MinusOne * BigInteger.Pow(10, 9); bool first = true;
        for (int j = 0; j <= h; j++) { BigInteger cj = BigInteger.Pow(3, aj[j]) * BigInteger.Pow(2, h - j); BigInteger fl = FloorDiv(H - zj[j], cj); if (first || fl > best) { best = fl; first = false; } }
        K = BigInteger.Max(0, 1 + best); p = 2 * BigInteger.Pow(3, a + m);
        BigInteger k0 = 0; if (m >= 1) { BigInteger M3 = BigInteger.Pow(3, m); k0 = Mod((r - z) * Inv(BigInteger.Pow(2, h), M3), M3); }
        BigInteger need = 3 * v + 1 + BigInteger.Pow(3, a + 1) * K; T0 = 1; while (q * BigInteger.Pow(2, T0) < need) T0++;
        BigInteger mod = BigInteger.Pow(3, a + m + 1); BigInteger rhs = Mod(3 * v + 1 + BigInteger.Pow(3, a + 1) * k0, mod);
        int found = 0; tt = -1; for (BigInteger e = 0; e < p; e += 1) { int t = T0 + (int)e; if (Mod(q * BigInteger.Pow(2, t), mod) == rhs) { found++; if (tt < 0) tt = t; } }
        if (found != 1) { info = "found " + found; return false; }
        BigInteger num = q * BigInteger.Pow(2, tt) - 1 - 3 * v; if (num % BigInteger.Pow(3, a + 1) != 0) { info = "k_t not integer"; return false; }
        BigInteger kt = num / BigInteger.Pow(3, a + 1); nt = z + BigInteger.Pow(2, h) * kt; if (kt < K) { info = "k_t < K"; return false; }
        if (m >= 1 && Mod(nt - r, BigInteger.Pow(3, m)) != 0) { info = "residue"; return false; }
        BigInteger ub = z + BigInteger.Pow(2, h) * (q * BigInteger.Pow(2, T0 + (int)p - 1) - 1 - 3 * v) / BigInteger.Pow(3, a + 1); if (nt > ub) { info = "upper bound"; return false; }
        if (simulate)
        {
            BigInteger s = nt; bool ok = true; for (int j = 1; j <= h; j++) { s = T(s); if (s != zj[j] + BigInteger.Pow(3, aj[j]) * BigInteger.Pow(2, h - j) * kt) ok = false; if (s <= H) ok = false; if ((nt + 0 == 0)) ok = false; }
            // parities of the inputs
            BigInteger u = nt; for (int j = 0; j < h; j++) { if (u.IsEven != zj[j].IsEven) ok = false; u = T(u); }
            if (u != (q * BigInteger.Pow(2, tt) - 1) / 3) ok = false;
            BigInteger w = u; int steps = 0; while (w != q && steps < tt + 5) { w = T(w); steps++; if (w == q) break; if (w < q) { ok = false; break; } }
            if (w != q || steps != tt) ok = false;   // one odd step and t-1 halvings
            if (!ok) { info = "path"; return false; }
        }
        return true;
    }

    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        // A07 table
        BigInteger nt, K, p; int T0, tt; string info;
        bool ok0 = Lift(63, 1, 244, 244, 0, 0, true, out nt, out K, out T0, out p, out tt, out info);
        BigInteger a1 = 3, D = 5; sb.Append("A07 row m=0: ok " + ok0 + ", K=" + K + ", T0=" + T0 + ", p=" + p + ", t=" + tt + ", n_t=" + nt + ", G-1 = " + Fr(5, 9 * nt) + "\n");
        bool ok1 = Lift(63, 1, 244, 244, 1, 1, true, out nt, out K, out T0, out p, out tt, out info);
        sb.Append("A07 row m=1, n=1 mod 3: ok " + ok1 + ", K=" + K + ", T0=" + T0 + ", p=" + p + ", t=" + tt + ", n_t=" + nt + ", G-1 = " + Fr(5, 9 * nt) + "\n");
        Random rnd = new Random(2026); int okc = 0, bad = 0;
        for (int it = 0; it < 400; it++)
        {
            BigInteger z = 2 * rnd.Next(1, 3000) + 1; int h = 1 + rnd.Next(4); BigInteger q = 2 * (1 + rnd.Next(400)); if (q % 3 == 0) q += 2; BigInteger H = q + rnd.Next(0, 3000); int m = rnd.Next(0, 3);
            BigInteger r = 0; if (m >= 1) { BigInteger M3 = BigInteger.Pow(3, m); do { r = rnd.Next(1, (int)M3); } while (r % 3 == 0); }
            BigInteger n2, K2, p2; int T02, t2; string inf; bool good = Lift(z, h, q, H, m, r, true, out n2, out K2, out T02, out p2, out t2, out inf);
            if (good) okc++; else { bad++; if (bad < 4) sb.Append("  A07 failure z=" + z + " h=" + h + " q=" + q + " H=" + H + " m=" + m + " r=" + r + ": " + inf + "\n"); }
        }
        sb.Append("A07 random constructions: " + okc + " pass, " + bad + " fail (unique exponent, integrality, k_t>=K, residue, upper bound, parities, states above H, path to q in exactly t steps)\n");
        // A08 forced exit
        int okf = 0, badf = 0;
        for (int it = 0; it < 3000; it++)
        {
            BigInteger m = rnd.Next(1, 100000), r = rnd.Next(1, 100000); int d = 0; { BigInteger tm = m; while (tm.IsEven) { tm >>= 1; d++; } }
            BigInteger al = r, be = m; bool par = true; for (int i = 0; i < d; i++) { if (!be.IsEven) par = false; if (al.IsEven) { al >>= 1; be >>= 1; } else { al = (3 * al + 1) >> 1; be = (3 * be) >> 1; } }
            BigInteger aa = be, bb = al; if (aa.IsEven || !par) { badf++; continue; }
            int E = 5; while (!((BigInteger.One << E) * m >= 27 * aa && (BigInteger.One << E) * r > 27 * bb + 23)) E++;
            BigInteger Q = BigInteger.One << E; BigInteger hh = Mod(-(27 * bb + 23) * Inv(27 * aa, Q), Q);
            bool all = par;
            foreach (int j in new int[] { 0, 1, 2, 7 })
            {
                BigInteger k = hh + Q * j; BigInteger s0 = r + m * k; BigInteger x = s0; for (int i = 0; i < d; i++) x = T(x);
                if (x != aa * k + bb) all = false; if (Mod(x, 32) != 11) all = false; if ((27 * x + 23) % Q != 0) all = false;
                BigInteger y = x; string w = ""; for (int i = 0; i < 5; i++) { w += y.IsEven ? "0" : "1"; y = T(y); } if (w != "11010") all = false;
                for (int i = 0; i < E - 5; i++) { if (!y.IsEven) all = false; y = T(y); }
                BigInteger Hj = 27 * aa * j + (27 * (aa * hh + bb) + 23) / Q; if (y != Hj) all = false; if (!(s0 > y)) all = false;
            }
            if (all) okf++; else badf++;
        }
        sb.Append("A08 random progressions (m,r < 10^5), all constructions: " + okf + " pass, " + badf + " fail\n");
        // worked example 6055 + 262144 k
        string rows = ""; for (int extra = 0; extra <= 2; extra++)
        {
            BigInteger al = 6055, be = 262144; for (int i = 0; i < 11 + 5 + extra; i++) { if (!be.IsEven) { rows += "parity lost; "; break; } if (al.IsEven) { al >>= 1; be >>= 1; } else { al = (3 * al + 1) >> 1; be = (3 * be) >> 1; } if (i == 10) rows += "v = " + al + " + " + be + "k; "; }
            rows += "extra " + extra + ": endpoint " + al + " + " + be + "k, difference " + (6055 - al) + " + " + (262144 - be) + "k;  ";
        }
        sb.Append("A08 example: " + rows + "\n");
        { BigInteger x = 6055; string w = ""; for (int i = 0; i < 18; i++) { w += x.IsEven ? "0" : "1"; x = T(x); } sb.Append("A08 source word of 6055: " + w + " (reported 111011010111101000)\n"); }
        // A16
        sb.Append("A16: 674899264/664344747 : 142767152/140921613 = " + Fr(674899264 * BigInteger.Parse("140921613"), BigInteger.Parse("664344747") * 142767152) + " ; 1766752/1743687 : 373736/369873 = " + Fr(1766752 * BigInteger.Parse("369873"), BigInteger.Parse("1743687") * 373736) + " (reported 364/363)\n");
        sb.Append("A16: f(95)f(91)f(103) = " + Fr(286 * 274 * 310, 285 * 273 * 309) + " (depth 4 new objective 142767152/140921613 reduced: " + Fr(142767152, 140921613) + "; depth 12: " + Fr(373736, 369873) + ")\n");
        BigInteger d5n = BigInteger.Pow(10 * 243 + 3 * 243 - 32 * 3 / 3 * 0, 0); // placeholder
        { // D(t) = [1 + (1 - (2/3)^t)/10]^2 = ((10*3^t + 3^t - 2^t)/(10*3^t))^2
          Func<int, string> Dt = tt2 => { BigInteger num = 11 * BigInteger.Pow(3, tt2) - BigInteger.Pow(2, tt2), den = 10 * BigInteger.Pow(3, tt2); return Fr(num * num, den * den); };
          BigInteger n5 = 11 * BigInteger.Pow(3, 5) - 32, d5 = 10 * BigInteger.Pow(3, 5), n6 = 11 * BigInteger.Pow(3, 6) - 64, d6 = 10 * BigInteger.Pow(3, 6);
          bool lt = n5 * n5 * 100 < 119 * d5 * d5 && 119 * d6 * d6 < 100 * n6 * n6;
          sb.Append("A16: D(5) = " + Dt(5) + " (reported 6974881/5904900), D(6) = " + Dt(6) + " (reported 2531281/2125764); D(5) < 119/100 < D(6): " + lt + "\n"); }
        // A17
        { string s1 = "", s2 = ""; BigInteger x = 1001; for (int i = 0; i < 3; i++) { s1 += x + "->"; x = T(x); } s1 += x; x = 2003; for (int i = 0; i < 4; i++) { s2 += x + "->"; x = T(x); } s2 += x; sb.Append("A17 paths: " + s1 + " ; " + s2 + " (reported 1001->1502->751->1127 and 2003->3005->4508->2254->1127)\n"); }
        // A20
        { // prefix: orbit of 63 until 719
          List<BigInteger> pre = new List<BigInteger>(); BigInteger x = 63; pre.Add(x); while (x != 719 && pre.Count < 200) { x = T(x); pre.Add(x); } HashSet<BigInteger> ps = new HashSet<BigInteger>(pre);
          sb.Append("A20 prefix: orbit of 63 reaches 719 after " + (pre.Count - 1) + " steps, contains 479 " + ps.Contains(479) + ", 137 " + ps.Contains(137) + ", 244 " + ps.Contains(244) + "\n");
          int[][] rowsA = { new[] {821,5,77}, new[] {851,4,479}, new[] {917,6,43}, new[] {995,7,70}, new[] {815,17,41}, new[] {827,13,74}, new[] {839,36,43}, new[] {863,13,77}, new[] {923,23,59}, new[] {935,17,47}, new[] {959,25,137} };
          int totalSteps = 0, okRows = 0;
          foreach (int[] rw in rowsA)
          {
              BigInteger y = rw[0]; bool good = true; for (int i = 1; i <= rw[1]; i++) { y = T(y); if (i < rw[1]) { if (y < 81 || ps.Contains(y) || y == 244) good = false; } }
              if (y != rw[2]) good = false; bool terminalOk = y < 81 || ps.Contains(y); if (!terminalOk) good = false; totalSteps += rw[1]; if (good) okRows++;
          }
          sb.Append("A20 eleven witnesses: " + okRows + " of 11 replay (terminal state equal, earlier states above 81, outside the prefix and not 244; terminal below 81 or in the prefix); total steps " + totalSteps + " (reported 166)\n");
          string loc = ""; foreach (long s0 in new long[] { 875, 971 }) { BigInteger u = s0; string od = ""; for (int i = 0; i < 4; i++) { od += (u.IsEven ? "0" : "1"); u = T(u); } loc += s0 + ": odd pattern " + od + "; "; }
          sb.Append("A20 local maximizers: " + loc + "1/3 + 2/9 + 8/27 = " + Fr(9 + 6 + 8, 27) + "\n"); }
        // A21: crossing census
        {
            int J = 1200; BigInteger[][] Hm = new BigInteger[J + 1][]; bool[][] ok = new bool[J + 1][]; BigInteger[] p3 = new BigInteger[J + 2]; p3[0] = 1; for (int i = 1; i < p3.Length; i++) p3[i] = p3[i - 1] * 3;
            for (int j = 0; j <= J; j++) { Hm[j] = new BigInteger[j + 1]; ok[j] = new bool[j + 1]; }
            Hm[0][0] = 0; ok[0][0] = true; int pairs = 0; BigInteger maxFloor = 0; int bj = 0, ba = 0;
            for (int j = 0; j < J; j++)
            {
                BigInteger pj = BigInteger.One << j;
                for (int a = 0; a <= j; a++)
                {
                    if (!ok[j][a]) continue;
                    // even step to (j+1, a): crossing if 3^a < 2^(j+1)
                    BigInteger pj1 = BigInteger.One << (j + 1);
                    if (p3[a] < pj1) { pairs++; BigInteger den = pj1 - p3[a]; BigInteger fl = Hm[j][a] / den; if (fl > maxFloor) { maxFloor = fl; bj = j + 1; ba = a; } }
                    else { if (!ok[j + 1][a] || Hm[j][a] > Hm[j + 1][a]) { ok[j + 1][a] = true; Hm[j + 1][a] = Hm[j][a]; } }
                    // odd step to (j+1, a+1)
                    if (p3[a + 1] > pj1) { BigInteger nu = 3 * Hm[j][a] + pj; if (!ok[j + 1][a + 1] || nu > Hm[j + 1][a + 1]) { ok[j + 1][a + 1] = true; Hm[j + 1][a + 1] = nu; } }
                }
            }
            sb.Append("A21 crossing census J<=1200: feasible crossing pairs " + pairs + " (reported 758), maximum floor " + maxFloor + " at (J,a)=(" + bj + "," + ba + ") (reported 72058 at (485,306))\n");
            int maxFirst = 0; for (int n = 2; n <= 72058; n++) { long x = n; int st = 0; while (x >= n) { x = (x & 1) == 0 ? x / 2 : (3 * x + 1) / 2; st++; } if (st > maxFirst) maxFirst = st; }
            sb.Append("A21 largest first descent of the integers 2..72058 (shortcut map): " + maxFirst + " (reported 135)\n");
        }
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}
