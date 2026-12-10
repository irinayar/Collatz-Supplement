// Check of K776/K777 (current article): for a legal connector W(x)=(3^d x+b)/2^B between centres u/v and u'/v',
// with E = v v' b + 2^B v u' - 3^d v' u and H = v2(E) >= 1:
//   v2(v' y + u') >= H + a  <=>  x = -(v' 3^d)^{-1} (v' b + 2^B u') mod 2^(H+B+a), and then v2(v x + u) = H exactly.
using System;
using System.Collections.Generic;
using System.Numerics;

public static class Res
{
    static int V2(BigInteger z) { if (z.IsZero) return 99; int h = 0; while (z.IsEven) { z /= 2; h++; } return h; }
    static BigInteger Mod(BigInteger a, BigInteger m) { var r = BigInteger.Remainder(a, m); return r.Sign < 0 ? r + m : r; }
    static BigInteger Inv(BigInteger a, BigInteger m) { return BigInteger.ModPow(Mod(a, m), m / 2 - 1, m); } // m=2^k, k>=3
    public static void Main()
    {
        // centres of expanding words: (1): 1/1, (1,2): 5/1, (1,1,2): 19/11, (1,1,1,3)?: computed below
        var centres = new List<int[]>();
        foreach (var w in new[] { new[] { 1 }, new[] { 1, 2 }, new[] { 1, 1, 2 }, new[] { 1, 1, 1, 2 }, new[] { 1, 1, 3 } })
        {
            BigInteger b = 0; int A = 0; int d = w.Length; for (int i = 0; i < d; i++) { b = 3 * b + BigInteger.Pow(2, A); A += w[i]; }
            BigInteger p = BigInteger.Pow(3, d), q = BigInteger.Pow(2, A); if (p <= q) continue;
            BigInteger g = BigInteger.GreatestCommonDivisor(b, p - q); centres.Add(new[] { (int)(b / g), (int)((p - q) / g) });
        }
        long tested = 0, resonant = 0, bad = 0, hits = 0;
        // connector words: all valuation words with d<=3, valuations <=3
        var words = new List<int[]>();
        for (int d = 1; d <= 3; d++) { int n = (int)Math.Pow(3, d); for (int c = 0; c < n; c++) { var w = new int[d]; int x = c; for (int i = 0; i < d; i++) { w[i] = 1 + x % 3; x /= 3; } words.Add(w); } }
        foreach (var w in words)
        {
            int d = w.Length; BigInteger b = 0; int B = 0; for (int i = 0; i < d; i++) { b = 3 * b + BigInteger.Pow(2, B); B += w[i]; }
            BigInteger p = BigInteger.Pow(3, d), q = BigInteger.Pow(2, B);
            foreach (var c1 in centres) foreach (var c2 in centres)
                {
                    if (c1[0] == c2[0] && c1[1] == c2[1]) continue;
                    BigInteger u = c1[0], v = c1[1], u2 = c2[0], v2 = c2[1];
                    BigInteger E = v * v2 * b + q * v * u2 - p * v2 * u; if (E.IsZero) continue; int H = V2(E); if (H < 1) continue;
                    resonant++;
                    for (int a = 1; a <= 4; a++)
                    {
                        BigInteger mod = BigInteger.Pow(2, H + B + a); BigInteger cls = Mod(-Inv(v2 * p, mod) * (v2 * b + q * u2), mod);
                        // legal x: odd, follows word w; scan x < 2^16
                        for (long x = 1; x < (1 << 16); x += 2)
                        {
                            long z = x; bool legal = true; for (int i = 0; i < d && legal; i++) { long t = 3 * z + 1; int k = 0; while ((t & 1) == 0) { t >>= 1; k++; } if (k != w[i]) legal = false; z = t; }
                            if (!legal) continue; tested++;
                            BigInteger y = z; bool deep = V2(v2 * y + u2) >= H + a; bool inClass = Mod(x - cls, mod).IsZero;
                            if (deep != inClass) bad++;
                            if (deep) { hits++; if (V2(v * x + u) != H) bad++; }
                        }
                    }
                }
        }
        Console.WriteLine("centres " + centres.Count + ", connector/centre pairs with H>=1: " + resonant + ", legal (x,a) tested " + tested + ", deep recharges " + hits + ", failures " + bad);
    }
}
