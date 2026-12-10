// n = 47 + 64t, T^6(n) = 182 + 243t = T^12(m), words of length 12 with nine odd inputs.
using System;
using System.Collections.Generic;
using System.Text;

public static class MeetingCheck
{
    static long T(long n) { return (n & 1L) == 0L ? n / 2 : (3 * n + 1) / 2; }
    public static string Run()
    {
        int words = 0, pairs = 0, bad = 0; SortedDictionary<long, List<string>> res = new SortedDictionary<long, List<string>>();
        for (int mask = 0; mask < 4096; mask++)
        {
            int a = 0; for (int i = 0; i < 12; i++) a += (mask >> i) & 1;
            if (a != 9) continue;
            words++;
            long B = 0; for (int i = 0; i < 12; i++) if (((mask >> i) & 1) == 1) B = 3 * B + (1L << i);
            if (((745472 - B) % 243 + 243) % 243 != 0) continue;
            pairs++;
            // t mod 81
            long found = -1;
            for (long t = 0; t < 81; t++) { long v = 745472 - B + 995328 * t; if (v % 19683 == 0) { found = t; break; } }
            if (found < 0) { bad++; continue; }
            long n0 = 47 + 64 * found, m0 = (745472 - B + 995328 * found) / 19683;
            // smallest positive representatives and checks for h = 0, 1, 7
            foreach (long h in new long[] { 0, 1, 7 })
            {
                long n = n0 + 5184 * h, m = m0 + 4096 * h;
                if (!(m > 0 && m < n)) bad++;
                long x = n; for (int i = 0; i < 6; i++) x = T(x);
                long y = m; for (int i = 0; i < 12; i++) { if ((y & 1L) != ((mask >> i) & 1)) { bad++; break; } y = T(y); }
                if (x != y || x != 182 + 243 * (found + 81 * h)) bad++;
            }
            StringBuilder w = new StringBuilder(); for (int i = 0; i < 12; i++) w.Append((mask >> i) & 1);
            if (!res.ContainsKey(found)) res[found] = new List<string>();
            res[found].Add(w + ":" + m0);
        }
        StringBuilder sb = new StringBuilder("words " + words + " pairs " + pairs + " failures " + bad + " residues " + res.Count + " [" + string.Join(",", res.Keys) + "]");
        List<long> left = new List<long>(); foreach (long t in res.Keys) if (t % 3 != 0 && t % 9 != 2) left.Add(t);
        sb.Append("\nleft after t=0 mod 3 and t=2 mod 9: " + string.Join(",", left));
        int outside = 0; for (int t = 0; t < 81; t++) if (t % 3 != 0 && t % 9 != 2 && !left.Contains(t)) outside++;
        sb.Append("; residues outside the four rules: " + outside);
        foreach (long t in res.Keys) { sb.Append("\n t=" + t + " n0=" + (47 + 64 * t) + " :"); foreach (string s in res[t]) sb.Append(" " + s); }
        return sb.ToString();
    }
}
