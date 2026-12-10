// Source-63 comparison: H = 64000, floor x = 81, u = 1079, q = 244, B = checked states before u, plus u and q.
// Odd inputs n prime to 3 in [lo,hi] whose first b odd-to-odd steps keep every shortcut state >= x, outside B
// and distinct; the set of b-th odd images above Y. Direct enumeration of the sources.
using System;
using System.Collections.Generic;

public static class ImageSets
{
    static HashSet<long> forbidden = new HashSet<long>();
    static void Init()
    {
        forbidden.Clear(); long v = 63;
        while (v != 1079) { forbidden.Add(v); v = (v & 1) == 1 ? (3 * v + 1) / 2 : v / 2; }
        forbidden.Add(1079); forbidden.Add(244);
    }
    static HashSet<long> Images(long lo, long hi, long Y, int b)
    {
        HashSet<long> set = new HashSet<long>(); HashSet<long> seen = new HashSet<long>();
        for (long n = lo; n <= hi; n++)
        {
            if ((n & 1) == 0 || n % 3 == 0) continue;
            seen.Clear(); long v = n; int odd = 0; bool ok = true;
            if (v < 81 || forbidden.Contains(v)) continue; seen.Add(v);
            while (odd < b)
            {
                // one odd step and the following halvings, to the next odd state
                v = (3 * v + 1) / 2;
                while (true)
                {
                    if (v < 81 || forbidden.Contains(v) || !seen.Add(v)) { ok = false; break; }
                    if ((v & 1) == 1) break;
                    v >>= 1;
                }
                if (!ok) break; odd++;
            }
            if (ok && v > Y) set.Add(v);
        }
        return set;
    }
    public static string Row(long H, long Y, long t, int b)
    {
        Init();
        HashSet<long> R = Images(H, Y, Y, b), S = Images(Y + 1, t, Y, b);
        int only = 0; foreach (long y in R) if (!S.Contains(y)) only++;
        return "Y=" + Y + " t=" + t + ": parent images " + R.Count + ", band images " + S.Count + ", parent-only " + only;
    }
}
