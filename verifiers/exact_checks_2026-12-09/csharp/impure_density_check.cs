// Shaw's impure numbers (usual map C) versus the smaller-ancestor density of the shortcut map T.
using System;

class P
{
    static void Main()
    {
        const int Cap = 1 << 26;
        foreach (bool usual in new[] { true, false })
        {
            var mo = new int[Cap];
            for (int m = 1; m < Cap; m++)
            {
                if (mo[m] != 0) continue;
                long v = m; int guard = 0;
                while (guard++ < 100000)
                {
                    if (v < Cap) { if (mo[v] != 0) break; mo[v] = m; }
                    v = (v & 1) == 0 ? v >> 1 : (usual ? 3 * v + 1 : (3 * v + 1) >> 1);
                }
            }
            foreach (int e in new[] { 20, 22, 24 })
            {
                long n = 1 << e, a = 0;
                for (long x = 1; x < n; x++) if (mo[x] < x) a++;
                Console.WriteLine($"{(usual ? "C (impure)" : "T")} N=2^{e}: share {(double)a / (n - 1):F6}");
            }
        }
        decimal lo = 181089049m / 387420489m, hi = lo + 0.0064651252m;
        Console.WriteLine($"1/3 + delta/2 in [{1m / 3 + lo / 2:F9}, {1m / 3 + hi / 2:F9}]; Shaw 91/162 = {91m / 162:F9}");
    }
}
