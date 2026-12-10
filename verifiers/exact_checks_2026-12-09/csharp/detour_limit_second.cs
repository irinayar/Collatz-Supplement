// Second computation: backward recursion with lower and upper truncation values; union by the isometry.
using System;
using System.Collections.Generic;

class P
{
    static void Main()
    {
        double log2 = Math.Log(2), log3 = Math.Log(3);
        double lo = 0, hi = 0; const int N = 700;
        for (int s = 1; s <= 10; s++)
        {
            // node after l letters with k odd: ratio 4^s 2^l / 3^k; value = first-word mass below the node
            var L = new double[N + 2]; var H = new double[N + 2];
            for (int k = 0; k <= N; k++) { double ln = 2 * s * log2 + N * log2 - k * log3; L[k] = ln < 0 ? 1 : 0; H[k] = ln < 0 ? 1 : Math.Exp(-2 * ln); }
            for (int l = N - 1; l >= 0; l--)
            {
                var L2 = new double[N + 2]; var H2 = new double[N + 2];
                for (int k = 0; k <= l; k++)
                {
                    double ln = 2 * s * log2 + l * log2 - k * log3;
                    if (ln < 0) { L2[k] = H2[k] = 1; continue; }
                    L2[k] = L[k] + L[k + 1] / 3; H2[k] = H[k] + H[k + 1] / 3;
                }
                L = L2; H = H2;
            }
            lo += L[0]; hi += H[0];
        }
        hi += Math.Pow(16, -10) / 15;
        Console.WriteLine($"sum over s of word mass: between {lo:F10} and {hi:F10}");
        // one-block detours: the class of s lies in an earlier class t exactly when v3(s - t) >= k(t)
        int K(int s) { int k = 1; while (!((k + 2 * s) * log2 < k * log3)) k++; return k; }
        double u = 0; var kept = new List<int>(); int inside = 0;
        for (int s = 1; s <= 300; s++)
        {
            bool covered = false;
            foreach (int t in kept) { int d = s - t, v = 0; while (d % 3 == 0) { d /= 3; v++; } if (v >= K(t)) { covered = true; break; } }
            if (covered) { inside++; continue; }
            kept.Add(s); u += Math.Pow(3, -K(s));
        }
        Console.WriteLine($"one-block detour union: {u:F12} (contained classes {inside})");
    }
}
