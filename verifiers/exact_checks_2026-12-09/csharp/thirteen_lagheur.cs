// K701 heuristic: expected number of coincidences C_w = C_w' (mod 3^a) under a random model.
// For each depth j, lag k0 and odd count a with 3^a > 2^j: P(j,a) = number of pairs (w, w') with w an (H)-word with a ones,
// w' = 0^{k0}u with a ones and S(w') <= S(w) - 1 (the only pairs which could give a failure). If C mod 3^a were uniform and
// independent, the expected number of failures would be E_j = sum_a P(j,a) / 3^a. Arguments: Jmin Jmax k0 amin.
using System;
using System.Collections.Generic;

public static class LagHeur
{
    static int J, A, K0; static double[] pw2, ip3; static double SigmaA; static List<double> Sw = new List<double>(); static double[] SS; static double pairs;
    static void Wp(int k, int r, double S)
    {
        if (r == A) { Sw.Add(S); return; }
        if (J - k < A - r) return;
        double add = 0; for (int q = 1; q <= A - r; q++) add += pw2[k + q - 1] * ip3[r + q];
        if (S + add > SigmaA - 1 + 1e-9) return;
        Wp(k + 1, r + 1, S + pw2[k] * ip3[r + 1]); Wp(k + 1, r, S);
    }
    static int Count(double x) { int lo = 0, hi = SS.Length; while (lo < hi) { int mid = (lo + hi) >> 1; if (SS[mid] <= x) lo = mid + 1; else hi = mid; } return lo; }
    static void Hw(int k, int r, double S)
    {
        if (k == J) { if (r == A) pairs += Count(S - 1 + 1e-12); return; }
        if (r + (J - k) < A || r > A) return;
        if (r + 1 <= A && Math.Pow(3, r + 1) > Math.Pow(2, k + 1)) Hw(k + 1, r + 1, S + pw2[k] * ip3[r + 1]);
        if (Math.Pow(3, r) > Math.Pow(2, k + 1)) Hw(k + 1, r, S);
    }
    public static void Main(string[] args)
    {
        int Jmin = int.Parse(args[0]), Jmax = int.Parse(args[1]); K0 = int.Parse(args[2]); int amin = int.Parse(args[3]);
        pw2 = new double[64]; ip3 = new double[64]; for (int i = 0; i < 64; i++) { pw2[i] = Math.Pow(2, i); ip3[i] = Math.Pow(3, -i); }
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (J = Jmin; J <= Jmax; J++)
        {
            double E = 0, P = 0; int amax = 0; double emax = 0;
            for (A = amin; A <= J; A++)
            {
                if (Math.Pow(3, A) <= Math.Pow(2, J)) continue;
                SigmaA = 0; for (int r = 1; r <= A; r++) { int t = 0; if (r > 1) { while (Math.Pow(2, t + 1) < Math.Pow(3, r - 1)) t++; } SigmaA += pw2[t] * ip3[r]; }
                Sw.Clear(); Wp(K0, 0, 0); if (Sw.Count == 0) continue;
                SS = Sw.ToArray(); Array.Sort(SS); pairs = 0; Hw(0, 0, 0);
                double e = pairs * ip3[A]; E += e; P += pairs; if (e > emax) { emax = e; amax = A; }
            }
            Console.WriteLine("j=" + J + " k0=" + K0 + ": candidate pairs " + P.ToString("E3") + ", expected coincidences E_j=" + E.ToString("E3") + " (largest share from a=" + amax + ")  [" + (int)sw.Elapsed.TotalSeconds + " s]");
            if (sw.Elapsed.TotalSeconds > 150) { Console.WriteLine("time limit"); break; }
        }
    }
}
