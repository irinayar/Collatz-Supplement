// Check of ChatGPT's cylinder-Fourier and growth-complexity results (2026-12-07):
// E_{r,A} = odd residues mod Q = 2^{A+1} whose first r odd-map valuations sum to A (each of the r valuations exact, last one exact):
// |E| = C(A-1, r-1); Parseval sum_k |S(k)|^2 = Q |E|; S(k + Q/2) = -S(k). Also P(A <= alpha r) for iid geometric(1/2) valuations
// against the Chernoff-type bound 2^{-r(alpha - alpha H(1/alpha))}, and the exponent alpha log2 alpha - (alpha-1) log2(alpha-1) at alpha = log2 3.
using System;
using System.Numerics;
using System.Collections.Generic;

public static class CylFourier
{
    static double H(double p) { return (p <= 0 || p >= 1) ? 0 : -p * Math.Log(p, 2) - (1 - p) * Math.Log(1 - p, 2); }
    public static void Main()
    {
        int okCount = 0, bad = 0, okPars = 0, okAnti = 0;
        for (int A = 1; A <= 14; A++) for (int r = 1; r <= A; r++)
        {
            long Q = 1L << (A + 1); var E = new List<long>();
            for (long x = 1; x < Q; x += 2) { BigInteger y = x; int sum = 0, steps = 0; bool exact = true; while (steps < r) { BigInteger t = 3 * y + 1; int v = 0; while (t.IsEven) { t /= 2; v++; } sum += v; steps++; y = t; if (sum > A) { exact = false; break; } } if (exact && sum == A) { // exactness of the last valuation requires the residue mod 2^{A+1}: check all lifts agree
                    bool allLifts = true; for (int lift = 1; lift < 3 && allLifts; lift++) { BigInteger z = x + lift * Q; int s2 = 0; for (int i = 0; i < r; i++) { BigInteger t = 3 * z + 1; int v = 0; while (t.IsEven) { t /= 2; v++; } s2 += v; z = t; } if (s2 != A) allLifts = false; }
                    if (allLifts) E.Add(x); } }
            BigInteger expect = 1; for (int i = 0; i < r - 1; i++) expect = expect * (A - 1 - i) / (i + 1);
            if (E.Count == (long)expect) okCount++; else bad++;
            if (A <= 10)
            {
                double pars = 0; bool anti = true;
                for (long k = 0; k < Q; k++) { double re = 0, im = 0; foreach (long x in E) { double ang = 2 * Math.PI * k * x / Q; re += Math.Cos(ang); im += Math.Sin(ang); } pars += re * re + im * im;
                    if (k < Q / 2) { double re2 = 0, im2 = 0; foreach (long x in E) { double ang = 2 * Math.PI * (k + Q / 2) * x / Q; re2 += Math.Cos(ang); im2 += Math.Sin(ang); } if (Math.Abs(re2 + re) > 1e-6 || Math.Abs(im2 + im) > 1e-6) anti = false; } }
                if (Math.Abs(pars - (double)Q * E.Count) < 1e-3 * Q * Math.Max(1, E.Count)) okPars++; if (anti) okAnti++;
            }
        }
        Console.WriteLine("|E_{r,A}| = C(A-1,r-1): " + okCount + " hold, " + bad + " fail (A<=14); Parseval holds in " + okPars + ", antisymmetry in " + okAnti + " cases (A<=10)");
        // Chernoff check: exact P(A <= alpha r) by convolution of geometric(1/2)
        foreach (int r in new int[] { 10, 20, 40 }) foreach (double alpha in new double[] { 1.0, 1.3, Math.Log(3, 2), 1.8 })
        {
            int N = (int)Math.Floor(alpha * r); double[] dist = new double[N + 1]; dist[0] = 1; for (int i = 0; i < r; i++) { double[] nd = new double[N + 1]; for (int s = 0; s <= N; s++) if (dist[s] > 0) for (int a = 1; s + a <= N; a++) nd[s + a] += dist[s] * Math.Pow(2, -a); dist = nd; }
            double P = 0; foreach (double d in dist) P += d; double bound = Math.Pow(2, -r * (alpha - alpha * H(1 / alpha)));
            Console.WriteLine("  r=" + r + " alpha=" + alpha.ToString("F4") + ": P=" + P.ToString("E3") + " bound=" + bound.ToString("E3") + (P <= bound * (1 + 1e-9) ? " ok" : " VIOLATED"));
        }
        double al = Math.Log(3, 2); Console.WriteLine("exponent at alpha=log2 3: " + (al * Math.Log(al, 2) - (al - 1) * Math.Log(al - 1, 2)).ToString("F6"));
    }
}
