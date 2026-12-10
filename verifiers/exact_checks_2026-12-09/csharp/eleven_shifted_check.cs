// Shifted targets: lift counts A_k, anchor optima D_k(4), D_k(7) by a table over residues mod 3^(k-1),
// the zero-prefix certificate minima, the constructed earlier-correction family, the counting family z=128t+95.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Shifted
{
    public static string Lifts()
    {
        // residues mod 2^(k^2) passing ||d/2^(j^2)|| < 1/32 for j<=k, by lifting
        List<long> cur = new List<long>(); cur.Add(0); StringBuilder sb = new StringBuilder("A_k:");
        for (int k = 1; k <= 6; k++)
        {
            long q = 1L << (k * k), qp = 1L << ((k - 1) * (k - 1)); List<long> next = new List<long>();
            foreach (long d0 in cur) for (long j = 0; j < q / qp; j++) { long d = d0 + qp * j; long r = Math.Min(d, q - d); if (32 * r < q) next.Add(d); }
            cur = next; sb.Append(" " + k + ":" + cur.Count);
        }
        return sb.ToString() + "; recurrence to 7: " + ((1L << 9) * 28543 - 1);
    }
    static long Pow3(int k) { long p = 1; for (int i = 0; i < k; i++) p *= 3; return p; }
    static double Step(double[] prev, long modPrev, long r, int k)
    {
        // D_k(r) = max_d 2^-d (1/2 + 3/2 D_{k-1}((2^(d+1) r - 1)/3)), r mod 3^k
        if (r % 3 == 0) return -1;
        long mod = modPrev * 3; long t = (2 * r) % mod; double best = -1, scale = 1;
        for (int d = 0; d <= 60; d++)
        {
            if (t % 3 == 1)
            {
                long child = ((t - 1) / 3) % modPrev; double c = k == 1 ? 0 : prev[child];
                if (c >= 0) { double v = scale * (0.5 + 1.5 * c); if (v > best) best = v; }
            }
            t = (2 * t) % mod; scale *= 0.5;
            if (best > 0 && scale * (Math.Pow(1.5, k) - 1) <= best) break;
        }
        return best;
    }
    public static string Anchors()
    {
        StringBuilder sb = new StringBuilder(); double[] prev = { 0 }; long modPrev = 1; double maxv = 0;
        double q4 = 1, q7 = 1;
        for (int k = 1; k <= 16; k++)
        {
            long mod = modPrev * 3;
            double d4 = Step(prev, modPrev, 4 % mod, k), d7 = Step(prev, modPrev, 7 % mod, k);
            q4 *= (6.0 * k + 3) / (6 * k + 4); q7 *= (6.0 * k + 21) / (6 * k + 22);
            if (d4 > maxv) maxv = d4; if (d7 > maxv) maxv = d7;
            sb.Append("(" + k + "," + d4.ToString("F9") + "," + d7.ToString("F9") + "," + (4 * (1 - q4)).ToString("F6") + "," + (7 * (1 - q7)).ToString("F6") + ")");
            if (k == 16) break;
            double[] cur = new double[mod]; for (long r = 0; r < mod; r++) cur[r] = Step(prev, modPrev, r, k); prev = cur; modPrev = mod; GC.Collect();
        }
        return sb.ToString() + "\nmax " + maxv + "; printed: D1=1/4,1/4 D2=" + 5.0 / 8 + "," + 7.0 / 64 + " D3=" + 53.0 / 128 + "," + 37.0 / 256 + " D5=" + 347.0 / 512 + "," + 485.0 / 2048 + " D8=" + 97823.0 / 131072 + "," + 31769.0 / 131072 + " D12=" + 26335205.0 / 33554432 + "," + 7955717.0 / 33554432 + " D16=" + 13576627135.0 / 17179869184 + "," + 1094327839.0 / 4294967296;
    }
    public static string Certificates()
    {
        StringBuilder sb = new StringBuilder();
        foreach (int[] ps in new int[][] { new int[] { 2, 3 }, new int[] { 2, 3, 5 } })
        {
            double best = 1e300; int[] J = new int[ps.Length];
            int total = (int)Math.Pow(9, ps.Length);
            for (int code = 0; code < total; code++)
            {
                int c = code; for (int i = 0; i < ps.Length; i++) { J[i] = c % 9; c /= 9; }
                double logQ = 0; for (int i = 0; i < ps.Length; i++) logQ += J[i] * J[i] * Math.Log(ps[i]);
                double worst = 0; for (int i = 0; i < ps.Length; i++) { double v = Math.Exp(logQ - (J[i] + 1) * (J[i] + 1) * Math.Log(ps[i])); if (v > worst) worst = v; }
                if (worst < best) best = worst;
            }
            sb.Append("min certificate " + ps.Length + " primes: " + best.ToString("F6") + "; ");
        }
        return sb.ToString();
    }
    static BigInteger T(BigInteger n) { return n.IsEven ? n >> 1 : (3 * n + 1) >> 1; }
    public static string Earlier(int[][] mk)
    {
        double al = Math.Log(2) / Math.Log(3); StringBuilder sb = new StringBuilder();
        foreach (int[] c in mk)
        {
            int m = c[0], k = c[1];
            double Rm = 243.0 / 32 * Math.Pow(3, -((m * al) % 1.0));
            int r = 1; while (Rm * Math.Pow(1.5, r) * Math.Pow(0.75, k) <= 3) r++;
            double rho = Rm * Math.Pow(1.5, r) * Math.Pow(0.75, k);
            StringBuilder w = new StringBuilder("11111"); for (int j = 1; j <= m; j++) w.Append((int)(Math.Floor(j * al) - Math.Floor((j - 1) * al)));
            w.Append(new string('1', r)); for (int i = 0; i < k; i++) w.Append("10"); string word = w.ToString(); int len = word.Length;
            // y = T^len(z) = 6 mod 64 : prescribe six further parity letters of 6 : 0,1,1,0,0,0
            string full = word + "011000";
            BigInteger z = 0, a = 0, step = 1, p3 = 1;
            for (int i = 0; i < full.Length; i++)
            {
                if ((a.IsEven ? '0' : '1') != full[i]) { z += step; a += p3; }
                if (full[i] == '1') { a = (3 * a + 1) >> 1; p3 *= 3; } else a >>= 1; step <<= 1;
            }
            // adjust the residue so that the endpoint is 6 mod 64
            BigInteger y0 = z; for (int i = 0; i < len; i++) y0 = T(y0);
            BigInteger period = BigInteger.One << len; z = z % period; while (true) { BigInteger t = z; for (int i = 0; i < len; i++) t = T(t); if (t % 64 == 6) break; z += period; }
            if (z < 1000) z += period * 64;
            BigInteger n = z, min = -1; int hits = 0, hitAt = -1; HashSet<BigInteger> seen = new HashSet<BigInteger>(); bool parity = true; double R = 1, A = 0, Abefore = 0;
            int before = 5 + m + r; BigInteger y = 0;
            for (int i = 1; i <= len + 400; i++)
            {
                if (i - 1 < len)
                {
                    bool odd = !n.IsEven; parity &= odd == (word[i - 1] == '1');
                    if (odd) { A += 1 / (3 * R); R *= 1.5; } else R *= 0.5;
                    if (i == before) Abefore = A;
                }
                n = T(n); if (i == len) y = n; if (n < z + 2) break; if (min < 0 || n < min) min = n;
                if (n % 6 == 4) { BigInteger x = (n - 1) / 3; if (x > z && 2 * x <= 3 * z + 1 && min >= x && !seen.Contains(n)) { hits++; hitAt = i; } }
                seen.Add(n);
            }
            int v = 0; BigInteger e = y - 1; while (e % 3 == 0) { e /= 3; v++; }
            sb.Append("m=" + m + " k=" + k + " r=" + r + " rho=" + rho.ToString("F4") + " parity " + parity + " hits " + hits + " at " + hitAt + " len " + len + " v3=" + v + " zbits " + (int)Math.Ceiling(BigInteger.Log(z, 2)) + (z < 100000000 ? " z=" + z : "") + " Abefore " + Abefore.ToString("F6") + " Afull " + A.ToString("F6") + " tail " + ((1 - Math.Pow(0.75, k)) / rho).ToString("F6") + "\n");
        }
        sb.Append("limits " + (16 / (243 * Math.Log(3))).ToString("F10") + " " + (16 / (243 * Math.Log(3) * Math.Log(2))).ToString("F10"));
        return sb.ToString();
    }
    public static string Family()
    {
        int bad = 0;
        for (long t = 0; t < 2000; t++)
        {
            long z = 128 * t + 95, n = z; long min = long.MaxValue; string w = ""; for (int i = 0; i < 6; i++) { w += (n & 1) == 1 ? "1" : "0"; n = (n & 1) == 1 ? (3 * n + 1) / 2 : n / 2; if (n < min) min = n; }
            long x = 162 * t + 121; if (w != "111110" || n != 486 * t + 364 || n != 3 * x + 1 || min < x || x <= z || 2 * x > 3 * z + 1) bad++;
        }
        return "family z=128t+95 failures " + bad + " of 2000";
    }
}
