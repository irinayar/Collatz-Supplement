// tau(n) = first j >= 0 with T^j(n) on the shortcut orbit of a smaller positive number (values below n included).
// For all n <= 2^23: the largest tau in each class r mod 2^k (n = 3 mod 4, k <= 11), the records by range, and
// the share of members of 3 mod 4 with tau > 24.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public static class DepthFloor
{
    public static string Run(int[][] boxes)
    {
        int N = 1 << 23; long small = 1L << 28;
        BitArray seen = new BitArray((int)small); HashSet<long> big = new HashSet<long>();
        int[][] best = new int[12][]; int[][] arg = new int[12][];
        for (int k = 2; k <= 11; k++) { best[k] = new int[1 << k]; arg[k] = new int[1 << k]; }
        long[] walk = new long[2000];
        int rec20 = 0, rec22 = 0, rec23 = 0, w23 = 0; long m3 = 0, over24 = 0; long maxValue = 0;
        for (int n = 1; n <= N; n++)
        {
            long v = n; int j = 0;
            while (true)
            {
                bool hit = v < small ? seen[(int)v] : big.Contains(v);
                if (hit) break;
                walk[j++] = v;
                if (v == 1) { // first visit of 1: add 1,2 cycle
                    seen[2] = true; break; }
                v = (v & 1) == 1 ? (3 * v + 1) >> 1 : v >> 1;
                if (v > maxValue) maxValue = v;
            }
            int tau = n == 1 ? 0 : j;
            for (int i = 0; i < j; i++) { long u = walk[i]; if (u < small) seen[(int)u] = true; else big.Add(u); }
            if ((n & 3) == 3)
            {
                m3++; if (tau > 24) over24++;
                for (int k = 2; k <= 11; k++) { int r = n & ((1 << k) - 1); if (tau > best[k][r]) { best[k][r] = tau; arg[k][r] = n; } }
                if (n <= (1 << 20)) rec20 = Math.Max(rec20, tau);
                if (n <= (1 << 22)) rec22 = Math.Max(rec22, tau);
                if (tau > rec23) { rec23 = tau; w23 = n; }
            }
        }
        int minF = 1 << 30, above100 = 0, above150 = 0; string minAt = "";
        foreach (int[] b in boxes)
        {
            int r = b[0], mod = b[1], k = 0; while ((1 << k) < mod) k++;
            int f = best[k][r]; if (f < minF) { minF = f; minAt = r + " mod " + mod + " witness " + arg[k][r]; }
            if (f > 100) above100++; if (f > 150) above150++;
        }
        return "boxes " + boxes.Length + "; smallest largest tau " + minF + " at " + minAt + "; above 100: " + above100 + ", above 150: " + above150
            + "\nrecords by range 2^20/2^22/2^23: " + rec20 + "/" + rec22 + "/" + rec23 + " witness " + w23
            + "\n3 mod 4: share with tau > 24 = " + (100.0 * over24 / m3).ToString("F4") + "%; large values stored " + big.Count + ", largest value " + maxValue;
    }
}
