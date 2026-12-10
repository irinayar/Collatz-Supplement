// A2 block 64: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block.
using System;
using System.Numerics;
using System.Text;

public static class A2Block71
{
    static int Descend(BigInteger n, out int ord, out BigInteger first)
    {
        BigInteger x = n; int sc = 0; ord = 0;
        while (true)
        {
            if (x.IsEven) { x >>= 1; ord++; } else { x = (3 * x + 1) >> 1; ord += 2; }   // ordinary steps: odd = 3x+1 then halve
            sc++;
            if (x < n) { first = x; return sc; }
            if (sc > 100000) { first = 0; return -1; }
        }
    }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        // survivors: words of length 32 starting with 1, never 3^a < 2^j
        long[,] ways = new long[33, 33]; ways[1, 1] = 1;   // after letter 1: j=1, a=1 (3>2 survives)
        for (int j = 1; j < 32; j++)
            for (int a = 0; a <= j; a++)
            {
                long w = ways[j, a]; if (w == 0) continue;
                for (int bit = 0; bit < 2; bit++)
                {
                    int na = a + bit, nj = j + 1;
                    if (BigInteger.Pow(3, na) > BigInteger.Pow(2, nj)) ways[nj, na] += w;
                }
            }
        long surv = 0; for (int a = 0; a <= 32; a++) surv += ways[32, a];
        sb.Append("survivors per 2^31 odd starts " + surv + "; times 656 = " + (surv * 656) + "; block adds " + (surv * 8));
        BigInteger two71 = BigInteger.One << 71;
        BigInteger iw = BigInteger.Parse("1396305502861"); BigInteger nw = two71 + 1 + 2 * iw; int ord; BigInteger first;
        int sc = Descend(nw, out ord, out first);
        sb.Append("\nwitness n=" + nw + " in block " + (iw >= BigInteger.Parse("1391569403904") && iw < BigInteger.Parse("1408749273088")) + " shortcut " + sc + " ordinary " + ord + " first below " + first);
        BigInteger lo = BigInteger.Parse("1391569403904"), hi = BigInteger.Parse("1408749273088");
        long bad = 0, maxSc = 0, cnt = 0;
        for (int side = 0; side < 2; side++)
            for (long k = 0; k < 200000; k++)
            {
                BigInteger i = side == 0 ? lo + k : hi - 1 - k; BigInteger n = two71 + 1 + 2 * i;
                int s = Descend(n, out ord, out first); cnt++;
                if (s < 0) bad++; else if (s > maxSc) maxSc = s;
            }
        sb.Append("\nsamples " + cnt + " not descended " + bad + " max shortcut " + maxSc);
        sb.Append("\nfirst start " + (two71 + 1 + 2 * lo) + " last " + (two71 + 1 + 2 * (hi - 1)) + " starts " + (hi - lo) + " cumulative / 2^31 = " + (hi / (BigInteger.One << 31)));
        return sb.ToString();
    }
}