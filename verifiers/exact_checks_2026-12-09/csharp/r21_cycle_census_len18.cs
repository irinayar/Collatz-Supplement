using System;
using System.Collections.Generic;
class P {
  static void Main() {
    long words = 0, cycleWords = 0; int profiles = 0;
    var starts = new SortedSet<long>(); var rot = new HashSet<string>(); int primitive = 0;
    var cyc = new List<string>();
    for (int k = 1; k <= 18; k++) {
      for (int a = 1; a <= k; a++) if (Math.Pow(3, a) < Math.Pow(2, k)) profiles++;
      long full = 1L << k;
      for (long w = 0; w < full; w++) {
        words++;
        // word letters: bit i (LSB first) = parity of input at step i
        long A = 0; int a = 0;
        // numerator: T^k(n) = (3^a n + A)/2^k ; build forward: x -> (3x+1)/2 for odd, x/2 for even; track as (m,c)/2^i
        // use recurrence on numerator N_i with scale 2^i: value = (3^{a_i} n + N_i)/2^i
        long N = 0; int ai = 0; long pow3 = 1;
        for (int i = 0; i < k; i++) {
          int bit = (int)((w >> i) & 1);
          if (bit == 1) { N = 3 * N + (1L << i); pow3 *= 3; ai++; }
          else { N = N; }
        }
        a = ai; A = N;
        long D = (1L << k) - pow3;
        if (a < 1 || D <= 0) continue;
        if (A % D != 0) continue;
        long n = A / D; if (n < 1) continue;
        // verify actual parity itinerary
        long x = n; bool ok = true;
        for (int i = 0; i < k; i++) { int par = (int)(x & 1); if (par != (int)((w >> i) & 1)) { ok = false; break; } x = par == 1 ? (3 * x + 1) / 2 : x / 2; }
        if (!ok || x != n) continue;
        cycleWords++; starts.Add(n);
        string s = ""; for (int i = 0; i < k; i++) s += ((w >> i) & 1) == 1 ? '1' : '0';
        cyc.Add($"k={k} start={n} word={s}");
        // rotation orbit & primitivity
        string best = s; for (int r = 1; r < k; r++) { string t = s.Substring(r) + s.Substring(0, r); if (string.CompareOrdinal(t, best) < 0) best = t; }
        rot.Add(k + ":" + best);
        bool prim = true; for (int d = 1; d < k; d++) if (k % d == 0 && s == (s.Substring(d) + s.Substring(0, d))) { prim = false; break; }
        if (prim) primitive++;
      }
    }
    Console.WriteLine($"words {words}; admissible profiles (a>=1, 3^a<2^k, k<=18): {profiles}; cycle words {cycleWords}; starts {string.Join(",", starts)}; rotation orbits (per length) {rot.Count}; primitive words {primitive}");
    foreach (var c in cyc) Console.WriteLine(c);
  }
}
