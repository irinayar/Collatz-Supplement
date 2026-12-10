using System;
using System.Collections.Generic;
using System.Numerics;
class P {
  static long T(long n) => (n & 1) == 0 ? n / 2 : (3 * n + 1) / 2;
  static void Main() {
    // (1) Codex six phases: replay and the complete (7 even, 16 odd) layer
    int[] r = {537,670,718,803,1564,1636};
    string[] w = {"11111111010010101111100","11111101101110001111100","11110111101110001111100","11111110101110001111100","11111011101110001111100","11101111101110001111100"};
    long[] n0 = {2788335,3477807,3726639,4167279,8112303,8485551}, m0 = {2063103,2573247,2757359,3083391,6002335,6278503};
    for (int i = 0; i < 6; i++) {
      bool ok = n0[i] == 4527 + 5184L * r[i] && m0[i] > 0 && m0[i] < n0[i];
      for (int t = 0; t < 50 && ok; t++) {
        long n = n0[i] + 11337408L * t, m = m0[i] + 8388608L * t, a = n, b = m;
        string sw = "111101";
        for (int k = 0; k < 6; k++) { if ((a & 1) != sw[k] - '0') ok = false; a = T(a); }
        for (int k = 0; k < 23; k++) { if ((b & 1) != w[i][k] - '0') ok = false; b = T(b); }
        if (a != b || a != 17192 + 19683L * r[i] + 43046721L * t || m >= n) ok = false;
      }
      Console.WriteLine($"phase {r[i]}: {(ok ? "OK" : "FAIL")}  source {n0[i]} origin {m0[i]} step diff {11337408 - 8388608}");
    }
    long words = 0; var inc = new List<(long h, string w)>();
    for (int mask = 0; mask < (1 << 23); mask++) {
      if (BitOperations.PopCount((uint)mask) != 16) continue; words++;
      long C = 0; for (int j = 0; j < 23; j++) if (((mask >> j) & 1) != 0) C = 3 * C + (1L << j);
      // meeting: 3^16 m + C = 2^23 y, with 3^5 n + 227 = 2^6 y  <=>  3^11 m = 2^17 n - D
      long num = C - 131072L * 227; if (num % 243 != 0) continue; long D = num / 243;
      // n = 4527 + 5184 h ; need 177147 m = 131072 n - D
      long found = -1;
      for (long h = 0; h < 2187; h++) { BigInteger v = (BigInteger)131072 * (4527 + 5184 * h) - D; if (v % 177147 == 0) { if (found >= 0) Console.WriteLine("two residues"); found = h; } }
      if (found >= 0) { var s = new char[23]; for (int j = 0; j < 23; j++) s[j] = ((mask >> j) & 1) != 0 ? '1' : '0'; inc.Add((found, new string(s))); }
    }
    Console.WriteLine($"words {words}; compatible incidences {inc.Count}");
    foreach (var (h, s) in inc) Console.WriteLine($"  h={h} mod 2187  h mod 243={h % 243}  {s}");
    // (2) census replication
    long cases = 0, rej = 0, pass = 0;
    for (int Q = 1; Q <= 22; Q++) {
      long mod = 1L << Q, start = Q < 5 ? 13 % mod : 13, stepn = Q < 5 ? mod : 32;
      for (long n = start; n < mod; n += stepn) {
        var bs = new int[Q + 1]; var Cs = new long[Q + 1]; var bt = new int[Q + 1]; var Ct = new long[Q + 1];
        long x = n, y = n + 2;
        for (int j = 0; j < Q; j++) {
          if ((x & 1) != 0) { bs[j+1] = bs[j] + 1; Cs[j+1] = 3 * Cs[j] + (1L << j); } else { bs[j+1] = bs[j]; Cs[j+1] = Cs[j]; }
          if ((y & 1) != 0) { bt[j+1] = bt[j] + 1; Ct[j+1] = 3 * Ct[j] + (1L << j); } else { bt[j+1] = bt[j]; Ct[j+1] = Ct[j]; }
          x = T(x); y = T(y);
        }
        for (int l = 1; l <= Q; l++) for (int j = 1; j <= Q; j++) {
          if (Math.Max(j, l) != Q) continue; cases++;
          int k = Math.Min(bs[l], bt[j]); BigInteger md = BigInteger.Pow(3, k);
          BigInteger d = (BigInteger)Cs[l] * (1L << j) - (BigInteger)Ct[j] * (1L << l);
          if (d % md != 0) rej++; else pass++;
        }
      }
    }
    Console.WriteLine($"census: cases {cases}, rejected {rej}, pass {pass}");
    // (3) ChatGPT periodic certificate controls
    long pairs = 0, positive = 0, bad = 0;
    for (int lu = 0; lu <= 4; lu++) for (int mu = 0; mu < (1 << lu); mu++)
    for (int lv = 1; lv <= 5; lv++) for (int mv = 0; mv < (1 << lv); mv++) {
      pairs++;
      long Cu = 0, Cv = 0; int a = 0, b = 0;
      for (int j = 0; j < lu; j++) if (((mu >> j) & 1) != 0) { Cu = 3 * Cu + (1L << j); b++; }
      for (int j = 0; j < lv; j++) if (((mv >> j) & 1) != 0) { Cv = 3 * Cv + (1L << j); a++; }
      long Dd = (1L << lv) - (long)Math.Pow(3, a);
      long num = (1L << lu) * Cv - Cu * Dd, den = (long)Math.Pow(3, b) * Dd;
      if (den < 0) { num = -num; den = -den; }
      if (num > 0 && num % den == 0) {
        positive++; long m = num / den;
        for (int j = 0; j < lu + 4 * lv; j++) { int bit = j < lu ? (mu >> j) & 1 : (mv >> ((j - lu) % lv)) & 1; if ((m & 1) != bit) { bad++; break; } m = T(m); }
      }
    }
    Console.WriteLine($"periodic certificates: pairs {pairs}, positive integer realizers {positive}, replay failures {bad}");
  }
}