// Argument "test": drops (H) and the 3^a>2^j filter and the sigma bound, to confirm that the search finds known failures (s=99, j=8, lag 2).
// K701 extension (sorted-array version, no table cap): same search as thirteen_lagsearch.cs.txt, partner words stored in sorted arrays, one odd count at a time; arguments Jmin Jmax k0 amin.
// K700 open case, exact word search. A counterexample to the lemma at lag k0 and depth j exists iff there are
//  w  : a parity word of length j with a ones satisfying (H) 3^{a_k} > 2^k for 1<=k<=j (then it starts with 1,1), and
//  w' : a word 0^{k0} u of length j with a ones,
// with C_w - C_w' = 3^a * delta, delta >= 1, where C = sum_r 3^{a-r} 2^{t_r}. (Then s = rho(w) + 2^j v and m1 = s + delta = 2^{k0} m0 realise it.)
// Equivalently S(w) - S(w') is a positive integer, S = C / 3^a. Search: all w' with S(w') <= sigma(a) - 1 (pruned DFS) stored by C mod 3^a;
// all (H)-words w looked up. Exact verification with BigInteger for every hit.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class LagSearch2
{
    static int J, A, K0; static long P3; static double[] pw2, ip3; static double SigmaA;
    static Dictionary<long, long> best = new Dictionary<long, long>(); static Dictionary<long, double> bestS = new Dictionary<long, double>();
    static bool test = false; static bool fill = false; static long nW = 0; static long[] RK, RB; static double[] RS; static long hits = 0, hWords = 0, wpCount = 0; static StringBuilder log = new StringBuilder(); static int shown = 0; static bool overflow = false;
    static void Wp(int k, int r, long c, double S, long bits)
    {
        if (overflow) return;
        if (r == A) { if (fill) { RK[nW] = c; RS[nW] = S; RB[nW] = bits; } nW++; wpCount++; return; }
        if (J - k < A - r) return;
        // minimal completion: remaining ones at k, k+1, ...
        double add = 0; for (int q = 1; q <= A - r; q++) add += pw2[k + q - 1] * ip3[r + q];
        if (S + add > SigmaA - 1 + 1e-9) return;
        Wp(k + 1, r + 1, (3 * c + p2mod[k]) % P3, S + pw2[k] * ip3[r + 1], bits | (1L << k));
        Wp(k + 1, r, c, S, bits);
    }
    static long[] p2mod;
    static void Hw(int k, int r, long c, double S, long bits)
    {
        if (k == J) { if (r != A) return; hWords++; int pos = Array.BinarySearch(RK, 0, (int)nW, c); if (pos >= 0) { while (pos > 0 && RK[pos - 1] == c) pos--; double sp = RS[pos]; long bb = RB[pos]; for (int q = pos; q < nW && RK[q] == c; q++) if (RS[q] < sp) { sp = RS[q]; bb = RB[q]; } if (S - sp > 0.5 && Verify(bits, bb)) { hits++; if (shown < 5) { shown++; log.Append("  hit j=" + J + " a=" + A + " k0=" + K0 + " w=" + Bits(bits) + " w'=" + Bits(bb) + " delta=" + Math.Round(S - sp) + "\n"); } } } return; }
        if (r + (J - k) < A) return; if (r > A) return;
        // next letter 1
        if (r + 1 <= A) { int r1 = r + 1; if (test || Math.Pow(3, r1) > Math.Pow(2, k + 1)) Hw(k + 1, r1, (3 * c + p2mod[k]) % P3, S + pw2[k] * ip3[r1], bits | (1L << k)); }
        // next letter 0
        if (test || Math.Pow(3, r) > Math.Pow(2, k + 1)) Hw(k + 1, r, c, S, bits);
    }
    static string Bits(long b) { var sb = new StringBuilder(); for (int k = 0; k < J; k++) sb.Append(((b >> k) & 1) == 1 ? '1' : '0'); return sb.ToString(); }
    static BigInteger C(long bits) { BigInteger c = 0; for (int k = 0; k < J; k++) if (((bits >> k) & 1) == 1) c = 3 * c + BigInteger.Pow(2, k); return c; }
    static bool Verify(long w, long wp)
    {
        BigInteger d = C(w) - C(wp), p = BigInteger.Pow(3, A);
        return d > 0 && d % p == 0;
    }
    public static void Main(string[] args)
    {
        int Jmax = int.Parse(args[0]); K0 = int.Parse(args[1]); int amin = int.Parse(args[2]);
        pw2 = new double[64]; ip3 = new double[64]; for (int i = 0; i < 64; i++) { pw2[i] = Math.Pow(2, i); ip3[i] = Math.Pow(3, -i); }
        var sw = System.Diagnostics.Stopwatch.StartNew();
        int Jmin = int.Parse(args[3]); test = args.Length > 4 && args[4] == "test"; for (J = Jmin; J <= Jmax; J++)
        {
            long jh = 0, jw = 0, jhits = 0; string note = "";
            for (A = amin; A <= J; A++)
            {
                if (!test && Math.Pow(3, A) <= Math.Pow(2, J)) continue;
                P3 = (long)BigInteger.Pow(3, A); p2mod = new long[J]; for (int k = 0; k < J; k++) p2mod[k] = (long)(BigInteger.Pow(2, k) % P3);
                SigmaA = 0; if (test) SigmaA = 3 * A; else for (int r = 1; r <= A; r++) { int t = 0; if (r > 1) { while (Math.Pow(2, t + 1) < Math.Pow(3, r - 1)) t++; } SigmaA += pw2[t] * ip3[r]; }
                wpCount = 0; hWords = 0; hits = 0; overflow = false;
                fill = false; nW = 0; Wp(K0, 0, 0, 0, 0); if (nW == 0) continue; if (nW > 40000000) { note += " toolarge(a=" + A + ")"; continue; }
                RK = new long[nW]; RS = new double[nW]; RB = new long[nW]; long n1 = nW; fill = true; nW = 0; wpCount = 0; Wp(K0, 0, 0, 0, 0);
                long[] idx = new long[nW]; for (long q = 0; q < nW; q++) idx[q] = q; long[] keys2 = (long[])RK.Clone(); Array.Sort(keys2, idx); double[] S2 = new double[nW]; long[] B2 = new long[nW]; for (long q = 0; q < nW; q++) { S2[q] = RS[idx[q]]; B2[q] = RB[idx[q]]; } RK = keys2; RS = S2; RB = B2; idx = null; GC.Collect();
                Hw(0, 0, 0, 0, 0);
                jh += hWords; jw += wpCount; jhits += hits;
            }
            Console.WriteLine("j=" + J + " k0=" + K0 + ": partner words w' with S(w')<=sigma(a)-1: " + jw + ", (H)-words checked against them: " + jh + ", counterexamples: " + jhits + note + "  [" + (int)sw.Elapsed.TotalSeconds + " s]");
            RK = null; RS = null; RB = null; GC.Collect(); if (sw.Elapsed.TotalSeconds > 200) { Console.WriteLine("time limit"); break; }
        }
        Console.Write(log.ToString());
    }
}
