// Boxes r mod 2^k (k <= 11): (1) the eleven stated whole-box meetings; (2) complete search for a whole-box
// direct descent or fixed affine smaller meeting at a source step j <= k; (3) the share without a coefficient
// crossing through total step T and the bound 1-(2/3)s.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Boxes
{
    // affine class a + b v after one shortcut step; b must be even
    static void Step(ref long a, ref long b) { if ((b & 1) != 0) throw new Exception("parity not fixed"); if ((a & 1) == 0) { a >>= 1; b >>= 1; } else { a = (3 * a + 1) >> 1; b = (3 * b) >> 1; } }
    public static string Meeting(long r, long mr, long ms, int l)
    {
        long a = r, b = 2048; for (int j = 0; j < 11; j++) Step(ref a, ref b);
        long c = mr, d = ms; for (int j = 0; j < l; j++) Step(ref c, ref d);
        bool ok = a == c && b == d && mr > 0 && mr < r && ms <= 2048;
        return r + ":" + (ok ? "ok" : "FAIL");
    }
    static long stride, rr; static string found;
    static void Inv(long A, long B, int l, string word, int j)
    {
        if (found != null) return;
        if (l >= 1 && B <= stride && A > 0 && A < rr) { found = "j=" + j + " l=" + l + " m=" + A + "+" + B + "v"; return; }
        if (l >= j) return;   // slope of m is at least stride * 2^(l-j)
        Inv(2 * A, 2 * B, l + 1, "0" + word, j);
        if (B % 3 == 0) { long num = 2 * A - 1; if (num > 0 && num % 3 == 0) Inv(num / 3, 2 * B / 3, l + 1, "1" + word, j); }
    }
    public static string Search(long r, long modulus)
    {
        int k = 0; while ((1L << k) < modulus) k++;
        long a = r, b = modulus; stride = modulus; rr = r; found = null;
        for (int j = 1; j <= k; j++)
        {
            Step(ref a, ref b);
            if (a < r && b <= modulus) return "descent j=" + j;
            Inv(a, b, 0, "", j);
            if (found != null) return found;
        }
        return null;
    }
    public static double NoCross(long r, long modulus, int T)
    {
        int k = 0; while ((1L << k) < modulus) k++;
        long x = r; int odd = 0; double[] p3 = new double[T + 2];
        for (int j = 1; j <= k; j++) { if ((x & 1) == 1) { odd++; x = (3 * x + 1) >> 1; } else x >>= 1; if (j <= T && odd * Math.Log(3) < j * Math.Log(2)) return 0; }
        Dictionary<int, double> cur = new Dictionary<int, double>(); cur[odd] = 1;
        for (int j = k + 1; j <= T; j++)
        {
            Dictionary<int, double> next = new Dictionary<int, double>();
            foreach (KeyValuePair<int, double> kv in cur)
                for (int bit = 0; bit < 2; bit++)
                {
                    int o = kv.Key + bit; if (o * Math.Log(3) < j * Math.Log(2)) continue;
                    double v; next.TryGetValue(o, out v); next[o] = v + kv.Value / 2;
                }
            cur = next;
        }
        double s = 0; foreach (double v in cur.Values) s += v; return s;
    }
}
