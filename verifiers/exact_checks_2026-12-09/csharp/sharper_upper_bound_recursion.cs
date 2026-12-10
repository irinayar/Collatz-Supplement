// Rigorous upper bounds for the ancestor densities by a union-bound recursion over 3-adic states, in integer fixed point.
// State (k, z mod 3^(K-k), l): k odd and l total backward letters. Value >= P(some later useful word | z).
// useful: k>=1 and num*2^l < den*3^k   (coefficient lambda = num*2^l/(den*3^k) < 1)
using System;
using System.Numerics;
using System.Linq;

class P
{
    const float ONE = 1f;
    static float Up(double v) => v >= 1 ? 1f : MathF.BitIncrement((float)v);
    static void Main(string[] args)
    {
        int K = int.Parse(args[0]), W = int.Parse(args[1]);
        const int Kmax = 220, Wg = 60;
        foreach (var (num, den, label, rootMod) in new[] { (1, 1, "ancestor of x (delta)", 1), (3, 2, "odd x at T(x)", 2) })
        {
            bool Useful(int l, int k) => k >= 1 && num * BigInteger.Pow(2, l) < den * BigInteger.Pow(3, k);
            var lmin = new int[Kmax + 2];
            for (int k = 1; k <= Kmax + 1; k++) { int l = 0; while (Useful(l, k)) l++; lmin[k] = l; }
            // bound lambda^-2, rounded up (valid by the potential with theta = 2)
            float Pot(int k, int l)
            {
                double lg = Math.Log2((double)num / den) + l - k * Math.Log2(3);
                double v = Math.Pow(2, -2 * lg);
                if (v >= 1) return ONE;
                return Up(v * (1 + 1e-9));
            }
            // leaf values: first-moment recursion in (k,l)
            var G = new float[Kmax + 2][];
            for (int k = Kmax; k >= K; k--)
            {
                G[k] = new float[Wg];
                for (int i = Wg - 1; i >= 0; i--)
                {
                    int l = lmin[k] + i;
                    if (k == Kmax) { G[k][i] = Pot(k, l); continue; }
                    float even = i + 1 < Wg ? G[k][i + 1] : Pot(k, l + 1);
                    float odd;
                    if (Useful(l + 1, k + 1)) odd = ONE;
                    else { int j = l + 1 - lmin[k + 1]; odd = j < Wg ? G[k + 1][j] : Pot(k + 1, l + 1); }
                    G[k][i] = Up(even + (double)odd / 3);
                }
            }
            long[] p3 = new long[K + 1]; p3[0] = 1; for (int i = 1; i <= K; i++) p3[i] = 3 * p3[i - 1];
            float[] next = null;                                       // layer k+1
            foreach (bool dummy in new[] { true })
                for (int k = K - 1; k >= 0; k--)
                {
                    long n = p3[K - k], n1 = p3[K - k - 1];
                    var cur = new float[n * W];
                    for (int i = W - 1; i >= 0; i--)
                    {
                        int l = lmin[k] + i;
                        // value of the odd child
                        bool oddUseful = Useful(l + 1, k + 1); int j = l + 1 - lmin[k + 1];
                        for (long z = 0; z < n; z++)
                        {
                            long dz = 2 * z % n;
                            float even = Useful(l + 1, k) ? ONE : (i + 1 < W ? cur[dz * W + i + 1] : Pot(k, l + 1));
                            double s = even;
                            if (z % 3 == 2)
                            {
                                long w = (2 * z - 1) / 3 % n1; float odd;
                                if (oddUseful) odd = ONE;
                                else if (k + 1 == K) odd = j < Wg ? G[K][j] : Pot(K, l + 1);
                                else odd = j < W ? next[w * W + j] : Pot(k + 1, l + 1);
                                s += odd;
                            }
                            cur[z * W + i] = (s >= 1 ? 1f : s == even ? even : MathF.BitIncrement((float)s));
                        }
                    }
                    next = cur;
                }
            // root: l = 0, k = 0 (lmin[0] = 0), average over the admissible residues of the root
            double sum = 0; long count = 0;
            for (long z = 0; z < p3[K]; z++)
            {
                if (rootMod == 2 && z % 3 != 2) continue;
                sum += next[z * W]; count++;
            }
            double up = sum / count * (1 + 1e-9);
            Console.WriteLine($"K={K} W={W} {label}: upper bound {up:F9}");
            if (num == 1) Console.WriteLine($"   impure density 1/3+delta/2 <= {1.0 / 3 + up / 2:F9}");
        }
    }
}
