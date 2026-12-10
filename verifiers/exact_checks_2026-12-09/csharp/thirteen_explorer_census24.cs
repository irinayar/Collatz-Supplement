// Explorer r66: per-class root census at J=24 (K696/K697/K740). For every class r mod 2^d, 2<=d<=13, r=3 mod 4,
// count the residues s mod 2^24 in the class that stay open (a) after direct descents only, (b) after direct descents
// and synchronous same-count meetings with a smaller start. K740: asynchronous meetings add nothing through J=33.
using System;
using System.Text;
using System.IO;

public static class Census24
{
    static void Step(ref long x, ref int o) { if ((x & 1) == 1) { x = (3 * x + 1) / 2; o++; } else x /= 2; }
    public static void Main(string[] args)
    {
        int J = args.Length > 0 ? int.Parse(args[0]) : 24; int N = 1 << J;
        long[] e = new long[N]; byte[] od = new byte[N]; for (int m = 0; m < N; m++) e[m] = m;
        bool[] setA = new bool[2], setD = new bool[2];
        long[] keys = new long[N]; int[] idx = new int[N]; int[] least = new int[N];
        double p3 = 1; double[] pow3 = new double[J + 2]; for (int a = 0; a <= J + 1; a++) { pow3[a] = p3; p3 *= 3; }
        for (int j = 1; j <= J; j++)
        {
            int M = 1 << j;
            for (int m = 1; m < N; m++) { long x = e[m]; int o = od[m]; Step(ref x, ref o); e[m] = x; od[m] = (byte)o; }
            int cnt = M - 1; for (int m = 1; m < M; m++) { keys[m - 1] = e[m] * 64 + od[m]; idx[m - 1] = m; }
            Array.Sort(keys, idx, 0, cnt);
            int r0 = 0;
            while (r0 < cnt) { int r1 = r0; int mn = idx[r0]; while (r1 + 1 < cnt && keys[r1 + 1] == keys[r0]) { r1++; if (idx[r1] < mn) mn = idx[r1]; } for (int q = r0; q <= r1; q++) least[q] = mn; r0 = r1 + 1; }
            bool[] curA = new bool[M], curD = new bool[M]; long openA = 0, openD = 0;
            for (int s = 3; s < M; s += 4)
            {
                long y = e[s]; int a = od[s];
                bool desc = y < s && Math.Pow(2, j) >= pow3[a];
                if ((j >= 3 && setD[s & ((M >> 1) - 1)]) || desc) curD[s] = true; else openD++;
                if ((j >= 3 && setA[s & ((M >> 1) - 1)]) || desc) { curA[s] = true; continue; }
                int pos = Array.BinarySearch(keys, 0, cnt, y * 64 + a);
                if (pos >= 0 && least[pos] < s) { curA[s] = true; continue; }
                openA++;
            }
            setA = curA; setD = curD;
            Console.Error.WriteLine("depth " + j + ": open after descents " + openD + ", after descents and meetings " + openA + " of " + (M / 4));
        }
        int Dmax = 13; StringBuilder sb = new StringBuilder();
        long[][] cA = new long[Dmax + 1][], cD = new long[Dmax + 1][];
        for (int d = 2; d <= Dmax; d++) { cA[d] = new long[1 << d]; cD[d] = new long[1 << d]; }
        for (int s = 3; s < N; s += 4)
            for (int d = 2; d <= Dmax; d++) { int r = s & ((1 << d) - 1); if (!setA[s]) cA[d][r]++; if (!setD[s]) cD[d][r]++; }
        for (int d = 2; d <= Dmax; d++)
            for (int r = 3; r < (1 << d); r += 4) sb.Append(d + " " + r + " " + cD[d][r] + " " + cA[d][r] + "\n");
        File.WriteAllText(args.Length > 1 ? args[1] : "census24_classes.txt", sb.ToString());
    }
}
