// R6 program 2: five-even valuation-two reduction, short-branch maximum, valuation-one failure window, finite tables.
// Independent machinery: (A) last-even recursion H(x,k) (B) forward plateau enumeration. Both used and cross-checked.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

static class P
{
    const long INF = long.MaxValue;

    static int V3(long z) { int a = 0; while (z % 3 == 0) { z /= 3; a++; } return a; }

    // (A) recursion: H(x,k)[r] = least origin of (x,k,r), r=0..R_k(x)
    static long[] H(long x, int k)
    {
        int a = 0; long u = x + 1; while (u % 3 == 0) { u /= 3; a++; }
        if (k == 0)
        {
            var res0 = new long[a + 1];
            for (int r = 0; r <= a; r++) res0[r] = Pw(2, r) * Pw(3, a - r) * u - 1;
            return res0;
        }
        var list = new List<long>();
        for (int l = 0; l <= a; l++)
        {
            long y = 2 * (Pw(2, l) * Pw(3, a - l) * u - 1);
            var ch = H(y, k - 1);
            for (int s = 0; s < ch.Length; s++)
            {
                int idx = l + s;
                while (list.Count <= idx) list.Add(INF);
                if (ch[s] < list[idx]) list[idx] = ch[s];
            }
        }
        for (int i = 0; i < list.Count; i++) if (list[i] == INF) throw new Exception("gap in feasible counts at x=" + x + " k=" + k);
        return list.ToArray();
    }
    static long Pw(long b, int e) { long r = 1; for (int i = 0; i < e; i++) r *= b; return r; }
    static long G(long[] a, int i) => (i >= 0 && i < a.Length) ? a[i] : INF;
    static int Rk(long x, int k) => H(x, k).Length - 1;

    // (B) forward plateau enumeration
    static void Plateau(long m, int k, Action<long, int> rec)
    {
        long x = m; int ev = 0, r = 0;
        while (true)
        {
            if (ev == k) rec(x, r);
            if ((x & 1) == 0) { ev++; x >>= 1; if (ev > k) break; }
            else { r++; x = (3 * x + 1) / 2; }
        }
    }

    static void Main()
    {
        long XMAX = 1_500_000;
        Console.WriteLine("R6 five-even valuation-two program");

        // ---- T1: recursion vs forward table (k=4,5,6)
        foreach (int k in new[] { 3, 4, 5, 6 })
        {
            long B = 1L << 20;
            var tab = new Dictionary<long, long>();
            for (long m = 1; m <= B; m++) Plateau(m, k, (x, r) => { long key = x * 64 + r; if (!tab.ContainsKey(key)) tab[key] = m; });
            long mism = 0, checkedPairs = 0, missingFromTab = 0;
            // every table entry equals recursion value
            foreach (var kv in tab) { long x = kv.Key / 64; int r = (int)(kv.Key % 64); var h = H(x, k); checkedPairs++; if (G(h, r) != kv.Value) mism++; }
            // every recursion value <= B appears in table (scan endpoints in a bounded range)
            long scanned = 0;
            for (long x = 1; x <= 400000; x++) { var h = H(x, k); for (int r = 0; r < h.Length; r++) if (h[r] <= B) { scanned++; if (!tab.TryGetValue(x * 64 + r, out var v) || v != h[r]) missingFromTab++; } }
            Console.WriteLine($"T1 k={k}: forward table (origins<=2^20) pairs {tab.Count}; recursion disagrees on {mism}/{checkedPairs}; recursion minima<=2^20 for x<=400000 scanned {scanned}, missing/different in table {missingFromTab}");
        }

        // ---- T2: valuation-two identity
        {
            long cmp = 0, bad = 0, cmpOld = 0, cmpInf = 0; long lowBad = 0, lowCmp = 0;
            long nx = 0;
            for (long x = 8; x <= XMAX; x++)
            {
                long u = x + 1; int a = 0; while (u % 3 == 0) { u /= 3; a++; }
                if (a < 2) continue;
                nx++;
                long x2 = 9 * (Pw(2, a - 2) * u) - 1;
                var h = H(x, 5); var h2 = H(x2, 5);
                int top = Math.Max(h.Length, h2.Length + a - 2) + 2;
                for (int r = a - 2; r <= top; r++)
                {
                    long L = G(h, r), Rr = G(h2, r - a + 2);
                    cmp++; if (r >= a) cmpOld++; if (L == INF && Rr == INF) cmpInf++;
                    if (L != Rr) bad++;
                }
                // low-count formula H_5(x,r)=32(2^r 3^(a-r) u -1) for r<=a
                for (int r = 0; r <= a; r++) { lowCmp++; if (G(h, r) != 32 * (Pw(2, r) * Pw(3, a - r) * u - 1)) lowBad++; }
                // check that r<a-2 is not covered but identity left side defined: nothing to compare
            }
            Console.WriteLine($"T2 valuation-two identity H_5(x,r)=H_5(x_2,r-a+2), x<= {XMAX}, a>=2: endpoints {nx}, comparisons {cmp} (r>=a: {cmpOld}; of which both infinite {cmpInf}), mismatches {bad}");
            Console.WriteLine($"T2b low-count formula r<=a: comparisons {lowCmp}, mismatches {lowBad}");
        }

        // ---- T3: R_4(2(9w-1)) = 2+v_3(64w-7)
        {
            long bad = 0; long W = 1_000_000; int maxv = 0; long wmax = 0; long bad3 = 0, cnt3 = 0;
            for (long w = 1; w <= W; w++)
            {
                int pred = 2 + V3(64 * w - 7);
                int R = Rk(2 * (9 * w - 1), 4);
                if (R != pred) bad++;
                if (pred > maxv) { maxv = pred; wmax = w; }
            }
            Console.WriteLine($"T3 R_4(2(9w-1)) = 2+v_3(64w-7) for w=1..{W}: mismatches {bad}; max value {maxv} at w={wmax}");
            // also with forward enumeration check small w: min origin exists for the claimed R and not above
            long badF = 0, cF = 0;
            long B = 1L << 22; var tab = new HashSet<long>();
            for (long m = 1; m <= B; m++) Plateau(m, 4, (x, r) => { if (x % 18 == 16) tab.Add(x * 64 + r); });
            for (long w = 1; w <= 3000; w++) { long y = 2 * (9 * w - 1); int R = Rk(y, 4); var h = H(y, 4); if (h[R] <= B) { cF++; if (!tab.Contains(y * 64 + R)) badF++; } if (tab.Contains(y * 64 + R + 1)) badF++; }
            Console.WriteLine($"T3b forward check (w<=3000, origins<=2^22): cases with min origin in range {cF}, disagreements {badF}");
        }

        // ---- T3c: R_5(y)=2 for y=25 mod 27 ; residues of numerators
        {
            Console.WriteLine("T3c numerator residues mod 27 of 9*2^i+3*2^j+2^l:");
            for (int k = 4; k <= 8; k++)
            {
                var set = new SortedSet<int>(); int n = 0;
                for (int i = 0; i < k + 3; i++) for (int j = i + 1; j < k + 3; j++) for (int l = j + 1; l < k + 3; l++) { n++; set.Add((int)((9 * Pw(2, i) + 3 * Pw(2, j) + Pw(2, l)) % 27)); }
                long req = (Pw(2, k + 3) % 27) * 25 % 27;
                Console.WriteLine($"  k={k}: words {n}, residues {{{string.Join(",", set)}}} ({set.Count}), required 2^(k+3)*25 mod 27 = {req}, present={set.Contains((int)req)}");
            }
            for (int k = 0; k <= 12; k++)
            {
                int mx = 0, mn = 99; long arg = 0;
                for (long t = 0; t <= 3000; t++) { long y = 25 + 27 * t; int R = Rk(y, k); if (R > mx) { mx = R; arg = y; } if (R < mn) mn = R; }
                Console.WriteLine($"  k={k}: R_k(y) over y=25+27t (t<=3000): min {mn}, max {mx} (first at y={arg})");
            }
        }

        // ---- T4: valuation-one reduction failure window
        {
            long cmp = 0, bad = 0, inWinCmp = 0, inWinBad = 0, outWinBad = 0, d0bad = 0; long predictedMis = 0, predictedWrong = 0;
            var byS = new SortedDictionary<int, (long c, long b)>();
            long examples = 0, finiteMis = 0, leftInf = 0;
            for (long x = 8; x <= XMAX; x++)
            {
                long u = x + 1; int a = 0; while (u % 3 == 0) { u /= 3; a++; }
                if (a < 2) continue;
                long x1 = 3 * Pw(2, a - 1) * u - 1;
                long q = Pw(2, a - 2) * u; long A = 64 * q - 7; int d = V3(A);
                var h = H(x, 5); var h1 = H(x1, 5);
                int top = Math.Max(h.Length, h1.Length + a - 1) + 2;
                for (int r = a - 1; r <= top; r++)
                {
                    long L = G(h, r), Rr = G(h1, r - a + 1);
                    cmp++; bool mis = L != Rr; if (mis) bad++; if (mis && Rr != INF) finiteMis++; if (mis && L == INF) leftInf++;
                    bool inWin = (r >= a + 1 && r <= a + d);
                    int s = r - a + 2;
                    if (inWin) { inWinCmp++; if (mis) inWinBad++; var t = byS.TryGetValue(Math.Min(s, 6), out var tt) ? tt : (0, 0); byS[Math.Min(s, 6)] = (t.c + 1, t.b + (mis ? 1 : 0)); }
                    else if (mis) outWinBad++;
                    if (d == 0 && r >= a && mis) d0bad++;
                    bool pred = (r >= a + 3 && r <= a + d);   // refined prediction
                    if (pred) predictedMis++;
                    if (pred != mis) predictedWrong++;
                    if (mis && examples < 4 && r == a + 3) { examples++; Console.WriteLine($"   example mismatch x={x} a={a} d={d} r={r}: H5(x,r)={L}, H5(x1,r-a+1)={(Rr == INF ? "inf" : Rr.ToString())}"); }
                }
            }
            Console.WriteLine($"T4 valuation-one reduction x<= {XMAX}, a>=2, r>=a-1: comparisons {cmp}, mismatches {bad}; mismatches outside the window a+1<=r<=a+d: {outWinBad}; with d=0 and r>=a: {d0bad}");
            Console.WriteLine($"   inside the window: comparisons {inWinCmp}, mismatches {inWinBad}; by s=r-a+2 (6 means >=6): " + string.Join("; ", byS.Select(kv => $"s={kv.Key}: {kv.Value.b}/{kv.Value.c}")));
            Console.WriteLine($"   mismatches with H_5(x_1,.) finite: {finiteMis}; with H_5(x,r) infinite: {leftInf}");
            Console.WriteLine($"   refined prediction (mismatch iff a+3<=r<=a+d): predicted {predictedMis}, wrong predictions {predictedWrong}");
        }

        // ---- T5: finite tables of Article II (x=9q-1, six even inputs)
        {
            Func<long, int, long> S = (q, s) => G(H(18 * q - 2, 5), s);
            Func<long, int, long> M = (q, s) => G(H(12 * q - 2, 5), s - 1);
            Func<long, int, long> Bn = (q, s) => G(H(8 * q - 2, 5), s - 2);
            long bad = 0, cnt = 0;
            // initial values and s=2
            for (long q = 1; q <= 400; q++)
            {
                if (q % 3 == 0) continue;
                cnt++;
                if (S(q, 0) != 576 * q - 64 || M(q, 1) != 384 * q - 64 || Bn(q, 2) != 256 * q - 64) bad++;
                if (S(q, 2) != 256 * q - 30 || M(q, 2) != 256 * q - 48 || Bn(q, 2) != 256 * q - 64) bad++;
                // count three
                if (q % 3 == 1) { if (!(3 * S(q, 3) == 512 * q - 62 && 3 * M(q, 3) == 512 * q - 104 && Bn(q, 3) == INF)) bad++; }
                else { if (!(3 * S(q, 3) == 512 * q - 61 && 3 * M(q, 3) == 512 * q - 112 && 3 * Bn(q, 3) == 512 * q - 160)) bad++; }
            }
            Console.WriteLine($"T5a initial values, s=2 branches, count-three table, q<=400 (3 not| q): cases {cnt}, mismatches {bad}");
            // count four
            var cTab = new Dictionary<int, (int c, string w)> { { 1, (232, "M") }, { 2, (284, "B") }, { 4, (199, "M") }, { 5, (368, "B") }, { 7, (220, "M") }, { 8, (416, "B") } };
            long bad4 = 0, cnt4 = 0;
            for (long q = 1; q <= 900; q++)
            {
                if (q % 3 == 0) continue;
                var h6 = H(9 * q - 1, 6); long v4 = G(h6, 4);
                var e = cTab[(int)(q % 9)];
                cnt4++;
                if (9 * v4 != 1024 * q - e.c) bad4++;
                long s4 = S(q, 4), m4 = M(q, 4), b4 = Bn(q, 4); long mn = Math.Min(s4, Math.Min(m4, b4));
                string win = mn == m4 ? "M" : mn == b4 ? "B" : "S";
                if (win != e.w) bad4++;
            }
            Console.WriteLine($"T5b count-four formula (1024q-c)/9 and winner, q<=900: cases {cnt4}, mismatches {bad4}");
            // count five
            var five = new (int q0, long v, long drop, string w)[] {
                (1,56,32,"M"),(2,130,66,"B"),(4,289,144,"M"),(5,354,174,"B"),(7,514,258,"M"),(8,580,284,"B"),(10,740,372,"M"),(11,812,408,"B"),(13,971,486,"M"),(14,1032,520,"B"),
                (16,1196,600,"M"),(17,1248,640,"B"),(19,1425,711,"M"),(20,1496,748,"M"),(22,1654,827,"M"),(23,1712,864,"B"),(25,1881,939,"M"),(26,1936,976,"B") };
            long bad5 = 0; long cnt5 = 0;
            foreach (var row in five)
                for (int t = 0; t <= 5; t++)
                {
                    long q = row.q0 + 27L * t; var h6 = H(9 * q - 1, 6);
                    long v5 = G(h6, 5), v4 = G(h6, 4); cnt5++;
                    if (v5 != row.v + 2048L * t || v4 - v5 != row.drop + 1024L * t) bad5++;
                    long s5 = S(q, 5), m5 = M(q, 5), b5 = Bn(q, 5); long mn = Math.Min(s5, Math.Min(m5, b5));
                    string win = mn == m5 ? "M" : mn == b5 ? "B" : "S";
                    if (win != row.w) bad5++;
                    if (row.q0 == 20 && !(s5 == INF && m5 + 1 == b5)) bad5++;
                }
            Console.WriteLine($"T5c count-five table (18 rows x lifts t=0..5): cases {cnt5}, mismatches {bad5}");
            // print table recomputed
            Console.WriteLine("   recomputed count-five rows: q0 H6(9q0-1,5) drop winner");
            foreach (var row in five)
            {
                long q = row.q0; var h6 = H(9 * q - 1, 6); long s5 = S(q, 5), m5 = M(q, 5), b5 = Bn(q, 5); long mn = Math.Min(s5, Math.Min(m5, b5));
                Console.WriteLine($"   {q}: {G(h6, 5)} {G(h6, 4) - G(h6, 5)} {(mn == m5 ? "M" : mn == b5 ? "B" : "S")}  [S5={(s5 == INF ? "empty" : s5.ToString())}, M5={m5}, B5={(b5 == INF ? "empty" : b5.ToString())}]");
            }
            // short branch formula S_s=2^(s-1)A/3^(s-2)-1 for 2<=s<=2+v3(A); A=64q-7 ; with H_5(18q-2,s)
            long badS = 0, cntS = 0;
            for (long q = 1; q <= 200000; q++)
            {
                // S_0 = 32(18q-2)=576q-64 in the H_5 reading; chat/article's S_0=288q-32 refers to H_4? we test both formula families on H_4 of 18q-2:
                long A = 64 * q - 7; int d = V3(A);
                var h4 = H(18 * q - 2, 4);
                cntS++;
                if (G(h4, 0) != 288 * q - 32 || G(h4, 1) != 192 * q - 24) badS++;
                for (int s = 2; s <= 2 + d && s < 12; s++) { long num = Pw(2, s - 1) * A; long den = Pw(3, s - 2); if (num % den != 0 || G(h4, s) != num / den - 1) badS++; }
                if (h4.Length - 1 != 2 + d) badS++;
            }
            Console.WriteLine($"T5d short branch H_4(18q-2,s): S_0=288q-32, S_1=192q-24, S_s=2^(s-1)A/3^(s-2)-1 on 2<=s<=2+v3(A), R_4=2+v3(A), q<=200000: cases {cntS}, mismatches {badS}");
        }

        // ---- T6: valuation-one fourth-count table for x=3u-1 (H_6)
        {
            // P_r=H_5(6u-2,r), Q_r=H_5(4u-2,r-1); x=3u-1; H_6(x,r)=min(P_r,Q_r)
            long bad = 0, cnt = 0;
            int[] u0 = { 1, 4, 7, 10, 13, 16, 19, 22, 25 };
            long?[] diff = { 14, 2, 16, null, -1, 4, 17, 5, 18 };
            long[] dropv = { 8, 66, 128, 174, 236, 284, 352, 408, 464 };
            for (int i = 0; i < 9; i++)
                for (int t = 0; t <= 6; t++)
                {
                    long u = u0[i] + 27L * t; var P = H(6 * u - 2, 5); var Q = H(4 * u - 2, 5);
                    long p4 = G(P, 4), q4 = G(Q, 3); // Q_4=H_5(4u-2,3)
                    cnt++;
                    if (diff[i] == null) { if (p4 != INF) bad++; }
                    else if (p4 - q4 != diff[i].Value) bad++;
                    var h6 = H(3 * u - 1, 6); long d34 = G(h6, 3) - G(h6, 4);
                    if (d34 != dropv[i] + 512L * t) bad++;
                    if (u0[i] == 13) { if (81 * p4 != 3072 * u - 1704 || 27 * q4 != 1024 * u - 541) bad++; }
                }
            Console.WriteLine($"T6 valuation-one fourth-count table (u mod 27 rows, lifts t<=6): cases {cnt}, mismatches {bad}");
            // u = 2 mod 3 subfamily
            long bad2 = 0, c2 = 0;
            for (long u = 2; u <= 3000; u += 3)
            {
                var P = H(6 * u - 2, 5); var Q = H(4 * u - 2, 5); c2++;
                // P_1=128u-48, P_2=(256u-104)/3, Q only at r=1 value 128u-64
                if (G(P, 1) != 128 * u - 48) bad2++;
                if (3 * G(P, 2) != 256 * u - 104) bad2++;
                if (Q.Length != 1 || G(Q, 0) != 128 * u - 64) bad2++;   // Q_1=H_5(4u-2,0)=32(4u-2)=128u-64, no further
                var h6 = H(3 * u - 1, 6);
                if (G(h6, 0) - G(h6, 1) != 64 * u) bad2++; if (3 * (G(h6, 1) - G(h6, 2)) != 128 * u - 88) bad2++;
            }
            Console.WriteLine($"T6b u=2 mod 3 subfamily: cases {c2}, mismatches {bad2}");
        }

        // ---- T7: attempts to reproduce the chat's counts
        {
            Console.WriteLine("T7 chat counts (5,805 / 14,665 / 990 / 600): scanning natural readings");
            long D1 = 0, D2 = 0, D3 = 0, D3a2 = 0; long hit1 = -1, hit2 = -1, hit3 = -1, hit4 = -1;
            for (long x = 1; x <= 200000; x++)
            {
                var h = H(x, 5); long u = x + 1; int a = 0; while (u % 3 == 0) { u /= 3; a++; }
                int R = h.Length - 1;
                D3 += R; if (a >= 2) D3a2 += R;
                if (a >= 2) { D1 += R - (a - 2) + 1; D2 += Math.Max(0, R - a + 1); }
                if (D1 == 5805 && hit1 < 0) hit1 = x; if (D2 == 5805 && hit2 < 0) hit2 = x; if (D3 == 14665 && hit3 < 0) hit3 = x; if (D3a2 == 14665 && hit4 < 0) hit4 = x;
            }
            Console.WriteLine($"   x<=200000: #(x,r) a>=2,a-2<=r<=R: {D1}; #(x,r) a>=2,a<=r<=R: {D2}; adjacent pairs sum R_5(x): {D3}; same for a>=2: {D3a2}");
            Console.WriteLine($"   first x with 5805 (reading1) {hit1}, (reading2) {hit2}; with 14665 (all) {hit3}, (a>=2) {hit4}   (-1 = never hit exactly)");
        }
        Console.WriteLine("done");
    }
}
