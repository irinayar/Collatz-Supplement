using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;

class P {
  static BigInteger Pw(int b, int e) => BigInteger.Pow(b, e);
  static BigInteger UOfRuns(int[] r, int[] d) {
    BigInteger U = 0; int pos = 0;
    for (int i = 0; i < r.Length; i++) { for (int j = 0; j < r[i]; j++) { U = 3 * U + Pw(2, pos); pos++; } pos += d[i]; }
    return U; }
  static IEnumerable<int[]> Comp(int total, int parts, Func<int,bool> ok) {
    var cur = new int[parts];
    IEnumerable<int[]> rec(int idx, int rem) {
      if (idx == parts - 1) { if (rem >= 1 && ok(rem)) { cur[idx] = rem; yield return (int[])cur.Clone(); } yield break; }
      for (int v = 1; v <= rem - (parts - idx - 1); v++) { if (!ok(v)) continue; cur[idx] = v; foreach (var x in rec(idx + 1, rem - v)) yield return x; }
    }
    return rec(0, total);
  }
  static IEnumerable<int[]> Vectors(int k, int[] alphabet, int maxSum) {
    var cur = new int[k];
    IEnumerable<int[]> rec(int idx, int sum) {
      if (idx == k) { yield return (int[])cur.Clone(); yield break; }
      foreach (var a in alphabet) { if (sum + a > maxSum) continue; cur[idx] = a; foreach (var x in rec(idx + 1, sum + a)) yield return x; }
    }
    return rec(0, 0);
  }
  static BigInteger Binom(int n, int k) { if (k < 0 || n < 0 || k > n) return 0; BigInteger r = 1; for (int i = 1; i <= k; i++) r = r * (n - k + i) / i; return r; }
  static bool Orbit(int[] r, int[] d, BigInteger U, BigInteger D, out BigInteger[] N) {
    int L = r.Sum() + d.Sum(); N = new BigInteger[L + 1]; N[0] = U; int j = 0;
    for (int i = 0; i < r.Length; i++) {
      for (int t = 0; t < r[i]; t++) { var x = 3 * N[j] + D; if (!x.IsEven) return false; N[j + 1] = x / 2; j++; }
      for (int t = 0; t < d[i]; t++) { if (!N[j].IsEven) return false; N[j + 1] = N[j] / 2; j++; }
    }
    return N[L] == N[0]; }
  static bool Primitive(int[] r, int[] d) { int k = r.Length; for (int per = 1; per < k; per++) { if (k % per != 0) continue; bool ok = true; for (int i = 0; i < k; i++) if (r[i] != r[i % per] || d[i] != d[i % per]) { ok = false; break; } if (ok) return false; } return true; }

  static void Family(string name, Func<int,int[]> rOf, Func<int,int[]> dOf, int tmax) {
    Console.WriteLine("== " + name);
    for (int t = 0; t <= tmax; t++) {
      var r = rOf(t); var d = dOf(t); int L = r.Sum() + d.Sum(), A = r.Sum();
      var D = Pw(2, L) - Pw(3, A); var U = UOfRuns(r, d);
      bool ok = Orbit(r, d, U, D, out var N);
      BigInteger mn = N.Take(L).Min();
      bool allGt1 = mn > D;
      int v5 = 0; var tmp = D; while (D.Sign > 0 && tmp % 5 == 0) { tmp /= 5; v5++; }
      // number of exceptional runs mod 25 (t_25 = 10) and mod 5 (t_5 = 2)
      int ex25 = r.Count(x => x % 10 != 0), ex5 = r.Count(x => x % 2 != 0);
      // value of the smallest valley as double
      double minv = Math.Exp((BigInteger.Log(mn) - BigInteger.Log(D)));
      if (t <= 3 || t % 4 == 0 || t == tmax)
        Console.WriteLine($"t={t} L={L} A={A} D>0={D.Sign > 0} 25|D={(D % 25 == 0)} v5(D)={v5} U mod 25={(int)(((U % 25) + 25) % 25)} 5|U={(U % 5 == 0)} primitive={Primitive(r, d)} orbitOK={ok} allValues>1={allGt1} min value={minv:F6} exceptional runs mod5={ex5} mod25={ex25}");
      if (!(D.Sign > 0 && D % 25 == 0 && ((U % 25) + 25) % 25 == 15 && Primitive(r, d) && ok && allGt1)) Console.WriteLine($"  *** claim fails at t={t}");
    }
  }

  static void Main() {
    Family("family 1: (1^16 0^10)(1^10 0^6)^(1+10t)",
      t => new[] { 16 }.Concat(Enumerable.Repeat(10, 1 + 10 * t)).ToArray(),
      t => new[] { 10 }.Concat(Enumerable.Repeat(6, 1 + 10 * t)).ToArray(), 12);
    Family("family 2: (1^2 0^2)(1^10 0^6)(1^2 0^2)(1^10 0^6)^(9+10t)",
      t => new[] { 2, 10, 2 }.Concat(Enumerable.Repeat(10, 9 + 10 * t)).ToArray(),
      t => new[] { 2, 6, 2 }.Concat(Enumerable.Repeat(6, 9 + 10 * t)).ToArray(), 12);
    // fixed points of the two analytic steps
    {
      double c16 = Math.Pow(1.5, 16), c10 = Math.Pow(1.5, 10), c2 = 2.25;
      Console.WriteLine($"family1: y_g=(c16-1)/(1024-c16)={(c16 - 1) / (1024 - c16):F6}, y*=(c10-1)/(64-c10)={(c10 - 1) / (64 - c10):F6}; exact test 2*3^16 > 1025*2^16: {2 * Pw(3, 16) > 1025 * Pw(2, 16)}");
    }
    // ---- restricted alphabet phase theorem
    long wc = 0, bad5 = 0, badPhase = 0, badDen = 0, badTwo = 0, twoCount = 0, badRot = 0, rotCount = 0;
    var alpha = new[] { 2, 10, 20, 30 };
    for (int k = 1; k <= 4; k++) foreach (var r in Vectors(k, alpha, 60)) {
      int A = r.Sum(); int s = r.Count(x => x == 2);
      for (int E = k; E <= 15; E++) {
        int L = A + E; var D = Pw(2, L) - Pw(3, A);
        bool d25 = (D % 25) == 0; bool form = (((E - 12 * s) % 20) + 20) % 20 == 0; if (d25 != form) badDen++;
        foreach (var d in Comp(E, k, x => true)) {
          wc++; var U = UOfRuns(r, d);
          if (U % 5 != 0) { bad5++; continue; }
          int Z = 0; BigInteger H = 0; var Zs = new List<int>();
          for (int i = 0; i < k; i++) { if (r[i] == 2) { H += Pw(2, Z); Zs.Add(Z); } Z += d[i]; }
          int lhs = (int)((((U / 5) % 5) + 5) % 5); int rhs = (int)((Pw(2, A - 2) * H) % 5);
          if (lhs != rhs) badPhase++;
          if (s == 2) { twoCount++; int z = Zs[1] - Zs[0]; bool a = (U % 25 == 0); bool b = (z % 4 == 2); if (a != b) badTwo++; }
          if (d25 && k >= 2) { // rotation invariance of the status 25|U over run-boundary rotations
            for (int sh = 1; sh < k; sh++) { var r2 = r.Skip(sh).Concat(r.Take(sh)).ToArray(); var d2 = d.Skip(sh).Concat(d.Take(sh)).ToArray();
              rotCount++; if ((UOfRuns(r2, d2) % 25 == 0) != (U % 25 == 0)) badRot++; }
          }
        }
      }
    }
    Console.WriteLine($"phase theorem sweep: words={wc}; 5|U failures={bad5}; U/5=2^(A-2)H mod 5 failures={badPhase}; 25|D iff L-A=12s (mod 20) failures (over (L,A) pairs)={badDen}; two-short-run words={twoCount}, 25|U iff z=2 mod 4 failures={badTwo}; rotation checks (25|D)={rotCount}, failures={badRot}");

    // ---- phase automaton counts for the two registered signatures
    foreach (var (L, A, k, s) in new[] { (58, 34, 5, 2), (46, 18, 5, 4) }) {
      int E = L - A; int nLong = k - s; int longOnes = A - 2 * s;
      // state after j blocks: (shortsUsed, onesUsed, zerosUsed, H mod 5); long run lengths multiples of 10 (>=10)
      var layer = new Dictionary<(int,int,int,int), long>(); layer[(0, 0, 0, 0)] = 1; int maxStates = 0; var sizes = new List<int>();
      for (int j = 0; j < k; j++) {
        var nx = new Dictionary<(int,int,int,int), long>();
        foreach (var kv in layer) { var (su, on, ze, H) = kv.Key;
          // short block
          if (su < s) for (int dd = 1; ze + dd + (k - j - 1) <= E; dd++) { int Hn = (H + (int)Pw(2, ze) % 5) % 5; var key = (su + 1, on + 2, ze + dd, Hn); nx[key] = nx.GetValueOrDefault(key) + kv.Value; }
          // long block: any multiple of 10
          if ((j - su) < nLong) for (int rr = 10; on + rr <= A; rr += 10) for (int dd = 1; ze + dd + (k - j - 1) <= E; dd++) { var key = (su, on + rr, ze + dd, H); nx[key] = nx.GetValueOrDefault(key) + kv.Value; }
        }
        layer = nx; sizes.Add(layer.Count); maxStates = Math.Max(maxStates, layer.Count);
      }
      long total = 0, zeroH = 0; foreach (var kv in layer) { var (su, on, ze, H) = kv.Key; if (su == s && on == A && ze == E) { total += kv.Value; if (H == 0) zeroH += kv.Value; } }
      Console.WriteLine($"automaton ({L},{A},{k},{s}): words={total}, H=0 mod 5: {zeroH}; layer sizes (blocks 1..{k}) = {string.Join(",", sizes)}; max layer = {maxStates}");
    }

    // ---- binomial moments
    {
      long mw = 0, idBad = 0, b25 = 0, b125 = 0, b625 = 0, rotBad = 0, rotN = 0; long c25 = 0, c125 = 0, c625 = 0;
      for (int k = 1; k <= 4; k++) for (int B = k; B <= 9; B++) {
        foreach (var u in Comp(B, k, x => true)) for (int E = k; E <= 14; E++) {
          int A = 2 * B; var r = u.Select(x => 2 * x).ToArray(); int L = A + E;
          foreach (var d in Comp(E, k, x => true)) {
            mw++; var U = UOfRuns(r, d);
            // S_j
            var S = new BigInteger[B + 1]; int Z = 0, T = B;
            var Zi = new int[k]; var Ti = new int[k]; int z0 = 0, t0 = B; for (int i = 0; i < k; i++) { Zi[i] = z0; Ti[i] = t0; z0 += d[i]; t0 -= u[i]; }
            for (int j = 1; j <= B; j++) { BigInteger s = 0; for (int i = 0; i < k; i++) s += Pw(2, Zi[i]) * (Binom(Ti[i], j) - Binom(Ti[i] - u[i], j)); S[j] = s; }
            BigInteger tot = 0; for (int j = 1; j <= B; j++) tot += Pw(5, j) * Pw(4, B - j) * S[j];
            if (tot != U) idBad++;
            bool a25 = U % 25 == 0, a125 = U % 125 == 0, a625 = U % 625 == 0;
            if (a25 != (S[1] % 5 == 0)) b25++;
            BigInteger S2 = B >= 2 ? S[2] : 0, S3 = B >= 3 ? S[3] : 0;
            if (a125 != ((4 * S[1] + 5 * S2) % 25 == 0)) b125++;
            if (a625 != ((16 * S[1] + 20 * S2 + 25 * S3) % 125 == 0)) b625++;
            if (a25) c25++; if (a125) c125++; if (a625) c625++;
            // rotation invariance of 25|U, 125|U when 25|D resp. 125|D
            var D = Pw(2, L) - Pw(3, A);
            if (k >= 2 && D % 125 == 0) { for (int sh = 1; sh < k; sh++) { var r2 = r.Skip(sh).Concat(r.Take(sh)).ToArray(); var d2 = d.Skip(sh).Concat(d.Take(sh)).ToArray(); var U2 = UOfRuns(r2, d2); rotN++; if ((U2 % 125 == 0) != a125 || (U2 % 25 == 0) != a25) rotBad++; } }
          }
        }
      }
      Console.WriteLine($"moments: even-run words checked={mw}; identity U=sum 5^j 4^(B-j) S_j failures={idBad}; 25|U iff 5|S1 failures={b25}; 125|U iff 4S1+5S2=0 mod 25 failures={b125}; 625|U iff 16S1+20S2+25S3=0 mod 125 failures={b625}; counts 25|U={c25}, 125|U={c125}, 625|U={c625}; rotation checks (125|D)={rotN} failures={rotBad}");
    }
    // ---- integer bound: pair factor
    {
      BigInteger num = 0; bool all = true; int cnt = 0;
      for (long x = 3; x <= 4000003; x += 4) { cnt++; // (9x+5)/(9x) <= 32/27  <=>  27(9x+5) <= 32*9x  <=> 243x+135 <= 288x <=> x >= 3
        if (!(27 * (9 * x + 5) <= 32 * 9 * x)) all = false; }
      Console.WriteLine($"pair factor (9x+5)/(9x) <= 32/27 for odd x=3 mod 4 up to 4000003 ({cnt} values): {all}; equality only at x=3: {27*(9*3+5)==32*9*3}");
      Console.WriteLine($"L/A <= (5 - log2 3)/2 = {(5 - Math.Log(3, 2)) / 2:F10}");
    }
  }
}
