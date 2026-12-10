// K701 obstruction search: at which modulus 3^b do the residues C_w (w an (H)-word with a ones) and C_w' (w' = 0u with a ones,
// S(w') <= sigma(a) - 1) stop meeting? For b = 1..8 print R_b = sum_c N_w(c) N_w'(c) / (N_w N_w' / 3^b) (1 = independent; 0 = disjoint),
// and the number of exact size-feasible pairs (S(w') <= S(w) - 1) whose residues agree mod 3^b. Arguments: j k0 amin.
using System;
using System.Collections.Generic;

public static class LagMod
{
    static int J, A, K0; static double[] pw2, ip3; static double SigmaA; const int BMAX = 8; static long[] m3;
    static List<double> wpS = new List<double>(); static List<long> wpC = new List<long>();
    static List<double> wS = new List<double>(); static List<long> wC = new List<long>();
    static void Wp(int k, int r, long c, double S)
    {
        if (r == A) { wpS.Add(S); wpC.Add(c); return; }
        if (J - k < A - r) return;
        double add = 0; for (int q = 1; q <= A - r; q++) add += pw2[k + q - 1] * ip3[r + q];
        if (S + add > SigmaA - 1 + 1e-9) return;
        Wp(k + 1, r + 1, (3 * c + P2(k)) % m3[BMAX], S + pw2[k] * ip3[r + 1]); Wp(k + 1, r, c, S);
    }
    static long P2(int k) { long v = 1; for (int i = 0; i < k; i++) v = v * 2 % m3[BMAX]; return v; }
    static void Hw(int k, int r, long c, double S)
    {
        if (k == J) { if (r == A) { wS.Add(S); wC.Add(c); } return; }
        if (r + (J - k) < A || r > A) return;
        if (r + 1 <= A && Math.Pow(3, r + 1) > Math.Pow(2, k + 1)) Hw(k + 1, r + 1, (3 * c + P2(k)) % m3[BMAX], S + pw2[k] * ip3[r + 1]);
        if (Math.Pow(3, r) > Math.Pow(2, k + 1)) Hw(k + 1, r, c, S);
    }
    public static void Main(string[] args)
    {
        J = int.Parse(args[0]); K0 = int.Parse(args[1]); int amin = int.Parse(args[2]);
        pw2 = new double[64]; ip3 = new double[64]; for (int i = 0; i < 64; i++) { pw2[i] = Math.Pow(2, i); ip3[i] = Math.Pow(3, -i); }
        m3 = new long[BMAX + 1]; m3[0] = 1; for (int b = 1; b <= BMAX; b++) m3[b] = 3 * m3[b - 1];
        double[] num = new double[BMAX + 1], den = new double[BMAX + 1]; long[] feas = new long[BMAX + 1]; long feasAll = 0;
        for (A = amin; A <= J; A++)
        {
            if (Math.Pow(3, A) <= Math.Pow(2, J)) continue;
            SigmaA = 0; for (int r = 1; r <= A; r++) { int t = 0; if (r > 1) { while (Math.Pow(2, t + 1) < Math.Pow(3, r - 1)) t++; } SigmaA += pw2[t] * ip3[r]; }
            wpS.Clear(); wpC.Clear(); wS.Clear(); wC.Clear(); Wp(K0, 0, 0, 0); if (wpS.Count == 0) continue; Hw(0, 0, 0, 0);
            for (int b = 1; b <= BMAX; b++)
            {
                var h1 = new Dictionary<long, double>(); foreach (long c in wC) { long x = c % m3[b]; double v; h1.TryGetValue(x, out v); h1[x] = v + 1; }
                var h2 = new Dictionary<long, double>(); foreach (long c in wpC) { long x = c % m3[b]; double v; h2.TryGetValue(x, out v); h2[x] = v + 1; }
                foreach (var kv in h1) { double v; if (h2.TryGetValue(kv.Key, out v)) num[b] += kv.Value * v; }
                den[b] += (double)wC.Count * wpC.Count / m3[b];
            }
            // exact size-feasible pairs and their agreement mod 3^b (quadratic; only for small lists)
            if ((double)wC.Count * wpC.Count <= 4e8)
                for (int x = 0; x < wC.Count; x++) for (int y = 0; y < wpC.Count; y++)
                    if (wpS[y] <= wS[x] - 1 + 1e-12) { feasAll++; for (int b = 1; b <= BMAX; b++) if ((wC[x] - wpC[y]) % m3[b] == 0) feas[b]++; }
        }
        Console.Write("j=" + J + " k0=" + K0 + ": R_b (b=1..8) =");
        for (int b = 1; b <= BMAX; b++) Console.Write(" " + (den[b] > 0 ? (num[b] / den[b]).ToString("F3") : "-"));
        Console.Write("\n   size-feasible pairs " + feasAll + "; of them agreeing mod 3^b (b=1..8):");
        for (int b = 1; b <= BMAX; b++) Console.Write(" " + feas[b]);
        Console.WriteLine();
    }
}
