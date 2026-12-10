// Checks of ChatGPT 14:51 (certified mass, height lemma, interval bound) and the actual union of first-step cylinders.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    static int bad = 0;
    static void Check(string name, bool ok, string info = "") { if (!ok) bad++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name} {info}"); }
    static BigInteger T(BigInteger x) => x.IsEven ? x / 2 : (3 * x + 1) / 2;
    static string Dec(BigInteger n, BigInteger d, int dg) { var q = n * BigInteger.Pow(10, dg) / d; return "0." + q.ToString().PadLeft(dg, '0'); }

    static void Main()
    {
        var p3 = new BigInteger[1000]; p3[0] = 1; for (int i = 1; i < 1000; i++) p3[i] = 3 * p3[i - 1];
        // ---- certified enclosure of the first-crossing mass
        const int S = 12, J = 900; int Km = J + 1;
        BigInteger H = 0;                    // over 3^Km
        BigInteger Rn = 0; BigInteger Rd = BigInteger.One << (2 * J + 4 * S);   // residual potential over Rd
        for (int s = 1; s <= S; s++)
        {
            var cur = new BigInteger[Km + 1]; cur[0] = 1; int lo = 0, hi = 0;
            for (int j = 0; j < J; j++)
            {
                var nx = new BigInteger[Km + 1];
                for (int k = lo; k <= hi; k++)
                {
                    var v = cur[k]; if (v.IsZero) continue;
                    nx[k] += v;                                                        // even letter: cannot cross
                    if (p3[k + 1] > (BigInteger.One << (j + 1 + 2 * s))) H += v * p3[Km - (k + 1)]; else nx[k + 1] += v;
                }
                cur = nx; hi++; while (lo < hi && cur[lo].IsZero) lo++;
            }
            for (int k = 0; k <= J; k++) if (!cur[k].IsZero) Rn += cur[k] * p3[k] * (BigInteger.One << (4 * S - 4 * s));
        }
        BigInteger hd = p3[Km];
        var lower = Dec(H, hd, 18);
        // upper = H/3^Km + R/Rd + 1/(15*16^S)
        BigInteger ud = hd * Rd * 15 * (BigInteger.One << (4 * S)), un = H * Rd * 15 * (BigInteger.One << (4 * S)) + Rn * hd * 15 * (BigInteger.One << (4 * S)) + hd * Rd;
        var upper = Dec(un, ud, 18);
        BigInteger Bn = BigInteger.Parse("44934604741054"), Bd = BigInteger.Pow(10, 15);
        Check("mass enclosure below 0.044934604741054", un * Bd < Bn * ud && H * BigInteger.Parse("1000000000000000000") > BigInteger.Parse("44934604741052000") * hd, $"{lower} .. {upper}");
        // ---- shell count
        BigInteger M0 = 2075 * (BigInteger.One << 60), Q = M0 / 2, W = 0;
        for (int s = 1; 2 * s <= 46; s++) W += (BigInteger.One << (47 - 2 * s)) - 1;
        BigInteger most = (Bn * Q + Bd - 1) / Bd + W;
        Check("shell: W47, 3^44 < M, and the lower count", W == BigInteger.Parse("46912496118419") && p3[44] < M0 && Q - most == BigInteger.Parse("1142407214306126309304") && Q == BigInteger.Parse("1196156061029603737600"), $"without such a meeting at least {Q - most} of {Q}");
        // ---- height lemma on all proper words with partner length <= 18
        bool lem = true; int exceptions = 0;
        for (int L = 3; L <= 18; L++)
            for (int s = 1; 2 * s <= L - 1; s++)
            {
                int j = L - 1 - 2 * s;
                for (int bits = 0; bits < (1 << j); bits++)
                {
                    var w = (j > 0 ? Convert.ToString(bits, 2).PadLeft(j, '0') : "") + "1" + new string('0', 2 * s);
                    int b = w.Count(c => c == '1'); BigInteger U = 0; for (int i = 0; i < w.Length; i++) if (w[i] == '1') U = 3 * U + (BigInteger.One << i);
                    BigInteger c3 = 3 * (BigInteger.One << (L - 1)) - p3[b];
                    if (c3 <= 0) continue;                               // contracting
                    // m < x forces c3 * x < U - 2^(L-1)
                    BigInteger bound = U - (BigInteger.One << (L - 1));
                    if (bound > 0) { exceptions++; if (!((bound + c3 - 1) / c3 - 1 < p3[L - 3])) lem = false; }
                }
            }
        bool ex = T(111) == 167; BigInteger z = 109; for (int i = 0; i < 28; i++) z = T(z); ex = ex && z == 167;
        Check("noncontracting words allow smaller origins only below 3^(L-3), L <= 18; the example 109, 111", lem && ex, $"{exceptions} words with a possible exception");
        // ---- actual union of the contracting cylinders, odd letters at most 18
        const int D = 18; int M = (int)p3[D];
        var det = new BitArray(M); var anc = new BitArray(M); double massDet = 0, massAnc = 0; long cylDet = 0, cylAnc = 0;
        var q3 = Enumerable.Range(0, 40).Select(i => (long)Math.Pow(3, i)).ToArray();
        // node: x = x0 + 3^k t, value = v0 + 2^len t (v0 reduced modulo 3^(D-k+1)); stop when 2^len < 3^k
        void Rec(BitArray map, bool isDet, int len, int k, long x0, long v0)
        {
            // even letter
            long mod = q3[D - k + 1];
            if ((double)(len + 1) * Math.Log(2) < D * Math.Log(3)) Rec(map, isDet, len + 1, k, x0, 2 * v0 % mod);
            if (k == D) return;
            long slope = 1; for (int i = 0; i < len; i++) slope = slope * 2 % mod;
            for (int t = 0; t < 3; t++)
            {
                long v = (v0 + slope * t) % mod; if (v % 3 != 2) continue;
                long x1 = x0 + q3[k] * t, w = (2 * v - 1) / 3 % q3[D - k];
                if (Math.Pow(2, len + 1) < q3[k + 1]) { for (long y = x1; y < M; y += q3[k + 1]) map[(int)y] = true; if (isDet) { massDet += Math.Pow(3, -(k + 1)); cylDet++; } else { massAnc += Math.Pow(3, -(k + 1)); cylAnc++; } }
                else Rec(map, isDet, len + 1, k + 1, x1, w);
                break;
            }
        }
        for (int s = 1; 4.0 * s * Math.Log(2) / 2 < D * Math.Log(3) - 2 * s * 0; s++) { if (Math.Pow(4, s) >= q3[D]) break; Rec(det, true, 2 * s, 0, 0, ((BigInteger.Pow(4, s) - 1) / 3 % q3[D + 1]) is var g ? (long)g : 0); }
        Rec(anc, false, 0, 0, 0, 0);
        long cd = 0, ca = 0, cu = 0; for (int i = 0; i < M; i++) { bool a = det[i], b = anc[i]; if (a) cd++; if (b) ca++; if (a || b) cu++; }
        double Bstar = 0.044934604741053, W1 = 0.517160543;
        double Ud = (double)cd / M, Ua = (double)ca / M, Uu = (double)cu / M;
        Check("ancestors alone reproduce 181089049/3^18", ca == 181089049, $"{ca}");
        Console.WriteLine($"     detours: union with k<=18 {Ud:F9}, first-word mass {massDet:F9}, all-length union <= {Ud + (Bstar - massDet):F9} ({cylDet} cylinders)");
        Console.WriteLine($"     ancestors: union {Ua:F9}, mass {massAnc:F9}, <= {Ua + (W1 - massAnc):F9} ({cylAnc} cylinders)");
        Console.WriteLine($"     both together: union {Uu:F9}, <= {Uu + (Bstar - massDet) + (W1 - massAnc):F9}; overlap in head {(double)(cd + ca - cu) / M:F9}");
        Console.WriteLine($"     detour cells {cd}");
        Console.WriteLine($"TOTAL failures {bad}");
    }
}
