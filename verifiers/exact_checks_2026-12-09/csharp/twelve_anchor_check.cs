// G2: anchor errors D_k(4), D_k(7) through depth 22 and the composition D_{k+5}(4) >= 347/512 + (243/512) D_k(7).
// D_0 = 0; D_k(a) = max_d 2^-d [ 1/2 + (3/2) D_{k-1}((2^(d+1) a - 1)/3) ] over d with 3 | 2^(d+1) a - 1; D_k depends only on a mod 3^k.
// Search in doubles with a pruning margin of 1e-9 (upper bound 2^-d (1.5^k - 1)); the value is rounded to a multiple of 2^-(2k+4) and compared with the
// reported exact rational; the attaining word is then replayed in exact BigInteger arithmetic.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class AnchorCheck
{
    static Dictionary<ulong, double>[] memo = new Dictionary<ulong, double>[30];
    static ulong[] p3 = new ulong[30];
    static long states = 0;
    const double NEG = -1e300;

    static ulong Pow2Mod(int e, ulong m) { ulong r = 1 % m; for (int i = 0; i < e; i++) { r = (r * 2) % m; } return r; }

    static double D(int k, ulong res, out int bestD)
    {
        bestD = -1;
        if (k == 0) return 0.0;
        if (res % 3 == 0) return NEG;
        double v;
        if (memo[k].TryGetValue(res, out v)) { bestD = -2; return v; }
        double best = NEG; int bd = -1;
        int d0 = (res % 3 == 1) ? 1 : 0;
        double top = Math.Pow(1.5, k) - 1.0;
        ulong m = p3[k]; ulong p2 = Pow2Mod(d0 + 1, m);
        for (int d = d0; d < 70; d += 2)
        {
            double bound = Math.Pow(0.5, d) * top;
            if (bound < best - 1e-9) break;
            ulong t = (p2 * (res % m)) % m; t = (t + m - 1) % m;       // 2^(d+1) a - 1 mod 3^k, divisible by 3
            ulong x = t / 3;                                            // residue mod 3^(k-1)
            int dummy; double sub = D(k - 1, x, out dummy);
            if (sub > NEG / 2) { double cand = Math.Pow(0.5, d) * (0.5 + 1.5 * sub); if (cand > best) { best = cand; bd = d; } }
            p2 = (p2 * 4) % m;
        }
        memo[k][res] = best; states++; bestD = bd;
        return best;
    }

    // exact replay of the maximising word from the anchor a (an actual integer), depth k: returns numerator over 2^s as BigInteger pair
    static void Replay(int k, BigInteger a, out BigInteger num, out int den2)
    {
        // returns D as num / 2^den2 following the double-found best d at each level
        if (k == 0) { num = 0; den2 = 0; return; }
        ulong res = (ulong)(a % p3[k]); int bd; D(k, res, out bd);
        // bd is -2 when memoised: recompute the best d by scanning
        double best = NEG; int bdd = -1;
        int d0 = (res % 3 == 1) ? 1 : 0; ulong m = p3[k]; ulong p2 = Pow2Mod(d0 + 1, m);
        for (int d = d0; d < 70; d += 2)
        {
            ulong t = (p2 * (res % m)) % m; t = (t + m - 1) % m; ulong x = t / 3; int dm; double sub = D(k - 1, x, out dm);
            if (sub > NEG / 2) { double cand = Math.Pow(0.5, d) * (0.5 + 1.5 * sub); if (cand > best + 1e-13) { best = cand; bdd = d; } }
            p2 = (p2 * 4) % m;
            if (Math.Pow(0.5, d) * (Math.Pow(1.5, k) - 1.0) < best - 1e-9) break;
        }
        BigInteger xv = (BigInteger.Pow(2, bdd + 1) * a - 1) / 3;
        BigInteger sn; int sd; Replay(k - 1, xv, out sn, out sd);
        // D = 2^-d [1/2 + 3/2 * sn/2^sd] = (2^sd + 3 sn) / 2^(sd + 1 + d)
        num = BigInteger.Pow(2, sd) + 3 * sn; den2 = sd + 1 + bdd;
    }

    static string Reduce(BigInteger n, int e) { while (e > 0 && n.IsEven) { n >>= 1; e--; } return n + "/" + BigInteger.Pow(2, e); }

    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        p3[0] = 1; for (int i = 1; i < 30; i++) p3[i] = p3[i - 1] * 3;
        for (int i = 0; i < 30; i++) memo[i] = new Dictionary<ulong, double>();
        string[] c4 = { "", "1/4","5/8","53/128","133/256","347/512","1631/2048","23909/32768","97823/131072","202207/262144","828511/1048576","13079029/16777216","26335205/33554432","53201851/67108864","846446647/1073741824","3390569557/4294967296","13576627135/17179869184","13576627135/17179869184","54435648703/68719476736","109258717895/137438953472","438197133047/549755813888","1756275316589/2199023255552","7035561619559/8796093022208" };
        string[] c7 = { "", "1/4","7/64","37/256","101/512","485/2048","7031/32768","14791/65536","31769/131072","488621/2097152","1974167/8388608","7955717/33554432","7955717/33554432","32354309/134217728","66302941/268435456","269994733/1073741824","1094327839/4294967296","4420358077/17179869184","70338308743/274877906944","70338308743/274877906944","141838878953/549755813888","570842300213/2199023255552","2293829554055/8796093022208" };
        string[] r4 = new string[23], r7 = new string[23]; double[] v4 = new double[23], v7 = new double[23]; int bad = 0;
        for (int k = 1; k <= 22; k++)
        {
            for (int w = 0; w < 2; w++)
            {
                ulong a = w == 0 ? 4UL : 7UL; int bd; double v = D(k, a % p3[k], out bd);
                double scaled = v * Math.Pow(2, 2 * k + 4); double rn = Math.Round(scaled);
                if (Math.Abs(scaled - rn) > 1e-3) { sb.Append("non-dyadic at k=" + k + " a=" + a + "\n"); bad++; }
                BigInteger en; int ed; Replay(k, new BigInteger(a), out en, out ed);
                string ex = Reduce(en, ed);
                string rd = Reduce(new BigInteger(rn), 2 * k + 4);
                if (ex != rd) { sb.Append("replay differs k=" + k + " a=" + a + " exact " + ex + " float " + rd + "\n"); bad++; }
                string claim = w == 0 ? c4[k] : c7[k];
                if (ex != claim) { sb.Append("DIFFERENT from reported k=" + k + " a=" + a + " mine " + ex + " reported " + claim + "\n"); bad++; }
                if (w == 0) { r4[k] = ex; v4[k] = v; } else { r7[k] = ex; v7[k] = v; }
            }
        }
        sb.Append("memo states " + states + "; tables compared with the reported values: mismatches " + bad + "\n");
        for (int k = 1; k <= 22; k++) sb.Append(k + " " + r4[k] + " " + r7[k] + " " + v4[k].ToString("F9", System.Globalization.CultureInfo.InvariantCulture) + " " + v7[k].ToString("F9", System.Globalization.CultureInfo.InvariantCulture) + "\n");
        // composition: D_{k+5}(4) >= 347/512 + 243/512 D_k(7), equality check in exact arithmetic (all fractions with denominator 2^(2k+...))
        int eq = 0, strict = 0, viol = 0;
        for (int k = 1; k <= 17; k++)
        {
            string[] p = r7[k].Split('/'); BigInteger n7 = BigInteger.Parse(p[0]), d7 = BigInteger.Parse(p[1]);
            string[] q = r4[k + 5].Split('/'); BigInteger n4 = BigInteger.Parse(q[0]), d4 = BigInteger.Parse(q[1]);
            // rhs = 347/512 + 243 n7 / (512 d7)
            BigInteger rn = 347 * d7 + 243 * n7, rd = 512 * d7;
            BigInteger l = n4 * rd, r = rn * d4;
            if (l == r) eq++; else if (l > r) strict++; else viol++;
        }
        sb.Append("composition k=1..17: equality " + eq + ", strict inequality " + strict + ", violated " + viol + "\n");
        // the fixed path 7 -> 11 -> 17 -> 26 -> 13 -> 20 -> 10 -> 5 -> 8 -> 4
        long[] path = { 7, 11, 17, 26, 13, 20, 10, 5, 8, 4 }; int qq = 0, ell = 0; bool ok = true;
        for (int i = 0; i + 1 < path.Length; i++) { long x = path[i]; ell++; if ((x & 1) == 1) { qq++; if ((3 * x + 1) / 2 != path[i + 1]) ok = false; } else if (x / 2 != path[i + 1]) ok = false; }
        sb.Append("path valid " + ok + ", odd inputs q=" + qq + ", steps l=" + ell + ", delta = 4 - 7*3^q/2^l = " + (BigInteger.Pow(2, ell) * 4 - 7 * BigInteger.Pow(3, qq)) + "/" + BigInteger.Pow(2, ell) + ", correction product 4/(7*243/512) = 2048/1701\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}
