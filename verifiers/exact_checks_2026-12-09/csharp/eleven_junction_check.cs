// Independent check of the junction-precision bounds (ChatGPT delivery of 2026-12-04 22:17).
// S_J = sum_{j>=J} (C_j + j)/(3*2^j), C_j = (j+1) * sum_{r=1}^{floor(j/32)} [t^j] P(t)^r,
// P(t) = sum_{l>=1} min(2^l, (l^3+l+2)/2) t^l. Exact to j = 319, analytic bound from 320.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class JunctionCheck
{
    public static string Run()
    {
        const int N = 319;
        BigInteger[] P = new BigInteger[N + 1];
        for (int l = 1; l <= N; l++)
            P[l] = BigInteger.Min(BigInteger.One << l, (BigInteger.Pow(l, 3) + l + 2) / 2);
        BigInteger[] C = new BigInteger[N + 1];
        BigInteger[] pow = new BigInteger[N + 1]; pow[0] = 1;
        for (int r = 1; r <= N / 32; r++)
        {
            BigInteger[] next = new BigInteger[N + 1];
            for (int i = 0; i <= N; i++)
            {
                if (pow[i].IsZero) continue;
                for (int l = 1; i + l <= N; l++) next[i + l] += pow[i] * P[l];
            }
            pow = next;
            for (int j = 32 * r; j <= N; j++) C[j] += pow[j];
        }
        for (int j = 0; j <= N; j++) C[j] *= (j + 1);
        double rho = 31.0 / 40.0;
        double tail = 2.0 / 3.0 * Math.Pow(rho, 320) * (321 / (1 - rho) + rho / ((1 - rho) * (1 - rho))) + 321.0 / 3.0 * Math.Pow(2.0, -319);
        StringBuilder sb = new StringBuilder("tail from 320: " + tail.ToString("E3"));
        int over = 0;
        for (int j = 32; j <= N; j++)
            if (BigInteger.Log(C[j] + 1) > Math.Log(2.0 * (j + 1)) + j * Math.Log(31.0 / 20.0)) over++;
        sb.Append("; j where C_j exceeds 2(j+1)(31/20)^j: " + over);
        foreach (int J in new int[] { 32, 64, 71, 100, 117 })
        {
            BigInteger num = 0;
            for (int j = J; j <= N; j++) num += (C[j] + j) << (N - j);
            double s = Math.Exp(BigInteger.Log(num) - N * Math.Log(2.0)) / 3.0 + tail;
            double an = 2.0 / 3.0 * Math.Pow(rho, J) * ((J + 1) / (1 - rho) + rho / ((1 - rho) * (1 - rho))) + (J + 1) / 3.0 * Math.Pow(2.0, 1 - J);
            sb.Append("\nJ=" + J + " exact-plus-tail " + s.ToString("E7") + " ; analytic " + an.ToString("E3"));
        }
        // P(5/6) bound and obstruction block slopes
        double p = 0, t = 1;
        for (int l = 1; l <= 2000; l++) { t *= 5.0 / 6.0; p += Math.Min(Math.Pow(2.0, l), (Math.Pow(l, 3) + l + 2) / 2) * t; }
        sb.Append("\nP(5/6) = " + p.ToString("F3") + " ; (31/24)^32 = " + Math.Pow(31.0 / 24.0, 32).ToString("F1"));
        double s0 = 1, lo = 10, hi = 0, plo = 10, phi = 0; int na = 0;
        for (int k = 0; k < 100000; k++)
        {
            bool a = s0 * 27.0 / 32.0 >= 1; string w = a ? "11100" : "111100"; if (a) na++;
            foreach (char c in w) { s0 *= c == '1' ? 1.5 : 0.5; if (s0 < plo) plo = s0; if (s0 > phi) phi = s0; }
            if (s0 < lo) lo = s0; if (s0 > hi) hi = s0;
        }
        sb.Append("\nblocks 100000 (A " + na + "): endpoint slopes [" + lo.ToString("F5") + ", " + hi.ToString("F5") + "], prefix slopes [" + plo.ToString("F5") + ", " + phi.ToString("F5") + "]");
        // balanced words: exact count against (l^3+l+2)/2
        List<int> cur = new List<int>(); cur.Add(0); int bad = 0; StringBuilder bc = new StringBuilder();
        List<string> words = new List<string>(); words.Add("");
        for (int l = 1; l <= 24; l++)
        {
            List<string> nx = new List<string>();
            foreach (string w in words)
                foreach (char c in "01")
                {
                    string v = w + c;
                    if (SuffixOk(v)) nx.Add(v);
                }
            words = nx;
            if (words.Count > (l * l * l + l + 2) / 2) bad++;
            if (l % 6 == 0) bc.Append(" l=" + l + ":" + words.Count);
        }
        sb.Append("\nbalanced words" + bc.ToString() + " ; lengths above the bound: " + bad);
        return sb.ToString();
    }
    // v without its last letter is balanced; compare every suffix with every factor of the same length
    static bool SuffixOk(string v)
    {
        int n = v.Length; int[] s = new int[n + 1];
        for (int i = 0; i < n; i++) s[i + 1] = s[i] + (v[i] == '1' ? 1 : 0);
        for (int m = 1; m < n; m++)
        {
            int suf = s[n] - s[n - m];
            for (int i = 0; i + m <= n; i++) if (Math.Abs(s[i + m] - s[i] - suf) > 1) return false;
        }
        return true;
    }
}
