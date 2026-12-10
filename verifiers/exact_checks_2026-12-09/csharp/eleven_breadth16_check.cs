// n = 3 mod 4, residues mod 65536: first uniform direct descent up to step 16, compressed cylinders at
// depths 13, 15, 16, and comparison with the listed new domains (residue:depth;...).
using System;
using System.Collections.Generic;
using System.Text;

public static class Breadth16
{
    static int FirstDescent(long r, long modulus, int max)
    {
        long a = r, b = modulus;
        for (int j = 1; j <= max; j++)
        {
            if ((b & 1) != 0) return 0;
            if ((a & 1) == 0) { a >>= 1; b >>= 1; } else { a = (3 * a + 1) >> 1; b = (3 * b) >> 1; }
            if (a < r && b <= modulus) return j;
        }
        return 0;
    }
    public static string Run(string listed)
    {
        Dictionary<int, int> counts = new Dictionary<int, int>(); HashSet<string> cyl = new HashSet<string>();
        for (long r = 3; r < 65536; r += 4)
        {
            int j = FirstDescent(r, 65536, 16); int key = j == 0 ? 0 : (j <= 12 ? 12 : j);
            if (!counts.ContainsKey(key)) counts[key] = 0; counts[key]++;
            if (j > 12) cyl.Add((r % (1L << j)) + ":" + j);
        }
        Dictionary<int, int> per = new Dictionary<int, int>(); foreach (string c in cyl) { int d = int.Parse(c.Split(':')[1]); if (!per.ContainsKey(d)) per[d] = 0; per[d]++; }
        int bad = 0, n = 0; Dictionary<int, int> lp = new Dictionary<int, int>();
        foreach (string item in listed.Split(';')) { if (item.Length == 0) continue; n++; if (!cyl.Contains(item)) bad++; int d = int.Parse(item.Split(':')[1]); if (!lp.ContainsKey(d)) lp[d] = 0; lp[d]++; }
        StringBuilder sb = new StringBuilder("counts");
        foreach (KeyValuePair<int, int> p in counts) sb.Append(" " + p.Key + "=" + p.Value);
        sb.Append("; cylinders " + cyl.Count + " (");
        foreach (KeyValuePair<int, int> p in per) sb.Append(" " + p.Key + ":" + p.Value);
        sb.Append(" ); listed " + n + " not among them " + bad + " (");
        foreach (KeyValuePair<int, int> p in lp) sb.Append(" " + p.Key + ":" + p.Value);
        sb.Append(" )");
        return sb.ToString();
    }
}
