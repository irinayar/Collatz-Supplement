// Bounded census for thresholds n = 1027, 1031, ..., 2047, horizon 48 odd transitions: genuine first returns to [n, H].
using System;
using System.Collections.Generic;
using System.Text;

public static class Census160
{
    public static string Run()
    {
        long pairs = 0, completed = 0, unfinished = 0, initial = 0; HashSet<string> words = new HashSet<string>(); int thr = 0;
        for (int n = 1027; n <= 2047; n += 4)
        {
            thr++; long H = (4L * n - 2) / 3;
            for (long u = n; u <= H; u++)
            {
                if ((u & 1) == 0) continue; pairs++;
                long x = u; string w = ""; int g = 0; bool done = false;
                while (g < 48)
                {
                    long y = 3 * x + 1; int e = 0; while ((y & 1) == 0) { y >>= 1; e++; } g++; w += (char)('a' + e); x = y;
                    if (x >= n && x <= H) { completed++; words.Add(w); if (u == n) initial++; done = true; break; }
                    if (x < n) { done = true; break; }
                }
                if (!done) unfinished++;
            }
        }
        return "thresholds " + thr + " source-threshold pairs " + pairs + " completed returns " + completed + " unfinished " + unfinished + " distinct words " + words.Count + " returns with u=n " + initial;
    }
}