using System;
using System.Collections.Generic;

// A2 program 2: for every m <= N in the K366 classes, build q as in the proof, check q<m, that the forward
// paths of q and m first meet at the stated point P with equal even counts and one more odd step for q, and
// check every earlier state ("stop") of m's path: (stop, e, o+1) must have no origin.
class P
{
    static long T(long z) => (z & 1) == 0 ? z / 2 : (3 * z + 1) / 2;
    // does (x, e, o) have an origin?  exact e even and exact o odd inputs.
    static bool Feasible(long x, int e, int o)
    {
        if (e == 0 && o == 0) return true;
        bool res = false;
        if (e > 0) res |= Feasible(2 * x, e - 1, o);
        if (!res && o > 0 && x % 3 == 2) res |= Feasible((2 * x - 1) / 3, e, o - 1);
        return res;
    }
    static void Main(string[] args)
    {
        long N = long.Parse(args[0]);
        long[] cnt = new long[5]; long bad = 0, badStop = 0, stops = 0, stopsMult3 = 0, stopsOther = 0;
        long overlapCheck = 0;
        for (long m = 1; m <= N; m++)
        {
            int cs = -1; long q = 0, Pexp = 0;
            if (m % 6 == 4) { cs = 1; q = 2 * (m - 1) / 3; Pexp = m / 2; }
            else if (m % 24 == 0)
            {
                cs = 2; int s = 0; long u = m / 3; while (u % 2 == 0) { u /= 2; s++; }
                q = (1L << (s - 3)) * (16 * u + 1); Pexp = (9 * u + 1) / 2;
            }
            else
            {
                long a = m % 96;
                if (a == 21 || a == 42 || a == 45 || a == 69 || a == 84 || a == 90 || a == 93)
                {
                    cs = 3; int s = 0; long u = m / 3; while (u % 2 == 0) { u /= 2; s++; }
                    if (s > 2 || (u % 8) != 7) { Console.WriteLine("class3 shape error m=" + m); bad++; continue; }
                    q = (1L << s) * (2 * u - 1); Pexp = (9 * u + 1) / 8;
                }
                else if (a == 85) { cs = 4; long j = (m - 85) / 96; q = 16 * (4 * j + 3); Pexp = 9 * j + 8; }
            }
            if (cs < 0) continue;
            cnt[cs]++;
            if (!(q >= 1 && q < m)) { Console.WriteLine($"q not in [1,m): m={m} q={q}"); bad++; continue; }
            // forward paths: positions of m path with counts
            var pm = new List<(long z, int e, int o)>();
            long z0 = m; int ee = 0, oo = 0;
            for (int i = 0; i < 80; i++)
            {
                pm.Add((z0, ee, oo));
                if ((z0 & 1) == 0) { ee++; z0 /= 2; } else { oo++; z0 = (3 * z0 + 1) / 2; }
            }
            // first common state of q's path with m's path (earliest in q's path)
            // meeting point = first visit of Pexp on m's path; q must visit Pexp with (e_m, o_m+1) counts
            // (q may pass through Pexp earlier with other counts, as for m=4, q=2 on the trivial cycle)
            int idx = -1; for (int t = 0; t < pm.Count; t++) if (pm[t].z == Pexp) { idx = t; break; }
            if (idx < 0) { Console.WriteLine("Pexp not on m path m=" + m); bad++; continue; }
            var pt = pm[idx];
            long y = q; int eq = 0, oq = 0; bool okq = false; (long z, int e, int o) mq = default;
            for (int i = 0; i < 80; i++)
            {
                if (y == Pexp && eq == pt.e && oq == pt.o + 1) { okq = true; mq = (y, eq, oq); break; }
                if ((y & 1) == 0) { eq++; y /= 2; } else { oq++; y = (3 * y + 1) / 2; }
            }
            if (!okq) { Console.WriteLine($"q does not reach P with required counts m={m}"); bad++; continue; }
            // the meeting point found must be the proof's one or earlier on m's path; require equal counts
            if (pt.z != Pexp) { Console.WriteLine($"meeting point differs m={m} found={pt.z} expected={Pexp}"); bad++; }
            if (!(mq.e == pt.e && mq.o == pt.o + 1)) { Console.WriteLine($"count mismatch m={m}: q has ({mq.e},{mq.o}), m has ({pt.e},{pt.o})"); bad++; }
            // stops: states of m's path strictly before the meeting point
            for (int t = 0; t < idx; t++)
            {
                var st = pm[t]; stops++;
                if (st.z % 3 == 0) stopsMult3++; else stopsOther++;
                // x = st.z with k=st.e even and r=st.o odd inputs on m's path; need (x,k,r+1) infeasible
                if (Feasible(st.z, st.e, st.o + 1)) { Console.WriteLine($"STOP FEASIBLE m={m} x={st.z} k={st.e} r={st.o}"); badStop++; }
                if (!Feasible(st.z, st.e, st.o)) { Console.WriteLine($"stop itself infeasible?! m={m}"); badStop++; }
            }
        }
        Console.WriteLine($"N={N}: class1(4 mod 6)={cnt[1]} class2(24|m)={cnt[2]} class3(7 classes)={cnt[3]} class4(85 mod 96)={cnt[4]}");
        Console.WriteLine($"construction failures={bad}; stops={stops} (mult of 3: {stopsMult3}, others: {stopsOther}); feasible-successor stops={badStop}");
    }
}
