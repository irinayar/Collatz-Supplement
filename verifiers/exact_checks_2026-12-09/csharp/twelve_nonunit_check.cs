// G4: conditioning lemma. For an affine form a t + b with v_p(a) = h, the number of t mod p^(k^2) passing the first k tests
// ||(a t + b)/p^(j^2)|| < eps (j = 1..k) is at most B_p(k,h) = p^(l^2) prod_{j=l+1}^k ceil(2 eps p^(2j-1)), l = min(k, ceil(sqrt h)).
// Exact integer arithmetic; eps = en/ed.
using System;
using System.Numerics;
using System.Text;

public static class NonunitCheck
{
    static long Pow(long b, int e) { long r = 1; for (int i = 0; i < e; i++) r *= b; return r; }
    static long CeilDiv(long a, long b) { return (a + b - 1) / b; }
    static int CeilSqrt(int h) { int l = 0; while (l * l < h) l++; return l; }
    static long B(int p, int k, int h, long en, long ed)
    {
        int l = Math.Min(k, CeilSqrt(h)); long r = Pow(p, l * l);
        for (int j = l + 1; j <= k; j++) r *= CeilDiv(2 * en * Pow(p, 2 * j - 1), ed);
        return r;
    }
    static BigInteger BigB(int p, int k, int h, long en, long ed)
    {
        int l = Math.Min(k, CeilSqrt(h)); BigInteger r = BigInteger.Pow(p, l * l);
        for (int j = l + 1; j <= k; j++) { BigInteger q = BigInteger.Pow(p, 2 * j - 1); r *= (2 * en * q + ed - 1) / ed; }
        return r;
    }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        long[][] eps = { new long[] { 1, 32 }, new long[] { 1, 8 }, new long[] { 1, 3 }, new long[] { 2, 5 } };
        long cases = 0, viol = 0, tight = 0, tests = 0; long maxCount3 = 0;
        for (int pi = 0; pi < 3; pi++)
        {
            int p = new int[] { 2, 3, 5 }[pi];
            for (int k = 1; k <= 4; k++)
            {
                long M = Pow(p, k * k); if (M > 2100000) continue;
                foreach (long[] e in eps)
                {
                    long en = e[0], ed = e[1];
                    for (int h = 0; h <= 6; h++)
                    {
                        long bound = B(p, k, h, en, ed);
                        int nb = M <= 70000 ? 20 : 3; int nu = M <= 70000 ? 3 : 1;
                        for (int ui = 0; ui < nu; ui++)
                        {
                            long u = 1; for (int c = 0; c <= ui; ) { u++; if (u % p != 0) c++; }
                            if (ui == 0) u = 1;
                            long a = Pow(p, h) * u;
                            for (int bi = 0; bi < nb; bi++)
                            {
                                long b = (bi * 7919L + (bi == 0 ? 0 : bi * bi)) % M; if (bi == 1) b = M - 1; if (bi == 2) b = M / 2;
                                long cnt = 0;
                                for (long t = 0; t < M; t++)
                                {
                                    long val = (a % M * t + b) % M; bool ok = true;
                                    for (int j = 1; j <= k && ok; j++)
                                    {
                                        long Mj = Pow(p, j * j); long r = val % Mj; long dist = Math.Min(r, Mj - r);
                                        if (ed * dist >= en * Mj) ok = false;
                                    }
                                    if (ok) cnt++;
                                }
                                tests += M; cases++;
                                if (cnt > bound) { viol++; sb.Append("VIOLATION p=" + p + " k=" + k + " eps=" + en + "/" + ed + " h=" + h + " a=" + a + " b=" + b + " count " + cnt + " bound " + bound + "\n"); }
                                if (cnt == bound) tight++;
                                if (p == 3 && k == 1 && en == 1 && ed == 32 && h == 1 && b == 0) maxCount3 = cnt;
                            }
                        }
                    }
                }
            }
        }
        sb.Append("cases " + cases + ", parameter tests " + tests + ", violations " + viol + ", cases with count = bound " + tight + "\n");
        // example: p=3, depth 1, eps 1/32: unit coefficient: count of t with ||t/3|| < 1/32 is 1; coefficient 3: all 3 residues pass (b=0)
        long c1 = 0, c3 = 0; for (long t = 0; t < 3; t++) { if (32 * Math.Min(t % 3, 3 - t % 3) < 3) c1++; if (32 * Math.Min((3 * t) % 3, 3 - (3 * t) % 3) < 3) c3++; }
        sb.Append("example p=3, k=1, eps=1/32, centre 0: unit coefficient passes " + c1 + " of 3 residues, coefficient 3 passes " + c3 + " of 3\n");
        // monotonicity of B in h
        bool mono = true; for (int p = 2; p <= 5; p++) { if (p == 4) continue; for (int k = 1; k <= 12; k++) foreach (long[] e in eps) for (int h = 0; h < 200; h++) if (BigB(p, k, h + 1, e[0], e[1]) < BigB(p, k, h, e[0], e[1])) mono = false; }
        sb.Append("B nondecreasing in h (p=2,3,5, k<=12, 4 radii, h<200, exact big integers): " + mono + "\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}
