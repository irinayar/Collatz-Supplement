// X1: the Step 29 parent n = n0 + N u, first descents of the 32 subclasses (all t >= 0 by affine coefficient comparison) and the three-run segment of the residual progressions.
// X2: the census of first descents of the 16384 root residues n = 3 mod 4 modulo 65536 up to depth 16 (exact affine replay).
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class X1X2
{
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        BigInteger n0 = BigInteger.Parse("11963051995521297132686137588671578983"), N = BigInteger.Parse("382817662786055771396296433360739237888");
        int v2N = 0; { BigInteger t = N; while (t.IsEven) { t >>= 1; v2N++; } }
        sb.Append("N = 2^" + v2N + " * odd; 32N = " + (32 * N) + " (reported 12250165209153784684681485867543655612416: " + (32 * N == BigInteger.Parse("12250165209153784684681485867543655612416")) + ")\n");
        int[] first = new int[32];
        for (int u0 = 0; u0 < 32; u0++)
        {
            BigInteger baseN = n0 + N * u0, M = 32 * N; BigInteger al = baseN, be = M; int k = 0; first[u0] = -1;
            while (k < 130)
            {
                if (!be.IsEven) { break; }          // parity would depend on t
                if (al.IsEven) { al >>= 1; be >>= 1; } else { al = (3 * al + 1) >> 1; be = (3 * be) >> 1; }
                k++;
                if (al < baseN && be <= M) { first[u0] = k; break; }
            }
            if (first[u0] < 0 && k < 130) first[u0] = -2 - k;   // parity dependence reached before a descent (should not happen before 130)
        }
        string t1 = ""; foreach (int u in new int[] { 0, 2, 4, 6, 8, 10, 12, 14, 16, 18, 20, 22, 24, 26, 28, 30 }) t1 += first[u] + " ";
        // classes: u even -> 126; u = 3 mod 4 -> 127; u = 1 mod 16 -> 129; 25, 29 mod 32 -> 130; 5, 9, 13, 21 mod 32 -> none
        int bad = 0; for (int u = 0; u < 32; u++) { int exp = (u % 2 == 0) ? 126 : (u % 4 == 3) ? 127 : (u % 16 == 1) ? 129 : (u == 25 || u == 29) ? 130 : -1; if (first[u] != exp) bad++; }
        sb.Append("first descent of the residues u mod 32 (all t>=0): u even " + first[0] + "," + first[2] + ",..; u=3 mod 4: " + first[3] + "," + first[7] + "; u=1,17: " + first[1] + "," + first[17] + "; u=25,29: " + first[25] + "," + first[29] + "; u=5,9,13,21: " + first[5] + "," + first[9] + "," + first[13] + "," + first[21] + "; deviations from the table: " + bad + "\n");
        int cover = 0; for (int u = 0; u < 32; u++) if (first[u] > 0) cover++;
        sb.Append("residues descending within 130 steps: " + cover + " of 32 (reported 28)\n");
        // residual progressions: the 18-letter segment 1^3 0 1^6 0 1^6 0
        int[] wordPar = new int[18]; { int p = 0; for (int i = 0; i < 3; i++) wordPar[p++] = 1; wordPar[p++] = 0; for (int i = 0; i < 6; i++) wordPar[p++] = 1; wordPar[p++] = 0; for (int i = 0; i < 6; i++) wordPar[p++] = 1; wordPar[p++] = 0; }
        foreach (int u0 in new int[] { 5, 9, 13, 21 })
        {
            BigInteger baseN = n0 + N * u0, M = 32 * N; BigInteger al = baseN, be = M; bool ok = true;
            for (int i = 0; i < 18; i++) { int par = al.IsEven ? 0 : 1; if (par != wordPar[i] || !be.IsEven) { ok = false; break; } if (par == 0) { al >>= 1; be >>= 1; } else { al = (3 * al + 1) >> 1; be = (3 * be) >> 1; } }
            BigInteger C = BigInteger.Pow(3, 15); BigInteger lhs = (C * baseN + 19215859); bool aff = ok && (lhs % (BigInteger.One << 18) == 0) && (lhs >> 18) == al && (C * M) >> 18 == be;
            BigInteger np1 = baseN + 1; int vv = 0; { BigInteger t = np1; while (t.IsEven) { t >>= 1; vv++; } }
            bool q0 = (np1 % 3 != 0) && vv == 3;
            sb.Append("u=" + u0 + " mod 32: the word holds for all t: " + ok + "; T^18(n) = (3^15 n + 19215859)/2^18: " + aff + "; v2(n+1)=" + vv + ", 3 does not divide n+1: " + (np1 % 3 != 0) + "; q0=(n+1)/8 coefficient in t: " + (M / 8) + "; T^18(n) > n for t=0: " + (al > baseN) + "\n");
        }
        sb.Append("D = 3^6 - 2^7 = " + (BigInteger.Pow(3, 6) - BigInteger.Pow(2, 7)) + "; 3^15 = " + BigInteger.Pow(3, 15) + "; 32N/8 = " + (32 * N / 8) + "\n");
        // X2: census
        int[] byDepth = new int[17]; int none = 0; int roots = 0;
        for (int r = 3; r < 65536; r += 4)
        {
            roots++; long cur = r; int a = 0; int found = -1;
            for (int j = 1; j <= 16; j++)
            {
                if ((cur & 1) == 0) cur >>= 1; else { cur = (3 * cur + 1) >> 1; a++; }
                if (cur < r && Math.Pow(2, j) >= Math.Pow(3, a)) { found = j; break; }
            }
            if (found < 0) none++; else byDepth[found]++;
        }
        int le12 = 0; for (int j = 1; j <= 12; j++) le12 += byDepth[j];
        sb.Append("census over " + roots + " root residues mod 65536: first descent <=12: " + le12 + ", 13: " + byDepth[13] + ", 14: " + byDepth[14] + ", 15: " + byDepth[15] + ", 16: " + byDepth[16] + ", none through 16: " + none + "\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}
