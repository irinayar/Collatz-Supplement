// Signed-exit packet: occupation recurrence to L=400 with halving rule, interval covers, partial summation
// from 2^k, exit-credit D_max, the polynomial identity and the 1079 -> 244 replay.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class ExitCap
{
    static BigInteger[] B, O;
    static void Build(int max)
    {
        B = new BigInteger[max + 1]; O = new BigInteger[max + 1]; B[0] = 1; O[0] = 1;
        BigInteger[] row = { 1 }; List<BigInteger> H = new List<BigInteger>(); List<int> M = new List<int>(); BigInteger p3 = 1;
        for (int L = 1; L <= max; L++)
        {
            BigInteger[] prev = row; row = new BigInteger[L + 1]; row[0] = 1; row[L] = 1; for (int r = 1; r < L; r++) row[r] = prev[r - 1] + prev[r];
            while (H.Count <= L) { int r = H.Count; BigInteger two = BigInteger.One << r; BigInteger h = r == 0 ? BigInteger.One : p3 + (p3 + two - 1) / two; H.Add(h); BigInteger tt = h - 1; int bits = 0; while (tt > 0) { tt >>= 1; bits++; } M.Add(bits); p3 *= 3; }
            BigInteger w = L, o = L;
            for (int r = 0; r <= L; r++) { BigInteger v = M[r] < L ? B[M[r]] : H[r]; w += BigInteger.Min(row[r], v); if (r >= 1) o += BigInteger.Min(prev[r - 1], v); }
            B[L] = BigInteger.Min(BigInteger.Min(BigInteger.One << L, 2 * B[L - 1]), w);
            O[L] = L == 1 ? BigInteger.One : BigInteger.Min(BigInteger.Min(BigInteger.One << (L - 1), 2 * O[L - 1]), o);
        }
    }
    static int CeilLog(BigInteger v) { BigInteger t = v - 1; int bits = 0; while (t > 0) { t >>= 1; bits++; } return bits; }
    static BigInteger Cover(BigInteger[] C, BigInteger h)
    {
        if (h <= 0) return 0;
        BigInteger best = C[CeilLog(h)]; BigInteger used = 0, rest = h;
        for (int bit = CeilLog(h); bit >= 0; bit--)
        {
            if ((h & (BigInteger.One << bit)).IsZero) continue;
            used += C[bit]; rest -= BigInteger.One << bit;
            BigInteger v = used + (rest > 0 ? C[CeilLog(rest)] : BigInteger.Zero); if (v < best) best = v;
        }
        return best;
    }
    // upper bound of sum 1/n over E in [N, inf), d = divisor
    static double Sum(BigInteger[] C, BigInteger N, int topExp, int cells, int d)
    {
        BigInteger M = BigInteger.One << topExp; BigInteger prev = N; double total = 0; BigInteger low = BigInteger.One << (CeilLog(N + 1) - 1); // dyadic bands
        BigInteger scale = BigInteger.One << 600;
        while (low < M)
        {
            for (int j = 1; j <= cells; j++)
            {
                BigInteger t = low + (low * j) / cells; if (t > M) t = M; if (t <= prev) continue;
                BigInteger u = Cover(C, t - N);
                // u (1/prev - 1/t)
                BigInteger num = u * (t - prev) * scale / (prev * t);
                total += (double)num / Math.Pow(2, 600); prev = t;
            }
            low *= 2;
        }
        total += (double)(Cover(C, M - N) * scale / M) / Math.Pow(2, 600);
        return total / d + 48.0 / (19.0 * (1 << 20));
    }
    public static string Run()
    {
        Build(420); StringBuilder sb = new StringBuilder();
        object[][] cases = { new object[] { BigInteger.One << 51, 128 }, new object[] { BigInteger.One << 52, 128 }, new object[] { BigInteger.One << 56, 8 }, new object[] { new BigInteger(64000), 32 } };
        foreach (object[] c in cases)
        {
            BigInteger N = (BigInteger)c[0]; int cells = (int)c[1];
            double odd = Sum(O, N, 400, cells, 3), all = Sum(B, N, 400, cells, 4);
            BigInteger H = N, a = (2 * H - 1 + 2) / 3, es = (3 * H - 2) / 2, t = H - 1;
            double dmax = 1.0 / (4 * (double)t) + (double)Cover(O, H - a) * (double)(es - t) / ((double)t * (4 * (double)es + 1));
            sb.Append("N=" + N + " odd " + odd.ToString("F15") + " all " + all.ToString("F15") + " G<" + Math.Exp(odd).ToString("F12") + " Q<" + Math.Exp(all).ToString("F12") + " | a=" + a + " Dmax " + dmax.ToString("F15") + " gap " + (all - odd).ToString("F15") + "\n");
        }
        sb.Append("ln1.5=" + Math.Log(1.5).ToString("F12"));
        return sb.ToString();
    }
    public static string Identities()
    {
        int bad = 0; for (long t = 1; t < 400; t++) { BigInteger l = BigInteger.Pow(3 * t + 1, 3) * BigInteger.Pow(4 * t + 1, 4) - BigInteger.Pow(3 * t, 3) * BigInteger.Pow(4 * t + 2, 4); BigInteger T = t; BigInteger r = 1440 * BigInteger.Pow(T, 5) + 2128 * BigInteger.Pow(T, 4) + 1147 * BigInteger.Pow(T, 3) + 267 * T * T + 25 * T + 1; if (l != r) bad++; }
        long n = 1079; BigInteger gn = 1, gd = 1, qn = 1, qd = 1; int inputs = 0, odds = 0;
        while (n != 244) { inputs++; qn *= 4 * n + 2; qd *= 4 * n + 1; if ((n & 1) == 1) { odds++; gn *= 3 * n + 1; gd *= 3 * n; n = (3 * n + 1) / 2; } else n /= 2; }
        BigInteger g = BigInteger.GreatestCommonDivisor(gn, gd), h = BigInteger.GreatestCommonDivisor(qn, qd); gn /= g; gd /= g; qn /= h; qd /= h;
        bool prod = gn * (1054183 * qd) == gd * (1053348 * qn);
        return "polynomial failures " + bad + "; inputs " + inputs + " odd " + odds + " G=" + gn + "/" + gd + " Q=" + qn + "/" + qd + " G=endpoint*Q " + prod;
    }
}
