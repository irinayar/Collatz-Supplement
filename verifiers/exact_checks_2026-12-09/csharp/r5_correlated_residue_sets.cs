using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;

// R5 program E: correlated residue sets of the affine numerator U over all anchored words of a signature:
// (1) DP over run states equals brute force for the moduli 5,25,125,625,7,307,191875;
// (2) the joint set modulo 625*307 is a proper subset of the product of the marginals (correlation);
// (3) for each benchmark signature: factorisation of D and, for every full prime power q || D, how many anchored words have q | U
//     versus how many have D | U (the "same witness must meet all components" statement of the 20:17 report).
class P {
  static BigInteger[] P2 = new BigInteger[200], P3 = new BigInteger[200];
  static IEnumerable<int[]> Comps(int total, int parts) {
    var cur = new int[parts];
    IEnumerable<int[]> rec(int idx, int rem) {
      if (idx == parts - 1) { if (rem >= 1) { cur[idx] = rem; yield return (int[])cur.Clone(); } yield break; }
      for (int v = 1; v <= rem - (parts - idx - 1); v++) { cur[idx] = v; foreach (var x in rec(idx + 1, rem - v)) yield return x; }
    }
    return rec(0, total);
  }
  static BigInteger UOf(int[] r, int[] d) { BigInteger U = 0; int pos = 0; for (int i = 0; i < r.Length; i++) { for (int j = 0; j < r[i]; j++) { U = 3 * U + P2[pos]; pos++; } pos += d[i]; } return U; }
  static int ModI(BigInteger x, int q) { var m = (int)BigInteger.Remainder(x, q); if (m < 0) m += q; return m; }

  // DP residue sets: state (blocks,a,z,h,o) -> set of U mod q
  static HashSet<int> DPSet(int L, int A, int k, int h, int o, int q) {
    int E = L - A; var cur = new Dictionary<(int, int, int, int), HashSet<int>>();
    cur[(0, 0, 0, 0)] = new HashSet<int> { 0 };
    for (int i = 0; i < k; i++) {
      var nxt = new Dictionary<(int, int, int, int), HashSet<int>>();
      foreach (var kv in cur) {
        var (a, z, hh, oo) = kv.Key; int len = a + z;
        for (int r = 1; a + r <= A; r++) {
          int h2 = hh + (r >= 2 ? 1 : 0), o2 = oo + (r % 2 == 1 ? 1 : 0); if (h2 > h || o2 > o) continue;
          int m3 = ModI(P3[r], q); int add = ModI(P2[len] * (P3[r] - P2[r]), q);
          for (int d = 1; z + d <= E; d++) {
            var key = (a + r, z + d, h2, o2);
            if (!nxt.TryGetValue(key, out var set)) { set = new HashSet<int>(); nxt[key] = set; }
            foreach (var v in kv.Value) set.Add((int)(((long)m3 * v + add) % q));
          }
        }
      }
      cur = nxt;
    }
    return cur.TryGetValue((A, E, h, o), out var res) ? res : new HashSet<int>();
  }
  static List<(BigInteger p, int e)> Factor(BigInteger n) {
    var res = new List<(BigInteger, int)>(); ulong x = (ulong)n;
    for (ulong p = 2; p * p <= x; p += (p == 2 ? 1UL : 2UL)) { if (x % p == 0) { int e = 0; while (x % p == 0) { x /= p; e++; } res.Add((p, e)); } }
    if (x > 1) res.Add((x, 1)); return res;
  }
  static void Main() {
    P2[0] = 1; P3[0] = 1; for (int i = 1; i < 200; i++) { P2[i] = P2[i - 1] * 2; P3[i] = P3[i - 1] * 3; }
    int[] mods = { 5, 25, 125, 625, 7, 307, 191875 };
    var small = new List<(int L, int A, int k, int h, int o)> { (12,7,3,2,1),(20,12,4,4,0),(22,13,3,2,1),(25,15,5,5,3),(30,18,3,2,2),(33,19,3,3,3),(38,23,3,3,1),(40,20,3,2,2) };
    Console.WriteLine("(1) DP residue set == brute force set, per modulus (equal / total comparisons)");
    long eqTot = 0, cmpTot = 0;
    foreach (var s in small) {
      var brute = mods.ToDictionary(q => q, q => new HashSet<int>());
      foreach (var r in Comps(s.A, s.k)) { if (r.Count(x => x >= 2) != s.h || r.Count(x => x % 2 == 1) != s.o) continue;
        foreach (var d in Comps(s.L - s.A, s.k)) { var U = UOf(r, d); foreach (var q in mods) brute[q].Add(ModI(U, q)); } }
      int eq = 0;
      foreach (var q in mods) { var dp = DPSet(s.L, s.A, s.k, s.h, s.o, q); if (dp.SetEquals(brute[q])) eq++; }
      eqTot += eq; cmpTot += mods.Length;
      long prod = (long)brute[625].Count * brute[307].Count;
      Console.WriteLine($"  ({s.L},{s.A},{s.k},{s.h},{s.o}): equal {eq}/{mods.Length}; |R(5)|={brute[5].Count} |R(25)|={brute[25].Count} |R(125)|={brute[125].Count} |R(625)|={brute[625].Count} |R(7)|={brute[7].Count} |R(307)|={brute[307].Count}; |R(191875)|={brute[191875].Count} vs product of marginals |R(625)|*|R(307)|={prod}");
    }
    Console.WriteLine($"  total DP-vs-brute equalities {eqTot}/{cmpTot}");
    Console.WriteLine("(3) per prime power q || D: anchored words with q | U, and with D | U");
    var sigs = new List<(int L, int A, int k, int h, int o)> { (12,7,3,2,1),(20,12,4,4,0),(22,13,3,2,1),(25,15,5,5,3),(30,18,3,2,2),(33,19,4,4,3),(33,19,4,3,3),(33,19,3,3,3),(38,23,3,3,1),(40,20,3,2,2) };
    foreach (var s in sigs) {
      var D = P2[s.L] - P3[s.A]; var f = Factor(D); long words = 0; var cnt = new long[f.Count]; long dU = 0;
      var qs = f.Select(t => BigInteger.Pow(t.p, t.e)).ToArray();
      foreach (var r in Comps(s.A, s.k)) { if (r.Count(x => x >= 2) != s.h || r.Count(x => x % 2 == 1) != s.o) continue;
        foreach (var d in Comps(s.L - s.A, s.k)) { words++; var U = UOf(r, d); bool all = true; for (int i = 0; i < qs.Length; i++) { if ((U % qs[i]).IsZero) cnt[i]++; else all = false; } if (all) dU++; } }
      Console.WriteLine($"  ({s.L},{s.A},{s.k},{s.h},{s.o}) D={D} = " + string.Join(" * ", f.Select(t => t.e == 1 ? t.p.ToString() : $"{t.p}^{t.e}")) + $" ; words={words}; q|U counts: " + string.Join(", ", f.Select((t, i) => $"{BigInteger.Pow(t.p, t.e)}:{cnt[i]}")) + $" ; D|U={dU}");
    }
  }
}
