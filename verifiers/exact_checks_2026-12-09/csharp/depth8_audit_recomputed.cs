// Depth-8 two-sided audit (16 November 2026 note), recomputed: mask, counts, cylinder list, refinement by depth.
using System;
using System.Collections.Generic;
using System.Linq;
class P {
 const long M = 1679616; // 6^8
 static long S(long n) => (n & 1) == 0 ? n / 2 : (3 * n + 1) / 2;
 // is there m < x with S^l(m) = y, l <= 8 ?
 static bool Anc(long y, int depth, long x) { if (y < x) return true; if (depth == 0) return false; if (Anc(2 * y, depth - 1, x)) return true; if (y % 3 == 2) { long z = (2 * y - 1) / 3; if (z > 0 && Anc(z, depth - 1, x)) return true; } return false; }
 static void Eval(long r, long shift, out bool desc, out bool meet) {
  long x = r + shift * M; var o = new long[9]; o[0] = x; desc = false; for (int i = 1; i <= 8; i++) { o[i] = S(o[i - 1]); if (o[i] < x) desc = true; }
  meet = false; for (int j = 0; j <= 8 && !meet; j++) meet = Anc(o[j], 8, x);
 }
 static void Main() {
  var gain = new Dictionary<int, List<long>> { { 3, new() }, { 7, new() } };
  int unstable = 0;
  foreach (int c in new[] { 3, 7 }) {
   int total = 0, d = 0, m = 0, a = 0;
   for (long r = c; r < M; r += 12) { total++; Eval(r, 1000, out bool ds, out bool mt); if (ds) d++; if (mt) m++; if (mt && !ds) { a++; gain[c].Add(r); }
     if (r % 97 == 0) { Eval(r, 100000, out bool ds2, out bool mt2); if (ds2 != ds || mt2 != mt) unstable++; } }
   Console.WriteLine($"class {c} mod 12: residues {total}; direct {d}; meeting {m}; additional {a}");
  }
  Console.WriteLine($"stability disagreements on sample: {unstable}");
  var cyl = new (long mod, long[] res)[] { (768, new long[]{63,207,735}), (576, new long[]{319}), (768, new long[]{223,463}), (1152, new long[]{31,103,283,751}), (2304, new long[]{679,859,1087,1327,1855,2119,2299}), (10368, new long[]{415,5275,6247,6895,8191}), (20736, new long[]{91,3007,3655,11431,12079,13051}) };
  var union = new HashSet<long>(); int overlaps = 0, count = 0;
  foreach (var (mod, res) in cyl) foreach (var rr in res) { count++; if (M % mod != 0) Console.WriteLine($"modulus {mod} does not divide"); for (long v = rr; v < M; v += mod) if (!union.Add(v)) overlaps++; }
  var mask = new HashSet<long>(gain[3].Concat(gain[7]));
  Console.WriteLine($"cylinders {count}; overlaps {overlaps}; union equals gain mask: {union.SetEquals(mask)}; sizes {union.Count} / {mask.Count}");
  foreach (int c in new[] { 3, 7 }) {
   Console.Write($"refinement class {c}:");
   var byLow = gain[c].GroupBy(r => r % 256).ToDictionary(g => g.Key, g => (long)g.Count());
   foreach (int K in new[] { 8, 9, 10, 12, 14, 16 }) {
    long surv = 0;
    foreach (var kv in byLow) for (long t = 0; t < (1L << (K - 8)); t++) {
      long n = kv.Key + 256 * t; if (n == 0) n = 1L << K; long z = n; long p3 = 1, p2 = 1; bool ok = true; long rep = n + (1L << K) * 1000; z = rep;
      for (int i = 1; i <= K; i++) { if ((z & 1) == 1) p3 *= 3; p2 *= 2; z = S(z); if (p3 <= p2) { ok = false; break; } }
      if (ok) surv += kv.Value; }
    Console.Write($" K={K}:{surv}/{(long)gain[c].Count << (K - 8)}");
   }
   Console.WriteLine();
  }
 }
}
