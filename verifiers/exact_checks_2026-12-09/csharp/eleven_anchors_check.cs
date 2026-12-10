// Shifted anchors: counts of classes with D_k < 1 / > 1 for k <= 9, worst class, extendible optimum E_9 (> 1),
// the unique-hit family z=4063+4096v, and the three joint-rate coefficients.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Anchors2
{
    // exhaustive optimisation over residues; unit = require the final anchor to be prime to 3
    static Dictionary<long, double>[] memo;
    static long P3(int k) { long p = 1; for (int i = 0; i < k; i++) p *= 3; return p; }
    static double D(int k, long a, bool unit)
    {
        // a is a residue modulo 3^k (unit = false) or 3^(k+1) (unit = true)
        if (k == 0) return (!unit || a % 3 != 0) ? 0 : -1;
        long mod = P3(unit ? k + 1 : k);
        a %= mod; if (a % 3 == 0) return -1;
        double v; if (memo[k].TryGetValue(a, out v)) return v;
        long childMod = P3(unit ? k : k - 1);
        long t = (2 * a) % mod; double best = -1, scale = 1;
        for (int d = 0; d <= 60; d++)
        {
            if (t % 3 == 1)
            {
                long child = ((t - 1) / 3) % childMod;
                double c = (k == 1 && !unit) ? 0 : D(k - 1, child, unit);
                if (c >= 0) { double w = scale * (0.5 + 1.5 * c); if (w > best) best = w; }
            }
            t = (2 * t) % mod; scale *= 0.5;
            if (best > 0 && scale * (Math.Pow(1.5, k) - 1) <= best) break;
        }
        memo[k][a] = best; return best;
    }
    static void Reset() { memo = new Dictionary<long, double>[24]; for (int i = 0; i < 24; i++) memo[i] = new Dictionary<long, double>(); }
    public static string Table()
    {
        StringBuilder sb = new StringBuilder(); Reset();
        for (int k = 1; k <= 9; k++)
        {
            long mod = P3(k); int below = 0, above = 0; double worst = 0; long at = -1, count = 0;
            for (long a = 1; a < mod + 1; a += 3)
            {
                double v = D(k, a % mod == 0 ? mod : a % mod, false); count++;
                if (v < 0) continue; if (v < 1) below++; else above++; if (v > worst + 1e-12) { worst = v; at = a; }
            }
            sb.Append("k=" + k + " classes " + count + " below " + below + " above " + above + " worst " + worst + " (formula " + (Math.Pow(3, k) - Math.Pow(2, k)) / Math.Pow(2, k + 1) + ") at " + at + " (" + (P3(k) - 1) / 2 % P3(k) + ")\n");
        }
        Reset(); int unsafeCount = 0; long total = 0;
        for (long a = 1; a < P3(10); a += 3) { total++; if (D(9, a, true) > 1) unsafeCount++; }
        sb.Append("extendible E_9 > 1: " + unsafeCount + " of " + total + " eligible classes modulo " + P3(10) + "\n");
        Reset(); sb.Append("D3(13)=" + D(3, 13, false));
        return sb.ToString();
    }
    static BigInteger T(BigInteger n) { return n.IsEven ? n >> 1 : (3 * n + 1) >> 1; }
    public static string Family()
    {
        int bad = 0;
        for (int v = 0; v < 200; v++)
        {
            BigInteger z = 4063 + 4096 * v, x = 5143 + 5184 * v, y = 15430 + 15552 * v, N = 9143 + 9216 * v;
            BigInteger n = z, min = -1; int hits = 0; BigInteger first = 0; HashSet<BigInteger> seen = new HashSet<BigInteger>(); List<BigInteger> path = new List<BigInteger>(); path.Add(z);
            for (int i = 1; i <= 2000; i++)
            {
                n = T(n); path.Add(n); if (n < z + 2) break; if (min < 0 || n < min) min = n;
                if (n % 6 == 4) { BigInteger xx = (n - 1) / 3; if (xx > z && 2 * xx <= 3 * z + 1 && min >= xx && !seen.Contains(n)) { hits++; first = n; } }
                seen.Add(n);
            }
            if (hits != 1 || first != y || y != 3 * x + 1 || path.Count < 7 || path[6] != y || path[2] != N || 16 * y - 27 * N != 19) bad++;
        }
        double c = Math.Log(16.0), r3 = Math.Log(2) / Math.Log(3), r5 = Math.Log(2) / Math.Log(5);
        return "family failures " + bad + " of 200; coefficients " + c.ToString("F10") + " " + (c * Math.Sqrt(1 + r3)).ToString("F10") + " " + (c * Math.Sqrt(1 + r3 + r5)).ToString("F10") + " thinning " + (c - c * Math.Sqrt(1 + r3 + r5)).ToString("F10");
    }
}
