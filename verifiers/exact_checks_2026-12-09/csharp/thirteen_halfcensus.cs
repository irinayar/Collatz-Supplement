// Census row 'below n/2' (suggested by the literature summary of 2026-12-07): residues mod 2^J of the root 3 mod 4 whose parity word never
// reaches 3^{a_k} < 2^k / 2 (k <= J), i.e. no coefficient drop below one half, counted exactly by a DP over the number of ones;
// compared with a(J) (A076227: words with 3^{a_k} > 2^k for k <= J, starting 11). Also the shares b(J)/2^{J-2} and b(J)/a(J).
using System;
using System.Numerics;

public static class HalfCensus
{
    static BigInteger[] Run(int Tmax, int factor, int[] report, Action<int, BigInteger> rep)
    {
        BigInteger[] cnt = new BigInteger[Tmax + 2]; cnt[2] = 1; // prefix 11
        for (int k = 3; k <= Tmax; k++)
        {
            BigInteger[] nx = new BigInteger[Tmax + 2]; BigInteger p2 = BigInteger.Pow(2, k);
            for (int a = 0; a <= k - 1; a++)
            {
                if (cnt[a].IsZero) continue;
                if (factor * BigInteger.Pow(3, a + 1) > p2) nx[a + 1] += cnt[a];
                if (factor * BigInteger.Pow(3, a) > p2) nx[a] += cnt[a];
            }
            cnt = nx; if (Array.IndexOf(report, k) >= 0) { BigInteger s = 0; foreach (var c in cnt) s += c; rep(k, s); }
        }
        return cnt;
    }
    public static void Main()
    {
        int[] rep = { 12, 16, 20, 24, 32, 64, 100, 200 }; var aJ = new System.Collections.Generic.Dictionary<int, BigInteger>();
        Run(200, 1, rep, (k, s) => aJ[k] = s);
        Run(200, 2, rep, (k, s) => {
            double sh = Math.Exp(BigInteger.Log(s) - (k - 2) * Math.Log(2)); double ra = Math.Exp(BigInteger.Log(s) - BigInteger.Log(aJ[k]));
            Console.WriteLine("J=" + k + ": a(J)=" + (aJ[k].ToString().Length > 20 ? aJ[k].ToString("E4") : aJ[k].ToString()) + ", no drop below 1/2: b(J)=" + (s.ToString().Length > 20 ? s.ToString("E4") : s.ToString()) + ", share of root " + sh.ToString("E4") + ", b/a " + ra.ToString("F4"));
        });
    }
}
