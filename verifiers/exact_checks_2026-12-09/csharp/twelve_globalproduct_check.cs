// G3: replay of the finite parts of the adapted reciprocal-sum bound for paths above D (exact rationals), the rounded-state count (1000 steps),
// the product bounds 133/100 and 6633/5000 and the anchor bounds; plus a floating-point scan of the low range n < 2^20 (maximum of the correction product).
// The hypothesis H(D) (every 1 <= n <= D has a terminating trajectory of length <= 2456) is NOT checked here.
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Text;

public static class GlobalProduct
{
    struct Q
    {
        public BigInteger n, d;
        public Q(BigInteger n, BigInteger d) { if (d.Sign < 0) { n = -n; d = -d; } BigInteger g = BigInteger.GreatestCommonDivisor(BigInteger.Abs(n), d); if (g > 1) { n /= g; d /= g; } this.n = n; this.d = d; }
        public static Q operator +(Q a, Q b) { return new Q(a.n * b.d + b.n * a.d, a.d * b.d); }
        public static Q operator -(Q a, Q b) { return new Q(a.n * b.d - b.n * a.d, a.d * b.d); }
        public static Q operator *(Q a, Q b) { return new Q(a.n * b.n, a.d * b.d); }
        public static Q operator /(Q a, Q b) { return new Q(a.n * b.d, a.d * b.n); }
        public static bool operator <(Q a, Q b) { return a.n * b.d < b.n * a.d; }
        public static bool operator >(Q a, Q b) { return a.n * b.d > b.n * a.d; }
        public static Q I(long v) { return new Q(v, 1); }
        public static Q Pw(Q b, int e) { return new Q(BigInteger.Pow(b.n, e), BigInteger.Pow(b.d, e)); }
        public string Dec(int digits) { BigInteger s = BigInteger.Pow(10, digits); BigInteger v = n * s / d; string t = BigInteger.Abs(v).ToString().PadLeft(digits + 1, '0'); return (v.Sign < 0 ? "-" : "") + t.Substring(0, t.Length - digits) + "." + t.Substring(t.Length - digits); }
    }

    static BigInteger[] RoundedCounts()
    {
        const int cap = 38, horizon = 1000;
        List<long> grid = new List<long>();
        for (int e = 3; e <= 23; e++) for (int h = 64; h <= 127; h++) grid.Add((long)h << (e - 3));
        int ov = grid.Count, ns = ov + 1;
        int[] even = new int[ns], odd = new int[ns];
        for (int i = 0; i < ov; i++)
        {
            even[i] = grid[i] < 128 ? -1 : grid.BinarySearch(grid[i] / 2);
            long need = (3 * (grid[i] + 8) + 1) / 2;
            int idx = ov; for (int j = 0; j < ov; j++) if (grid[j] >= need) { idx = j; break; }   // least grid member >= need
            odd[i] = idx;
        }
        even[ov] = ov; odd[ov] = ov;
        BigInteger[] cur = new BigInteger[ns * cap], nxt = new BigInteger[ns * cap]; BigInteger[] counts = new BigInteger[horizon + 1];
        cur[odd[0] * cap] = 1;
        for (int m = 1; m <= horizon; m++)
        {
            BigInteger c = 0; for (int i = 0; i < ns; i++) c += cur[i * cap + cap - 1]; counts[m] = c;
            if (m == horizon) break;
            for (int i = 0; i < nxt.Length; i++) nxt[i] = 0;
            for (int i = 0; i < ns; i++) for (int k = 0; k < cap; k++)
            {
                BigInteger v = cur[i * cap + k]; if (v.IsZero) continue;
                if (even[i] >= 0) nxt[even[i] * cap + k] += v;
                int kk = k + 1 < cap ? k + 1 : cap - 1; nxt[odd[i] * cap + kk] += v;
            }
            BigInteger[] t = cur; cur = nxt; nxt = t;
        }
        return counts;
    }

    public static string Run(string csvPath)
    {
        StringBuilder sb = new StringBuilder();
        BigInteger[] cnt = RoundedCounts();
        if (csvPath != null && File.Exists(csvPath))
        {
            string[] lines = File.ReadAllLines(csvPath); int same = 0, tot = 0;
            for (int i = 1; i < lines.Length; i++) { string[] p = lines[i].Split(','); if (p.Length < 2) continue; int m = int.Parse(p[0]); tot++; if (BigInteger.Parse(p[1]) == cnt[m]) same++; }
            sb.Append("counts equal to the reported table: " + same + " of " + tot + "\n");
        }
        BigInteger sumNum = 0; for (int m = 61; m <= 1000; m++) sumNum += cnt[m] << (1000 - m);
        Q S = new Q(sumNum, BigInteger.One << 1000);
        sb.Append("S = " + S.Dec(40) + " ; S < 3/32: " + (S < new Q(3, 32)) + "\n");
        BigInteger Dv = BigInteger.Parse("28019077177231758495"); Q D = new Q(Dv, 1);
        bool d1 = BigInteger.Pow(3, 37) * 24 < Dv; sb.Append("24*3^37 < D: " + d1 + "\n");
        Q b = new Q(1, 1) / D + new Q(65, BigInteger.One << 63);
        Q t1 = new Q(BigInteger.Pow(3, 600) - 1, BigInteger.One << 1001);
        Q t2 = new Q(2, 3) * Q.Pw(new Q(19, 20), 601) / new Q(1, 20);
        Q t3 = new Q(3, 5) * Q.Pw(new Q(981, 1000), 1001) / new Q(19, 1000);
        Q L = t1 + t2 + t3;
        sb.Append("b = " + b.Dec(30) + " ; L = " + L.Dec(30) + " ; (15/4)L < 10^-6: " + (new Q(15, 4) * L < new Q(1, 1000000)) + "\n");
        sb.Append("27/32 < (19/20)^3: " + (new Q(27, 32) < Q.Pw(new Q(19, 20), 3)) + " ; (5/4)^5 (2/3)^3 < (981/1000)^5: " + (Q.Pw(new Q(5, 4), 5) * Q.Pw(new Q(2, 3), 3) < Q.Pw(new Q(981, 1000), 5)) + "\n");
        Q recip = I8(1, 12) + I8(1, 13) + I8(1, 15) + I8(1, 16) + I8(1, 18) + I8(1, 19) + I8(1, 21) + I8(1, 22);
        sb.Append("sum of the eight reciprocals = " + recip.n + "/" + recip.d + " (reported 6719267/13693680): " + (recip.n == 6719267 && recip.d == 13693680) + " ; < 1/2: " + (recip < new Q(1, 2)) + "\n");
        Q H0 = new Q(15, 4) * b + new Q(9, 1) / D + new Q(15, 4) * L + new Q(15, 8) * S;
        sb.Append("H0 = " + H0.Dec(40) + "\n");
        Q cD = new Q(11 * Dv + 9, 3 * Dv + 1);
        Q H1 = cD * (b + L + recip * S) + new Q(9, 1) / D;
        sb.Append("H1 = " + H1.Dec(40) + "\n");
        // product bounds
        Q M = Q.I(1 << 20); Q r0 = new Q(BigInteger.One << 61, BigInteger.Pow(3, 32) * 993);
        foreach (int w in new int[] { 0, 1 })
        {
            Q H = w == 0 ? H0 : H1; Q a = (H + Q.I(2456) / M) / Q.I(3);
            bool small = a < Q.I(4);
            Q ex = Q.I(1) + a + a * a / Q.I(2) + a * a * a / (Q.I(6) * (Q.I(1) - a / Q.I(4)));
            Q G = r0 * ex;
            Q target = w == 0 ? new Q(133, 100) : new Q(6633, 5000);
            sb.Append((w == 0 ? "simple" : "sharper") + ": a = " + a.Dec(25) + " (0<=a<4: " + small + "), G < " + G.Dec(25) + " ; G < " + target.n + "/" + target.d + ": " + (G < target) + "\n");
            Q C = target;
            Q d4 = Q.I(4) - Q.I(4) / C; Q d7 = Q.I(7) - Q.I(2048) / (Q.I(243) * C);
            sb.Append("  D_k(4) < " + d4.n + "/" + d4.d + " ; D_k(7) < " + d7.n + "/" + d7.d + "\n");
        }
        // low scan: product 2^m/(3^k n) over the trajectory of n to 1, n < 2^20, in doubles
        double best = 0, second = 0; long argBest = 0; int maxSteps = 0;
        for (long n0 = 1; n0 < (1 << 20); n0++)
        {
            long x = n0; double prod = 1.0; int st = 0;
            while (x != 1) { if ((x & 1) == 1) { prod *= 1.0 + 1.0 / (3.0 * x); x = (3 * x + 1) / 2; } else x /= 2; st++; }
            if (st > maxSteps) maxSteps = st;
            if (prod > best) { second = best; best = prod; argBest = n0; } else if (prod > second) second = prod;
        }
        double r0d = Math.Pow(2, 61) / (Math.Pow(3, 32) * 993);
        sb.Append("low scan n<2^20 (doubles): max product " + best.ToString("F12", System.Globalization.CultureInfo.InvariantCulture) + " at n=" + argBest + ", second " + second.ToString("F12", System.Globalization.CultureInfo.InvariantCulture) + ", r0 = " + r0d.ToString("F12", System.Globalization.CultureInfo.InvariantCulture) + ", longest trajectory " + maxSteps + " shortcut steps\n");
        sb.Append(RecordTable(r0, H1));
        return sb.ToString();
    }

    // records of rho(n) = 2^m / (3^k n) over the first-descent trajectories of 1 <= n < 2^20 in four classes
    static string RecordTable(Q r0, Q H1)
    {
        StringBuilder sb = new StringBuilder();
        int LIM = 1 << 20; string[] nm = { "all", "units", "avoiding 7", "units avoiding 7" };
        double[] best = new double[4]; long[] cnt = new long[4]; long[] cntNoStart7 = new long[4];
        double[] rho = new double[LIM]; byte[] visits7 = new byte[LIM]; int[] mm = new int[LIM], kk = new int[LIM];
        for (int n0 = 1; n0 < LIM; n0++)
        {
            long x = n0; double prod = 1.0; int st = 0, od = 0; bool v7 = false;
            while (x != 1) { if (x == 7) v7 = true; if ((x & 1) == 1) { prod *= 1.0 + 1.0 / (3.0 * x); x = (3 * x + 1) / 2; od++; } else x /= 2; st++; }
            rho[n0] = prod; mm[n0] = st; kk[n0] = od; visits7[n0] = (byte)(v7 ? 1 : 0);
        }
        for (int c = 0; c < 4; c++)
        {
            bool unit = c == 1 || c == 3, av7 = c == 2 || c == 3; BigInteger bn = 0, bd = 1; int arg = 0; long count = 0;
            double mx = 0; for (int n0 = 1; n0 < LIM; n0++) { if (unit && n0 % 3 == 0) continue; if (av7 && visits7[n0] == 1) continue; count++; if (rho[n0] > mx) mx = rho[n0]; }
            for (int n0 = 1; n0 < LIM; n0++)
            {
                if (unit && n0 % 3 == 0) continue; if (av7 && visits7[n0] == 1) continue;
                if (rho[n0] < mx - 1e-9) continue;
                BigInteger num = BigInteger.Pow(2, mm[n0]), den = BigInteger.Pow(3, kk[n0]) * n0;     // rho = num/den
                if (arg == 0 || num * bd > bn * den) { bn = num; bd = den; arg = n0; }
            }
            BigInteger g = BigInteger.GreatestCommonDivisor(bn, bd);
            sb.Append("class " + nm[c] + ": count " + count + ", least maximiser " + arg + ", rho = " + (bn / g) + "/" + (bd / g) + "\n");
            if (c == 2) { rAn = bn / g; rAd = bd / g; }
            if (c == 3) { rUn = bn / g; rUd = bd / g; }
            if (c == 1) { uN = arg; }
        }
        Q rA = new Q(rAn, rAd), rUA = new Q(rUn, rUd); Q c133 = new Q(6633, 5000);
        Q BA = rA / r0 * c133, BUA = rUA / r0 * c133;
        sb.Append("B_A = " + BA.n + "/" + BA.d + " = " + BA.Dec(20) + "\nB_UA = " + BUA.n + "/" + BUA.d + " = " + BUA.Dec(20) + "\n");
        // witness u = 891793: deficits along its path to 7 and then 4
        long u = uN; long y = u; int s7 = 0, o7 = 0; while (y != 7) { if ((y & 1) == 1) { y = (3 * y + 1) / 2; o7++; } else y /= 2; s7++; }
        BigInteger d7n = 7 * BigInteger.Pow(2, s7) - u * BigInteger.Pow(3, o7); BigInteger d7d = BigInteger.Pow(2, s7);
        BigInteger d4n = 4 * BigInteger.Pow(2, s7 + 9) - u * BigInteger.Pow(3, o7 + 5); BigInteger d4d = BigInteger.Pow(2, s7 + 9);
        Q d4 = new Q(d4n, d4d), d7 = new Q(d7n, d7d);
        sb.Append("witness u=" + u + ": " + s7 + " steps with " + o7 + " odd inputs to 7; d4 = " + d4.n + "/" + d4.d + " = " + d4.Dec(18) + "; d7 = " + d7.n + "/" + d7.d + " = " + d7.Dec(18) + "\n");
        double ru = rho[u]; sb.Append("rho(u) = " + ru.ToString("F12", System.Globalization.CultureInfo.InvariantCulture) + " < B_UA and < B_A: " + (new Q((long)Math.Round(ru * 1e12), 1000000000000L) < BUA) + "\n");
        double thrA = 3 * Math.Log(ru / ((double)rAn / (double)rAd)) - 2456.0 / LIM; double thrUA = 3 * Math.Log(ru / ((double)rUn / (double)rUd)) - 2456.0 / LIM;
        sb.Append("thresholds for the raw high budget: " + thrA.ToString("F12", System.Globalization.CultureInfo.InvariantCulture) + " (all-source avoidance), " + thrUA.ToString("F12", System.Globalization.CultureInfo.InvariantCulture) + " (unit basin); audited H1 = " + H1.Dec(12) + "\n");
        return sb.ToString();
    }
    static BigInteger rAn, rAd, rUn, rUd; static int uN;
    static Q I8(long a, long b) { return new Q(a, b); }
    public static void Main(string[] args) { Console.WriteLine(Run(args.Length > 0 ? args[0] : null)); }
}
