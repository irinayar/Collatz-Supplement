using System;
using System.Collections.Generic;
using System.Linq;

// A1: audit of seven:turning (turning band, rotation index) and of the reduction |w| <= N(delta0) of seven:wind-typical.
// Exact integer arithmetic for the orbit (denominator D = 2^L-3^A, scaled by 2^L), exact cyclic-order test for the sense of each turn,
// doubles only for the size of the angles.
static class P
{
    static void Main(string[] args)
    {
        int Lmax = int.Parse(args[0]);
        // per-L statistics
        long totalNec = 0, totalGE1 = 0, trivialCount = 0;
        long[] necByL = new long[Lmax + 1], ge1ByL = new long[Lmax + 1];
        // checks over nontrivial words with all values > 1
        long tiePeak = 0, tieValley = 0, tieSame = 0, repeated = 0, words = 0, exactTie = 0, floatTieDisagree = 0, signDisagree = 0;
        long rhoFormulaViol = 0, rhoCentralViol = 0, windIiiViol = 0, chainViol = 0, plvrViol = 0, bandViol = 0, flatViol = 0, windHalfViol = 0;
        long rhoGtW = 0, rhoEqW = 0;
        double maxBand = 0, maxTheta = -9, minThetaNorm = 9, maxThetaOverStrict = -9;
        long rhoEqW_runOutside = 0, rhoEqW_allInside = 0, rhoNeqW_allInside = 0, iffFails = 0, oneRunPR = 0, oneRunPL = 0, oneRunTotal = 0;
        long wRedViol = 0, distViol = 0, peakBandViol = 0; double maxDistGap = 0;
        double maxPhiOver = -9;
        var diff = new SortedDictionary<int, long>();
        // Lmax-limited statistics for the 'Lmax=18' paper numbers are printed per L cumulative

        var cumul = new List<string>();
        long cumulWords18 = 0; double bandAt18 = 0, thetaAt18 = -9;
        for (int L = 2; L <= Lmax; L++)
        {
            Int128 p2 = (Int128)1 << L;
            long wordsThisL = 0;
            for (long w = 1; w < (1L << L) - 1; w++)
            {
                bool canon = true;
                for (int r = 1; r < L && canon; r++)
                {
                    long rot = ((w << r) | (w >> (L - r))) & ((1L << L) - 1);
                    if (rot <= w) canon = false;
                }
                if (!canon) continue;
                int A = System.Numerics.BitOperations.PopCount((ulong)w);
                Int128 p3 = 1; for (int i = 0; i < A; i++) p3 *= 3;
                if (p3 >= p2) continue;
                necByL[L]++; totalNec++;
                int[] e = new int[L]; for (int i = 0; i < L; i++) e[i] = (int)((w >> i) & 1);
                Int128 D = p2 - p3;
                Int128 U = 0; for (int i = 0; i < L; i++) if (e[i] == 1) U = 3 * U + ((Int128)1 << i);
                // M_i = x_i * D * 2^L (exact integer)
                Int128 sc = D * p2; var M = new Int128[L + 1]; M[0] = U * p2;
                for (int i = 0; i < L; i++)
                {
                    if (e[i] == 1) { Int128 t = 3 * M[i] + sc; if (t % 2 != 0) throw new Exception("odd"); M[i + 1] = t / 2; }
                    else { if (M[i] % 2 != 0) throw new Exception("odd even"); M[i + 1] = M[i] / 2; }
                }
                if (M[L] != M[0]) throw new Exception("not closed");
                // all values >= 1 ?
                bool ge1 = true; bool hasOne = false;
                for (int i = 0; i < L; i++) { if (M[i] < sc) ge1 = false; if (M[i] == sc) hasOne = true; }
                if (ge1) continue; if (M.Take(L).Distinct().Count() < L) { repeated++; continue; }
                
                
                // distinct?
                if (M.Take(L).Distinct().Count() < L) throw new Exception("repeated value");
                wordsThisL++;
                words++;
                Int128 c = M.Take(L).Min(), H = M.Take(L).Max(), S = c + H;
                double scd = (double)sc;
                double[] x = new double[L]; for (int i = 0; i < L; i++) x[i] = (double)M[i] / scd;
                double cd = (double)c / scd, Hd = (double)H / scd, Sd = cd + Hd, mid = Sd / 2;
                double[] py = new double[L];
                for (int i = 0; i < L; i++) { double yy = Math.Sqrt(Math.Max((x[i] - cd) * (Hd - x[i]), 0)); py[i] = (M[i] == c || M[i] == H) ? 0 : (e[i] == 1 ? yy : -yy); }
                // exact centre-chord test
                bool tie = false, ftie = false;
                double[] dl = new double[L];
                for (int j = 0; j < L; j++)
                {
                    int k = (j + 1) % L;
                    bool anti = (M[j] + M[k] == S) && (e[j] != e[k] || (M[j] == c && M[k] == H) || (M[j] == H && M[k] == c));
                    if (anti) { tie = true; if (e[j] != e[k]) { if (e[j]==1) tiePeak++; else tieValley++; } else tieSame++; }
                    double ax = x[j] - mid, ay = py[j], bx = x[k] - mid, by = py[k];
                    double a = Math.Atan2(ax * by - ay * bx, ax * bx + ay * by); dl[j] = a;
                    if (Math.Abs(Math.Abs(a) - Math.PI) < 1e-9) ftie = true;
                }
                if (tie) { exactTie++; continue; }
                if (ftie) floatTieDisagree++;
                // exact cyclic keys
                Int128 T = 2 * (H - c);
                Int128[] key = new Int128[L]; for (int i = 0; i < L; i++) key[i] = e[i] == 1 ? M[i] : 2 * H - M[i];
                Func<Int128, Int128> mod = v => { Int128 r = v % T; if (r < 0) r += T; return r; };
                double[] tau = new double[L]; // tau[j] = exterior angle at vertex j (between chord j-1 and chord j)
                for (int j = 0; j < L; j++)
                {
                    int i0 = (j + L - 1) % L, i2 = (j + 1) % L;
                    Int128 a1 = mod(key[j] - key[i0]), b1 = mod(key[i2] - key[i0]);
                    if (a1 == 0 || b1 == 0 || a1 == b1) throw new Exception("coincident points");
                    bool cw = a1 < b1;
                    double d1x = x[j] - x[i0], d1y = py[j] - py[i0], d2x = x[i2] - x[j], d2y = py[i2] - py[j];
                    double ang = Math.Atan2(d1x * d2y - d1y * d2x, d1x * d2x + d1y * d2y);
                    if ((ang < 0) != cw) signDisagree++;
                    tau[j] = cw ? -Math.Abs(ang) : Math.Abs(ang);
                }
                // excursions
                int runs = 0, runs2 = 0, nRL = 0; bool anyOutside = false, allRunGe2Inside = true, hasPL_VR = false;
                var peakPos = new List<int>();
                for (int a = 0; a < L; a++)
                {
                    if (e[a] == 1 && e[(a + 1) % L] == 0)
                    {
                        // a = last odd of a run; go back to find run length
                        int len = 0; int q = a; while (e[q] == 1) { len++; q = (q + L - 1) % L; if (len > L) throw new Exception("all odd"); }
                        // peak p = x_{a+1}
                        int pp = (a + 1) % L;
                        bool PL = M[a] + M[pp] < S;
                        // end of even run: b
                        int b = pp; while (e[(b + 1) % L] == 0) b = (b + 1) % L;
                        bool VR = 3 * M[b] > 2 * S;
                        runs++; if (len >= 2) runs2++;
                        if (!PL && !VR) { nRL += 0; }
                        bool RL = (!PL) && (!VR); // (P_R, V_L): P_R = not PL, V_L = not VR
                        if (RL) { nRL++; peakPos.Add(pp); }
                        if (PL && VR) hasPL_VR = true;
                        if (len >= 2 && !RL) anyOutside = true;
                        if (len >= 2 && !RL) allRunGe2Inside = false;
                        if (len == 1) { oneRunTotal++; if (PL) oneRunPL++; else oneRunPR++; }
                        // peak band for RL: p >= (3S+1)/5  <=>  5p >= 3S + scale
                        if (RL && !(5 * M[pp] >= 3 * S + sc)) peakBandViol++;
                    }
                }
                int k0 = runs;
                if (hasPL_VR) plvrViol++;
                double wsum = 0; foreach (var d in dl) wsum += d;
                int wind = (int)Math.Round(wsum / (2 * Math.PI)); if (Math.Abs(wsum / (2 * Math.PI) - wind) > 1e-6) windHalfViol++;
                double tsum = 0; foreach (var t in tau) tsum += t;
                int rho = (int)Math.Round(tsum / (2 * Math.PI)); if (Math.Abs(tsum / (2 * Math.PI) - rho) > 1e-6) rhoCentralViol++;
                if (wind != -nRL) windIiiViol++;
                if (rho != -runs2) rhoFormulaViol++;
                if (!(-k0 <= rho && rho <= wind && wind <= 0)) chainViol++;
                if (rho > wind) rhoGtW++;
                if (rho == wind) { rhoEqW++; if (anyOutside) rhoEqW_runOutside++; }
                // converse of the false iff
                bool iffLeft = (rho == wind), iffRight = allRunGe2Inside;
                if (iffLeft != iffRight) iffFails++;
                diff.TryGetValue(wind - rho, out long cc); diff[wind - rho] = cc + 1;
                // windows
                bool allGe2 = runs2 == runs;
                double wMaxBand = 0, wMaxTheta = -9, wMinTheta = 9;
                for (int s = 0; s < L; s++)
                {
                    double th = 0; int Dc = 0;
                    for (int t = 2; t <= L + 1; t++)
                    {
                        int v = (s + t - 1) % L; // vertex s+t-1 enters the window
                        th += tau[v];
                        int vp = (v + L - 1) % L, vn = (v + 1) % L;
                        if (e[vp] == 0 && e[v] == 1 && e[vn] == 1) Dc++;
                        double bandv = Math.Abs(th / (2 * Math.PI) + Dc);
                        if (bandv > wMaxBand) wMaxBand = bandv;
                        if (th / (2 * Math.PI) > wMaxTheta) wMaxTheta = th / (2 * Math.PI);
                        if (th / (2 * Math.PI) < wMinTheta) wMinTheta = th / (2 * Math.PI);
                        if (bandv >= 1) bandViol++;
                        if (th >= 1.5 * Math.PI) maxThetaOverStrict = Math.Max(maxThetaOverStrict, th);
                        if (allGe2)
                        {
                            if (!(th < 0) || th < -2 * Math.PI * k0 - 1e-9) flatViol++;
                        }
                        // at t = L+1 the sum is 2 pi rho: D must equal runs2
                        if (t == L + 1 && Dc != runs2) rhoFormulaViol++;
                    }
                }
                if (allGe2) { for (int j = 0; j < L; j++) if (!(tau[j] < 0)) flatViol++; }
                maxBand = Math.Max(maxBand, wMaxBand); maxTheta = Math.Max(maxTheta, wMaxTheta); minThetaNorm = Math.Min(minThetaNorm, wMinTheta);
                if (L <= 18) { bandAt18 = Math.Max(bandAt18, wMaxBand); thetaAt18 = Math.Max(thetaAt18, wMaxTheta); cumulWords18++; }

                // ---- reduction of seven:wind-typical: |w| <= N_s(delta0) for every starting point s ----
                double eps = L - A * Math.Log(3, 2);
                double d0 = Math.Log(5.0 / 3.0, 2) + eps;
                for (int s = 0; s < L; s++)
                {
                    // g_j for the word started at s; position j <-> index (s+j)%L
                    double[] g = new double[L]; double acc = 0;
                    for (int j = 0; j < L; j++) { g[j] = acc; acc += e[(s + j) % L] == 1 ? Math.Log(3, 2) - 1 : -1; }
                    double gm = g.Max();
                    int Nd = 0; for (int j = 0; j < L; j++) if (g[j] >= gm - d0 - 1e-12) Nd++;
                    if (-wind > Nd) wRedViol++;
                    // every (P_R,V_L) peak lies within the band
                    foreach (int pp in peakPos) { int j = ((pp - s) % L + L) % L; if (!(g[j] >= gm - d0 - 1e-12)) peakBandViol++; }
                    // distortion bound
                    for (int j = 0; j < L; j++) for (int j2 = 0; j2 < L; j2++)
                        {
                            double gap = Math.Abs(Math.Log(x[(s + j) % L] / x[(s + j2) % L], 2) - (g[j] - g[j2]));
                            if (gap > maxDistGap) maxDistGap = gap;
                            if (gap > eps + 1e-9) distViol++;
                        }
                }
            }
            if (L == 18 || L == 20 || L == Lmax)
                cumul.Add($"L<={L}: primitive necklaces with 3^A<2^L: {totalNec}; with all values >=1: {totalGE1}; nontrivial & no centre chord & all >=1 so far: {words}");
        }
        Console.WriteLine("necklaces by L (all, all values>=1): " + string.Join(" ", Enumerable.Range(2, Lmax - 1).Select(l => l + ":" + necByL[l] + "/" + ge1ByL[l])));
        foreach (var s in cumul) Console.WriteLine(s);
        Console.WriteLine($"trivial-cycle hits {trivialCount}; exact centre-chord words (values>=1): {exactTie}; float-tie flagged but not exact: {floatTieDisagree}; turn-sign disagreements exact vs float: {signDisagree}");
        Console.WriteLine($"tie chords: peak {tiePeak}, valley {tieValley}, same-parity c-H {tieSame}"); Console.WriteLine($"words with a value below 1 checked: {words}; with repeated values skipped: {repeated}");
        Console.WriteLine($"w != -nRL (Thm wind-lower iii): {windIiiViol}; (P_L,V_R) excursions: {plvrViol}; rho != -runs2 violations: {rhoFormulaViol}; -k<=rho<=w<=0 violations: {chainViol}; rho>w: {rhoGtW}; tau-sum/2pi not integer: {rhoCentralViol}; winding-sum not integer: {windHalfViol}");
        Console.WriteLine($"band |Theta/2pi + D| : max {maxBand:F6}, violations (>=1): {bandViol}; max Theta/2pi {maxTheta:F6} ; windows with Theta >= 3pi/2: {(maxThetaOverStrict > -9 ? "yes" : "none")}");
        Console.WriteLine($"(L<=18 subset: words {cumulWords18}; max band {bandAt18:F6}; max Theta/2pi {thetaAt18:F6})");
        Console.WriteLine($"all-runs>=2 words: violations of tau<0 / strict decrease / range [-2pi k,0): {flatViol}");
        Console.WriteLine($"rho==w: {rhoEqW}; of these with a run>=2 excursion outside (P_R,V_L): {rhoEqW_runOutside}");
        Console.WriteLine($"false iff (rho==w  <=>  every excursion with run>=2 is (P_R,V_L)) fails for {iffFails} words");
        Console.WriteLine($"excursions with exactly one odd letter: {oneRunTotal}, of type P_L {oneRunPL}, P_R {oneRunPR}");
        Console.WriteLine("distribution of w - rho: " + string.Join(", ", diff.Select(kv => kv.Key + ":" + kv.Value)));
        Console.WriteLine($"[reduction] |w| > N_s(delta0) for some start: {wRedViol}; (P_R,V_L) peak outside the band {peakBandViol}; distortion violations {distViol}; largest observed |log2 ratio - g-diff| / eps is {maxDistGap:F6} (absolute)");
    }
}
