// How much inverse meetings at a state can cover: capacity of the proper cores, and the word mass at ratio 4^-s.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    // sum of 3^-k over first words with 2^len / 3^k < lambda; returns (mass, bound for what is left)
    static (double mass, double rest) W(double lambda, int N)
    {
        double log2 = Math.Log(2), log3 = Math.Log(3), ll = Math.Log(lambda);
        if (lambda > 1) return (1, 0);
        var cur = new double[N + 2]; cur[0] = 1; double mass = 0;     // cur[k] = number of non-crossed words with k odd, times 3^-k
        for (int len = 0; len < N; len++)
        {
            var nx = new double[N + 2];
            for (int k = 0; k <= len; k++)
            {
                if (cur[k] == 0) continue;
                nx[k] += cur[k];                                   // even letter: ratio doubles, cannot cross
                double v = cur[k] / 3;
                if ((len + 1) * log2 - (k + 1) * log3 < ll) mass += v; else nx[k + 1] += v;
            }
            cur = nx;
        }
        double rest = 0; for (int k = 0; k <= N; k++) if (cur[k] != 0) rest += cur[k] * Math.Exp(-2 * (N * log2 - k * log3 - ll));
        return (mass, rest);
    }

    static void Main()
    {
        // word mass at the roots of the detours
        double sum = 0, rest = 0;
        for (int s = 1; s <= 12; s++) { var r = W(Math.Pow(4, -s), 600); sum += r.mass; rest += r.rest; if (s <= 4) Console.WriteLine($"s={s}: word mass {r.mass:F9}  (ratio to 16^-s {r.mass * Math.Pow(16, s):F4}), rest below {r.rest:E1}"); }
        double tail = Math.Pow(16, -12) / 15;
        Console.WriteLine($"sum over s of word mass {sum:F9}, uncertainty below {rest + tail:E1}; compare 1/15 = {1.0 / 15:F9}");
        var one = W(1, 600); Console.WriteLine($"word mass at ratio 1: {one.mass:F9}, rest below {one.rest:E1}");

        // the single-block detour classes themselves: exact union of x = f(s) mod 3^k(s), s >= 1
        var p3 = Enumerable.Range(0, 400).Select(i => BigInteger.Pow(3, i)).ToArray();
        int K(int s) { int k = 1; while (!((BigInteger.One << (k + 2 * s)) < p3[k])) k++; return k; }
        BigInteger Inv(BigInteger a, BigInteger m) { BigInteger g0 = m, g1 = ((a % m) + m) % m, s0 = 0, s1 = 1; while (g1 != 0) { var q = g0 / g1; (g0, g1) = (g1, g0 - q * g1); (s0, s1) = (s1, s0 - q * s1); } return ((s0 % m) + m) % m; }
        var kept = new List<(BigInteger r, int k)>(); double u = 0; int contained = 0;
        for (int s = 1; s <= 80; s++)
        {
            int k = K(s); BigInteger m = p3[k], a = BigInteger.Pow(4, s), r = ((-((a + 2) / 3) * Inv(a, m)) % m + m) % m;
            if (kept.Any(c => r % p3[c.k] == c.r)) { contained++; continue; }
            kept.Add((r, k)); u += Math.Pow(3, -k);
        }
        Console.WriteLine($"one-block detours s>=1: density {u:F12}, classes contained in earlier ones among s<=80: {contained}");

        // capacity of proper cores at the state after an undescended word
        for (int j = 1; j <= 10; j++)
        {
            var kappas = new List<double>(); int merged = 0; double maxRest = 0;
            for (int bits = 0; bits < (1 << j); bits++)
            {
                var w = Convert.ToString(bits, 2).PadLeft(j, '0');
                int a = 0; bool ok = true; for (int i = 0; i < j; i++) { if (w[i] == '1') a++; if (!(p3[a] > (BigInteger.One << (i + 1)))) { ok = false; break; } }
                if (!ok) continue;
                // representative of the class and its state
                BigInteger x = 0; for (int i = 0; i < j; i++) { BigInteger y = x + (BigInteger.One << j); for (int t = 0; t < i; t++) y = y.IsEven ? y / 2 : (3 * y + 1) / 2; if ((y.IsEven ? '0' : '1') != w[i]) x += BigInteger.One << i; }
                x += BigInteger.One << j; BigInteger y0 = x; for (int i = 0; i < j; i++) y0 = y0.IsEven ? y0 / 2 : (3 * y0 + 1) / 2;
                double kappa = 0, pr = 0; bool low = false, own = false;
                void Rec(BigInteger v, int odds, int len, string word)
                {
                    if (odds == a) { if (word == w) { own = true; return; } if (len <= j) low = true; kappa += Math.Pow(4, j - len); return; }
                    double bound = Math.Pow(4, j - len) * Math.Pow(4.0 / 15, a - odds);
                    if (bound < 1e-9) { pr += bound; return; }
                    BigInteger mod = p3[a - odds], r = v % mod; if (r % 3 == 0) return;
                    int e0 = r % 3 == 2 ? 1 : 2;
                    for (int e = e0; ; e += 2)
                    {
                        if (Math.Pow(4, j - len - e) * Math.Pow(4.0 / 15, a - odds - 1) < 1e-10) { pr += Math.Pow(4, j - len - e) * Math.Pow(4.0 / 15, a - odds - 1) * 16 / 15; break; }
                        BigInteger nv = ((BigInteger.One << e) * r - 1) / 3 % p3[a - odds - 1];
                        Rec(nv, odds + 1, len + e, "1" + new string('0', e - 1) + word);
                    }
                }
                Rec(y0 % p3[a], 0, 0, "");
                if (!own) throw new Exception("own core missing " + w);
                if (low) merged++;
                kappas.Add(kappa); maxRest = Math.Max(maxRest, pr);
            }
            if (kappas.Count == 0) continue;
            Console.WriteLine($"j={j,2}: words {kappas.Count,3}, proper capacity mean {kappas.Average():F5}, min {kappas.Min():F5}, max {kappas.Max():F5}, words with another core of length <= j: {merged}, pruned below {maxRest:E1}");
        }
    }
}
