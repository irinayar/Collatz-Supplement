// K697 proof attempt, empirical side: for residues s = 3 mod 4 modulo 2^j (j <= J) WITHOUT a direct descent at any depth k <= j
// (census sense: T^k(s) < s and 2^k >= 3^{a_k}), and every asynchronous same-count partner (least m0 < s with T^i(m0) = T^j(s), i < j,
// same odd count a, m0 < 2^J), test: (A) m1 = 2^(j-i) m0 < s; (B) prefix dominance a_k(s) >= a_k(m1) for all k <= j;
// (C) s has 3^{a_k} > 2^k for all 1 <= k <= j; (D) T^k(s) > s for all 1 <= k <= j.
using System;
using System.Collections.Generic;
using System.Text;

public static class AsyncProof
{
    static void Step(ref long x, ref int o) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; o++; } else x /= 2; }
    static bool Pow3Gt2(int a, int k) { return Math.Pow(3, a) > Math.Pow(2, k); }
    public static string Run(int J)
    {
        int N = 1 << J; long[] e = new long[N]; byte[] od = new byte[N]; for (int m = 0; m < N; m++) e[m] = m;
        var least = new List<Dictionary<long, int>>(); least.Add(null);
        for (int i = 1; i <= J; i++)
        {
            var dct = new Dictionary<long, int>();
            for (int m = 1; m < N; m++) { long x = e[m]; int o = od[m]; Step(ref x, ref o); e[m] = x; od[m] = (byte)o; long key = x * 64 + o; if (!dct.ContainsKey(key)) dct[key] = m; }
            least.Add(dct);
        }
        e = null; GC.Collect();
        long noDesc = 0, pairs = 0, failA = 0, failB = 0, failC = 0, failD = 0; string firstB = "";
        for (int j = 2; j <= J; j++)
        {
            int M = 1 << j;
            for (int s = 3; s < M; s += 4)
            {
                long x = s; int a = 0; bool desc = false, cOk = true, dOk = true; int[] pre = new int[j + 1];
                for (int k = 1; k <= j; k++) { Step(ref x, ref a); pre[k] = a; if (x < s && !Pow3Gt2(a, k)) desc = true; if (!Pow3Gt2(a, k)) cOk = false; if (x <= s) dOk = false; }
                if (desc) continue;
                noDesc++; if (!cOk) failC++; if (!dOk) failD++;
                long key = x * 64 + a;
                for (int i = 1; i < j; i++)
                {
                    int m0; if (!least[i].TryGetValue(key, out m0) || m0 >= s) continue;
                    pairs++; int k0 = j - i; long m1 = (long)m0 << k0; if (m1 >= s) failA++;
                    // prefix counts of m1: zeros for k <= k0, then those of m0
                    long z = m0; int b = 0; bool dom = true;
                    for (int k = 1; k <= j; k++) { if (k > k0) Step(ref z, ref b); if (b > pre[k]) { dom = false; } }
                    if (!dom) { failB++; if (firstB.Length == 0) firstB = "s=" + s + " j=" + j + " i=" + i + " m0=" + m0; }
                }
            }
        }
        return "J=" + J + ": residues without a descent through j (all j<=J): " + noDesc + "; (C) fails " + failC + ", (D) fails " + failD +
               "\nasynchronous pairs with least m0 < s: " + pairs + "; (A) m1 >= s in " + failA + "; (B) dominance fails in " + failB + (failB > 0 ? " (first " + firstB + ")" : "");
    }
    public static void Main(string[] args) { int J = args.Length > 0 ? int.Parse(args[0]) : 18; Console.WriteLine(Run(J)); }
}
