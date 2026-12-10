// Partner words of lengths 15-19 at source steps 1-10 on all 5184 progressions (variant of eleven_step39full_check).
// All 5184 progressions n = N_j + B*b + 81*B*w (j < 64, b < 81): direct descent, or a fixed smaller origin
// A + Q*w with forward word of length <= 12 reaching the same value, at source depth <= 92.
using System;
using System.Collections.Generic;
using System.Numerics;

public static class Step39Cap
{
    public static string Run()
    {
        BigInteger R = BigInteger.Parse("1306224645636967"), M = BigInteger.Parse("324259173170675712");
        BigInteger B = M << 37, two31 = BigInteger.One << 31;
        List<int> wl = new List<int>(), wb = new List<int>(); List<long> wc = new List<long>(); List<int> wm = new List<int>();
        for (int l = 15; l <= 19; l++)
            for (int mask = 0; mask < (1 << l); mask++)
            {
                long c = 0; int b = 0;
                for (int i = 0; i < l; i++) if (((mask >> i) & 1) == 1) { c = 3 * c + (1L << i); b++; }
                wl.Add(l); wb.Add(b); wc.Add(c); wm.Add(mask);
            }
        long[] p3 = new long[20]; p3[0] = 1; for (int i = 1; i <= 19; i++) p3[i] = 3 * p3[i - 1];
        bool[,] ok = new bool[64, 81];
        long eligible = 0, cand = 0, meetings = 0, descents = 0, bad = 0; int hist = 0; int[,] H = new int[11, 20];
        for (int j = 0; j < 64; j++)
        {
            BigInteger N = R + M * (100663434 + two31 * j);
            BigInteger x = N, y = B; int a = 0;
            for (int d = 1; d <= 10; d++)
            {
                if (!y.IsEven) bad++;
                if (x.IsEven) { x >>= 1; y >>= 1; } else { x = (3 * x + 1) >> 1; y = (3 * y) >> 1; a++; }
                // direct descent: x + y*(b + 81 w) < N + B*(b + 81 w)
                if (y <= B)
                    for (int b = 0; b < 81; b++)
                    {
                        BigInteger end = x + y * b, src = N + B * b;
                        if (end > 0 && end < src) { descents++; ok[j, b] = true; }
                    }
                // slope test 2^l * y <= p * B
                BigInteger[] yl = new BigInteger[20]; for (int l = 0; l <= 19; l++) yl[l] = y << l;
                bool[,] fits = new bool[20, 20]; 
                
                for (int l = 15; l <= 19; l++) for (int k = 0; k <= l; k++) fits[l, k] = (yl[l] <= B * p3[k]) && ((81 * yl[l]) % p3[k]).IsZero;
                long mod = p3[19];
                long xr = (long)(x % mod), yr = (long)(y % mod);
                for (int w = 0; w < wl.Count; w++)
                {
                    int l = wl[w], k = wb[w];
                    if (!fits[l, k]) continue;
                    eligible++;
                    long p = p3[k], two = 1L << l;
                    long base0 = ((two % p) * (xr % p) - (wc[w] % p)) % p; if (base0 < 0) base0 += p;
                    long step = ((two % p) * (yr % p)) % p;
                    long v = base0;
                    for (int b = 0; b < 81; b++, v = (v + step) % p)
                    {
                        if (v != 0) continue;
                        cand++;
                        BigInteger num = ((x + y * b) << l) - wc[w];
                        if (num.Sign <= 0) continue;
                        BigInteger A = num / p, src = N + B * b;
                        if (A >= src) continue;
                        // replay for w = 0 and w = 1
                        BigInteger Q = (y * 81 << l) / p;
                        for (int t = 0; t < 2; t++)
                        {
                            BigInteger m = A + Q * t;
                            for (int i = 0; i < l; i++) { int dgt = (wm[w] >> i) & 1; if ((m.IsEven ? 0 : 1) != dgt) { bad++; break; } m = m.IsEven ? m >> 1 : (3 * m + 1) >> 1; }
                            if (m != x + y * b + y * 81 * t) bad++;
                        }
                        meetings++; ok[j, b] = true; if (j != 1 && b != (((75 - 19 * j) % 81) + 81) % 81) bad++; if (j == 1 && b != 56) bad++; hist = hist + 0; H[d, l]++;
                    }
                }
            }
        }
        int success = 0, row1 = 0, other = 0, mismatch = 0;
        for (int j = 0; j < 64; j++)
            for (int b = 0; b < 81; b++)
            {
                bool expected = j == 1 || b == (((75 - 19 * j) % 81) + 81) % 81;
                if (ok[j, b]) { success++; if (j == 1) row1++; else other++; }
                if (ok[j, b] != expected) mismatch++;
            }
        string hs = ""; for (int d = 1; d <= 10; d++) for (int l = 15; l <= 19; l++) if (H[d, l] > 0) hs += " (" + d + "," + l + "):" + H[d, l]; return hs + " hist " + hist + "\nprogressions 5184, endpoints " + (64 * 92) + ", words " + wl.Count + "; eligible word-endpoint pairs " + eligible + ", congruence candidates " + cand
            + ", meetings " + meetings + ", descents " + descents + ", failures " + bad + "; successful progressions " + success + " (j=1: " + row1 + ", others " + other + "), differences from the 144 covered " + mismatch;
    }
}
