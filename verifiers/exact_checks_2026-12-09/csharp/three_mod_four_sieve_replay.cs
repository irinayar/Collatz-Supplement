// Independent replay of the 3 mod 4 sieve: depth-first over parity words of x = 4K+3, first prefix with 3^b < 2^j.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

class P
{
    static void Main()
    {
        foreach (int D in new[] { 20, 24, 28 })
        {
            long classes = 0, covered = 0, surviving = 0, bad = 0;
            var exceptional = new SortedSet<long>();
            // node: K = r mod 2^(j-2); T^j(4r+3) = (A(4r+3)+C)/2^j with A = 3^b
            void Walk(long r, int j, long A, long C, long z)
            {
                long two = 1L << j;
                if (j > 2 && A < two)
                {
                    classes++; covered += 1L << (D - j);
                    // failures of T^j(4K+3) < 4K inside the class: K <= (3A + C) / (4(2^j - A))
                    long bound = (3 * A + C) / (4 * (two - A));
                    long step = 1L << (j - 2);
                    for (long K = r; K <= bound; K += step) exceptional.Add(K);
                    // direct check of the first admissible member above the bound and of K = r + step * 7
                    foreach (long K in new[] { r + step * (bound / step + 1), r + step * 1000 })
                    {
                        BigInteger v = 4 * (BigInteger)K + 3; int first = -1; int odd = 0;
                        for (int i = 1; i <= j; i++) { if (!v.IsEven) { odd++; v = (3 * v + 1) / 2; } else v /= 2; if (first < 0 && BigInteger.Pow(3, odd) < (BigInteger.One << i)) first = i; }
                        if (first != j || (K > bound && !(v < 4 * (BigInteger)K))) bad++;
                    }
                    return;
                }
                if (j == D) { surviving++; return; }
                long m = 1L << (j - 2);
                // children K = r and r + 2^(j-2): states z and z + A
                foreach (var (r2, z2) in new[] { (r, z), (r + m, z + A) })
                {
                    if ((z2 & 1) == 1) Walk(r2, j + 1, 3 * A, 3 * C + two, (3 * z2 + 1) / 2);
                    else Walk(r2, j + 1, A, C, z2 / 2);
                }
            }
            // start at depth 2: both first steps odd for 4r+3, T^2(3) = 8, A = 9, C = 5
            Walk(0, 2, 9, 5, 8);
            Console.WriteLine($"D={D}: stopped classes {classes}, covered {covered}, surviving {surviving}, sum ok {covered + surviving == 1L << (D - 2)}, direct-check failures {bad}, exceptional K = {{{string.Join(",", exceptional)}}}");
        }
    }
}
