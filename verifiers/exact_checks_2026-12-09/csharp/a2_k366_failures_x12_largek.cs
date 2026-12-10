using System;
using System.Collections.Generic;

// A2 program 3: failures of strict monotonicity for x in {1,2} (and optionally x up to xmax) at large k, and
// whether any failing least origin m lies in the K366 classes.
class P
{
    static long[,] mn = new long[40, 80];
    static int K, OM; static long nodes;
    static void Dfs(long z, int e, int o)
    {
        nodes++;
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
        int xmax = int.Parse(args[0]); int kmin = int.Parse(args[1]); int kmax = int.Parse(args[2]);
        for (int k = kmin; k <= kmax; k++)
        {
            long pairs = 0, fails = 0, failsInClass = 0; nodes = 0; var sb = new List<string>();
            for (int x = 1; x <= xmax; x++)
            {
                K = k; OM = 70;
                for (int i = 0; i < 40; i++) for (int j = 0; j < 80; j++) mn[i, j] = long.MaxValue;
                Dfs(x, 0, 0);
                for (int r = 0; r + 1 < 80; r++)
                {
                    long a = mn[k, r], b = mn[k, r + 1];
                    if (a == long.MaxValue || b == long.MaxValue) continue;
                    pairs++;
                    if (!(b < a))
                    {
                        fails++; bool c = InClass(a); if (c) failsInClass++;
                        sb.Add($"  x={x} r={r}: H(r)={a}, H(r+1)={b}, H(r) in classes: {c}");
                    }
                }
            }
            Console.WriteLine($"k={k}: x<={xmax}, pairs={pairs}, failures={fails}, failures with H(r) in classes={failsInClass}, nodes={nodes}");
            foreach (var s in sb) Console.WriteLine(s);
        }
    }
}
