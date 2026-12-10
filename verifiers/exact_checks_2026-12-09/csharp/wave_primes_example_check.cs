// Check the P = {2,...,13} example: odd t, t and T(t) 13-smooth, t = 2 mod 3 (so mu = (2t-1)/3 starts a wave).
using System;
using System.Collections.Generic;

class P
{
    static bool Smooth(UInt128 v) { foreach (uint p in new uint[] { 2, 3, 5, 7, 11, 13 }) while (v % p == 0) v /= p; return v == 1; }
    static void Main()
    {
        UInt128 limit = 1; for (int i = 0; i < 30; i++) limit *= 10;
        var list = new List<UInt128> { 1 };
        foreach (uint p in new uint[] { 3, 5, 7, 11, 13 }) { int c = list.Count; for (int i = 0; i < c; i++) { var v = list[i]; while (v <= limit / p) { v *= p; list.Add(v); } } }
        var res = new List<UInt128>();
        foreach (var t in list) if (t % 3 == 2 && t > 1 && Smooth((3 * t + 1) / 2)) res.Add(t);
        res.Sort();
        foreach (var t in res)
        {
            UInt128 mu = (2 * t - 1) / 3, v = mu; var wave = new List<UInt128> { v };
            while (v % 2 == 1) { v = (3 * v + 1) / 2; wave.Add(v); }
            Console.WriteLine($"t={t}: mu={mu}, wave {string.Join(",", wave)}, all of mu+1 and wave 13-smooth: {Smooth(mu + 1) && wave.TrueForAll(w => w == mu || Smooth(w))}");
        }
    }
}
