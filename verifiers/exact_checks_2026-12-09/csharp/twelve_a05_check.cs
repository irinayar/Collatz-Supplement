// A05: grouped-image bound V (and the raw bound V0) against the actual number of distinct images above Y of the b-th odd successors of the odd starts n in [l,t], 3 not dividing n.
// A06: set identities of the common cover and their monotonicity (random finite sets).
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class A05
{
    static BigInteger Binom(int n, int k) { if (k < 0 || n < 0 || k > n) return 0; BigInteger r = 1; for (int i = 1; i <= k; i++) r = r * (n - k + i) / i; return r; }
    static BigInteger H(int k, BigInteger N) { BigInteger r = N % 3; return k * (N / 3) + (r < k ? r : k); }
    static BigInteger CeilDiv(BigInteger a, BigInteger b) { BigInteger rem; BigInteger q = BigInteger.DivRem(a, b, out rem); if (rem.Sign != 0 && ((a.Sign > 0) == (b.Sign > 0))) q += 1; return q; }
    static BigInteger CMax(int s, int b) { return BigInteger.Pow(3, b - 1) + (BigInteger.One << (s - b + 1)) * (BigInteger.Pow(3, b - 1) - BigInteger.Pow(2, b - 1)); }

    // compositions of r into p positive parts: constants c_P = sum_{j<p} 3^(p-1-j) 2^(s_j), s_j partial sums before part j
    static void Comps(int p, int r, List<BigInteger> consts)
    {
        int[] parts = new int[p];
        Rec(0, p, r, parts, consts);
    }
    static void Rec(int i, int p, int left, int[] parts, List<BigInteger> consts)
    {
        if (i == p - 1) { if (left < 1) return; parts[i] = left; BigInteger c = 0; int s = 0; for (int j = 0; j < p; j++) { c += BigInteger.Pow(3, p - 1 - j) * (BigInteger.One << s); s += parts[j]; } consts.Add(c); return; }
        for (int a = 1; a <= left - (p - 1 - i); a++) { parts[i] = a; Rec(i + 1, p, left - a, parts, consts); }
    }

    static BigInteger Bound(int b, long l, long t, long Y, int p, int R, bool grouped)
    {
        BigInteger Delta = BigInteger.Pow(2, b - 1) * (Y + 2) - BigInteger.Pow(3, b - 1);
        int S; if (Delta.Sign > 0) { S = b; BigInteger rhs = BigInteger.Pow(2, b - 1) * BigInteger.Pow(3, b - 1) * (3 * t + 1); while ((BigInteger.One << (S + 1)) * Delta <= rhs) S++; } else S = 60;
        BigInteger V0 = 0, sub = 0;
        for (int s = b; s <= S; s++)
        {
            BigInteger Ms = BigInteger.One << (s + 1);
            BigInteger ls = BigInteger.Max(l, CeilDiv((BigInteger.One << s) * (Y + 1) - CMax(s, b), BigInteger.Pow(3, b)));
            BigInteger W = t - ls + 1; if (W <= 0) continue; BigInteger Ns = CeilDiv(W, Ms);
            V0 += Binom(s - 1, b - 1) * H(2, Ns);
            if (!grouped || b == 1) continue;
            for (int r = p; r <= R; r++)
            {
                if (s - r < b - p) continue;
                List<BigInteger> consts = new List<BigInteger>(); Comps(p, r, consts);
                Dictionary<BigInteger, List<BigInteger>> groups = new Dictionary<BigInteger, List<BigInteger>>(); BigInteger m3 = BigInteger.Pow(3, p);
                foreach (BigInteger c in consts) { BigInteger key = ((c % m3) + m3) % m3; if (!groups.ContainsKey(key)) groups[key] = new List<BigInteger>(); groups[key].Add(c); }
                foreach (var g in groups.Values)
                {
                    BigInteger c0 = g[0]; foreach (BigInteger c in g) if (c < c0) c0 = c; BigInteger D = 0; bool all3 = true; foreach (BigInteger c in g) { BigInteger d = (c - c0) / m3; if (d > D) D = d; if (d % 3 != 0) all3 = false; }
                    int k = all3 ? 2 : 3; BigInteger mm = g.Count; BigInteger raw = mm * H(2, Ns); BigInteger alt = H(k, CeilDiv(W + D, Ms)); BigInteger mn = BigInteger.Min(raw, alt);
                    sub += Binom(s - r - 1, b - p - 1) * (raw - mn);
                }
            }
        }
        return grouped ? V0 - sub : V0;
    }

    static long Actual(int b, long l, long t, long Y)
    {
        HashSet<BigInteger> imgs = new HashSet<BigInteger>();
        for (long n = l; n <= t; n++)
        {
            if ((n & 1) == 0 || n % 3 == 0) continue; BigInteger x = n;
            for (int i = 0; i < b; i++) { BigInteger y = 3 * x + 1; while (y.IsEven) y >>= 1; x = y; }
            if (x > Y) imgs.Add(x);
        }
        return imgs.Count;
    }

    public static string Run()
    {
        StringBuilder sb = new StringBuilder(); int ok = 0, bad = 0, strictG = 0, strictR = 0;
        foreach (int b in new int[] { 4, 5, 6 }) foreach (long t in new long[] { 1024, 2048, 4096 }) foreach (long Y in new long[] { t / 2, t / 4 })
        foreach (long l in new long[] { 1, t / 8 })
        {
            long act = Actual(b, l, t, Y); BigInteger v0 = Bound(b, l, t, Y, 2, 8, false); BigInteger v = Bound(b, l, t, Y, 2, 8, true);
            bool good = act <= v && v <= v0; if (good) ok++; else bad++; if (v < v0) strictG++; if (act < v) strictR++;
            if (!good || (b == 5 && t == 2048 && l == 1)) sb.Append("b=" + b + " t=" + t + " Y=" + Y + " l=" + l + ": actual " + act + ", grouped V " + v + ", raw V0 " + v0 + (good ? "" : "   VIOLATION") + "\n");
        }
        sb.Append("A05 controls (b=4,5,6; t=1024,2048,4096; Y=t/2,t/4; l=1,t/8; p=2, R=8): " + ok + " with actual <= V <= V0, " + bad + " violations; V strictly below V0 in " + strictG + "; actual strictly below V in " + strictR + " of " + (ok + bad) + "\n");
        foreach (int pp in new int[] { 2, 3 }) foreach (int RR in new int[] { 8, 12, 16 }) { int okq = 0, badq = 0, sg = 0; foreach (int b in new int[] { 4, 5, 6 }) foreach (long t in new long[] { 1024, 4096 }) foreach (long Y in new long[] { t / 2, t / 4 }) { if (pp >= b) continue; long act = Actual(b, 1, t, Y); BigInteger v0 = Bound(b, 1, t, Y, pp, RR, false); BigInteger v = Bound(b, 1, t, Y, pp, RR, true); if (act <= v && v <= v0) okq++; else badq++; if (v < v0) sg++; } sb.Append("grouping p=" + pp + ", R=" + RR + ": valid " + okq + ", violations " + badq + ", V < V0 in " + sg + "\n"); }
        // A06: random finite sets
        Random rnd = new Random(606); int okS = 0, badS = 0, monoBad = 0;
        for (int it = 0; it < 20000; it++)
        {
            int U = 12 + rnd.Next(20); bool[] R0 = new bool[U], S0 = new bool[U], M = new bool[U];
            for (int i = 0; i < U; i++) { R0[i] = rnd.Next(2) == 0; S0[i] = R0[i] && rnd.Next(2) == 0; M[i] = rnd.Next(3) == 0; }
            int a = rnd.Next(8);
            int nS0 = 0, nS0M = 0, nRS0 = 0, nRS0M = 0, nR0 = 0;
            for (int i = 0; i < U; i++) { if (S0[i]) { nS0++; if (M[i]) nS0M++; } if (R0[i]) nR0++; if (R0[i] && !S0[i]) { nRS0++; if (M[i]) nRS0M++; } }
            int nS = 0, nRS = 0, nRuS = 0; for (int i = 0; i < U; i++) { bool inR = R0[i] && !M[i], inS = S0[i] && !M[i]; if (inS) nS++; if (inR && !inS) nRS++; if (inR || inS) nRuS++; }
            bool id1 = nS == nS0 - nS0M, id2 = nRS == nRS0 - nRS0M; int lhs = nS + Math.Min(a, nRS), rhs = Math.Min(nRuS, nS + a);
            if (id1 && id2 && lhs == rhs) okS++; else badS++;
            // monotonicity: enlarging both covers by a random extra set cannot decrease the joint term
            bool[] R1 = (bool[])R0.Clone(), S1 = (bool[])S0.Clone(); for (int i = 0; i < U; i++) if (rnd.Next(4) == 0) { R1[i] = true; if (rnd.Next(2) == 0) S1[i] = true; } for (int i = 0; i < U; i++) if (S1[i]) R1[i] = true;
            int s1 = 0, rs1 = 0; for (int i = 0; i < U; i++) { bool inR = R1[i] && !M[i], inS = S1[i] && !M[i]; if (inS) s1++; if (inR && !inS) rs1++; }
            // R1 contains R0 and S1 contains S0, but R1 minus S1 may shrink; the joint term min(|R u S|, |S| + a) is what is monotone
            int ruS1 = 0; for (int i = 0; i < U; i++) if ((R1[i] && !M[i]) || (S1[i] && !M[i])) ruS1++;
            if (Math.Min(ruS1, s1 + a) < rhs) monoBad++;
        }
        sb.Append("A06 identities on 20000 random finite sets: " + okS + " exact, " + badS + " failures; enlarged covers lowering min(|R u S|, |S|+a): " + monoBad + "\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}
