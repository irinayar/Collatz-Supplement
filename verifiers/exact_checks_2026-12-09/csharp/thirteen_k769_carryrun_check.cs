// K769 check: carry runs of X_r = M(3/2)^r (ChatGPT, 2026-12-07) and the link
// u_r = rho_r / 2^r with rho_r the least positive residue of -3^r M modulo 2^r (K768); growth of rho_r (Yu-type bound).
using System;
using System.Numerics;

public static class Carry
{
    public static void Main()
    {
        int R = 400; long bad = 0, steps = 0, runs = 0, badRun = 0, badLink = 0, badSwitch = 0, longPairs = 0;
        double worst = double.MaxValue; string wpos = "";
        for (int M = 1; M <= 3000; M++)
        {
            int t = 0; while ((M >> t & 1) == 0) t++; long M0 = M >> t;
            BigInteger p3 = 1, p2 = 1; BigInteger[] K = new BigInteger[R + 2]; BigInteger[] rho = new BigInteger[R + 2]; int[] e = new int[R + 1];
            for (int r = 0; r <= R + 1; r++)
            {
                BigInteger num = M * p3; BigInteger q = BigInteger.Divide(num, p2); K[r] = q + 1;            // K_r = floor(X_r)+1
                rho[r] = K[r] * p2 - num;                                                                    // 2^r u_r, in (0, 2^r]
                BigInteger lpr = BigInteger.Remainder(-num, p2); if (lpr.Sign < 0) lpr += p2; if (lpr.IsZero) lpr = p2;
                if (lpr != rho[r]) badLink++;
                p3 *= 3; p2 *= 2;
            }
            for (int r = 0; r <= R; r++)
            {
                BigInteger ee = 2 * K[r + 1] - 3 * K[r]; int ev = (int)ee; e[r] = ev; steps++;
                if (ev < -2 || ev > 1 || ((ev - (int)(K[r] % 2)) % 2 != 0)) bad++;
            }
            // zero-run length formula: L = min(v2(K_r), floor(log_{3/2}(1/u_r))) at starts of zero runs
            for (int r = 1; r <= R - 60; r++)
            {
                if (e[r] != 0 || e[r - 1] == 0) continue; runs++;
                int L = 0; while (r + L <= R && e[r + L] == 0) L++;
                int v = 0; BigInteger k = K[r]; while (k.IsEven) { k /= 2; v++; }
                // floor(log_{3/2}(2^r/rho_r)) computed exactly: largest j with 3^j rho_r <= 2^(r+j)
                int j = 0; while (BigInteger.Pow(3, j + 1) * rho[r] <= BigInteger.Pow(2, r + j + 1)) j++;
                if (L != Math.Min(v, j)) badRun++;
            }
            // switch rule: two adjacent constant runs of length >= 2 with different e need the old shifted value exhausted
            for (int r = 1; r + 4 <= R; r++)
            {
                if (e[r] == e[r - 1]) continue; int L1 = 0; while (r + L1 <= R && e[r + L1] == e[r]) L1++;
                int s = r + L1; if (s + 2 > R) continue; int L2 = 0; while (s + L2 <= R && e[s + L2] == e[s]) L2++;
                if (L1 >= 2 && L2 >= 2) { longPairs++; BigInteger z = K[s] + e[r]; int h = 0; while (!z.IsZero && z.IsEven) { z /= 2; h++; } if (h > 1) badSwitch++; }
            }
            // growth of rho: log2(rho'_r) * log2(r) / (r - t), with rho' = rho_r / 2^t, for r >= 20
            for (int r = 20; r <= R; r++)
            {
                double lr = BigInteger.Log(rho[r] / BigInteger.Pow(2, t), 2); double v = Math.Max(lr, Math.Log(M0, 2)) * Math.Log(r, 2) / (r - t);
                if (v < worst) { worst = v; wpos = "M=" + M + " r=" + r + " log2 rho'=" + lr.ToString("F2"); }
            }
        }
        Console.WriteLine("steps " + steps + ", bad corrections " + bad + "; u=rho/2^r link failures " + badLink);
        Console.WriteLine("zero runs " + runs + ", run-length formula failures " + badRun);
        Console.WriteLine("adjacent long runs " + longPairs + ", switch-rule failures " + badSwitch);
        Console.WriteLine("min of log2 max(M0,rho') * log2 r / (r-t) over M<=3000, 20<=r<=400: " + worst.ToString("F3") + " at " + wpos);
    }
}
