using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;

class P {
  static BigInteger Pw(int b, int e) => BigInteger.Pow(b, e);
  static BigInteger UOf(List<int> bits) { BigInteger U = 0; for (int i = 0; i < bits.Count; i++) if (bits[i] == 1) U = 3 * U + Pw(2, i); return U; }
  static List<int> Bits(int[] r, int[] d) { var b = new List<int>(); for (int i = 0; i < r.Length; i++) { b.AddRange(Enumerable.Repeat(1, r[i])); b.AddRange(Enumerable.Repeat(0, d[i])); } return b; }
  // run formula: sum 2^{s_i} 3^{n_i} (3^{r_i} - 2^{r_i})
  static BigInteger UrunFormula(int[] r, int[] d) {
    int A = r.Sum(); int s = 0, O = 0; BigInteger U = 0;
    for (int i = 0; i < r.Length; i++) { int n = A - O - r[i]; U += Pw(2, s) * Pw(3, n) * (Pw(3, r[i]) - Pw(2, r[i])); s += r[i] + d[i]; O += r[i]; }
    return U; }
  // rho form: sum 2^{Z_i} (F(O_i) - F(O_{i+1})), F(m) = 3^{A-m} 2^m
  static BigInteger UrhoFormula(int[] r, int[] d) {
    int A = r.Sum(); int Z = 0, O = 0; BigInteger U = 0;
    for (int i = 0; i < r.Length; i++) { U += Pw(2, Z) * (Pw(3, A - O) * Pw(2, O) - Pw(3, A - O - r[i]) * Pw(2, O + r[i])); O += r[i]; Z += d[i]; }
    return U; }
  static IEnumerable<int[]> Comp(int total, int parts, Func<int,bool> ok) {
    var cur = new int[parts];
    IEnumerable<int[]> rec(int idx, int rem) {
      if (idx == parts - 1) { if (rem >= 1 && ok(rem)) { cur[idx] = rem; yield return (int[])cur.Clone(); } yield break; }
      for (int v = 1; v <= rem - (parts - idx - 1); v++) { if (!ok(v)) continue; cur[idx] = v; foreach (var x in rec(idx + 1, rem - v)) yield return x; }
    }
    return rec(0, total);
  }
  static long ModPow(long b, long e, long m) { long r = 1 % m; b %= m; while (e > 0) { if ((e & 1) == 1) r = r * b % m; b = b * b % m; e >>= 1; } return r; }
  static long Order(long a, long q) { long v = a % q, t = 1; while (v != 1) { v = v * a % q; t++; } return t; }
  static long Totient(long n) { long r = n; long x = n; for (long p = 2; p * p <= x; p++) if (x % p == 0) { while (x % p == 0) x /= p; r -= r / p; } if (x > 1) r -= r / x; return r; }
  static long InvMod(long a, long m) => ModPow(a, Totient(m) - 1, m);
  static long TqOrd(long q) { return Order(3 * InvMod(2, q) % q, q); }
  static Dictionary<long,int> Factor(long n) { var f = new Dictionary<long,int>(); for (long p = 2; p * p <= n; p++) while (n % p == 0) { f[p] = f.GetValueOrDefault(p) + 1; n /= p; } if (n > 1) f[n] = f.GetValueOrDefault(n) + 1; return f; }
  static long Binom(int n, int k) { if (k < 0 || n < 0 || k > n) return 0; BigInteger r = 1; for (int i = 1; i <= k; i++) r = r * (n - k + i) / i; return (long)r; }
  static long Formula(int L, int A, int k, int h) {
    if (!(1 <= k && k <= Math.Min(A, L - A) && 0 <= h && h <= k)) return 0;
    if (h == 0) return A == k ? Binom(L - A - 1, k - 1) : 0;
    if (A < k + h) return 0;
    return Binom(k, h) * Binom(A - k - 1, h - 1) * Binom(L - A - 1, k - 1);
  }
  static void Main() {
    // (1) identities
    long idChecks = 0, idBad = 0;
    for (int L = 3; L <= 16; L++) for (int A = 1; A < L; A++) for (int k = 1; k <= Math.Min(A, L - A); k++) {
      foreach (var r in Comp(A, k, x => true)) foreach (var d in Comp(L - A, k, x => true)) {
        var U1 = UOf(Bits(r, d)); var U2 = UrunFormula(r, d); var U3 = UrhoFormula(r, d);
        idChecks++; if (U1 != U2 || U1 != U3) idBad++;
      }
    }
    Console.WriteLine($"identity run formula and rho-form: words checked={idChecks}, mismatches={idBad}");
    // (2) signature count as in the audit note
    long sigCount = 0;
    for (int L = 3; L <= 14; L++) for (int A = 1; A < L; A++) for (int k = 1; k <= Math.Min(A, L - A); k++) for (int h = 0; h <= k; h++) sigCount++;
    Console.WriteLine($"(L,A,k,h) signatures L=3..14: {sigCount}; times 5 moduli = {sigCount * 5} (audit note: 4190 comparisons)");
    long cmp = 0, cmpBad = 0, fsumBad = 0; long[] mods = { 5, 25, 7, 49, 13 };
    for (int L = 3; L <= 14; L++) for (int A = 1; A < L; A++) for (int k = 1; k <= Math.Min(A, L - A); k++) for (int h = 0; h <= k; h++) {
      var hist = new Dictionary<long, Dictionary<long, long>>(); foreach (var q in mods) hist[q] = new Dictionary<long, long>();
      long cnt = 0;
      foreach (var r in Comp(A, k, x => true)) { if (r.Count(x => x >= 2) != h) continue; foreach (var d in Comp(L - A, k, x => true)) { var U = UOf(Bits(r, d)); cnt++; foreach (var q in mods) { long u = (long)(U % q); hist[q][u] = hist[q].GetValueOrDefault(u) + 1; } } }
      if (cnt != Formula(L, A, k, h)) fsumBad++;
      foreach (var q in mods) {
        var dp = new Dictionary<(int,int,int,int,long), long>(); dp[(0,0,0,0,0)] = 1;
        for (int blk = 0; blk < k; blk++) { var nx = new Dictionary<(int,int,int,int,long), long>(); int rem = k - blk - 1;
          foreach (var kv in dp) { var (ell, a, used, lng, u) = kv.Key;
            for (int rr = 1; rr <= A - a - rem; rr++) { int hh = lng + (rr >= 2 ? 1 : 0); if (hh > h) continue;
              long v = (long)((Pw(3, rr) % q * u + Pw(2, ell) % q * ((Pw(3, rr) - Pw(2, rr)) % q + q)) % q);
              for (int dd = 1; dd <= L - ell - rr - rem; dd++) { var key = (ell + rr + dd, a + rr, used + 1, hh, v); nx[key] = nx.GetValueOrDefault(key) + kv.Value; } } }
          dp = nx; }
        var res = new Dictionary<long, long>(); foreach (var kv in dp) { var (ell, a, used, lng, u) = kv.Key; if (ell == L && a == A && used == k && lng == h) res[u] = res.GetValueOrDefault(u) + kv.Value; }
        bool same = res.Count == hist[q].Count && res.All(kv => hist[q].GetValueOrDefault(kv.Key) == kv.Value);
        cmp++; if (!same) cmpBad++;
      }
    }
    Console.WriteLine($"DP(run-block, mod q) vs letter-level enumeration: comparisons={cmp}, mismatches={cmpBad}; formula-count mismatches={fsumBad}");
    // (3) full-D rows
    foreach (var (L, A, k, h) in new[] { (8,4,2,1), (8,4,2,2), (12,7,3,2), (16,9,3,3), (20,12,4,4) }) {
      var D = Pw(2, L) - Pw(3, A); long words = 0, div = 0;
      foreach (var r in Comp(A, k, x => true)) { if (r.Count(x => x >= 2) != h) continue; foreach (var d in Comp(L - A, k, x => true)) { words++; if (UOf(Bits(r, d)) % D == 0) div++; } }
      var f = Factor((long)D); string ords = string.Join(", ", f.Select(kv => { long q = 1; for (int i = 0; i < kv.Value; i++) q *= kv.Key; return $"{q}:t={TqOrd(q)}"; }));
      Console.WriteLine($"fullD ({L},{A},{k},{h}) D={D} anchored={words} D|U={div}  prime-power orders {ords}");
    }
    // (4) run-order theorem on every anchored word with D>0, L<=17, every q=p^f | D
    long elig = 0, viol = 0, eqBad = 0, words4 = 0;
    for (int L = 3; L <= 17; L++) for (int A = 1; A < L; A++) {
      var D = Pw(2, L) - Pw(3, A); if (D.Sign <= 0) continue; long Dl = (long)D; var f = Factor(Dl);
      var qs = new List<long>(); foreach (var kv in f) { long q = 1; for (int e = 1; e <= kv.Value; e++) { q *= kv.Key; qs.Add(q); } }
      var tq = qs.ToDictionary(q => q, q => TqOrd(q));
      foreach (var q in qs) for (int rr = 1; rr <= A; rr++) { bool z = (Pw(3, rr) - Pw(2, rr)) % q == 0; if (z != (rr % tq[q] == 0)) eqBad++; }
      for (int k = 1; k <= Math.Min(A, L - A); k++) foreach (var r in Comp(A, k, x => true)) foreach (var d in Comp(L - A, k, x => true)) {
        words4++; var U = UOf(Bits(r, d));
        foreach (var q in qs) { int ex = r.Count(x => x % tq[q] != 0); if (ex == 1) { elig++; if (U % q == 0) viol++; } }
      }
    }
    Console.WriteLine($"run-order theorem: words={words4}, eligible (word,q) pairs with exactly one exceptional run={elig}, violations (q|U)={viol}; divisibility-equivalence failures={eqBad}");
    // (5) rotation by one letter
    long rot = 0, rotBad = 0;
    for (int L = 5; L <= 14; L++) for (int A = 1; A < L; A++) {
      var D = Pw(2, L) - Pw(3, A); if (D.Sign <= 0) continue;
      for (int m = 1; m < (1 << L); m++) { if (BitOperations.PopCount((uint)m) != A) continue; var bits = Enumerable.Range(0, L).Select(i => (m >> i) & 1).ToList();
        var U0 = UOf(bits); var g0 = BigInteger.GreatestCommonDivisor(U0, D);
        var b2 = bits.Skip(1).Concat(bits.Take(1)).ToList(); var U1 = UOf(b2);
        BigInteger rhs = bits[0] == 1 ? 3 * U0 + D : U0;
        rot++; if (BigInteger.GreatestCommonDivisor(U1, D) != g0 || 2 * U1 != rhs) rotBad++;
      }
    }
    Console.WriteLine($"rotation: words={rot}, failures of 2U'=U (b0=0) / 2U'=3U+D (b0=1) or gcd invariance={rotBad}");
  }
}
