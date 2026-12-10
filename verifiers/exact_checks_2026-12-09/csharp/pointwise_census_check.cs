// Independent check of the proper-partner census for odd 3 <= x <= 100001, and of the local certificate on every x <= 3001.
using System;
using System.Collections.Generic;

class P
{
    static long T(long v) => (v & 1) == 0 ? v >> 1 : (3 * v + 1) >> 1;
    static void Main()
    {
        const int X = 100001;
        var len = new int[X + 1]; var org = new int[X + 1]; var peak = new long[X + 1];
        for (int i = 0; i <= X; i++) { len[i] = int.MaxValue; peak[i] = long.MaxValue; }
        for (int m = 1; m < X; m++)
        {
            long v = m, hi = m; int r = 0;
            while (true)
            {
                if (v % 6 == 4) { long x = (v - 1) / 3; if (x > m && x <= X) { if (r + 1 < len[x]) { len[x] = r + 1; org[x] = m; } if (hi < peak[x]) peak[x] = hi; } }
                if (v == 1) break;
                v = T(v); r++; if (v > hi) hi = v;
            }
        }
        int pos = 0, neg = 0, maxLen = 0, xLen = 0; long maxPk = 0, xPk = 0;
        for (int x = 3; x <= X; x += 2)
        {
            if (len[x] == int.MaxValue) { neg++; continue; }
            pos++; if (len[x] > maxLen) { maxLen = len[x]; xLen = x; } if (peak[x] > maxPk) { maxPk = peak[x]; xPk = x; }
        }
        Console.WriteLine($"positive {pos}, negative {neg}, share {(double)pos / (pos + neg):F5}");
        Console.WriteLine($"largest shortest length {maxLen} at x={xLen} from m={org[xLen]}; largest smallest peak {maxPk} at x={xPk}");
        Console.WriteLine($"x=837 length {len[837]}; 837^8 < 2^80: {System.Numerics.BigInteger.Pow(837, 8) < (System.Numerics.BigInteger.One << 80)}");
        // local certificate on all odd x <= 3001: decision and bounds agree with the census
        int bad = 0;
        for (int x = 3; x <= 3001; x += 2)
        {
            long q = 3L * x + 1; bool hit = false, allBelow = true; int D = 0; long Pm = 0; int band = 0;
            for (long m = (2L * x - 1 + 2) / 3; m < x; m++)
            {
                if ((m & 1) == 0) continue; band++;
                var seen = new HashSet<long> { m }; long v = m; int d = 0;
                while (true)
                {
                    v = T(v); d++; if (v > Pm) Pm = v; if (v == q) hit = true;
                    if (v < x) break; if (!seen.Add(v)) { allBelow = false; break; }
                }
                if (d > D) D = d;
            }
            bool census = len[x] != int.MaxValue;
            if (band != (x + 1) / 6 || hit != census) bad++;
            if (census && (len[x] > (allBelow ? D - 1 : D) || peak[x] > Math.Max(Pm, q))) bad++;
        }
        Console.WriteLine($"local certificate disagreements: {bad}");
    }
}
