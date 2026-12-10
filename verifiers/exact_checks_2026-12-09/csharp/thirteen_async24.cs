// K696/K697 extended: census of the root (3 mod 4) by direct descents, synchronous and asynchronous same-count meetings up to depth J (memory-lean, sort-based least partners).
using System;
using System.Collections.Generic;
using System.Text;

public static class Async24
{
    static void Step(ref long x, ref int o) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; o++; } else x /= 2; }
    public static string Run(int J)
    {
        StringBuilder sb = new StringBuilder(); int N = 1 << J;
        long[] e = new long[N]; byte[] od = new byte[N]; for (int m = 0; m < N; m++) e[m] = m;
        bool[] settled = new bool[2]; var wanted = new Dictionary<long, int[]>(); int[] openSync = new int[J + 1];
        long[] keys = new long[N]; int[] idx = new int[N];
        for (int j = 1; j <= J; j++)
        {
            int M = 1 << j;
            for (int m = 1; m < N; m++) { long x = e[m]; int o = od[m]; Step(ref x, ref o); e[m] = x; od[m] = (byte)o; }
            int cnt = M - 1; for (int m = 1; m < M; m++) { keys[m - 1] = e[m] * 64 + od[m]; idx[m - 1] = m; }
            Array.Sort(keys, idx, 0, cnt);
            // least m per key: scan runs
            int[] leastOfRun = new int[cnt]; int r0 = 0;
            while (r0 < cnt) { int r1 = r0; int mn = idx[r0]; while (r1 + 1 < cnt && keys[r1 + 1] == keys[r0]) { r1++; if (idx[r1] < mn) mn = idx[r1]; } for (int q = r0; q <= r1; q++) leastOfRun[q] = mn; r0 = r1 + 1; }
            bool[] cur = new bool[M];
            for (int s = 3; s < M; s += 4)
            {
                if (j >= 3 && settled[s & ((M >> 1) - 1)]) { cur[s] = true; continue; }
                long y = e[s]; int a = od[s];
                if (y < s && Math.Pow(2, j) >= Math.Pow(3, a)) { cur[s] = true; continue; }
                long key = y * 64 + a; int pos = Array.BinarySearch(keys, 0, cnt, key);
                if (pos >= 0 && leastOfRun[pos] < s) { cur[s] = true; continue; }
                openSync[j]++; if (!wanted.ContainsKey(key)) { int[] arr = new int[J + 1]; for (int q = 0; q <= J; q++) arr[q] = int.MaxValue; wanted[key] = arr; }
            }
            settled = cur;
        }
        keys = null; idx = null; GC.Collect();
        for (int m = 0; m < N; m++) { e[m] = m; od[m] = 0; }
        for (int i = 1; i <= J; i++)
            for (int m = 1; m < N; m++) { long x = e[m]; int o = od[m]; Step(ref x, ref o); e[m] = x; od[m] = (byte)o; int[] arr; if (wanted.TryGetValue(x * 64 + o, out arr) && m < arr[i]) arr[i] = m; }
        e = null; GC.Collect();
        settled = new bool[2];
        for (int j = 1; j <= J; j++)
        {
            int M = 1 << j; bool[] cur = new bool[M]; long open = 0; int asyncOnly = 0;
            for (int s = 3; s < M; s += 4)
            {
                if (j >= 3 && settled[s & ((M >> 1) - 1)]) { cur[s] = true; continue; }
                long y = s; int a = 0; for (int q = 0; q < j; q++) Step(ref y, ref a);
                if (y < s && Math.Pow(2, j) >= Math.Pow(3, a)) { cur[s] = true; continue; }
                int[] arr; bool meet = false, asy = false;
                if (wanted.TryGetValue(y * 64 + a, out arr)) { bool syncP = arr[j] < s; for (int i = 1; i <= j; i++) if (arr[i] < s) { meet = true; if (i < j && !syncP) asy = true; } }
                else meet = true;
                if (meet) { cur[s] = true; if (asy) asyncOnly++; continue; }
                open++;
            }
            settled = cur;
            if (j >= 20) sb.Append("depth " + j + ": open (with asynchronous meetings) " + open + " of " + (M / 4) + ", synchronous census " + openSync[j] + ", settled only asynchronously " + asyncOnly + "\n");
        }
        return sb.ToString();
    }
    public static void Main(string[] args) { int J = args.Length > 0 ? int.Parse(args[0]) : 22; Console.WriteLine(Run(J)); }
}
