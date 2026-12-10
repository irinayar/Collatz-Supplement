// Independent check of the ThreePrimes chat's note (2026-12-07 10:50) on cycle sizes and D = 2^L - 3^A:
// (1) admissibility 0 < L - A log2 3 < A log2(1 + 1/(3(N0+1))), N0 = 2^71, for the twelve listed sizes (log2 3 to 60 digits, exact integers);
// (2) no prime q < 10^8 divides D for the two smallest sizes; (3) the listed small factors for the twelve sizes up to 2*10^6 (with exponents, q^e for e<=4);
// (4) the order t_q of 3/2 modulo q^e for the listed factors below 200.
using System;
using System.Numerics;
using System.Collections.Generic;

public static class CyclesD
{
    static ulong MulMod(ulong a, ulong b, ulong m) { return (ulong)((BigInteger)a * b % m); }
    static ulong PowMod(ulong b, ulong e, ulong m) { ulong r = 1 % m; b %= m; while (e > 0) { if ((e & 1) == 1) r = r * b % m; b = b * b % m; e >>= 1; } return r; } // m < 2^32
    public static void Main()
    {
        long[,] S = { {72057431991,114208327604},{137528045312,217976794617},{144114863982,228416655208},{150701682652,238856515799},{209585477303,332185122221},{216172295973,342624982812},{222759114643,353064843403},{275056090624,435953589234},{281642909294,446393449825},{288229727964,456833310416},{294816546634,467273171007},{301403365304,477713031598} };
        BigInteger scale = BigInteger.Pow(10, 60);
        BigInteger log23 = BigInteger.Parse("1584962500721156181453738943947816508759814407692481060455752");  // log2 3 * 10^60, truncated (error < 1e-60)
        double N0 = Math.Pow(2, 71);
        for (int k = 0; k < 12; k++)
        {
            long A = S[k, 0], L = S[k, 1];
            BigInteger f = (BigInteger)L * scale - A * log23; // L - A log2 3, scaled by 10^60 (error below A*1e-60)
            double fd = (double)(f / BigInteger.Pow(10, 30)) / 1e30;
            double ub = A * (1.0 / (3 * (N0 + 1))) / Math.Log(2);
            Console.WriteLine("A=" + A + " L=" + L + ": L-A log2 3 = " + fd.ToString("E6") + ", bound " + ub.ToString("E6") + (f > 0 && fd < ub ? "  admissible" : "  NOT admissible"));
        }
        // primes below 10^8 (odd sieve)
        int N = 100000000; var comp = new System.Collections.BitArray(N / 2 + 1);
        for (int i = 3; (long)i * i < N; i += 2) if (!comp[i / 2]) for (long j = (long)i * i; j < N; j += 2 * i) comp[(int)(j / 2)] = true;
        for (int k = 0; k < 2; k++)
        {
            ulong A = (ulong)S[k, 0], L = (ulong)S[k, 1]; int found = 0; long tested = 0;
            for (int q = 5; q < N; q += 2) { if (comp[q / 2]) continue; tested++; if (PowMod(2, L, (ulong)q) == PowMod(3, A, (ulong)q)) { found++; Console.WriteLine("  factor " + q); } }
            Console.WriteLine("size " + (k + 1) + ": primes 5 <= q < 10^8 tested " + tested + ", dividing D: " + found);
        }
        for (int k = 0; k < 12; k++)
        {
            ulong A = (ulong)S[k, 0], L = (ulong)S[k, 1]; var parts = new List<string>();
            for (int q = 5; q < 2000000; q += 2)
            {
                if (comp[q / 2]) continue; if (PowMod(2, L, (ulong)q) != PowMod(3, A, (ulong)q)) continue;
                int e = 1; ulong qe = (ulong)q;
                while (e < 4 && qe * (ulong)q < 4000000000UL && PowMod(2, L, qe * (ulong)q) == PowMod(3, A, qe * (ulong)q)) { e++; qe *= (ulong)q; }
                string t = "";
                if (q < 200) { ulong inv2 = PowMod(2, (ulong)(q - 2), (ulong)q); ulong r = 3 * inv2 % (ulong)q; ulong x = r; int o = 1; while (x != 1) { x = x * r % (ulong)q; o++; } t = ",t=" + o; }
                parts.Add("(" + q + "^" + e + t + ")");
            }
            Console.WriteLine("A=" + S[k, 0] + ": factors below 2*10^6: " + (parts.Count == 0 ? "none" : string.Join(" ", parts)));
        }
        // order of 3/2 modulo 125
        { ulong m = 125; ulong inv2 = 63; ulong r = 3 * inv2 % m; ulong x = r; int o = 1; while (x != 1) { x = x * r % m; o++; } Console.WriteLine("order of 3/2 mod 125: " + o); }
    }
}
