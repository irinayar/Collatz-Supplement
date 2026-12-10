using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;
using System.Text;

// R5 program A: general signed 5-adic moment expansion (Theorem G), canonical binomial moments S_j for even-run words,
// alternative-reading tests, finite (118,74,2,2) control through the moments, regenerated "mixed signed phase" table.
class P {
  static BigInteger[,] Bin = new BigInteger[400, 400];
  static BigInteger C(int n, int k) { if (k < 0 || n < 0 || k > n) return 0; return Bin[n, k]; }
  static BigInteger Pow(int b, int e) => BigInteger.Pow(b, e);
  static void Init() { for (int n = 0; n < 400; n++) { Bin[n, 0] = 1; for (int k = 1; k <= n; k++) Bin[n, k] = Bin[n - 1, k - 1] + (k <= n - 1 ? Bin[n - 1, k] : 0); } }

  // word as blocks
  class Wd {
    public int[] r, d; public int L, A, K;
    public BigInteger U, D;
    public int[] O, Z; // O_i odd letters before run i, Z_i even letters before run i
    public Wd(int[] r, int[] d) {
      this.r = r; this.d = d; K = r.Length; A = r.Sum(); L = A + d.Sum();
      D = Pow(2, L) - Pow(3, A);
      U = 0; int pos = 0;
      O = new int[K + 1]; Z = new int[K + 1];
      for (int i = 0; i < K; i++) {
        O[i] = r[i] == 0 ? 0 : 0;
      }
      int o = 0, z = 0;
      for (int i = 0; i < K; i++) { O[i] = o; Z[i] = z; for (int j = 0; j < r[i]; j++) { U = 3 * U + Pow(2, pos); pos++; } pos += d[i]; o += r[i]; z += d[i]; }
      O[K] = o; Z[K] = z;
    }
  }

  static BigInteger Mj(Wd w, int j) {
    BigInteger m = 0;
    for (int i = 0; i < w.K; i++) {
      int a = w.A - w.O[i], b = a - w.r[i];
      BigInteger t = C(a, j) * (((a - j) % 2 == 0) ? 1 : -1) - C(b, j) * (((b - j) % 2 == 0) ? 1 : -1);
      m += Pow(2, w.Z[i]) * t;
    }
    return m;
  }
  static BigInteger Mod(BigInteger x, BigInteger m) { var r = BigInteger.Remainder(x, m); if (r.Sign < 0) r += m; return r; }
  static BigInteger InvMod(BigInteger a, BigInteger m) { return BigInteger.ModPow(a, (m / 5 * 4) - 1, m); } // phi(5^k)=4*5^(k-1)

  static IEnumerable<int[]> Comps(int total, int parts, Func<int,bool> ok) {
    var cur = new int[parts];
    IEnumerable<int[]> rec(int idx, int rem) {
      if (idx == parts - 1) { if (rem >= 1 && ok(rem)) { cur[idx] = rem; yield return (int[])cur.Clone(); } yield break; }
      for (int v = 1; v <= rem - (parts - idx - 1); v++) { if (!ok(v)) continue; cur[idx] = v; foreach (var x in rec(idx + 1, rem - v)) yield return x; }
    }
    return rec(0, total);
  }

  static void Main() {
    Init();
    // ---------- Part 1: Theorem G on all anchored words with L<=16
    long words = 0, idFail = 0; long[] ladFail = new long[6]; long[] ladYes = new long[6];
    for (int L = 2; L <= 16; L++) for (int A = 1; A < L; A++) for (int k = 1; k <= Math.Min(A, L - A); k++)
      foreach (var r in Comps(A, k, x => true)) foreach (var d in Comps(L - A, k, x => true)) {
        var w = new Wd(r, d); words++;
        // identity U = sum_j 5^j 2^{A-j} M_j
        BigInteger s = 0; var M = new BigInteger[A + 1];
        for (int j = 0; j <= A; j++) { M[j] = Mj(w, j); s += Pow(5, j) * Pow(2, A - j) * M[j]; }
        if (s != w.U) idFail++;
        for (int kk = 1; kk <= 4; kk++) {
          BigInteger mod = Pow(5, kk), inv2 = InvMod(2, mod);
          BigInteger t = 0; for (int j = 0; j < kk && j <= A; j++) t += Pow(5, j) * BigInteger.ModPow(inv2, j, mod) * M[j];
          bool lhs = Mod(w.U, mod) == 0, rhs = Mod(t, mod) == 0;
          if (lhs) ladYes[kk]++; if (lhs != rhs) ladFail[kk]++;
        }
      }
    Console.WriteLine($"PART1 theoremG: words={words} identityFail={idFail}");
    for (int kk = 1; kk <= 4; kk++) Console.WriteLine($"  5^{kk}|U: yes={ladYes[kk]} ladderFail={ladFail[kk]}");

    // ---------- Part 2: even-run words: canonical S_j and alternatives
    long ew = 0, ewId = 0, ew25 = 0, ew125 = 0, ew625 = 0, f2 = 0, f3 = 0, f4 = 0, altFail1 = 0, altFail2 = 0, altFail3 = 0, altIdOk1 = 0;
    for (int L = 3; L <= 22; L++) for (int A = 2; A < L; A += 2) for (int k = 1; k <= Math.Min(A / 2, L - A); k++)
      foreach (var u in Comps(A / 2, k, x => true)) foreach (var d in Comps(L - A, k, x => true)) {
        var r = u.Select(x => 2 * x).ToArray(); var w = new Wd(r, d); ew++;
        int B = A / 2;
        // pairs q=1..B with weight 2^{Z(q)}
        var wq = new BigInteger[B + 1]; int q = 1;
        for (int i = 0; i < k; i++) for (int t = 0; t < u[i]; t++) { wq[q] = Pow(2, w.Z[i]); q++; }
        var S = new BigInteger[B + 2];
        for (int j = 1; j <= B; j++) { BigInteger s = 0; for (int qq = 1; qq <= B; qq++) s += wq[qq] * C(B - qq, j - 1); S[j] = s; }
        BigInteger tot = 0; for (int j = 1; j <= B; j++) tot += Pow(5, j) * Pow(4, B - j) * S[j];
        if (tot != w.U) ewId++;
        bool u25 = Mod(w.U, 25) == 0, u125 = Mod(w.U, 125) == 0, u625 = Mod(w.U, 625) == 0;
        if (u25) ew25++; if (u125) ew125++; if (u625) ew625++;
        if (u25 != (Mod(S[1], 5) == 0)) f2++;
        BigInteger S2 = B >= 2 ? S[2] : 0, S3 = B >= 3 ? S[3] : 0;
        if (u125 != (Mod(4 * S[1] + 5 * S2, 25) == 0)) f3++;
        if (u625 != (Mod(16 * S[1] + 20 * S2 + 25 * S3, 125) == 0)) f4++;
        // alternative 1: reversed pair order, C(q-1,j-1)
        BigInteger tot1 = 0; var S1a = new BigInteger[B + 1];
        for (int j = 1; j <= B; j++) { BigInteger s = 0; for (int qq = 1; qq <= B; qq++) s += wq[qq] * C(qq - 1, j - 1); S1a[j] = s; tot1 += Pow(5, j) * Pow(4, B - j) * s; }
        if (tot1 != w.U) altFail1++;
        // alternative 2: weights 2^{position of pair start} instead of 2^{Z}
        var wq2 = new BigInteger[B + 1]; q = 1; int pos = 0;
        for (int i = 0; i < k; i++) { for (int t = 0; t < u[i]; t++) { wq2[q] = Pow(2, pos); q++; pos += 2; } pos += d[i]; }
        BigInteger tot2 = 0; for (int j = 1; j <= B; j++) { BigInteger s = 0; for (int qq = 1; qq <= B; qq++) s += wq2[qq] * C(B - qq, j - 1); tot2 += Pow(5, j) * Pow(4, B - j) * s; }
        if (tot2 != w.U) altFail2++;
        // alternative 3: 3-adic style expansion 9^{B-q} left as is with 5^j 9^{B-j} (not 4)
        BigInteger tot3 = 0; for (int j = 1; j <= B; j++) { BigInteger s = 0; for (int qq = 1; qq <= B; qq++) s += wq[qq] * C(B - qq, j - 1); tot3 += Pow(5, j) * Pow(9, B - j) * s; }
        if (tot3 != w.U) altFail3++;
      }
    Console.WriteLine($"PART2 even-run words (L<=22): {ew} identityFail(S canonical)={ewId}; 25|U={ew25} fail={f2}; 125|U={ew125} fail={f3}; 625|U={ew625} fail={f4}");
    Console.WriteLine($"  alt1(reversed order) identity failures={altFail1}; alt2(position weights) failures={altFail2}; alt3(9^(B-j) instead of 4^(B-j)) failures={altFail3}  (of {ew})");
  }
}
