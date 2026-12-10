using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;
using System.Numerics;

// R5 program D: all-seam peak-window subsets (window of R3 section 7 evaluated on every block rotation) for the benchmark signatures,
// number of anchored words and of rotation classes; compared with the registered sizes 6,20,50,690,1106 of the 20:17 report.
class P {
  static UInt128[] P2 = new UInt128[100], P3 = new UInt128[100];
  static IEnumerable<int[]> Comps(int total, int parts) {
    var cur = new int[parts];
    IEnumerable<int[]> rec(int idx, int rem) {
      if (idx == parts - 1) { if (rem >= 1) { cur[idx] = rem; yield return (int[])cur.Clone(); } yield break; }
      for (int v = 1; v <= rem - (parts - idx - 1); v++) { cur[idx] = v; foreach (var x in rec(idx + 1, rem - v)) yield return x; }
    }
    return rec(0, total);
  }
  // window of the word given by blocks r[],d[] rotated by s blocks
  static bool Window(int[] r, int[] d, int s, int L, int A) {
    int k = r.Length; int pos = 0, ac = 0; UInt128 gmin = 0, gmax = 0; bool first = true;
    for (int t = 0; t < k; t++) {
      int i = (s + t) % k;
      pos += r[i]; ac += r[i];            // peak = position after the odd run
      UInt128 g = P3[ac] * P2[L - pos];
      if (first) { gmin = gmax = g; first = false; } else { if (g < gmin) gmin = g; if (g > gmax) gmax = g; }
      pos += d[i];
    }
    // 5 * gmin * 2^L >= 3 * gmax * 3^A
    return 5 * gmin * P2[L] >= 3 * gmax * P3[A];
  }
  // pairwise form of the all-seam window: for every pair of peaks i<j: 3*G_j <= 5*G_i and 5*G_j*2^L >= 3*G_i*3^A
  static bool Pairwise(int[] r, int[] d, int L, int A) {
    int k = r.Length; var G = new UInt128[k]; int pos = 0, ac = 0;
    for (int i = 0; i < k; i++) { pos += r[i]; ac += r[i]; G[i] = P3[ac] * P2[L - pos]; pos += d[i]; }
    for (int i = 0; i < k; i++) for (int j = i + 1; j < k; j++) {
      if (!(3 * G[j] <= 5 * G[i])) return false;
      if (!(5 * G[j] * P2[L] >= 3 * G[i] * P3[A])) return false;
    }
    return true;
  }
  static void PairCheck() {
    long words = 0, bad = 0, passAll = 0; 
    for (int L = 4; L <= 24; L++) for (int A = 2; A < L; A++) {
      if (P2[L] <= P3[A]) continue;
      for (int k = 1; k <= Math.Min(A, L - A); k++) foreach (var r in Comps(A, k)) foreach (var d in Comps(L - A, k)) {
        words++; bool all = true; for (int s = 0; s < k && all; s++) if (!Window(r, d, s, L, A)) all = false;
        bool pw = Pairwise(r, d, L, A); if (all != pw) bad++; if (all) passAll++;
      }
    }
    Console.WriteLine($"PAIRWISE vs ALL-SEAM, all anchored words with D>0 and L<=24: words={words} passAllSeam={passAll} disagreements={bad}");
  }
  static UInt128 UOf128(int[] r, int[] d) { UInt128 U = 0; int pos = 0; for (int i = 0; i < r.Length; i++) { for (int j = 0; j < r[i]; j++) { U = 3 * U + P2[pos]; pos++; } pos += d[i]; } return U; }
  static IEnumerable<int[]> CompsOk(int total, int parts, Func<int, bool> ok) { foreach (var c in Comps(total, parts)) if (c.All(ok)) yield return c; }
  static void Ctrl() {
    // (L,A,k, run predicate, extra vector predicate, name)
    var cases = new List<(int L, int A, int k, Func<int,bool> ok, Func<int[],bool> vec, string name)> {
      (25,15,5, x => x >= 2, v => true, "(25,15,5,5) runs>=2"),
      (58,34,5, x => x == 2 || x % 10 == 0, v => v.Count(x => x == 2) == 2, "(58,34,5,2) runs in {2,10m}"),
      (46,18,5, x => x == 2 || x % 10 == 0, v => v.Count(x => x == 2) == 4, "(46,18,5,4) runs in {2,10m}") };
    foreach (var c in cases) {
      long words = 0, win = 0, winU25 = 0, all25 = 0;
      foreach (var r in CompsOk(c.A, c.k, c.ok)) { if (!c.vec(r)) continue;
        foreach (var d in Comps(c.L - c.A, c.k)) {
          words++; var U = UOf128(r, d); bool u25 = U % 25 == 0; if (u25) all25++;
          if (WindowBig(r, d, 0, c.L, c.A)) { win++; if (u25) winU25++; }
        } }
      Console.WriteLine($"{c.name}: anchored={words}; one-seam window={win}; 25|U among all={all25}; 25|U among window={winU25}");
    }
  }
  static bool WindowBig(int[] r, int[] d, int s, int L, int A) {
    int k = r.Length; int pos = 0, ac = 0; BigInteger gmin = 0, gmax = 0; bool first = true;
    for (int t = 0; t < k; t++) { int i = (s + t) % k; pos += r[i]; ac += r[i]; BigInteger g = BigInteger.Pow(3, ac) * BigInteger.Pow(2, L - pos); if (first) { gmin = gmax = g; first = false; } else { if (g < gmin) gmin = g; if (g > gmax) gmax = g; } pos += d[i]; }
    return 5 * gmin * BigInteger.Pow(2, L) >= 3 * gmax * BigInteger.Pow(3, A);
  }
  static void Scan() {
    for (int L = 6; L <= 28; L++) for (int A = 2; A < L; A++) {
      if (P2[L] <= P3[A]) continue;
      for (int k = 1; k <= Math.Min(A, L - A); k++) for (int h = 0; h <= k; h++) for (int o = 0; o <= k; o++) {
        // quick count bound
        long words = 0, classesAll = 0, wAll = 0; bool any = false;
        foreach (var r in Comps(A, k)) {
          int hh = r.Count(x => x >= 2), oo = r.Count(x => x % 2 == 1); if (hh != h || oo != o) continue;
          foreach (var d in Comps(L - A, k)) {
            words++; if (words > 400000) break; any = true;
            bool all = true; for (int s = 0; s < k && all; s++) if (!Window(r, d, s, L, A)) all = false;
            if (all) { wAll++; bool canon = true;
              for (int s = 1; s < k && canon; s++) { int cmp = 0; for (int t = 0; t < k && cmp == 0; t++) { int i = (s + t) % k; cmp = r[i].CompareTo(r[t]); if (cmp == 0) cmp = d[i].CompareTo(d[t]); } if (cmp < 0) canon = false; }
              if (canon) classesAll++; }
          }
          if (words > 400000) break;
        }
        if (any && words <= 400000 && (classesAll == 6 || classesAll == 20 || classesAll == 50 || classesAll == 690 || classesAll == 1106)) Console.WriteLine($"({L},{A},{k},{h},{o}): anchored={words} allSeamClasses={classesAll} allSeamWords={wAll}");
      }
    }
  }
  static void Main() {
    P2[0] = 1; P3[0] = 1; for (int i = 1; i < 100; i++) { P2[i] = P2[i - 1] * 2; P3[i] = P3[i - 1] * 3; }
    if (Environment.GetCommandLineArgs().Length > 1) { if (Environment.GetCommandLineArgs()[1] == "pair") PairCheck(); else if (Environment.GetCommandLineArgs()[1] == "ctrl") Ctrl(); else Scan(); return; }
    var sigs = new List<(int L, int A, int k, int h, int o)> { (12,7,3,2,1),(11,6,3,2,2),(20,12,4,4,0),(22,13,3,2,1),(25,15,5,5,3),(30,18,3,2,2),(33,19,4,4,3),(33,19,4,3,3),(33,19,3,3,3),(38,23,3,3,1),(40,20,3,2,2),(46,18,5,4,4) };
    foreach (var sg in sigs) {
      int L = sg.L, A = sg.A, k = sg.k;
      long words = 0, w0 = 0, wAll = 0, classes0 = 0, classesAll = 0, anyRot = 0;
      foreach (var r in Comps(A, k)) {
        int hh = r.Count(x => x >= 2), oo = r.Count(x => x % 2 == 1); if (hh != sg.h || oo != sg.o) continue;
        foreach (var d in Comps(L - A, k)) {
          words++;
          bool ok0 = Window(r, d, 0, L, A); bool all = true, any = false;
          for (int s = 0; s < k; s++) { bool w = Window(r, d, s, L, A); if (!w) all = false; else any = true; }
          if (ok0) w0++; if (all) wAll++; if (any) anyRot++;
          // class representative: lexicographically least rotation (as sequence of (r,d) pairs) equals the word itself
          bool canon = true;
          for (int s = 1; s < k && canon; s++) {
            int cmp = 0;
            for (int t = 0; t < k && cmp == 0; t++) { int i = (s + t) % k; cmp = r[i].CompareTo(r[t]); if (cmp == 0) cmp = d[i].CompareTo(d[t]); }
            if (cmp < 0) canon = false;
          }
          if (canon) { if (ok0) classes0++; if (all) classesAll++; }
        }
      }
      Console.WriteLine($"({L},{A},{k},{sg.h},{sg.o}): anchored={words}; window(one seam)={w0}; window(all seams)={wAll}; classes: one-seam-canonical={classes0}, all-seams={classesAll}; some-seam={anyRot}");
    }
  }
}
