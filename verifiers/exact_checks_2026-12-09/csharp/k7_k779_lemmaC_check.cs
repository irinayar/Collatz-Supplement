// Check of Lemma C (ThreePrimes chat, 2026-12-07 23:50): n = 2^k t - 1 with t odd, t = 3^k (mod 4), meets n-1 at step k+2
// under the shortcut map T, with equal numbers of odd steps; also report the first meeting step and the odd counts.
using System;
using System.Numerics;

public static class LemmaC
{
    static BigInteger T(BigInteger x, ref int odd) { if (!x.IsEven) { odd++; return (3 * x + 1) / 2; } return x / 2; }
    public static void Main()
    {
        int bad = 0, cases = 0, notFirst = 0;
        for (int k = 1; k <= 40; k++)
        {
            int r = (int)BigInteger.ModPow(3, k, 4);
            for (int t = r; t < r + 4 * 25; t += 4)
            {
                BigInteger n = BigInteger.Pow(2, k) * t - 1, m = n - 1; int on = 0, om = 0; BigInteger x = n, z = m; int first = -1;
                for (int j = 1; j <= k + 2; j++) { x = T(x, ref on); z = T(z, ref om); if (x == z && first < 0) first = j; }
                cases++;
                if (!(x == z && on == om)) bad++;
                if (first != k + 2) notFirst++;
            }
        }
        Console.WriteLine("cases " + cases + " (k<=40, 25 values of t each), failures (no meeting at k+2 with equal counts) " + bad + ", meeting earlier than k+2: " + notFirst);
        // the wrong residue t = 3^k + 2 mod 4 must not meet at k+2
        int wrongMeet = 0; for (int k = 1; k <= 30; k++) { int r = ((int)BigInteger.ModPow(3, k, 4) + 2) % 4; for (int t = r; t < r + 40; t += 4) { BigInteger n = BigInteger.Pow(2, k) * t - 1, m = n - 1; int on = 0, om = 0; BigInteger x = n, z = m; for (int j = 1; j <= k + 2; j++) { x = T(x, ref on); z = T(z, ref om); } if (x == z && on == om) wrongMeet++; } }
        Console.WriteLine("other odd residue of t: meetings at k+2 with equal counts " + wrongMeet);
    }
}
