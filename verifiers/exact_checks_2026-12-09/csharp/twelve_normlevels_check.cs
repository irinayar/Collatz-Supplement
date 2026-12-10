// V1/V3: the explicit witness t = 45908515398943028017764636050818178614463 at the centres (6,6,7), radius 1/32: exact norm levels and tails; waits; the three hit lists.
// Usage: normlevels.exe <path to norm_levels_exact.csv>
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text;

public static class NormLevels
{
    static string Frac(BigInteger n, BigInteger d) { BigInteger g = BigInteger.GreatestCommonDivisor(n, d); if (g.IsZero) return "0"; n /= g; d /= g; return n + "/" + d; }
    public static string Run(string csvPath)
    {
        StringBuilder sb = new StringBuilder();
        BigInteger t = BigInteger.Parse("45908515398943028017764636050818178614463");
        BigInteger z = 128 * t + 95, x = 162 * t + 121, y = 486 * t + 364;
        sb.Append("z=" + z + "\nx=" + x + "\ny=" + y + "\n");
        sb.Append("eligible family: 3x+1=y " + (3 * x + 1 == y) + ", x odd " + (!x.IsEven) + ", z<x<=(3z+1)/2 " + (z < x && 2 * x <= 3 * z + 1) + "\n");
        // the forward trajectory from z (shortcut map) to y
        BigInteger s = z; bool allHigh = true; int step = 0; string kinds = "";
        while (s != y && step < 20) { s = s.IsEven ? s >> 1 : (3 * s + 1) >> 1; step++; if (s < x) allHigh = false; kinds += (s.IsEven ? "E" : "O"); }
        sb.Append("trajectory reaches y after " + step + " steps, parity pattern of the outputs " + kinds + ", all outputs >= x: " + allHigh + "\n");
        // read the csv
        Dictionary<string, string> csv = new Dictionary<string, string>();
        if (csvPath != null && File.Exists(csvPath)) { string[] L = File.ReadAllLines(csvPath); for (int i = 1; i < L.Length; i++) { string[] p = L[i].Split(','); if (p.Length >= 4) csv[p[0] + ":" + p[1]] = p[3]; } }
        int[] primes = { 2, 3, 5 }; BigInteger[] dd = { y - 6, z - 6, x - 7 }; int same = 0, tot = 0; BigInteger lim = new BigInteger(1) ;
        for (int pi = 0; pi < 3; pi++)
        {
            int p = primes[pi]; BigInteger d = dd[pi]; BigInteger absd = BigInteger.Abs(d); BigInteger maxN = 0, maxD = 1; int maxLev = 0;
            for (int j = 1; j < 40; j++)
            {
                BigInteger q = BigInteger.Pow(p, j * j); BigInteger r = ((d % q) + q) % q; BigInteger m = BigInteger.Min(r, q - r);
                bool omitted = q > 2 * absd && absd * maxD < maxN * q;   // beyond 2|d| the values are |d|/q, decreasing; stop at the first level whose bound is below the maximum
                string key = p + ":" + j; string fr = Frac(m, q);
                if (omitted)
                {
                    // first omitted level: value equals |d| / q and bounds every later level
                    string fr2 = Frac(absd, q); tot++; if (csv.ContainsKey(key) && csv[key] == fr2) same++;
                    sb.Append("p=" + p + ": first omitted level " + j + ", bound " + fr2.Substring(0, Math.Min(30, fr2.Length)) + "... = " + (double.Parse((absd * BigInteger.Pow(10, 30) / q).ToString()) / 1e30).ToString("E9", System.Globalization.CultureInfo.InvariantCulture) +"; exact norm = max of the earlier levels = " + Frac(maxN, maxD) + " at level " + maxLev + " (" + ((double)maxN / (double)maxD).ToString("F12", System.Globalization.CultureInfo.InvariantCulture) + "), strict 1/32: " + (32 * maxN < maxD) + ", tail < max: " + (absd * maxD < maxN * q) + "\n");
                    break;
                }
                tot++; if (csv.ContainsKey(key) && csv[key] == fr) same++;
                if (m * maxD > maxN * q) { maxN = m; maxD = q; maxLev = j; }
            }
        }
        sb.Append("levels and tails equal to the supplied csv: " + same + " of " + tot + "\n");
        // waits: floor and ceiling of E * beta, beta = log_{3/2} 3, exact via integer comparison (3/2)^k vs 3^E
        string waits = "";
        foreach (int E in new int[] { 2, 3, 4, 16, 64 })
        {
            // largest k with (3/2)^k <= 3^E  <=>  3^k <= 2^k 3^E
            int k = 0; while (BigInteger.Pow(3, k + 1) <= BigInteger.Pow(2, k + 1) * BigInteger.Pow(3, E)) k++;
            bool exact = BigInteger.Pow(3, k) == BigInteger.Pow(2, k) * BigInteger.Pow(3, E);
            waits += "E=" + E + ": " + k + "," + (exact ? k : k + 1) + "  ";
        }
        sb.Append("waits (floor, ceiling of E log_{3/2}3): " + waits + "\n");
        // hit lists: eligible hit = state y_t even with x=(y_t-1)/3 odd integer >= 5, z < x <= (3z+1)/2, every state at times 1..t at least x
        long[] zs = { 5722165503L, 1202724319L, 3364099687L };
        foreach (long z0 in zs)
        {
            List<long> st = new List<long>(); st.Add(z0); long cur = z0;
            for (int tt = 1; tt <= 300; tt++) { cur = (cur & 1) == 0 ? cur / 2 : (3 * cur + 1) / 2; st.Add(cur); if (cur == 1) break; }
            List<int> hits = new List<int>();
            for (int tt = 1; tt < st.Count; tt++)
            {
                long c = st[tt]; if ((c & 1) != 0 || (c - 1) % 3 != 0) continue; long xx = (c - 1) / 3;
                if ((xx & 1) == 1 && xx >= 5 && xx > z0 && 2 * xx <= 3 * z0 + 1) { bool ok = true; for (int u = 1; u <= tt; u++) if (st[u] < xx) ok = false; if (ok) hits.Add(tt); }
            }
            int exitStep = -1; if (hits.Count > 0) for (int tt = hits[hits.Count - 1] + 1; tt < st.Count; tt++) if (st[tt] < z0 + 2) { exitStep = tt; break; }
            string gaps = ""; for (int i = 1; i < hits.Count; i++) gaps += (i > 1 ? "," : "") + (hits[i] - hits[i - 1]);
            sb.Append("z=" + z0 + ": hit times " + string.Join(",", hits) + "; gaps " + gaps + "; first step below z+2 after the last hit " + exitStep + "\n");
        }        return sb.ToString();
    }
    public static void Main(string[] args) { Console.WriteLine(Run(args.Length > 0 ? args[0] : null)); }
}
