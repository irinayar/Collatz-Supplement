// K682 follow-up: same-count meetings of the root cylinders at depth 16. For the 16384 residues r = 3 mod 4 modulo 65536 (n = r + 65536 v), a same-count partner is a positive integer m0 < r
// with T^16(m0) = T^16(r) and the same number of odd steps in the first 16 steps; then T^16(m0 + 65536 v) = T^16(r + 65536 v) and m0 + 65536 v < r + 65536 v for all v >= 0.
using System;
using System.Collections.Generic;
using System.Text;

public static class Meet16
{
    static void Orbit(long n, out long end, out int odd) { long x = n; odd = 0; for (int i = 0; i < 16; i++) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; odd++; } else x /= 2; } end = x; }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        // all positive integers below 65536: group by (endpoint, odd count)
        Dictionary<long, List<int>> groups = new Dictionary<long, List<int>>();
        for (int m = 1; m < 65536; m++) { long e; int od; Orbit(m, out e, out od); long key = e * 32 + od; List<int> l; if (!groups.TryGetValue(key, out l)) { l = new List<int>(); groups[key] = l; } l.Add(m); }
        int roots = 0, withPartner = 0, withPartnerAndDirect12 = 0, direct12 = 0, partnerNoDirect12 = 0, partnerDirect13to16 = 0, noPartner = 0;
        List<int> partnerNoDirect = new List<int>();
        for (int r = 3; r < 65536; r += 4)
        {
            roots++; long e; int od; Orbit(r, out e, out od); List<int> l = groups[e * 32 + od]; bool partner = false; foreach (int m in l) if (m < r) { partner = true; break; }
            // direct descent depth: first j<=16 with T^j(r) < r and 2^j >= 3^a
            long x = r; int a = 0; int found = -1; for (int j = 1; j <= 16; j++) { if ((x & 1) == 0) x >>= 1; else { x = (3 * x + 1) >> 1; a++; } if (x < r && Math.Pow(2, j) >= Math.Pow(3, a)) { found = j; break; } }
            bool d12 = found > 0 && found <= 12; if (d12) direct12++;
            if (partner) { withPartner++; if (d12) withPartnerAndDirect12++; else { partnerNoDirect12++; partnerNoDirect.Add(r); if (found > 0) partnerDirect13to16++; } } else noPartner++;
        }
        sb.Append("root residues " + roots + ": with a same-count partner m0 < r " + withPartner + " (reported 10749), without " + noPartner + "; direct descent <=12 among all " + direct12 + " (12768 reported)\n");
        sb.Append("same-count meetings with direct descent <= 12: " + withPartnerAndDirect12 + "; without: " + partnerNoDirect12 + " (of these with a direct descent at depth 13..16: " + partnerDirect13to16 + ")\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}
