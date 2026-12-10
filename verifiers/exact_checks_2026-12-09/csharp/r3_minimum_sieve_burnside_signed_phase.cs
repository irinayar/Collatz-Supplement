using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;

class P {
  static BigInteger Pw(int b, int e) => BigInteger.Pow(b, e);
  static BigInteger UOfBits(IList<int> bits) { BigInteger U = 0; for (int i = 0; i < bits.Count; i++) if (bits[i] == 1) U = 3 * U + Pw(2, i); return U; }
  static IEnumerable<int[]> Comp(int total, int parts, Func<int,bool> ok) {
    var cur = new int[parts];
    IEnumerable<int[]> rec(int idx, int rem) {
      if (idx == parts - 1) { if (rem >= 1 && ok(rem)) { cur[idx] = rem; yield return (int[])cur.Clone(); } yield break; }
      for (int v = 1; v <= rem - (parts - idx - 1); v++) { if (!ok(v)) continue; cur[idx] = v; foreach (var x in rec(idx + 1, rem - v)) yield return x; }
    }
    return rec(0, total);
  }
  static BigInteger Binom(int n, int k) { if (k < 0 || n < 0 || k > n) return 0; BigInteger r = 1; for (int i = 1; i <= k; i++) r = r * (n - k + i) / i; return r; }
  static int Phi(int n) { int r = n, x = n; for (int p = 2; p * p <= x; p++) if (x % p == 0) { while (x % p == 0) x /= p; r -= r / p; } if (x > 1) r -= r / x; return r; }
  static BigInteger Nform(int L, int A, int k, int h, int o) {
    int E = L - A; if (k < 1 || E < k) return 0;
    if (h == 0) return (A == k && o == k) ? Binom(E - 1, k - 1) : 0;
    int twice = A - 2 * h - o; if (twice < 0 || twice % 2 != 0) return 0; int s = twice / 2; int t = o - (k - h);
    if (t < 0 || t > h || h > k) return 0;
    return Binom(E - 1, k - 1) * Binom(k, h) * Binom(h, t) * Binom(s + h - 1, h - 1);
  }
  static BigInteger Burnside(int L, int A, int k, int h, int o) {
    int E = L - A; int g = k; foreach (var v in new[] { A, E, h, o }) g = (int)BigInteger.GreatestCommonDivisor(g, v); if (h == 0 || o == 0) { g = (int)BigInteger.GreatestCommonDivisor(k, (int)BigInteger.GreatestCommonDivisor(A, E)); if (h != 0) g = (int)BigInteger.GreatestCommonDivisor(g, h); if (o != 0) g = (int)BigInteger.GreatestCommonDivisor(g, o); }
    BigInteger sum = 0;
    for (int m = 1; m <= g; m++) { if (k % m != 0 || A % m != 0 || E % m != 0 || h % m != 0 || o % m != 0) continue; sum += Phi(m) * Nform(L / m, A / m, k / m, h / m, o / m); }
    return sum / k;
  }
  static void Main() {
    // 1. N formula and Burnside against brute force
    long sigs = 0, nBad = 0, bBad = 0; BigInteger totalWords = 0;
    for (int L = 2; L <= 18; L++) for (int A = 1; A < L; A++) for (int k = 1; k <= Math.Min(A, L - A); k++) {
      var bucket = new Dictionary<(int,int), long>(); var classes = new Dictionary<(int,int), HashSet<string>>();
      foreach (var r in Comp(A, k, x => true)) { int h = r.Count(x => x >= 2), o = r.Count(x => x % 2 == 1);
        foreach (var d in Comp(L - A, k, x => true)) {
          bucket[(h, o)] = bucket.GetValueOrDefault((h, o)) + 1;
          // canonical rotation of block sequence
          string best = null; for (int sh = 0; sh < k; sh++) { var sb = new System.Text.StringBuilder(); for (int i = 0; i < k; i++) { sb.Append(r[(i + sh) % k]).Append(',').Append(d[(i + sh) % k]).Append(';'); } var sstr = sb.ToString(); if (best == null || string.CompareOrdinal(sstr, best) < 0) best = sstr; }
          if (!classes.ContainsKey((h, o))) classes[(h, o)] = new HashSet<string>(); classes[(h, o)].Add(best);
        } }
      for (int h = 0; h <= k; h++) for (int o = 0; o <= k; o++) {
        long bc = bucket.GetValueOrDefault((h, o)); long cc = classes.ContainsKey((h, o)) ? classes[(h, o)].Count : 0;
        var Nf = Nform(L, A, k, h, o); var Bf = Burnside(L, A, k, h, o);
        sigs++; totalWords += bc; if (Nf != bc) nBad++; if (Bf != cc) bBad++;
      }
    }
    Console.WriteLine($"N formula and Burnside vs brute force, L<=18: signatures (L,A,k,h,o) compared={sigs}, anchored words enumerated={totalWords}, N mismatches={nBad}, Burnside mismatches={bBad}");
    Console.WriteLine($"(20,12,4,4,0): N={Nform(20, 12, 4, 4, 0)}, Burnside classes={Burnside(20, 12, 4, 4, 0)}");
    { // brute for (20,12,4,4,0)
      var set = new HashSet<string>(); long cnt = 0;
      foreach (var r in Comp(12, 4, x => x >= 2 && x % 2 == 0)) foreach (var d in Comp(8, 4, x => true)) { cnt++; string best = null; for (int sh = 0; sh < 4; sh++) { var sb = new System.Text.StringBuilder(); for (int i = 0; i < 4; i++) sb.Append(r[(i + sh) % 4]).Append(',').Append(d[(i + sh) % 4]).Append(';'); var s2 = sb.ToString(); if (best == null || string.CompareOrdinal(s2, best) < 0) best = s2; } set.Add(best); }
      Console.WriteLine($"  brute: anchored words={cnt}, rotation classes={set.Count}");
    }
    // 2. c = D control and least-element inequalities
    long classesN = 0, ineqChecks = 0, ineqBad = 0, ctrlBad = 0, primN = 0;
    for (int L = 3; L <= 16; L++) for (int A = 1; A < L; A++) {
      var D = Pw(2, L) - Pw(3, A); if (D.Sign <= 0) continue;
      var seen = new HashSet<int>();
      for (int m = 1; m < (1 << L); m++) {
        if (BitOperations.PopCount((uint)m) != A) continue;
        // canonical rotation = minimal integer among rotations
        int mm = m; int best = m; for (int sh = 1; sh < L; sh++) { mm = ((mm >> 1) | ((mm & 1) << (L - 1))); if (mm < best) best = mm; }
        if (best != m) continue;
        var bits = Enumerable.Range(0, L).Select(i => (m >> i) & 1).ToList();
        classesN++;
        var U = UOfBits(bits); var N = new BigInteger[L + 1]; N[0] = U; bool ok = true;
        for (int j = 0; j < L; j++) { if (bits[j] == 1) { var t = 3 * N[j] + D; if (!t.IsEven) { ok = false; break; } N[j + 1] = t / 2; } else { if (!N[j].IsEven) { ok = false; break; } N[j + 1] = N[j] / 2; } }
        if (!ok || N[L] != N[0]) { ctrlBad++; continue; }
        // primitive?
        bool prim = true; for (int p = 1; p < L; p++) { if (L % p != 0) continue; bool same = true; for (int i = 0; i < L; i++) if (bits[i] != bits[i % p]) { same = false; break; } if (same) { prim = false; break; } }
        if (prim) primN++;
        // rotate to the least element
        int j0 = 0; for (int j = 1; j < L; j++) if (N[j] < N[j0]) j0 = j;
        var rot = bits.Skip(j0).Concat(bits.Take(j0)).ToList(); var Ur = UOfBits(rot);
        if (Ur != N[j0] || rot[0] != 1 || rot[L - 1] != 0) { ctrlBad++; continue; }
        BigInteger n = Ur; BigInteger c = D;
        for (int j = 1; j < L; j++) { // prefix of j bits
          var pre = rot.Take(j).ToList(); int a = pre.Sum(); var Uu = UOfBits(pre); var lhs = (Pw(2, j) - Pw(3, a)) * n; var rhs = c * Uu - (prim ? Pw(2, j) : 0);
          ineqChecks++; if (lhs > rhs) ineqBad++;
          var suf = rot.Skip(L - j).ToList(); int b = suf.Sum(); var Uv = UOfBits(suf); var l2 = (Pw(2, j) - Pw(3, b)) * n; var r2 = c * Uv + (prim ? Pw(3, b) : 0);
          ineqChecks++; if (l2 < r2 || Pw(2, j) <= Pw(3, b)) ineqBad++;
        }
      }
    }
    Console.WriteLine($"c=D control: rotation classes of words with D>0, L<=16: {classesN} (primitive {primN}); control failures (not a genuine cycle / least element not run start)={ctrlBad}; least-element prefix/suffix inequalities checked={ineqChecks}, violations={ineqBad}");
    // 3. signed phase mod 5 for arbitrary words
    long sw = 0, sBad = 0;
    for (int L = 2; L <= 16; L++) for (int A = 1; A < L; A++) for (int k = 1; k <= Math.Min(A, L - A); k++)
      foreach (var r in Comp(A, k, x => true)) foreach (var d in Comp(L - A, k, x => true)) {
        sw++; BigInteger U = 0; int pos = 0; for (int i = 0; i < k; i++) { for (int j = 0; j < r[i]; j++) { U = 3 * U + Pw(2, pos); pos++; } pos += d[i]; }
        int O = 0, Z = 0; BigInteger sum = 0;
        for (int i = 0; i < k; i++) { if (r[i] % 2 == 1) { BigInteger sgn = ((A - O) % 2 == 0) ? 1 : -1; sum += sgn * Pw(2, Z); } O += r[i]; Z += d[i]; }
        BigInteger rhs = (Pw(2, A + 1) * sum) % 5; if (rhs < 0) rhs += 5; if (((U % 5) + 5) % 5 != rhs) sBad++;
      }
    Console.WriteLine($"signed phase mod 5, U = 2^(A+1) * sum_(odd r_i) (-1)^(A-O_i) 2^(Z_i): words={sw}, failures={sBad}");
  }
}
