// All odd 13-smooth n up to 10^30 with (3n+1)/2 also 13-smooth; and the two path exceptions n = 3, 7.
using System;
using System.Collections.Generic;

class P
{
    static void Main()
    {
        UInt128 limit = 1; for (int i = 0; i < 30; i++) limit *= 10;
        int[] primes = { 3, 5, 7, 11, 13 };
        var list = new List<UInt128> { 1 };
        foreach (int p in primes)
        {
            int count = list.Count;
            for (int i = 0; i < count; i++) { UInt128 v = list[i]; while (v <= limit / (uint)p) { v *= (uint)p; list.Add(v); } }
        }
        var V = new List<UInt128>();
        foreach (var n in list)
        {
            UInt128 t = (3 * n + 1) >> 1;
            foreach (int p in new[] { 2, 3, 5, 7, 11, 13 }) while (t % (uint)p == 0) t /= (uint)p;
            if (t == 1) V.Add(n);
        }
        V.Sort();
        Console.WriteLine($"odd 13-smooth n up to 10^30 tested: {list.Count}; members of V: {V.Count}: {string.Join(",", V)}");
        Console.WriteLine($"members not 1 mod 4: {string.Join(",", V.FindAll(v => v % 4 != 1))}; members not divisible by 3: {V.FindAll(v => v % 3 != 0).Count}");
    }
}
