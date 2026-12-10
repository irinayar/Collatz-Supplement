// U083: two-lag distinct-image model. Rows i = bins of the lag-k images, columns j = bins of the lag-l images, m_ij = number of compatible starts, capacities A_i, B_j.
// (1) the cut formula  min over P (rows), Q (columns) of  sum_{i not in P} A_i + sum_{i in P, j not in Q} m_ij + sum_{j in Q} B_j  equals the maximum integer flow
//     (random instances, flow by augmenting paths); (2) on random actual configurations (starts with an image in a row bin and in a column bin, injective images) the number of starts
//     never exceeds the cut value; (3) a tiny instance in which the cut bound is strictly smaller than both of min(sum A, sum B) and sum m.
using System;
using System.Text;

public static class TwoLag
{
    static Random rnd = new Random(7);
    static int MaxFlow(int R, int C, int[,] m, int[] A, int[] B)
    {
        int N = R + C + 2, s = R + C, t = R + C + 1; int[,] cap = new int[N, N];
        for (int i = 0; i < R; i++) { cap[s, i] = A[i]; for (int j = 0; j < C; j++) cap[i, R + j] = m[i, j]; }
        for (int j = 0; j < C; j++) cap[R + j, t] = B[j];
        int flow = 0;
        while (true)
        {
            int[] prev = new int[N]; for (int i = 0; i < N; i++) prev[i] = -1; prev[s] = s; System.Collections.Generic.Queue<int> q = new System.Collections.Generic.Queue<int>(); q.Enqueue(s);
            while (q.Count > 0 && prev[t] < 0) { int u = q.Dequeue(); for (int v = 0; v < N; v++) if (prev[v] < 0 && cap[u, v] > 0) { prev[v] = u; q.Enqueue(v); } }
            if (prev[t] < 0) break;
            int b = int.MaxValue; for (int v = t; v != s; v = prev[v]) b = Math.Min(b, cap[prev[v], v]);
            for (int v = t; v != s; v = prev[v]) { cap[prev[v], v] -= b; cap[v, prev[v]] += b; }
            flow += b;
        }
        return flow;
    }
    static int MinCut(int R, int C, int[,] m, int[] A, int[] B)
    {
        int best = int.MaxValue;
        for (int P = 0; P < (1 << R); P++) for (int Q = 0; Q < (1 << C); Q++)
        {
            int v = 0;
            for (int i = 0; i < R; i++) { if (((P >> i) & 1) == 0) v += A[i]; else for (int j = 0; j < C; j++) if (((Q >> j) & 1) == 0) v += m[i, j]; }
            for (int j = 0; j < C; j++) if (((Q >> j) & 1) == 1) v += B[j];
            if (v < best) best = v;
        }
        return best;
    }
    public static string Run()
    {
        StringBuilder sb = new StringBuilder(); int bad1 = 0, n1 = 0, bad2 = 0, n2 = 0, strict = 0;
        for (int it = 0; it < 5000; it++)
        {
            int R = 1 + rnd.Next(4), C = 1 + rnd.Next(4); int[,] m = new int[R, C]; int[] A = new int[R], B = new int[C];
            for (int i = 0; i < R; i++) { A[i] = rnd.Next(6); for (int j = 0; j < C; j++) m[i, j] = rnd.Next(5); }
            for (int j = 0; j < C; j++) B[j] = rnd.Next(6);
            int f = MaxFlow(R, C, m, A, B), c = MinCut(R, C, m, A, B); n1++; if (f != c) bad1++;
            int sa = 0, sb2 = 0, sm = 0; for (int i = 0; i < R; i++) { sa += A[i]; for (int j = 0; j < C; j++) sm += m[i, j]; } for (int j = 0; j < C; j++) sb2 += B[j];
            if (c < Math.Min(sa, Math.Min(sb2, sm))) strict++;
            // (2) actual configurations: choose x_ij <= m_ij starts per cell with row sums <= A_i, column sums <= B_j at random; the total must be <= c
            int[,] x = new int[R, C]; int[] rs = new int[R], cs = new int[C]; int total = 0;
            for (int rep = 0; rep < 30; rep++) { int i = rnd.Next(R), j = rnd.Next(C); if (x[i, j] < m[i, j] && rs[i] < A[i] && cs[j] < B[j]) { x[i, j]++; rs[i]++; cs[j]++; total++; } }
            n2++; if (total > c) bad2++;
        }
        sb.Append("random networks " + n1 + ": max flow differs from the cut formula in " + bad1 + "; random feasible fillings " + n2 + ": exceeding the cut value in " + bad2 + "; cut value strictly below min(sum A, sum B, sum m) in " + strict + " of them\n");
        // (3) explicit instance: 2 rows, 2 columns, m = [[2,0],[0,2]] is not strict; use A=(3,3), B=(3,3), m=[[1,1],[1,1]]: cut value 4 < min(6,6,4)? choose m=[[2,1],[1,2]], A=(2,2), B=(3,3)
        int[,] mm = { { 2, 1 }, { 1, 2 } }; int[] AA = { 2, 2 }, BB = { 3, 3 };
        sb.Append("instance m=[[2,1],[1,2]], A=(2,2), B=(3,3): max flow " + MaxFlow(2, 2, mm, AA, BB) + ", cut value " + MinCut(2, 2, mm, AA, BB) + ", sum A " + 4 + ", sum B " + 6 + ", sum m " + 6 + "\n");
        int[,] m2 = { { 3, 0 }, { 0, 1 } }; int[] A2 = { 5, 5 }, B2 = { 1, 5 };
        sb.Append("instance m=[[3,0],[0,1]], A=(5,5), B=(1,5): max flow " + MaxFlow(2, 2, m2, A2, B2) + ", cut value " + MinCut(2, 2, m2, A2, B2) + ", sum A " + 10 + ", sum B " + 6 + ", sum m " + 4 + "\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}
