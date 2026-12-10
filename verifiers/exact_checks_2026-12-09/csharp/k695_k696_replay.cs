// k695_k696_replay.cs (Claude, writer, 2026-12-09): independent replay of the census of K695 and K696 from the definitions
// K695: depth 16, partners among positive integers below 65536 with the same endpoint T^16 and odd count a;
//       for a residue r = 3 mod 4 (r < 65536) without a smaller same-count partner, test the three lifts n = r + 65536 v (v=0,1,2)
//       with one extra odd step: a smaller m with endpoint x + 3^a v and odd count a+1.
// K696: through depth 22: residue r = 3 mod 4 mod 2^j that is open at depth j-1 (inherited), is settled by a direct descent
//       (T^j(r) < r and 3^a <= 2^j) or by a same-count meeting with a smaller residue (same endpoint and count), else stays open.
using System; using System.Collections.Generic;
class P {
  static void Orbit(long r, int j, out long x, out int a) { x = r; a = 0; for (int i = 0; i < j; i++) { if ((x & 1) != 0) { x = (3 * x + 1) / 2; a++; } else x /= 2; } }
  static void Main() {
    // K695
    var first = new Dictionary<long, int>();
    for (int r = 1; r < 65536; r++) { Orbit(r, 16, out long x, out int a); long k = x * 32 + a; if (!first.ContainsKey(k)) first[k] = r; }
    int res = 0, sub = 0, full = 0;
    for (int r = 3; r < 65536; r += 4) {
      Orbit(r, 16, out long x, out int a); if (first[x * 32 + a] < r) continue;
      int c = 0; long p3 = 1; for (int i = 0; i < a; i++) p3 *= 3;
      for (int v = 0; v < 3; v++) { long n = r + 65536L * v; long key = (x + p3 * v) * 32 + a + 1; if (first.ContainsKey(key) && first[key] < n) c++; }
      if (c > 0) res++; sub += c; if (c == 3) full++;
    }
    Console.WriteLine($"K695: residues with an extra-count partner {res}, refined subclasses {sub}, residues with all three {full} (reported 120, 167, 2)");
    // K696
    bool[] open = new bool[4]; open[3] = true;
    for (int j = 3; j <= 22; j++) {
      int N = 1 << j; var keys = new Dictionary<long, int>(N); bool[] cur = new bool[N]; long d = 0, m = 0, remain = 0;
      for (int r = 1; r < N; r++) {
        Orbit(r, j, out long x, out int a); long key = x * 32 + a; bool seen = keys.ContainsKey(key); if (!seen) keys.Add(key, r);
        if (r % 4 != 3 || !open[r % (N / 2)]) continue;
        long p3 = 1; for (int i = 0; i < a; i++) p3 *= 3;
        if (x < r && p3 <= N) d++; else if (seen) m++; else { cur[r] = true; remain++; }
      }
      open = cur;
      if (j >= 12) Console.WriteLine($"K696 depth {j}: open {remain}, new descent {d}, new meeting {m}, open share {(double)remain / (N / 4):F6}");
    }
  }
}
