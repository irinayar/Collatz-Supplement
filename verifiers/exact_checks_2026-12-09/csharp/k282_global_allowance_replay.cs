// Corrected certificate. State (k, z mod 3^n with n=K-k, l). Boundary when digits are known: min(1, 3^n / lambda^2).
// lambda = num*2^l/(den*3^k). All rounding is upward; the final average is accumulated exactly in integers.
using System;
using System.Numerics;

class P
{
    static void Main(string[] args)
    {
        int K = int.Parse(args[0]), W = int.Parse(args[1]);
        const int Kmax = 220, Wg = 60;
        foreach (var (num, den, label, rootMod) in new[] { (1, 1, "delta", 1), (3, 2, "delta1", 2) })
        {
            bool Useful(int l, int k) => k >= 1 && num * BigInteger.Pow(2, l) < den * BigInteger.Pow(3, k);
            var lmin = new int[Kmax + 3];
            for (int k = 1; k <= Kmax + 2; k++) { int l = 0; while (Useful(l, k)) l++; lmin[k] = l; }
            // min(1, 3^n * lambda^-2), from exact integers, then moved up one float step
            float Bound(int n, int k, int l)
            {
                BigInteger p = BigInteger.Pow(3, n + 2 * k) * den * den, q = BigInteger.Pow(4, l) * num * num;
                if (p >= q) return 1f;
                int shift = Math.Max(0, (int)q.GetBitLength() - 900);
                double v = (double)(p >> shift) / (double)(q >> shift);
                if (shift > 0) v = (double)((p >> shift) + 1) / (double)(q >> shift);
                return v >= 1 ? 1f : MathF.BitIncrement(MathF.BitIncrement((float)v));
            }
            var G = new float[Kmax + 2][];
            for (int k = Kmax; k >= K; k--)
            {
                G[k] = new float[Wg];
                for (int i = Wg - 1; i >= 0; i--)
                {
                    int l = lmin[k] + i;
                    if (k == Kmax) { G[k][i] = Bound(0, k, l); continue; }
                    float even = i + 1 < Wg ? G[k][i + 1] : Bound(0, k, l + 1);
                    float odd;
                    if (Useful(l + 1, k + 1)) odd = 1f;
                    else { int j = l + 1 - lmin[k + 1]; odd = j < Wg ? G[k + 1][j] : Bound(0, k + 1, l + 1); }
                    double s = even + (double)odd / 3;
                    G[k][i] = s >= 1 ? 1f : MathF.BitIncrement((float)s);
                }
            }
            long[] p3 = new long[K + 1]; p3[0] = 1; for (int i = 1; i <= K; i++) p3[i] = 3 * p3[i - 1];
            float[] next = null;
            for (int k = K - 1; k >= 0; k--)
            {
                long n = p3[K - k], n1 = p3[K - k - 1];
                var cur = new float[n * W];
                for (int i = W - 1; i >= 0; i--)
                {
                    int l = lmin[k] + i;
                    bool oddUseful = Useful(l + 1, k + 1); int j = l + 1 - lmin[k + 1];
                    bool evenUseful = Useful(l + 1, k);
                    float evenOut = 0f;                                    // truncated conditional states give 0; one global allowance is added below
                    float oddOut = k + 1 == K ? (oddUseful ? 1f : j < Wg ? G[K][j] : Bound(0, K, l + 1))
                                              : (oddUseful ? 1f : j >= W ? 0f : -1f);
                    for (long z = 0; z < n; z++)
                    {
                        long dz = 2 * z % n;
                        float even = evenUseful ? 1f : (i + 1 < W ? cur[dz * W + i + 1] : evenOut);
                        if (z % 3 != 2) { cur[z * W + i] = even; continue; }
                        float odd = oddOut >= 0 ? oddOut : next[(2 * z - 1) / 3 % n1 * W + j];
                        double s = (double)even + odd;
                        cur[z * W + i] = s >= 1 ? 1f : MathF.BitIncrement((float)s);     // always round up when the odd child exists
                    }
                }
                next = cur;
            }
            BigInteger sum = 0; long count = 0, part = 0; int inPart = 0;
            for (long z = 0; z < p3[K]; z++)
            {
                if (rootMod == 2 && z % 3 != 2) continue;
                part += (long)Math.Ceiling((double)next[z * W] * (1L << 40)); count++;
                if (++inPart == 1 << 20) { sum += part; part = 0; inPart = 0; }
            }
            sum += part;
            // allowance for all truncated paths: 1/(a L) for a=1, and 3/(a L)=2/L on the class 2 mod 3 for a=3/2, with L=2^W
            sum += (BigInteger)count * (BigInteger.One << (40 - W)) * (rootMod == 2 ? 2 : 1);
            BigInteger micro = (sum * 1000000 + count * (BigInteger.One << 40) - 1) / (count * (BigInteger.One << 40));
            Console.WriteLine($"K={K} W={W} {label}: upper bound {(double)sum / count / (1L << 40):F9}; certified <= {micro}/1000000; bound x 1e9 = {(sum * 1000000000 + count * (BigInteger.One << 40) - 1) / (count * (BigInteger.One << 40))}");
        }
    }
}
