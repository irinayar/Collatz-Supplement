// Step 40: t = 100663434 + 11132555231232*(h + 64 v), n = R + M t; fixed affine smaller origins with
// forward word of length <= 14 reaching T^s(n), s <= 98, and direct descents, for the 64 children h.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class Step40
{
    static BigInteger stride, n0; static long visits; static List<string> hits = new List<string>(); static int H, Sx;
    static void Dfs(BigInteger A, BigInteger Q, int depth, string word)
    {
        visits++;
        if (depth >= 1 && Q <= stride && A.Sign > 0 && A < n0) hits.Add("h=" + H + " s=" + Sx + " l=" + depth + " word " + word + " A=" + A + " Q=" + Q);
        if (depth == 14) return;
        Dfs(A << 1, Q << 1, depth + 1, "0" + word);
        if ((Q % 3).IsZero) { BigInteger num = (A << 1) - 1; if ((num % 3).IsZero) Dfs(num / 3, (Q << 1) / 3, depth + 1, "1" + word); }
    }
    public static string Run()
    {
        BigInteger R = BigInteger.Parse("1306224645636967"), M = BigInteger.Parse("324259173170675712"), t0 = 100663434, d = BigInteger.Parse("11132555231232");
        stride = M * d * 64; hits.Clear(); visits = 0; int descents = 0;
        for (H = 0; H < 64; H++)
        {
            n0 = R + M * (t0 + d * H); BigInteger x = n0, y = stride;
            for (Sx = 1; Sx <= 98; Sx++)
            {
                if (!y.IsEven) throw new Exception("parity not fixed");
                if (x.IsEven) { x >>= 1; y >>= 1; } else { x = (3 * x + 1) >> 1; y = (3 * y) >> 1; }
                if (x < n0 && y <= stride) descents++;
                Dfs(x, y, 0, "");
            }
        }
        StringBuilder sb = new StringBuilder("stride " + stride + " = 729*2^98: " + (stride == 729 * (BigInteger.One << 98)) + "; visits " + visits + "; descents " + descents + "; meetings " + hits.Count);
        foreach (string s in hits) sb.Append("\n" + s);
        BigInteger n = R + M * (t0 + d * 12), m = BigInteger.Parse("34766074877426164085094079659181"), ms = BigInteger.Parse("185418926295795674171523850821174");
        for (int v = 0; v < 3; v++)
        {
            BigInteger a = n + stride * v, b = m + ms * v, e = a; for (int i = 0; i < 98; i++) e = e.IsEven ? e >> 1 : (3 * e + 1) >> 1;
            sb.Append("\nv=" + v + " T^98(n)=T(m): " + (e == (3 * b + 1) / 2 && !b.IsEven) + ", m<n: " + (b < a) + " n=" + a);
        }
        sb.Append("\nn mod 3 = " + (n % 3) + ", (n+1) mod 16 = " + ((n + 1) % 16) + "; n-m = " + (n - m) + " step " + (stride - ms));
        return sb.ToString();
    }
}
