using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;
using System.Text;
using System.IO;

// R5 program C: sharp middle-numerator extrema DP (validated against brute force) and the two-ended minimum-anchor sieve
// with visited-node counting for the nine benchmark signatures of the 20:17 report, c=1 and the positive control c=D.
class Sg { public int L, A, k, h, o, E; public BigInteger D; public Sg(int L, int A, int k, int h, int o) { this.L = L; this.A = A; this.k = k; this.h = h; this.o = o; E = L - A; D = BigInteger.Pow(2, L) - BigInteger.Pow(3, A); } }

class P {
  static BigInteger[] P2 = new BigInteger[400], P3 = new BigInteger[400];
  static BigInteger[,] Bin = new BigInteger[200, 200];
  static BigInteger C(int n, int k) { if (k < 0 || n < 0 || k > n) return 0; return Bin[n, k]; }
  static void Init() {
    P2[0] = 1; P3[0] = 1; for (int i = 1; i < 400; i++) { P2[i] = P2[i - 1] * 2; P3[i] = P3[i - 1] * 3; }
    for (int n = 0; n < 200; n++) { Bin[n, 0] = 1; for (int k = 1; k <= n; k++) Bin[n, k] = Bin[n - 1, k - 1] + (k <= n - 1 ? Bin[n - 1, k] : 0); }
  }
  static BigInteger Mod(BigInteger x, BigInteger m) { var r = BigInteger.Remainder(x, m); if (r.Sign < 0) r += m; return r; }
  static BigInteger FloorDiv(BigInteger a, BigInteger b) { var q = BigInteger.DivRem(a, b, out var rem); if (!rem.IsZero && ((a.Sign < 0) != (b.Sign < 0))) q -= 1; return q; }
  static BigInteger CeilDiv(BigInteger a, BigInteger b) { return -FloorDiv(-a, b); }

  // ---------- DP of middle numerators
  static BigInteger[,,,,] Mn, Mx; static bool[,,,,] Ok; static Sg S;
  static void BuildDP(Sg s) {
    S = s;
    Mn = new BigInteger[s.k + 1, s.A + 1, s.E + 1, s.h + 1, s.o + 1]; Mx = new BigInteger[s.k + 1, s.A + 1, s.E + 1, s.h + 1, s.o + 1]; Ok = new bool[s.k + 1, s.A + 1, s.E + 1, s.h + 1, s.o + 1];
    Ok[0, 0, 0, 0, 0] = true;
    for (int i = 0; i < s.k; i++) for (int a = 0; a <= s.A; a++) for (int z = 0; z <= s.E; z++) for (int hh = 0; hh <= s.h; hh++) for (int oo = 0; oo <= s.o; oo++) {
      if (!Ok[i, a, z, hh, oo]) continue; int len = a + z;
      for (int r = 1; a + r <= s.A; r++) {
        int h2 = hh + (r >= 2 ? 1 : 0), o2 = oo + (r % 2 == 1 ? 1 : 0); if (h2 > s.h || o2 > s.o) continue;
        var add = P2[len] * (P3[r] - P2[r]);
        for (int d = 1; z + d <= s.E; d++) {
          var nmn = P3[r] * Mn[i, a, z, hh, oo] + add; var nmx = P3[r] * Mx[i, a, z, hh, oo] + add;
          if (!Ok[i + 1, a + r, z + d, h2, o2]) { Ok[i + 1, a + r, z + d, h2, o2] = true; Mn[i + 1, a + r, z + d, h2, o2] = nmn; Mx[i + 1, a + r, z + d, h2, o2] = nmx; }
          else { if (nmn < Mn[i + 1, a + r, z + d, h2, o2]) Mn[i + 1, a + r, z + d, h2, o2] = nmn; if (nmx > Mx[i + 1, a + r, z + d, h2, o2]) Mx[i + 1, a + r, z + d, h2, o2] = nmx; }
        }
      }
    }
  }

  // ---------- search
  class Node { public List<(int r, int d)> pre = new List<(int, int)>(), suf = new List<(int, int)>(); }
  static bool Strict, UseMin, NoCRT; static int CMode; // CMode 1: c=1 ; 2: c=D
  static long Visited, Generated, Survivors;
  static int Strategy; // 0 front-only, 1 front-first alternating, 2 back-first alternating

  static List<int> Bits(List<(int r, int d)> bl) { var b = new List<int>(); foreach (var x in bl) { for (int j = 0; j < x.r; j++) b.Add(1); for (int j = 0; j < x.d; j++) b.Add(0); } return b; }

  static bool Test(Node nd, out int kk) {
    var s = S; BigInteger c = CMode == 1 ? 1 : s.D;
    var pb = Bits(nd.pre); var sbits = Bits(nd.suf);
    int p = pb.Count, t = sbits.Count; int a = pb.Sum(), b = sbits.Sum();
    int zp = p - a, zs = t - b;
    int hp = nd.pre.Count(x => x.r >= 2), hs = nd.suf.Count(x => x.r >= 2), op = nd.pre.Count(x => x.r % 2 == 1), os = nd.suf.Count(x => x.r % 2 == 1);
    kk = s.k - nd.pre.Count - nd.suf.Count; int B = s.A - a - b, Ez = s.E - zp - zs, hh = s.h - hp - hs, oo = s.o - op - os;
    if (B < 0 || Ez < 0 || hh < 0 || oo < 0 || kk < 0) return false;
    if (!Ok[kk, B, Ez, hh, oo]) return false;
    // U_u, U_v
    BigInteger Uu = 0; var Upre = new BigInteger[p + 1]; var apre = new int[p + 1];
    for (int j = 0; j < p; j++) { if (pb[j] == 1) { Uu = 3 * Uu + P2[j]; apre[j + 1] = apre[j] + 1; } else apre[j + 1] = apre[j]; Upre[j + 1] = Uu; }
    BigInteger Uv = 0; for (int j = 0; j < t; j++) if (sbits[j] == 1) Uv = 3 * Uv + P2[j];
    var mnm = Mn[kk, B, Ez, hh, oo]; var mxm = Mx[kk, B, Ez, hh, oo];
    BigInteger Umin = P3[B + b] * Uu + P2[p] * (P3[b] * mnm + P2[B + Ez] * Uv);
    BigInteger Umax = P3[B + b] * Uu + P2[p] * (P3[b] * mxm + P2[B + Ez] * Uv);
    BigInteger lo = CeilDiv(c * Umin, s.D), hi = FloorDiv(c * Umax, s.D);
    if (lo < 1) lo = 1;
    if (UseMin) {
      for (int j = 1; j <= p; j++) {
        var cj = P2[j] - P3[apre[j]]; var rhs = c * Upre[j] - ((Strict && j < s.L) ? P2[j] : 0);
        if (cj.Sign > 0) { var v = FloorDiv(rhs, cj); if (v < hi) hi = v; } else if (cj.Sign < 0) { var v = CeilDiv(rhs, cj); if (v > lo) lo = v; }
      }
      // suffix of t' letters
      for (int tt = 1; tt <= t; tt++) {
        BigInteger Ut = 0; int bt = 0; for (int j = t - tt; j < t; j++) if (sbits[j] == 1) { Ut = 3 * Ut + P2[j - (t - tt)]; bt++; }
        var ct = P2[tt] - P3[bt]; var rhs = c * Ut + ((Strict && tt < s.L) ? P3[bt] : 0);
        if (ct.Sign > 0) { var v = CeilDiv(rhs, ct); if (v > lo) lo = v; } else if (ct.Sign < 0) { var v = FloorDiv(rhs, ct); if (v < hi) hi = v; }
      }
    }
    if (lo > hi) return false;
    // CRT
    BigInteger M = 1, r = 0;
    if (p > 0) { var m2 = P2[p]; var x = Mod(P3[a], m2); var inv = BigInteger.ModPow(x, P2[p - 1] - 1, m2); r = Mod(-c * Uu * inv, m2); M = m2; }
    if (b > 0) {
      var m3 = P3[b]; var x = Mod(P2[t], m3); var inv = BigInteger.ModPow(x, 2 * P3[b - 1] - 1, m3); var r3 = Mod(c * Uv * inv, m3);
      if (M == 1) { r = r3; M = m3; }
      else { var invM = BigInteger.ModPow(Mod(M, m3), 2 * P3[b - 1] - 1, m3); var tt = Mod((r3 - r) * invM, m3); r = r + M * tt; M = M * m3; }
    }
    if (!NoCRT && M > 1) { var n0 = lo + Mod(r - lo, M); if (n0 > hi) return false; }
    return true;
  }

  static void Expand(Node nd, bool prefixTurn) {
    var s = S;
    // residual state
    var pb = Bits(nd.pre); var sb = Bits(nd.suf); int a = pb.Sum() + sb.Sum(); int zz = pb.Count + sb.Count - a;
    int hp = nd.pre.Count(x => x.r >= 2) + nd.suf.Count(x => x.r >= 2), op = nd.pre.Count(x => x.r % 2 == 1) + nd.suf.Count(x => x.r % 2 == 1);
    int kk = s.k - nd.pre.Count - nd.suf.Count; int B = s.A - a, Ez = s.E - zz, hh = s.h - hp, oo = s.o - op;
    for (int r = 1; r <= B; r++) for (int d = 1; d <= Ez; d++) {
      int h2 = hh - (r >= 2 ? 1 : 0), o2 = oo - (r % 2 == 1 ? 1 : 0); if (h2 < 0 || o2 < 0) continue;
      if (!Ok[kk - 1, B - r, Ez - d, h2, o2]) continue;
      var ch = new Node(); ch.pre.AddRange(nd.pre); ch.suf.AddRange(nd.suf);
      if (prefixTurn) ch.pre.Add((r, d)); else ch.suf.Insert(0, (r, d));
      Generated++;
      if (Test(ch, out int k2)) {
        Visited++;
        if (k2 == 0) Survivors++;
        else {
          bool nextPrefix = Strategy == 0 ? true : !prefixTurn;
          Expand(ch, nextPrefix);
        }
      }
    }
  }
  static (long vis, long gen, long surv) Run(Sg s, int strategy, bool useMin, bool strict, int cmode) {
    Strategy = strategy; UseMin = useMin; Strict = strict; CMode = cmode; Visited = 0; Generated = 0; Survivors = 0;
    var root = new Node();
    if (Test(root, out int kk)) {
      Visited++;
      if (kk == 0) Survivors++; else Expand(root, strategy != 2);
    }
    return (Visited, Generated, Survivors);
  }

  static (long vis, long gen, long surv) RunEnds(Sg s, int strategy, bool useMin, bool strict, int cmode) {
    Strategy = strategy; UseMin = useMin; Strict = strict; CMode = cmode; Visited = 0; Generated = 0; Survivors = 0;
    var root = new Node();
    if (!Test(root, out int kk0)) return (Visited, Generated, Survivors);
    Visited++;
    for (int r1 = 1; r1 <= s.A; r1++) for (int d1 = 1; d1 <= s.E; d1++) {
      int h1 = s.h - (r1 >= 2 ? 1 : 0), o1 = s.o - (r1 % 2 == 1 ? 1 : 0); if (h1 < 0 || o1 < 0) continue;
      if (!Ok[s.k - 1, s.A - r1, s.E - d1, h1, o1]) continue;
      for (int r2 = 1; r2 <= s.A - r1; r2++) for (int d2 = 1; d2 <= s.E - d1; d2++) {
        int h2 = h1 - (r2 >= 2 ? 1 : 0), o2 = o1 - (r2 % 2 == 1 ? 1 : 0); if (h2 < 0 || o2 < 0 || s.k < 2) continue;
        if (!Ok[s.k - 2, s.A - r1 - r2, s.E - d1 - d2, h2, o2]) continue;
        var nd = new Node(); nd.pre.Add((r1, d1)); nd.suf.Add((r2, d2)); Generated++;
        if (Test(nd, out int k2)) { Visited++; if (k2 == 0) Survivors++; else Expand(nd, strategy != 2 ? true : true); }
      }
    }
    return (Visited, Generated, Survivors);
  }
  // ---------- counting formulas
  static BigInteger N(int L, int A, int k, int h, int o) {
    int E = L - A;
    if (h == 0) return (A == k && o == k) ? C(E - 1, k - 1) : 0;
    int twice = A - 2 * h - o; if (twice < 0 || (twice & 1) != 0) return 0; int s = twice / 2; int t = o - (k - h);
    if (t < 0 || t > h) return 0;
    return C(E - 1, k - 1) * C(k, h) * C(h, t) * C(s + h - 1, h - 1);
  }
  static int Phi(int n) { int c = 0; for (int i = 1; i <= n; i++) if (Gcd(i, n) == 1) c++; return c; }
  static int Gcd(int a, int b) { while (b != 0) { var t = a % b; a = b; b = t; } return a; }
  static int Mu(int n) { int r = 1; for (int p = 2; p * p <= n; p++) if (n % p == 0) { n /= p; if (n % p == 0) return 0; r = -r; } if (n > 1) r = -r; return r; }
  static BigInteger Necklaces(Sg g) { BigInteger s = 0; for (int m = 1; m <= g.k; m++) if (g.k % m == 0 && g.A % m == 0 && g.E % m == 0 && g.h % m == 0 && g.o % m == 0) s += Phi(m) * N(g.L / m, g.A / m, g.k / m, g.h / m, g.o / m); return s / g.k; }
  static BigInteger PrimitiveNecklaces(Sg g) { BigInteger s = 0; for (int m = 1; m <= g.k; m++) if (g.k % m == 0 && g.A % m == 0 && g.E % m == 0 && g.h % m == 0 && g.o % m == 0) s += Mu(m) * N(g.L / m, g.A / m, g.k / m, g.h / m, g.o / m); return s / g.k; }

  // brute-force extrema check
  static IEnumerable<int[]> rec2(int total, int parts) {
    var cur = new int[parts];
    IEnumerable<int[]> rec(int idx, int rem) {
      if (idx == parts - 1) { if (rem >= 1) { cur[idx] = rem; yield return (int[])cur.Clone(); } yield break; }
      for (int v = 1; v <= rem - (parts - idx - 1); v++) { cur[idx] = v; foreach (var x in rec(idx + 1, rem - v)) yield return x; }
    }
    return rec(0, total);
  }
  static void CheckExtrema() {
    long checks = 0, bad = 0;
    for (int L = 4; L <= 17; L++) for (int A = 2; A < L; A++) for (int k = 1; k <= Math.Min(A, L - A); k++) for (int h = 0; h <= k; h++) for (int o = 0; o <= k; o++) {
      if (N(L, A, k, h, o).IsZero) continue;
      var s = new Sg(L, A, k, h, o); BuildDP(s);
      // brute force over all middles directly equals whole word here (empty prefix, suffix): extrema of U over all words of signature
      BigInteger mn = BigInteger.Zero, mx = BigInteger.Zero; bool first = true; long cnt = 0;
      foreach (var r in rec2(A, k)) { int hh = r.Count(x => x >= 2), oo = r.Count(x => x % 2 == 1); if (hh != h || oo != o) continue;
        foreach (var d in rec2(L - A, k)) {
          BigInteger U = 0; int pos = 0; for (int i = 0; i < k; i++) { for (int j = 0; j < r[i]; j++) { U = 3 * U + P2[pos]; pos++; } pos += d[i]; }
          cnt++; if (first) { mn = mx = U; first = false; } else { if (U < mn) mn = U; if (U > mx) mx = U; } } }
      checks++; if (cnt != (long)N(L, A, k, h, o) || mn != Mn[k, A, L - A, h, o] || mx != Mx[k, A, L - A, h, o]) bad++;
    }
    Console.WriteLine($"EXTREMA DP vs brute force: signatures checked={checks} (all with L<=17), mismatches={bad}");
  }

  static void Main(string[] args) {
    Init();
    CheckExtrema();
    var sigs = new List<(Sg s, int priorN, int newN, string name)> {
      (new Sg(22,13,3,2,1), 557, 245, ""), (new Sg(25,15,5,5,3), 174, 96, ""), (new Sg(30,18,3,2,2), 2688, 894, ""), (new Sg(33,19,4,4,3), 1433, 589, ""),
      (new Sg(33,19,4,3,3), 6103, 1172, ""), (new Sg(33,19,3,3,3), 463, 253, ""), (new Sg(38,23,3,3,1), 4256, 1868, ""), (new Sg(40,20,3,2,2), 6316, 1884, ""), (new Sg(46,18,5,4,4), 6382, 1244, "") };
    if (args.Length > 0 && args[0] == "fast") sigs = sigs.Take(8).ToList();
    foreach (var e in sigs) {
      var s = e.s; BuildDP(s);
      Console.WriteLine($"=== ({s.L},{s.A},{s.k},{s.h},{s.o}) D={s.D} N={N(s.L, s.A, s.k, s.h, s.o)} necklaces={Necklaces(s)} primitive necklaces={PrimitiveNecklaces(s)}   registered prior/new nodes: {e.priorN}/{e.newN}");
      string[] sn = { "front-only", "front-first-alt", "back-first-alt" };
      long bestPrior = long.MaxValue, bestNew = long.MaxValue, bestNewStrict = long.MaxValue;
      var line = new StringBuilder();
      for (int st = 0; st < 3; st++) {
        var pr = Run(s, st, false, false, 1); var nw = Run(s, st, true, false, 1); var ns = Run(s, st, true, true, 1);
        Console.WriteLine($"  {sn[st],-16} prior visited={pr.vis} (gen {pr.gen}, survivors {pr.surv}) | new nonstrict visited={nw.vis} (gen {nw.gen}, surv {nw.surv}) | new strict visited={ns.vis} (gen {ns.gen}, surv {ns.surv})");
        bestPrior = Math.Min(bestPrior, pr.vis); bestNew = Math.Min(bestNew, nw.vis); bestNewStrict = Math.Min(bestNewStrict, ns.vis);
      }
      Console.WriteLine($"  BEST prior={bestPrior} new={bestNew} newStrict={bestNewStrict}  fewer(strict)={(1.0 - (double)bestNewStrict / bestPrior) * 100:F2}%  | registered {e.priorN}/{e.newN} fewer={(1.0 - (double)e.newN / e.priorN) * 100:F2}%");
    }
    Console.WriteLine("--- variant: no CRT (envelope + integer interval only)"); foreach (var e in sigs) { var s = e.s; BuildDP(s); NoCRT = true; var l = new List<string>(); for (int st = 0; st < 3; st++) { var pr = Run(s, st, false, false, 1); var nw = Run(s, st, true, false, 1); var ns = Run(s, st, true, true, 1); l.Add($"[{st}] prior vis/gen={pr.vis}/{pr.gen} new nonstrict {nw.vis}/{nw.gen} strict {ns.vis}/{ns.gen}"); } NoCRT = false; Console.WriteLine($"({s.L},{s.A},{s.k},{s.h},{s.o}) reg {e.priorN}/{e.newN}: " + string.Join(" ; ", l)); }
    // ---- positive control c=D: survivors must equal N (prior) and necklaces (min-anchored)
    var ctrl = new List<Sg> { new Sg(20,12,4,4,0), new Sg(22,13,3,2,1), new Sg(25,15,5,5,3), new Sg(30,18,3,2,2), new Sg(33,19,3,3,3), new Sg(38,23,3,3,1), new Sg(40,20,3,2,2), new Sg(33,19,4,4,3), new Sg(33,19,4,3,3) };
    foreach (var s in ctrl) {
      BuildDP(s);
      var pr = Run(s, 1, false, false, 2); var nw = Run(s, 1, true, false, 2); var ns = Run(s, 1, true, true, 2);
      Console.WriteLine($"CONTROL c=D ({s.L},{s.A},{s.k},{s.h},{s.o}): anchored N={N(s.L, s.A, s.k, s.h, s.o)} prior survivors={pr.surv} | min-anchored nonstrict survivors={nw.surv} vs necklaces={Necklaces(s)} | strict survivors={ns.surv} vs primitive necklaces={PrimitiveNecklaces(s)} | nodes {pr.vis}/{nw.vis}/{ns.vis}");
    }
  }
}
