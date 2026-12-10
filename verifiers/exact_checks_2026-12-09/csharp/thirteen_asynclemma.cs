// K697 lemma test: whenever a residue s = 3 mod 4 modulo 2^j has an asynchronous same-count partner (m0 < s, i < j, T^i(m0) = T^j(s), same odd count),
// is the even multiple m1 = 2^(j-i) m0 (which reaches T^j(s) at time j with the same odd count) also below s? Exhaustive over s < 2^j, j <= J, partners m0 < 2^J.
// Also the affine form: s - 2^d m0 = (2^d C_m - C_s)/3^a, d = j - i.
using System;
using System.Collections.Generic;
using System.Text;

public static class AsyncLemma
{
    public static string Run(int J)
    {
        StringBuilder sb = new StringBuilder(); int N = 1 << J;
        long[] e = new long[N]; byte[] od = new byte[N]; for (int m = 0; m < N; m++) e[m] = m;
        // per depth i: least m per key (endpoint, odd count) among m < 2^J
        var least = new List<Dictionary<long, int>>(); least.Add(null);
        for (int i = 1; i <= J; i++)
        {
            var dct = new Dictionary<long, int>();
            for (int m = 1; m < N; m++) { long x = e[m]; if ((x & 1) == 1) { e[m] = (3 * x + 1) / 2; od[m]++; } else e[m] = x / 2; long key = e[m] * 64 + od[m]; int cur; if (!dct.TryGetValue(key, out cur)) dct[key] = m; }
            least.Add(dct);
        }
        // recompute endpoints of the residues s < 2^j at each depth j
        long pairs = 0, holds = 0, fails = 0, failDesc = 0, failSync = 0, failNone = 0; string firstFail = "";
        for (int j = 2; j <= J; j++)
        {
            int M = 1 << j;
            for (int s = 3; s < M; s += 4)
            {
                long y = s; int a = 0; for (int q = 0; q < j; q++) { if ((y & 1) == 1) { y = (3 * y + 1) / 2; a++; } else y /= 2; }
                long key = y * 64 + a;
                for (int i = 1; i < j; i++)
                {
                    int m0; if (!least[i].TryGetValue(key, out m0) || m0 >= s) continue;
                    pairs++; long m1 = (long)m0 << (j - i);
                    if (m1 < s) holds++; else { fails++; if (firstFail.Length == 0) firstFail = "s=" + s + " j=" + j + " i=" + i + " m0=" + m0 + " m1=" + m1; bool desc = false; for (int jj = 2; jj <= j && !desc; jj++) { long r = s & ((1L << jj) - 1); long yy = r; int aa = 0; for (int q = 0; q < jj; q++) { if ((yy & 1) == 1) { yy = (3 * yy + 1) / 2; aa++; } else yy /= 2; } if (yy < r && Math.Pow(2, jj) >= Math.Pow(3, aa)) desc = true; } int ms; bool syncP = least[j].TryGetValue(key, out ms) && ms < s; if (desc) failDesc++; else if (syncP) failSync++; else failNone++; }
                }
            }
        }
        sb.Append("failing cases: class has a direct descent at a depth <= j: " + failDesc + ", otherwise a synchronous partner below s: " + failSync + ", neither: " + failNone + "\n"); sb.Append("depths <= " + J + ": asynchronous pairs (s, j, i) with the least partner m0 < s: " + pairs + "; the even multiple 2^(j-i) m0 is below s in " + holds + ", not in " + fails + (fails > 0 ? " (first: " + firstFail + ")" : "") + "\n");
        return sb.ToString();
    }
    public static void Main(string[] args) { int J = args.Length > 0 ? int.Parse(args[0]) : 18; Console.WriteLine(Run(J)); }
}
