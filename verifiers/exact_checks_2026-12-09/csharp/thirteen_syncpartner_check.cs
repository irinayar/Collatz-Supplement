// For the K701 counterexample s = 11843133435 (depth 34, word w): does the residue s mod 2^L have a synchronous same-count partner
// m < s mod 2^L at some depth L <= 34 (census meeting)? A partner has a word w'' of length L with the same number a_L of ones and
// C_{w''} = C_{w_L} + 3^{a_L} delta', delta' >= 1, i.e. C_{w''} = C_{w_L} mod 3^{a_L} and S(w'') >= S(w_L) + 1; then m = s_L - delta' (needs m >= 1).
// Pruned search over words by the largest attainable S. Exact verification in integers for every candidate.
using System;
using System.Numerics;

public static class SyncPartner
{
    static int L, A; static long P3; static double target; static long tmod; static double[] pw2, ip3; static long found; static BigInteger sL; static BigInteger Cw; static string firstHit;
    static long[] p2mod;
    static void Dfs(int k, int r, long c, double S, long bits)
    {
        if (r == A) { if (k <= L && S >= target - 1e-9 && c == tmod) { // remaining zeros
                BigInteger C = 0; for (int t = 0; t < L; t++) if (((bits >> t) & 1) == 1) C = 3 * C + BigInteger.Pow(2, t);
                BigInteger d = (C - Cw); BigInteger p = BigInteger.Pow(3, A); if (d > 0 && d % p == 0) { BigInteger delta = d / p; BigInteger m = sL - delta; if (m >= 1) { found++; if (firstHit == null) firstHit = "L=" + L + " delta=" + delta + " m=" + m; } } }
            return; }
        if (k == L) return; if (L - k < A - r) return;
        // max attainable S: remaining ones at the latest positions L-(A-r) .. L-1
        double add = 0; for (int q = 0; q < A - r; q++) add += pw2[L - (A - r) + q] * ip3[r + 1 + q];
        if (S + add < target - 1e-9) return;
        Dfs(k + 1, r + 1, (3 * c + p2mod[k]) % P3, S + pw2[k] * ip3[r + 1], bits | (1L << k));
        Dfs(k + 1, r, c, S, bits);
    }
    public static void Main()
    {
        string w = "1101101101101011010110110110110101"; BigInteger s = BigInteger.Parse("11843133435");
        pw2 = new double[64]; ip3 = new double[64]; for (int i = 0; i < 64; i++) { pw2[i] = Math.Pow(2, i); ip3[i] = Math.Pow(3, -i); }
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (L = 13; L <= 34; L++)
        {
            string wl = w.Substring(0, L); A = 0; foreach (char ch in wl) if (ch == '1') A++;
            sL = s % BigInteger.Pow(2, L); Cw = 0; double Sw = 0; int rr = 0; for (int t = 0; t < L; t++) if (wl[t] == '1') { Cw = 3 * Cw + BigInteger.Pow(2, t); rr++; Sw += Math.Pow(2, t) * Math.Pow(3, -rr); }
            P3 = (long)BigInteger.Pow(3, A); tmod = (long)(Cw % P3); target = Sw + 1; p2mod = new long[L]; for (int k = 0; k < L; k++) p2mod[k] = (long)(BigInteger.Pow(2, k) % P3);
            found = 0; firstHit = null; Dfs(0, 0, 0, 0, 0);
            Console.WriteLine("L=" + L + " a=" + A + " s_L=" + sL + ": synchronous partners below s_L: " + found + (firstHit != null ? " (first " + firstHit + ")" : "") + "  [" + (int)sw.Elapsed.TotalSeconds + " s]");
            if (sw.Elapsed.TotalSeconds > 240) { Console.WriteLine("time limit"); break; }
        }
    }
}
