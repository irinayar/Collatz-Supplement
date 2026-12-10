// (1) Exact check of the lag-1 failing pairs found at depth 35, a = 23: s = residue of word w mod 2^35, m1 = s + delta (delta = 3),
//     T^35(s) = T^35(m1) with 23 odd steps each, m1 even, m0 = m1/2 < s, (H) for w.
// (2) The share c_L of y = T(n) = (3n+1)/2 (n = 3 mod 4, large) having a backward path of l <= L steps (x -> 2x, or x -> (2x-1)/3 when x = 2 mod 3)
//     with u odd steps and 3*2^{l-1} < 3^u (so the start m is below n for large n); computed over all residues y = 2 mod 3 modulo 3^K, K = L+1.
using System;
using System.Numerics;

public static class J35cL
{
    static BigInteger Run(BigInteger x, int n, out int odd, out string word) { odd = 0; var sb = new System.Text.StringBuilder(); for (int i = 0; i < n; i++) { if (!x.IsEven) { x = (3 * x + 1) / 2; odd++; sb.Append('1'); } else { x /= 2; sb.Append('0'); } } word = sb.ToString(); return x; }
    static bool Path(BigInteger x, int l, int u, int L)
    {
        if (l >= 1 && 3 * BigInteger.Pow(2, l - 1) < BigInteger.Pow(3, u)) return true;
        if (l == L) return false;
        // prune: even with all remaining steps odd the condition cannot be met
        int rem = L - l; if (3 * BigInteger.Pow(2, L - 1) >= BigInteger.Pow(3, u + rem) && !(3 * BigInteger.Pow(2, l + rem - 1) < BigInteger.Pow(3, u + rem))) return false;
        if (Path(2 * x, l + 1, u, L)) return true;
        BigInteger m3 = ((x % 3) + 3) % 3; if (m3 == 2 && Path((2 * x - 1) / 3, l + 1, u + 1, L)) return true;
        return false;
    }
    public static void Main()
    {
        string[] ws = { "11011011011100110110101101110011011", "11011011011011010110101101110011011", "11011011011010111010101101110011011", "11011011011010110101101110110101011", "11011011011010110101101101101101101" };
        foreach (string w in ws)
        {
            int j = w.Length, a = 0; BigInteger C = 0; for (int t = 0; t < j; t++) if (w[t] == '1') { C = 3 * C + BigInteger.Pow(2, t); a++; }
            BigInteger M = BigInteger.Pow(2, j), p3 = BigInteger.Pow(3, a), inv = BigInteger.ModPow(p3, BigInteger.Pow(2, j - 1) - 1, M);
            BigInteger s = ((-C % M + M) % M) * inv % M; int o1, o2; string w1, w2;
            BigInteger e1 = Run(s, j, out o1, out w1), e2 = Run(s + 3, j, out o2, out w2);
            bool H = true; int ak = 0; for (int k = 1; k <= j; k++) { if (w[k - 1] == '1') ak++; if (BigInteger.Pow(3, ak) <= BigInteger.Pow(2, k)) { H = false; break; } }
            Console.WriteLine("s=" + s + " word ok " + (w1 == w) + ", T^35(s)=" + e1 + " (" + o1 + " odd), T^35(s+3)=" + e2 + " (" + o2 + " odd), s+3 even " + ((s + 3).IsEven) + ", m0=(s+3)/2<s " + ((s + 3) / 2 < s) + ", (H) " + H + ", meet " + (e1 == e2 && o1 == o2));
        }
        for (int L = 2; L <= 11; L++)
        {
            int K = L + 1; BigInteger mod = BigInteger.Pow(3, K), big = mod * 1000003; long cnt = 0, tot = 0;
            for (BigInteger r = 2; r < mod; r += 3) { tot++; BigInteger y = r + big; if (Path(y, 0, 0, L)) cnt++; }
            BigInteger g = BigInteger.GreatestCommonDivisor(cnt, tot); Console.WriteLine("L=" + L + ": c_L = " + (cnt / g) + "/" + (tot / g) + " = " + ((double)cnt / tot).ToString("F6"));
        }
    }
}
