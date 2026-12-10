// K179/K180: backward residue trees of pair words and macro words; minima, maxima, residues mod 4, fee inequalities.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Trees179
{
    static void Word(int[] e, out BigInteger A, out BigInteger B, out BigInteger D)
    {
        B = 0; int E = 0; for (int i = 0; i < e.Length; i++) { B = 3 * B + (BigInteger.One << E); E += e[i]; }
        A = BigInteger.Pow(3, e.Length); D = BigInteger.One << E;
    }
    static int[] Cat(params int[][] w) { List<int> l = new List<int>(); foreach (int[] x in w) l.AddRange(x); return l.ToArray(); }
    static BigInteger Inv(BigInteger a, BigInteger m)
    {
        BigInteger g = m, x = 0, y = 1, aa = a % m, t;
        BigInteger r0 = m, r1 = aa, s0 = 0, s1 = 1;
        while (!r1.IsZero) { BigInteger q = r0 / r1; t = r0 - q * r1; r0 = r1; r1 = t; t = s0 - q * s1; s0 = s1; s1 = t; }
        return ((s0 % m) + m) % m;
    }
    static BigInteger mn, mx; static long leaves; static bool all3; static BigInteger[] Ainv; static BigInteger[] mod; static BigInteger Dd; static BigInteger[] Bs; static int depthMax;
    static void Dfs(int j, BigInteger r)
    {
        if (j > depthMax) { leaves++; if (r % 4 != 3) all3 = false; if (leaves == 1 || r < mn) mn = r; if (leaves == 1 || r > mx) mx = r; return; }
        foreach (BigInteger B in Bs)
        {
            BigInteger rn = (((Dd * r - B) % mod[j]) * Ainv[j]) % mod[j]; if (rn.Sign < 0) rn += mod[j];
            Dfs(j + 1, rn);
        }
    }
    static string Tree(int[][] words, int depth, string name)
    {
        BigInteger A = 0, D = 0; Bs = new BigInteger[words.Length];
        for (int i = 0; i < words.Length; i++) { BigInteger a, b, d; Word(words[i], out a, out b, out d); A = a; D = d; Bs[i] = b; }
        Dd = D; depthMax = depth; mod = new BigInteger[depth + 2]; Ainv = new BigInteger[depth + 2];
        for (int j = 1; j <= depth; j++) { mod[j] = 2 * BigInteger.Pow(D, j); Ainv[j] = Inv(A, mod[j]); }
        leaves = 0; all3 = true; mn = 0; mx = 0; Dfs(1, 1);
        return name + ": A=" + A + " D=" + D + " B=" + string.Join(",", Bs) + " leaves " + leaves + " all 3 mod 4: " + all3 + "\n  min " + mn + "\n  max " + mx + "\n";
    }
    public static string Run()
    {
        int[] A2 = { 1, 2, 1, 2, 2 }, A3 = { 1, 2, 1, 2, 1, 2, 2 };
        StringBuilder sb = new StringBuilder();
        int[][] pairs = { Cat(A2, A3), Cat(A3, A2) };
        string t1 = Tree(pairs, 15, "pairs depth 15"); sb.Append(t1); BigInteger m2 = mn;
        int[][] macros = { Cat(A2, A2, A3, A3), Cat(A2, A3, A2, A3), Cat(A2, A3, A3, A2), Cat(A3, A2, A2, A3), Cat(A3, A2, A3, A2), Cat(A3, A3, A2, A2) };
        string t2 = Tree(macros, 8, "macros depth 8"); sb.Append(t2); BigInteger m8 = mn;
        BigInteger lhs2 = 168 * m2, rhs2num = 1669158 * (4 * (BigInteger.Pow(2, 256) - 1) + 1); sb.Append("fee K2: 168*m2*7153 >= 1669158*(4(2^256-1)+1): " + (lhs2 * 7153 >= rhs2num) + "\n");
        BigInteger lhs8 = 168 * m8, rhs8num = BigInteger.Parse("1814421282246") * (4 * (BigInteger.Pow(2, 272) - 1) + 1); sb.Append("fee K4: 168*m8*7551629537 >= 1814421282246*(4(2^272-1)+1): " + (lhs8 * 7551629537 >= rhs8num) + "\n");
        return sb.ToString();
    }
}