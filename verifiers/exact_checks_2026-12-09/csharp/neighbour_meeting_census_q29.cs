// Meetings T^l(n) = T^j(n+2), n = 13 mod 32, all 1<=j,l<=29, counted at layer Q = max(j,l).
using System;
using System.Collections.Generic;
using System.Linq;
class P {
  static void Main() {
    var sw = System.Diagnostics.Stopwatch.StartNew();
    var p3 = new long[31]; p3[0] = 1; for (int i = 1; i < 31; i++) p3[i] = p3[i-1] * 3;
    long cases = 0, rejected = 0, identities = 0, roots = 0;
    var starts = new SortedSet<long>();
    var bs = new int[30]; var bt = new int[30]; var cs = new long[30]; var ct = new long[30];
    for (int Q = 1; Q <= 29; Q++) {
      long mod = 1L << Q;
      long count = Q > 5 ? 1L << (Q - 5) : 1;
      for (long i = 0; i < count; i++) {
        long r = Q >= 5 ? 13 + 32 * i : 13 % mod;
        long u = r, v = r + 2; int a = 0, b = 0; long c = 0, d = 0;
        for (int s = 0; s < Q; s++) {
          if ((u & 1) == 1) { u = (3 * u + 1) >> 1; a++; c = 3 * c + (1L << s); } else u >>= 1;
          if ((v & 1) == 1) { v = (3 * v + 1) >> 1; b++; d = 3 * d + (1L << s); } else v >>= 1;
          bs[s+1] = a; cs[s+1] = c; bt[s+1] = b; ct[s+1] = d;
        }
        for (int k = 1; k <= 2 * Q - 1; k++) {
          int l = k <= Q ? Q : k - Q, j = k <= Q ? k : Q;
          cases++;
          int e = Math.Min(bs[l], bt[j]);
          long m = p3[e];
          Int128 diff = ((Int128)cs[l] << j) - ((Int128)ct[j] << l);
          if (e > 0 && diff % m != 0) { rejected++; continue; }
          // 2^j (3^bs n + Cs) = 2^l (3^bt (n+2) + Ct)
          Int128 slope = ((Int128)p3[bs[l]] << j) - ((Int128)p3[bt[j]] << l);
          Int128 rhs = ((Int128)(2 * p3[bt[j]] + ct[j]) << l) - ((Int128)cs[l] << j);
          if (slope == 0) { if (rhs == 0) identities++; continue; }
          if (rhs % slope != 0) continue;
          Int128 n = rhs / slope;
          if (n > 0 && n % 32 == 13 && n % mod == r % mod) { roots++; starts.Add((long)n); }
        }
      }
      if (Q == 22 || Q >= 26) Console.WriteLine($"Q<={Q}: cases {cases} rejected {rejected} identities {identities} roots {roots} starts {starts.Count} [{sw.Elapsed.TotalSeconds:F0}s]");
      if (sw.Elapsed.TotalSeconds > 400) { Console.WriteLine($"stopped after Q={Q}"); break; }
    }
    int worst = 0; int fail = 0;
    foreach (var n in starts) {
      long x = n + 2, z = x; int s = 0;
      while (z >= x && s < 1000) { z = (z & 1) == 1 ? (3 * z + 1) / 2 : z / 2; s++; }
      if (z >= x) fail++; worst = Math.Max(worst, s);
    }
    Console.WriteLine("starts: " + string.Join(" ", starts));
    Console.WriteLine($"targets n+2 without descent: {fail}; longest first descent: {worst}");
  }
}