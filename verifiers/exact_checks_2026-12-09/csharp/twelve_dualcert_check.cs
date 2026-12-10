// U052: weak-duality certificate for the fractional count allocation, tested on random instances in exact integer arithmetic (all masses and allocations are multiples of 1/12),
// and a search for a small instance in which the fractional optimum is certified by a dual certificate but exceeds the maximum union score (no tuple attains it).
// Instance: groups g, options o with count n_g(o) >= 0 and key sets X_g(o) (bitmasks over keys), K = 0.
// Primal cap of an allocation lambda (sum_g lambda_kg <= 1): sum_g max_o [ n_g(o) - lambda_g(X_g(o)) ].  Dual value of masses p: sum_go p_go n_g(o) - sum_k max_g sum_{o: k in X_g(o)} p_go.
using System;
using System.Text;

public static class DualCert
{
    const int Q = 12;   // denominator
    static Random rnd = new Random(20261206);

    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        // 1. random weak-duality tests: dual value <= primal cap for random feasible lambda and random masses
        long tests = 0, viol = 0;
        for (int it = 0; it < 20000; it++)
        {
            int G = 2 + rnd.Next(3), nk = 2 + rnd.Next(4); int[] no = new int[G]; int[][] n = new int[G][]; int[][] X = new int[G][];
            for (int g = 0; g < G; g++) { no[g] = 1 + rnd.Next(4); n[g] = new int[no[g]]; X[g] = new int[no[g]]; for (int o = 0; o < no[g]; o++) { n[g][o] = rnd.Next(4); X[g][o] = rnd.Next(1 << nk); } }
            // random lambda: for each key split Q units among the groups (sum <= Q)
            int[,] lam = new int[nk, G];
            for (int k = 0; k < nk; k++) { int rem = Q; for (int g = 0; g < G; g++) { int v = rnd.Next(rem + 1); if (rnd.Next(3) == 0) v = 0; lam[k, g] = v; rem -= v; } }
            long primal = 0; // times Q
            for (int g = 0; g < G; g++) { long best = long.MinValue; for (int o = 0; o < no[g]; o++) { long v = (long)n[g][o] * Q; for (int k = 0; k < nk; k++) if (((X[g][o] >> k) & 1) == 1) v -= lam[k, g]; if (v > best) best = v; } primal += best; }
            // random masses (multiples of 1/Q summing to Q per group)
            long dual = 0; long[,] mass = new long[nk, G];
            for (int g = 0; g < G; g++)
            {
                int rem = Q; for (int o = 0; o < no[g]; o++) { int v = o == no[g] - 1 ? rem : rnd.Next(rem + 1); rem -= v; dual += (long)v * n[g][o]; for (int k = 0; k < nk; k++) if (((X[g][o] >> k) & 1) == 1) mass[k, g] += v; }
            }
            for (int k = 0; k < nk; k++) { long c = 0; for (int g = 0; g < G; g++) if (mass[k, g] > c) c = mass[k, g]; dual -= c; }
            tests++; if (dual > primal) viol++;
        }
        sb.Append("random weak-duality tests " + tests + ", violations " + viol + "\n");
        // 2. search: 3 groups, 3 keys, each key shared by two groups; options with X among the two incident keys; K = 0
        int found = 0;
        for (int trial = 0; trial < 4000 && found < 1; trial++)
        {
            int G = 3; int[] inc = { 3, 6, 5 };   // group g sees keys: g0: {0,1}, g1: {1,2}, g2: {0,2}
            int[][] n = new int[G][]; int[][] X = new int[G][]; int[] no = new int[G];
            for (int g = 0; g < G; g++) { no[g] = 2 + rnd.Next(2); n[g] = new int[no[g]]; X[g] = new int[no[g]]; for (int o = 0; o < no[g]; o++) { n[g][o] = rnd.Next(3); X[g][o] = inc[g] & rnd.Next(8); } }
            // max union score over tuples
            long hmax = long.MinValue; int[] cho = new int[G];
            for (cho[0] = 0; cho[0] < no[0]; cho[0]++) for (cho[1] = 0; cho[1] < no[1]; cho[1]++) for (cho[2] = 0; cho[2] < no[2]; cho[2]++)
            {
                int u = 0; long s = 0; for (int g = 0; g < G; g++) { u |= X[g][cho[g]]; s += n[g][cho[g]]; }
                long h = s - Pop(u); if (h > hmax) hmax = h;
            }
            // best primal cap over allocations on a 1/Q grid: each key shared by two groups -> lambda for the first group a_k, the other Q - a_k
            long bestPrimal = long.MaxValue;
            int[][] share = { new[] { 0, 2 }, new[] { 0, 1 }, new[] { 1, 2 } };   // key k is seen by these groups
            for (int a0 = 0; a0 <= Q; a0++) for (int a1 = 0; a1 <= Q; a1++) for (int a2 = 0; a2 <= Q; a2++)
            {
                int[] ak = { a0, a1, a2 }; long cap = 0;
                for (int g = 0; g < G; g++)
                {
                    long best = long.MinValue;
                    for (int o = 0; o < no[g]; o++)
                    {
                        long v = (long)n[g][o] * Q;
                        for (int k = 0; k < 3; k++) if (((X[g][o] >> k) & 1) == 1) { int lamv = (share[k][0] == g) ? ak[k] : Q - ak[k]; v -= lamv; }
                        if (v > best) best = v;
                    }
                    cap += best;
                }
                if (cap < bestPrimal) bestPrimal = cap;
            }
            if (bestPrimal <= hmax * Q) continue;
            // best dual value over masses on a 1/Q grid
            long bestDual = long.MinValue; int[][] bestPP = null; // times Q
            int[] p0 = new int[no[0]], p1 = new int[no[1]], p2 = new int[no[2]];
            foreach (int[] a in Comps(no[0], Q)) foreach (int[] b in Comps(no[1], Q)) foreach (int[] c in Comps(no[2], Q))
            {
                long val = 0; long[] mk = new long[3 * 3]; int[][] pp = { a, b, c };
                for (int g = 0; g < G; g++) for (int o = 0; o < no[g]; o++) { val += (long)pp[g][o] * n[g][o]; for (int k = 0; k < 3; k++) if (((X[g][o] >> k) & 1) == 1) mk[k * 3 + g] += pp[g][o]; }
                for (int k = 0; k < 3; k++) { long cmax = 0; for (int g = 0; g < G; g++) if (mk[k * 3 + g] > cmax) cmax = mk[k * 3 + g]; val -= cmax; }
                if (val > bestDual) { bestDual = val; bestPP = new int[][] { (int[])a.Clone(), (int[])b.Clone(), (int[])c.Clone() }; }
            }
            if (bestDual == bestPrimal && bestDual > hmax * Q)
            {
                found++;
                sb.Append("instance with a gap: fractional optimum " + bestDual + "/" + Q + " certified by the dual, maximum union score " + hmax + "\n");
                sb.Append("  masses (in twelfths): "); for (int g = 0; g < G; g++) sb.Append("g" + g + "=(" + string.Join(",", bestPP[g]) + ") "); sb.Append("\n");
                for (int g = 0; g < G; g++) { sb.Append("  group " + g + ": "); for (int o = 0; o < no[g]; o++) sb.Append("(n=" + n[g][o] + ", X=" + Mask(X[g][o]) + ") "); sb.Append("\n"); }
            }
        }
        if (found == 0) sb.Append("no gap instance found in the search\n");
        return sb.ToString();
    }
    static int Pop(int u) { int c = 0; while (u != 0) { c += u & 1; u >>= 1; } return c; }
    static string Mask(int m) { string s = "{"; for (int k = 0; k < 3; k++) if (((m >> k) & 1) == 1) s += (s.Length > 1 ? "," : "") + "k" + (k + 1); return s + "}"; }
    static System.Collections.Generic.IEnumerable<int[]> Comps(int parts, int total)
    {
        if (parts == 1) { yield return new int[] { total }; yield break; }
        for (int v = 0; v <= total; v++) foreach (int[] rest in Comps(parts - 1, total - v)) { int[] r = new int[parts]; r[0] = v; Array.Copy(rest, 0, r, 1, parts - 1); yield return r; }
    }
    public static void Main() { Console.WriteLine(Run()); }
}
