// How many never-descended parity words survive C08 applied at every state whose coefficient is below 2,
// and in addition the predecessor (2z-1)/3 after an even run of even length when the coefficient is below 3/2.
using System;
using System.Linq;
using System.Numerics;

class P
{
    static void Main()
    {
        // state: a = number of odd letters; mode 0 = last letter even or start, 1 = in a run that started high,
        // 2 = in a run that started below 2, 3 = one even letter after such a run (next must be odd)
        // c08 off: restriction ignored. anc on: also track the parity of the trailing even run.
        double log2 = Math.Log(2), log3 = Math.Log(3);
        foreach (var (name, c08, anc) in new[] { ("never descended", false, false), ("after C08 at low states", true, false), ("after both rules", true, true) })
        {
            int N = 6000; var cur = new double[N + 2, 5]; cur[0, 0] = 1; double logScale = 0;
            Console.WriteLine($"== {name}");
            for (int i = 0; i < N; i++)
            {
                var nx = new double[N + 2, 5]; double total = 0;
                for (int a = 0; a <= i; a++)
                    for (int m = 0; m < 5; m++)
                    {
                        double v = cur[a, m]; if (v == 0) continue;
                        // odd letter
                        {
                            bool lowStart = a * log3 - i * log2 < log2;          // coefficient 3^a/2^i < 2
                            int to = m == 1 ? 1 : m == 2 ? 2 : (c08 && lowStart ? 2 : 1);
                            if ((a + 1) * log3 > (i + 1) * log2) { nx[a + 1, to] += v; total += v; }
                        }
                        // even letter (forbidden after one even following a low run)
                        if (m != 3 && a * log3 > (i + 1) * log2)
                        {
                            // modes 0 and 4 carry the parity of the trailing even run: 0 = even length (or none), 4 = odd length
                            int to = m == 2 ? 3 : (m == 1 ? 4 : (m == 0 ? 4 : 0));
                            if (anc && to == 0 && a * log3 - (i + 1) * log2 < Math.Log(1.5)) continue;   // predecessor (2z-1)/3 is smaller
                            nx[a, to] += v; total += v;
                        }
                    }
                // renormalise
                for (int a = 0; a <= i + 1; a++) for (int m = 0; m < 5; m++) nx[a, m] /= 2;
                total /= 2;
                cur = nx;
                if (i + 1 == 20 || i + 1 == 50 || i + 1 == 100 || i + 1 == 200 || i + 1 == 500 || i + 1 == 1000 || i + 1 == 2000 || i + 1 == 4000 || i + 1 == 6000)
                    Console.WriteLine($"n={i + 1,5}  density of survivors {total:E10}");
            }
        }
        // exact small check against actual integers: survivors modulo 2^22
        int K = 22; long sv0 = 0, sv1 = 0, wrong = 0;
        for (long r = 0; r < (1L << K); r++)
        {
            // parity word of length K of the representative r + 2^K
            long x = r + (1L << K); var w = new int[K]; long y = x; var st = new long[K + 1]; st[0] = x;
            for (int i = 0; i < K; i++) { w[i] = (int)(y & 1); y = (y & 1) == 1 ? (3 * y + 1) / 2 : y / 2; st[i + 1] = y; }
            int a = 0; bool alive = true; for (int i = 0; i < K; i++) { a += w[i]; if (!(a * log3 > (i + 1) * log2)) { alive = false; break; } }
            if (!alive) continue; sv0++;
            bool hit = false; a = 0;
            for (int i = 0; i < K && !hit; i++)
            {
                if (w[i] == 1 && (i == 0 || w[i - 1] == 0) && a * log3 - i * log2 < log2)
                {
                    int j = i; while (j < K && w[j] == 1) j++;
                    if (j + 1 < K && w[j] == 0 && w[j + 1] == 0)
                    {
                        hit = true; long z = st[i], mm = (z - 1) / 2; int q = j - i;
                        long u = z; for (int s = 0; s < q + 2; s++) u = (u & 1) == 1 ? (3 * u + 1) / 2 : u / 2;
                        long v = mm; for (int s = 0; s < q + 1; s++) v = (v & 1) == 1 ? (3 * v + 1) / 2 : v / 2;
                        if (u != v || !(mm < x)) wrong++;
                    }
                }
                a += w[i];
            }
            if (!hit) sv1++;
        }
        Console.WriteLine($"integers mod 2^{K}: never descended {sv0} ({(double)sv0 / (1L << K):E10}), survivors of C08 {sv1} ({(double)sv1 / (1L << K):E10}), failed replays {wrong}");
    }
}
