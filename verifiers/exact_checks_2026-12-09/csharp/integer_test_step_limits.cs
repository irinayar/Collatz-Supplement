// Direct integer test: for random x = 3 mod 4, which smaller m reach T^2(x), and along which kind of path?
// Search is limited to 24 odd steps from y, so the observed shares are lower values for the true ones.
using System;

class P
{
    const int K = 24;
    static double[] shrink = new double[K + 1];
    // is there m < x in the inverse tree of n? skip = one predecessor not to use at the first step (0 = none)
    static bool Find(long n, long x, int k)
    {
        if (n < x) return true;
        if (n * shrink[K - k] >= x) return false;
        if (k < K && n % 3 == 2 && Find((2 * n - 1) / 3, x, k + 1)) return true;
        return Find(2 * n, x, k);
    }
    static void Main()
    {
        for (int i = 0; i <= K; i++) shrink[i] = Math.Pow(2.0 / 3.0, i) * 0.999999;
        var rnd = new Random(20261127);
        const int N = 400000; int anc = 0, first = 0, second = 0, any = 0, secondOnly = 0;
        for (int t = 0; t < N; t++)
        {
            long x = 1_000_000_000_000L + 4L * rnd.NextInt64(0, 250_000_000_000L) + 3;
            long tx = (3 * x + 1) / 2, y = (3 * tx + 1) / 2;
            // ancestors of x itself: a strictly smaller m reaching x
            bool a = (x % 3 == 2 && Find((2 * x - 1) / 3, x, 1)) || Find(2 * x, x, 0);
            // reaching T(x) not through x
            bool f = Find(2 * tx, x, 0);
            // reaching T^2(x) not through T(x)
            bool s = Find(2 * y, x, 0);
            if (a) anc++; if (f) first++; if (s) second++; if (a || f || s) any++; if (s && !a && !f) secondOnly++;
        }
        Console.WriteLine($"samples {N} of x = 3 mod 4 near 10^12, at most {K} odd steps in the search");
        Console.WriteLine($"ancestors of x      {(double)anc / N:F5}   (limit for finite rule lists 0.47389)");
        Console.WriteLine($"proper first step   {(double)first / N:F5}   (limit 0.03778)");
        Console.WriteLine($"proper second step  {(double)second / N:F6}  (limit 16/12285 = {16.0 / 12285:F6})");
        Console.WriteLine($"any of the three    {(double)any / N:F5}   (limit 0.49300)");
        Console.WriteLine($"second step only    {(double)secondOnly / N:F6}  ({secondOnly} numbers)");
    }
}
