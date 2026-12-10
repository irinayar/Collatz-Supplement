// Backward search on all 5184 progressions: origins A + Q*w (0 < Q <= 81B, 0 < A < smallest member) with a
// forward word of length 15..s+9 reaching the source state at step s = 11..20, for all w.
using System;
using System.Collections.Generic;
using System.Numerics;

public static class Step39Inv
{
    static BigInteger S; static BigInteger[] thr; static BigInteger n0; static long nodes, found; static int[,] H; static bool bridge; static long outside;
    static void Dfs(BigInteger A, BigInteger Q, int depth, int s)
    {
        nodes++;
        if (depth >= 15 && Q <= S && A.Sign > 0 && A < n0) { found++; H[s, depth]++; if (!bridge) outside++; }
        int lmax = s + 9;
        if (depth == lmax) return;
        int rem = lmax - depth - 1;
        // inverse even step
        BigInteger q2 = Q << 1;
        if (q2 <= thr[rem]) Dfs(A << 1, q2, depth + 1, s);
        // inverse odd step, valid for all w
        if ((Q % 3).IsZero)
        {
            BigInteger num = (A << 1) - 1;
            if ((num % 3).IsZero) { BigInteger q3 = q2 / 3; if (q3 <= thr[rem]) Dfs(num / 3, q3, depth + 1, s); }
        }
    }
    public static string Run()
    {
        BigInteger R = BigInteger.Parse("1306224645636967"), M = BigInteger.Parse("324259173170675712");
        BigInteger B = M << 37, two31 = BigInteger.One << 31; S = 81 * B;
        thr = new BigInteger[40]; for (int r = 0; r < 40; r++) thr[r] = (S * BigInteger.Pow(3, r)) >> r;
        H = new int[21, 40]; nodes = 0; found = 0; outside = 0;
        for (int j = 0; j < 64; j++)
        {
            BigInteger N = R + M * (100663434 + two31 * j);
            BigInteger x = N, y = B; BigInteger[] xs = new BigInteger[21], ys = new BigInteger[21];
            for (int s = 1; s <= 20; s++) { if (x.IsEven) { x >>= 1; y >>= 1; } else { x = (3 * x + 1) >> 1; y = (3 * y) >> 1; } xs[s] = x; ys[s] = y; }
            for (int b = 0; b < 81; b++)
            {
                n0 = N + B * b; bridge = b == (((75 - 19 * j) % 81) + 81) % 81;
                for (int s = 11; s <= 20; s++) Dfs(xs[s] + ys[s] * b, ys[s] * 81, 0, s);
            }
        }
        string hist = "";
        for (int s = 11; s <= 20; s++) for (int l = 15; l <= s + 9; l++) if (H[s, l] > 0) hist += " (" + s + "," + l + "):" + H[s, l];
        return "nodes " + nodes + ", meetings " + found + ", outside bridge atoms " + outside + "\n" + hist;
    }
}
