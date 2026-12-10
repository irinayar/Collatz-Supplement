using System;
using System.Collections.Generic;

// A2 program 1: inverse-tree least origins H_k(x,r); reproduces the K366 count (x<=600, k<=11, r<=14)
// under several readings, and tests the proposition on all adjacent feasible pairs.
class P
{
    static long[,] mn = new long[40, 64];
    static int K, OM;
    static void Dfs(long z, int e, int o)
    {
        if (z < mn[e, o]) mn[e, o] = z;
        if (e < K) Dfs(checked(2 * z), e + 1, o);
        if (o < OM && z % 3 == 2) Dfs((2 * z - 1) / 3, e, o + 1);
    }
    static bool InClass(long m)
    {
        if (m % 6 == 4) return true;
        if (m % 24 == 0) return true;
        long a = m % 96;
        return a == 21 || a == 42 || a == 45 || a == 69 || a == 84 || a == 85 || a == 90 || a == 93;
    }
    static void Main(string[] args)
    {
        int xmax = int.Parse(args[0]); int kmax = int.Parse(args[1]); int rcap = int.Parse(args[2]);
        // variants: x from {1,3}, k from {0,1}, rule for r: A: r+1<=rcap ; B: r<=rcap (r+1 may be rcap+1)
        foreach (int x0 in new[] { 1, 3 })
        foreach (int k0 in new[] { 0, 1 })
        foreach (char rule in new[] { 'A', 'B' })
        {
            long pairs = 0, inCls = 0, fail = 0, failInCls = 0;
            for (int x = x0; x <= xmax; x++)
            {
                for (int k = k0; k <= kmax; k++)
                {
                    K = k; OM = rule == 'A' ? rcap : rcap + 1;
                    for (int i = 0; i < 40; i++) for (int j = 0; j < 64; j++) mn[i, j] = long.MaxValue;
                    Dfs(x, 0, 0);
                    for (int r = 0; r + 1 <= OM; r++)
                    {
                        long a = mn[k, r], b = mn[k, r + 1];
                        if (a == long.MaxValue || b == long.MaxValue) continue;
                        if (rule == 'A' && r + 1 > rcap) continue;
                        pairs++;
                        bool c = InClass(a);
                        if (c) inCls++;
                        if (!(b < a)) { fail++; if (c) failInCls++; }
                    }
                }
            }
            Console.WriteLine($"x>={x0} k>={k0} rule {rule}: pairs={pairs} inClasses={inCls} failures={fail} failuresInClasses={failInCls}");
        }
    }
}
