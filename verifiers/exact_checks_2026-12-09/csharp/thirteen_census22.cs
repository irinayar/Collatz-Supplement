// Census of the root n = 3 mod 4 by direct descents and same-count meetings up to depth J (J <= 22).
// For a depth j and a residue s mod 2^j: descent at j if T^j(s) < s and 2^j >= 3^a (a = odd steps of the first j); same-count meeting at j if some positive m0 < s has
// T^j(m0) = T^j(s) with the same number of odd steps (then T^j(m0 + 2^j v) = T^j(s + 2^j v) and m0 + 2^j v < s + 2^j v for all v >= 0).
// A residue r mod 2^J is settled by depth J if for some j <= J its reduction r mod 2^j is settled at j (a subclass inherits the certificate: n = (r mod 2^j) + 2^j w).
using System;
using System.Collections.Generic;
using System.Text;

public static class Census22
{
    public static string Run(int J)
    {
        StringBuilder sb = new StringBuilder();
        int N = 1 << J;
        // endpoint and odd count of every m < 2^J at every depth j: compute incrementally per m and record at each depth
        // settled flags per depth j for residues s < 2^j
        bool[] prevSettled = new bool[4];   // mod 4: residue 3 is not settled at depths 1, 2
        long[] endJ = new long[N]; byte[] oddJ = new byte[N];
        for (int m = 0; m < N; m++) { endJ[m] = m; oddJ[m] = 0; }
        int[] descByDepth = new int[J + 1], meetByDepth = new int[J + 1];
        bool[] settled = new bool[2];
        for (int j = 1; j <= J; j++)
        {
            int M = 1 << j;
            // advance all m < 2^J by one step (values for m < 2^j are the exact depth-j data)
            for (int m = 1; m < N; m++) { long x = endJ[m]; if ((x & 1) == 1) { endJ[m] = (3 * x + 1) / 2; oddJ[m]++; } else endJ[m] = x / 2; }
            // least m in [1, 2^j) per key (endpoint, odd count)
            Dictionary<long, int> least = new Dictionary<long, int>(M);
            for (int m = 1; m < M; m++) { long key = endJ[m] * 64 + oddJ[m]; if (!least.ContainsKey(key)) least[key] = m; }
            bool[] cur = new bool[M];
            for (int s = 3; s < M; s += 4)
            {
                bool inh = (j >= 3) && settled[s & ((M >> 1) - 1)];
                if (inh) { cur[s] = true; continue; }
                long e = endJ[s]; int a = oddJ[s];
                bool desc = e < s && Math.Pow(2, j) >= Math.Pow(3, a);
                bool meet = least[e * 64 + a] < s;
                if (desc) { descByDepth[j]++; cur[s] = true; }
                else if (meet) { meetByDepth[j]++; cur[s] = true; }
            }
            settled = cur;
            if (j >= 12)
            {
                long open = 0, total = M / 4; for (int s = 3; s < M; s += 4) if (!cur[s]) open++;
                sb.Append("depth " + j + ": open residues " + open + " of " + total + " (open share " + ((double)open / total).ToString("F6", System.Globalization.CultureInfo.InvariantCulture) + "); newly settled at this depth: descents " + descByDepth[j] + ", same-count meetings " + meetByDepth[j] + "\n");
            }
        }
        return sb.ToString();
    }
    public static void Main(string[] args) { int J = args.Length > 0 ? int.Parse(args[0]) : 20; Console.WriteLine(Run(J)); }
}
