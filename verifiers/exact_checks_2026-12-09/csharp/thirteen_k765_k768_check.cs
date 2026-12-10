// Checks for K765 (Lemma B) and K766-K768 (ChatGPT, 2026-12-07).
using System;
using System.Collections.Generic;
using System.Numerics;

public static class Check
{
    static long Mod(long a, long m) { long r = a % m; return r < 0 ? r + m : r; }
    static long Lpr(BigInteger a, long m) { long r = (long)BigInteger.Remainder(a, m); if (r < 0) r += m; return r == 0 ? m : r; } // least positive residue
    public static void Main()
    {
        // K765: same-count meeting at step J of residue s (partner 0<m<s, same T^J, same a) iff some residue s' has the
        // same a, b_{s'} = b_s mod 3^a, b_{s'} > b_s and d=(b_{s'}-b_s)/3^a < s; then m = s-d and m = s' mod 2^J.
        for (int J = 4; J <= 16; J++)
        {
            int N = 1 << J; long[] y = new long[N]; int[] a = new int[N]; BigInteger[] b = new BigInteger[N];
            for (int s = 0; s < N; s++) { long z = s; int c = 0; BigInteger bb = 0; for (int i = 1; i <= J; i++) { if ((z & 1) == 1) { bb = 3 * bb + BigInteger.Pow(2, i - 1); c++; z = (3 * z + 1) / 2; } else z /= 2; } y[s] = z; a[s] = c; b[s] = bb; }
            var byKey = new Dictionary<long, int>(); for (int m = 1; m < N; m++) { long k = y[m] * 64 + a[m]; int old; if (!byKey.TryGetValue(k, out old) || m < old) byKey[k] = m; }
            var groups = new Dictionary<string, List<int>>(); for (int s = 0; s < N; s++) { string k = a[s] + ":" + BigInteger.Remainder(b[s], BigInteger.Pow(3, a[s])); List<int> l; if (!groups.TryGetValue(k, out l)) groups[k] = l = new List<int>(); l.Add(s); }
            int bad = 0, meets = 0;
            for (int s = 1; s < N; s++)
            {
                int m0; bool census = byKey.TryGetValue(y[s] * 64 + a[s], out m0) && m0 < s;
                bool lemma = false; BigInteger p3 = BigInteger.Pow(3, a[s]);
                foreach (int s2 in groups[a[s] + ":" + BigInteger.Remainder(b[s], p3)])
                {
                    if (b[s2] <= b[s]) continue; BigInteger d = (b[s2] - b[s]) / p3; if (d >= s) continue;
                    long m = s - (long)d; if (Mod(m - s2, N) != 0 || y[m] != y[s] || a[m] != a[s]) bad++; lemma = true;
                }
                if (census) meets++; if (census != lemma) bad++;
            }
            if (J == 16 || bad > 0) Console.WriteLine("K765 J=" + J + ": meetings " + meets + ", mismatches " + bad);
        }

        // K766 example: x=1063, P=61, v=7, u=1.
        long x = 1063, P = 61, v = 7, u = 1, M = (v * x + u) / P, Mp = (v * 1795 + u) / P, p = 27, q = 16, dd = q * Mp - p * M;
        long tt = 0; for (long z = 0; z < 2 * v; z++) if (Mod(P * z - (v + u), 2 * v) == 0) tt = z;
        Console.WriteLine("K766: M=" + M + " M'=" + Mp + " d=" + dd + " t=" + tt + " (qt-pM) mod 2vq=" + Mod(q * tt - p * M, 2 * v * q) + " b=" + (P * dd + u * (p - q)) / v + "; A=3: residue " + Mod(8 * tt - p * M, 2 * v * 8) + " vs upper " + (7.0 * 19 * (34.0 / 7) / 61).ToString("F3"));

        // K767: count of r in one period with least positive residue of -3^r M0 mod 2^m (times 2^t) <= D, vs bound D/(4*2^t)+2.
        var rnd = new Random(7); int bad7 = 0, tests = 0;
        for (int it = 0; it < 4000; it++)
        {
            int m = 3 + rnd.Next(12), t = rnd.Next(4); long M0 = 2 * rnd.Next(1, 1 << 20) + 1; long D = rnd.Next(1, 1 << (m + t));
            int T = 1 << (m - 2); int cnt = 0; BigInteger p3 = 1; var seen = new HashSet<long>();
            for (int r = 0; r < T; r++) { long rho = (1L << t) * Lpr(-p3 * M0, 1L << m); if (rho <= D) cnt++; seen.Add(Mod(-(long)BigInteger.Remainder(p3 * M0, 1L << m), 1L << m) % 8); p3 *= 3; }
            tests++; if (cnt > D / (4.0 * (1L << t)) + 2) bad7++; if (seen.Count != 2) bad7++;
        }
        { long M0 = 61; int t = 1, m = 5; BigInteger p3 = 1; string s = ""; for (int r = 0; r < 8; r++) { s += (2 * Lpr(-p3 * M0, 32)) + " "; p3 *= 3; } Console.WriteLine("K767: tests " + tests + ", failures " + bad7 + "; example residues " + s); }

        // K768: cluster bound for r in [n,R] with rho_r = lpr(-3^r M mod 2^r) <= D.
        int bad8 = 0, t8 = 0; long worstFrac = 0;
        for (int it = 0; it < 3000; it++)
        {
            long Mv = rnd.Next(1, 1 << 24); int tv = 0; while ((Mv >> tv & 1) == 0) tv++;
            int n = tv + 1 + rnd.Next(20); int R = n + rnd.Next(60); long D = 1L << tv; D += rnd.Next(0, (int)Math.Min(1 << 20, (1L << n) - D)); if (D >= (1L << n)) continue;
            int cnt = 0; for (int r = n; r <= R; r++) { long rho = Lpr(-BigInteger.Pow(3, r) * Mv, 1L << Math.Min(r, 62)); if (r > 62) break; if (rho <= D) cnt++; }
            int g = 0; while (Math.Pow(3, g + 1) <= ((1L << n) - 1.0) / D) g++;
            int span = 0; while (Math.Pow(3, span + 1) <= (double)D / (1L << tv)) span++;
            long bound = (1 + (R - n) / (g + 1)) * (long)(1 + span); t8++; if (cnt > bound) bad8++;
        }
        Console.WriteLine("K768: tests " + t8 + ", cluster-bound failures " + bad8);
        // exact geometric continuation inside a cluster: rho_s = 3^d rho_r when both <= D and (3^d+1)D < 2^r
        int bad9 = 0, pairs = 0;
        for (int it = 0; it < 3000; it++)
        {
            long Mv = rnd.Next(1, 1 << 24); int r = 10 + rnd.Next(30); long D = 1 + rnd.Next(1 << 8);
            long rr = Lpr(-BigInteger.Pow(3, r) * Mv, 1L << r); if (rr > D) continue;
            for (int d = 1; d <= 8; d++) { if ((Math.Pow(3, d) + 1) * D >= Math.Pow(2, r)) break; long rs = Lpr(-BigInteger.Pow(3, r + d) * Mv, 1L << (r + d)); if (rs <= D) { pairs++; if (rs != (long)Math.Pow(3, d) * rr) bad9++; } }
        }
        Console.WriteLine("K768: close pairs " + pairs + ", geometric-continuation failures " + bad9);
    }
}
