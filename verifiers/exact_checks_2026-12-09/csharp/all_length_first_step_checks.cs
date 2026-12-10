// Unrestricted first-step partners: finite interval certificate, tail constants, and the short pullback.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using BitOperations = System.Numerics.BitOperations;

class P
{
    static int bad = 0;
    static void Check(string name, bool ok, string info = "") { if (!ok) bad++; Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name} {info}"); }
    static BigInteger T(BigInteger x) => x.IsEven ? x / 2 : (3 * x + 1) / 2;
    static void Main()
    {
        BigInteger M = 2075 * (BigInteger.One << 60), A = M, B = 2 * M, Q = M / 2;
        var p3 = Enumerable.Range(0, 200).Select(i => BigInteger.Pow(3, i)).ToArray();
        BigInteger Two(int e) => BigInteger.One << e;
        const int D = 70, k = 64, b = 36;
        // surviving words of length D (every prefix coefficient above 1)
        var cur = new Dictionary<int, BigInteger> { [0] = 1 };
        for (int j = 1; j <= D; j++) { var nx = new Dictionary<int, BigInteger>(); foreach (var kv in cur) foreach (int bit in new[] { 0, 1 }) { int a = kv.Key + bit; if (p3[a] > Two(j)) nx[a] = nx.GetValueOrDefault(a) + kv.Value; } cur = nx; }
        BigInteger ND = cur.Values.Aggregate(BigInteger.Zero, (s, v) => s + v);
        // stopped proper words with full length <= D: prefix u (j letters, odd c), then 1, then 2s zeros
        BigInteger SD = 0;
        for (int s = 1; 2 * s + 1 <= D; s++)
        {
            var live = new Dictionary<int, BigInteger> { [0] = 1 };           // non-contracting prefixes, read backwards
            for (int j = 1; j + 1 + 2 * s <= D; j++)
            {
                var nx = new Dictionary<int, BigInteger>();
                foreach (var kv in live)
                {
                    nx[kv.Key] = nx.GetValueOrDefault(kv.Key) + kv.Value;
                    int c = kv.Key + 1;
                    if (Two(2 * s + j) < p3[c]) SD += kv.Value; else nx[c] = nx.GetValueOrDefault(c) + kv.Value;
                }
                live = nx;
            }
        }
        (BigInteger n, BigInteger d) H = (0, 1);
        for (int i = 1; i <= D; i++) { var two = Two((int)p3[i].GetBitLength()); BigInteger n = i * two, d = 2 * (two - p3[i]); if (n * H.d > H.n * d) H = (n, d); }
        BigInteger a0 = (2 * A - 1 + 2) / 3, PD = ((B - a0 + Two(D) - 1) / Two(D)) * ND;
        BigInteger Y = 3 * M - 1;
        BigInteger binom = 0, c64 = 1; var row = new BigInteger[k + 1]; for (int r = 0; r <= k; r++) { row[r] = c64; c64 = c64 * (k - r) / (r + 1); }
        for (int r = b + 1; r <= k; r++) binom += row[r];
        BigInteger low = (p3[b] * Y * Two(b) + (p3[b] - Two(b)) * Two(k)) / (Two(k) * Two(b));     // floor(3^b Y/2^k + (3/2)^b - 1)
        BigInteger V = low + ((Q + Two(k) - 1) / Two(k)) * binom;
        BigInteger Cn = BigInteger.Parse("7317203770900429527703"), Cd = BigInteger.Parse("193710244500000000000000");
        BigInteger beta_n = BigInteger.Parse("22467302370527"), beta_d = BigInteger.Parse("500000000000000");
        Check("C* = beta - (15370913 - 12596734)/3^18", (beta_n * p3[18] - (15370913 - 12596734) * beta_d) * Cd == Cn * beta_d * p3[18]);
        BigInteger most = (Cn * Q + Cd - 1) / Cd + SD + k * PD + V;
        Check("N70", ND == BigInteger.Parse("1241503538986719152"), $"{ND}");
        Check("S70", SD == BigInteger.Parse("37296787882593159"), $"{SD}");
        Check("H(70) below 1799 and below M", H.n < 1799 * H.d && H.n < M * H.d, $"{(double)H.n / (double)H.d:F3}");
        Check("P70 and V(64,36)", PD == BigInteger.Parse("3724510616960157456") && V == BigInteger.Parse("214532258029274356242"), $"{PD}, {V}");
        Check("no-partner lower count", Q - most == BigInteger.Parse("698034270932397418216"), $"{Q - most} of {Q} ({(double)((Q - most) * 100000000 / Q) / 1e6:F6}%)");
        double p = Math.Log(2) / Math.Log(3), h = -(p * Math.Log2(p) + (1 - p) * Math.Log2(1 - p));
        Check("entropy margin above 1/20 and the integer inequality", 1 - h > 0.05 && BigInteger.Pow(31, 20) < 2 * BigInteger.Pow(30, 20), $"1-h = {1 - h:F9}");
        // orbit-union lemma on all maps of at most 5 points
        bool orb = true; long cases = 0;
        for (int n = 1; n <= 4; n++)
            for (int code = 0; code < (int)Math.Pow(n, n); code++)
            {
                var f = new int[n]; int c = code; for (int i = 0; i < n; i++) { f[i] = c % n; c /= n; }
                for (int seeds = 0; seeds < (1 << n); seeds++)
                {
                    var Vset = 0; int P2 = 0; for (int i = 0; i < n; i++) if ((seeds >> i & 1) == 1) { P2++; int x = i; while ((Vset >> x & 1) == 0) { Vset |= 1 << x; x = f[x]; } }
                    for (int J = 0; J < (1 << n); J++) for (int t = 0; t <= 5; t++)
                    {
                        int img = 0; for (int i = 0; i < n; i++) if ((J >> i & 1) == 1) { int x = i; for (int u = 0; u < t; u++) x = f[x]; img |= 1 << x; }
                        if (BitOperations.PopCount((uint)(Vset & J)) > BitOperations.PopCount((uint)img) + t * P2) orb = false; cases++;
                    }
                }
            }
        Check("orbit-union inequality on all maps of at most 4 points", orb, $"{cases} cases");
        // the short pullback: detour s = 1, k = 4 in the hard cylinder
        BigInteger x0 = BigInteger.Parse("6207957767832752623"), step = BigInteger.Parse("1494186269970473680896"); bool sp = step == 81 * Two(64);
        foreach (var h2 in new BigInteger[] { 0, 2, 3, BigInteger.Pow(10, 9) })
        { BigInteger x = x0 + step * h2, m = 32 * (2 * x + 1) / 81 - 1, y = m; for (int i = 0; i < 7; i++) y = T(y); if (y != T(x) || !(m <= x - 2) || (2 * x + 1) % 81 != 0) sp = false; }
        BigInteger x2 = x0 + step * 2, m2 = 32 * (2 * x2 + 1) / 81 - 1;
        Check("short pullback and its base-linked member", sp && x2 > M && x2 < 2 * M && m2 < M && x2 == BigInteger.Parse("2994580497708780114415"), $"m = {m2}");
        Console.WriteLine($"TOTAL failures {bad}");
    }
}

