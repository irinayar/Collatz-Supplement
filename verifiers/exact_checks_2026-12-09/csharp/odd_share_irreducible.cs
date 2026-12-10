using System;
using System.Collections.Generic;
class P {
  static void Main() {
    int M = 13; long Q = 1; for (int i = 0; i < M; i++) Q *= 3;
    var succ = new List<int>[Q]; var pred = new List<int>[Q];
    for (int a = 0; a < Q; a++) { succ[a] = new List<int>(6); pred[a] = new List<int>(6); }
    for (long a = 1; a < Q; a++) { if (a % 3 == 0) continue; for (int t = 0; t < 3; t++) { long x = a + t * Q; for (int e = 1; e <= 6; e++) { long num = ((1L << e) * x - 1) % (9 * Q); if (num % 3 != 0) continue; long y = num / 3; if (y % 3 == 0) continue; int b = (int)(y % Q); succ[a].Add(b); pred[b].Add((int)a); } } }
    foreach (var g in new[] { succ, pred }) { var seen = new bool[Q]; var st = new Stack<int>(); st.Push(1); seen[1] = true; long n = 1; while (st.Count > 0) { int a = st.Pop(); foreach (var b in g[a]) if (!seen[b]) { seen[b] = true; n++; st.Push(b); } } Console.WriteLine($"reached {n} of {2 * Q / 3}"); }
  }
}