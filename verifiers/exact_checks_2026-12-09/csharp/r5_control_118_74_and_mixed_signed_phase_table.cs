using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;
using System.Text;
using System.IO;

// R5 program B: (118,74,2,2) control through the moments S_1,S_2; regenerated "mixed signed phase" table by (L,A,k,h,o).
class P {
  static BigInteger[,] Bin = new BigInteger[200, 200];
  static BigInteger C(int n, int k) { if (k < 0 || n < 0 || k > n) return 0; return Bin[n, k]; }
  static BigInteger[] P2 = new BigInteger[400], P3 = new BigInteger[400];
  static void Init() {
    for (int n = 0; n < 200; n++) { Bin[n, 0] = 1; for (int k = 1; k <= n; k++) Bin[n, k] = Bin[n - 1, k - 1] + (k <= n - 1 ? Bin[n - 1, k] : 0); }
    P2[0] = 1; P3[0] = 1; for (int i = 1; i < 400; i++) { P2[i] = P2[i - 1] * 2; P3[i] = P3[i - 1] * 3; }
  }
  static BigInteger Mod(BigInteger x, BigInteger m) { var r = BigInteger.Remainder(x, m); if (r.Sign < 0) r += m; return r; }
  static IEnumerable<int[]> Comps(int total, int parts, Func<int,bool> ok) {
    var cur = new int[parts];
    IEnumerable<int[]> rec(int idx, int rem) {
      if (idx == parts - 1) { if (rem >= 1 && ok(rem)) { cur[idx] = rem; yield return (int[])cur.Clone(); } yield break; }
      for (int v = 1; v <= rem - (parts - idx - 1); v++) { if (!ok(v)) continue; cur[idx] = v; foreach (var x in rec(idx + 1, rem - v)) yield return x; }
    }
    return rec(0, total);
  }
  static BigInteger UOf(int[] r, int[] d, out int[] O, out int[] Z) {
    int K = r.Length; O = new int[K + 1]; Z = new int[K + 1];
    BigInteger U = 0; int pos = 0, o = 0, z = 0;
    for (int i = 0; i < K; i++) { O[i] = o; Z[i] = z; for (int j = 0; j < r[i]; j++) { U = 3 * U + P2[pos]; pos++; } pos += d[i]; o += r[i]; z += d[i]; }
    O[K] = o; Z[K] = z; return U;
  }
  static BigInteger N(int L, int A, int k, int h, int o) {
    int E = L - A;
    if (h == 0) return (A == k && o == k) ? C(E - 1, k - 1) : 0;
    int twice = A - 2 * h - o; if (twice < 0 || (twice & 1) != 0) return 0; int s = twice / 2; int t = o - (k - h);
    if (t < 0 || t > h) return 0;
    return C(E - 1, k - 1) * C(k, h) * C(h, t) * C(s + h - 1, h - 1);
  }
  static int Phi(int n) { int c = 0; for (int i = 1; i <= n; i++) if (Gcd(i, n) == 1) c++; return c; }
  static int Gcd(int a, int b) { while (b != 0) { var t = a % b; a = b; b = t; } return a; }
  static BigInteger Necklaces(int L, int A, int k, int h, int o) {
    BigInteger s = 0;
    for (int m = 1; m <= k; m++) if (k % m == 0 && A % m == 0 && (L - A) % m == 0 && h % m == 0 && o % m == 0) s += Phi(m) * N(L / m, A / m, k / m, h / m, o / m);
    return s / k;
  }

  static void Main() {
    Init();
    {
      int L = 118, A = 74, k = 2; int B = 37;
      long total = 0, s25 = 0, s125 = 0, u25 = 0, u125 = 0, mism = 0, flat = 0, flat25 = 0, flat125 = 0;
      BigInteger D = P2[L] - P3[A];
      foreach (var u in Comps(B, k, x => true)) foreach (var d in Comps(L - A, k, x => true)) {
        var r = new[] { 2 * u[0], 2 * u[1] };
        int[] O, Z; var U = UOf(r, d, out O, out Z); total++;
        var wq = new List<BigInteger>(); for (int i = 0; i < k; i++) for (int t = 0; t < u[i]; t++) wq.Add(P2[Z[i]]);
        BigInteger S1 = 0, S2 = 0;
        for (int q = 1; q <= B; q++) { S1 += wq[q - 1]; S2 += wq[q - 1] * (B - q); }
        bool m25 = Mod(S1, 5) == 0, m125 = Mod(4 * S1 + 5 * S2, 25) == 0;
        bool a25 = Mod(U, 25) == 0, a125 = Mod(U, 125) == 0;
        if (m25 != a25 || m125 != a125) mism++;
        if (m25) s25++; if (m125) s125++; if (a25) u25++; if (a125) u125++;
        var bits = new List<int>(); for (int i = 0; i < k; i++) { for (int j = 0; j < r[i]; j++) bits.Add(1); for (int j = 0; j < d[i]; j++) bits.Add(0); }
        var Nn = new BigInteger[L + 1]; Nn[0] = U; bool ok = true;
        for (int j = 0; j < L && ok; j++) { if (bits[j] == 1) { var t2 = 3 * Nn[j] + D; if (!t2.IsEven) ok = false; else Nn[j + 1] = t2 / 2; } else { if (!Nn[j].IsEven) ok = false; else Nn[j + 1] = Nn[j] / 2; } }
        if (!ok) { Console.WriteLine("orbit failure"); continue; }
        BigInteger mn = Nn.Take(L).Min(), mx = Nn.Take(L).Max(), S = mn + mx;
        bool pos = mn >= D; bool fl = true; int p0 = 0;
        for (int i = 0; i < k; i++) { int s = p0; var a = Nn[s + r[i] - 1]; var p = Nn[s + r[i]]; var m = Nn[(s + r[i] + d[i]) % L == 0 ? 0 : s + r[i] + d[i]]; if (!(a + p > S)) fl = false; if (!(3 * m < S)) fl = false; p0 += r[i] + d[i]; }
        if (pos && fl) { flat++; if (m25) flat25++; if (m125) flat125++; }
      }
      Console.WriteLine($"CONTROL (118,74,2,2): anchored={total}; via moments: 5|S1={s25}, (4S1+5S2=0 mod 25)={s125}; via U: 25|U={u25}, 125|U={u125}; mismatches={mism}");
      Console.WriteLine($"  positive&flat={flat}; of these 5|S1: {flat25}; 125-level: {flat125}");
    }
    var sigs = new List<(int L,int A,int k,int h,int o)> {
      (20,12,4,4,0),(22,13,3,2,1),(25,15,5,5,3),(30,18,3,2,2),(33,19,4,4,3),(33,19,4,3,3),(33,19,3,3,3),(38,23,3,3,1),(40,20,3,2,2),(46,18,5,4,4) };
    var sb = new StringBuilder();
    sb.Append("{\n  \"description\": \"REGENERATED by R5 (not the lost original): mixed signed 5-adic phase counts per signature (L,A,k,h,o)\",\n");
    sb.Append("  \"schema\": \"signature, anchored words enumerated and by formula, necklaces by Burnside, signed-phase sum M0 zero mod 5 (=5|U), valuation histogram v5(U) in 0..4+, positive count, D|U count\",\n  \"results\": [\n");
    bool firstSig = true;
    foreach (var sg in sigs) {
      int L = sg.L, A = sg.A, k = sg.k, h = sg.h, o = sg.o; var D = P2[L] - P3[A];
      long enumd = 0, m0zero = 0, posc = 0, dU = 0; var vh = new long[5];
      foreach (var r in Comps(A, k, x => true)) {
        int hh = r.Count(x => x >= 2), oo = r.Count(x => x % 2 == 1); if (hh != h || oo != o) continue;
        foreach (var d in Comps(L - A, k, x => true)) {
          enumd++;
          int[] O, Z; var U = UOf(r, d, out O, out Z);
          BigInteger M0 = 0; for (int i = 0; i < k; i++) { int a = A - O[i]; if (r[i] % 2 == 1) M0 += P2[Z[i]] * ((a % 2 == 0) ? 1 : -1); }
          if (Mod(M0, 5) == 0) m0zero++;
          int v = 0; var tmp = U; while (v < 4 && Mod(tmp, 5) == 0) { tmp /= 5; v++; } vh[v]++;
          if (D.Sign > 0) {
            if (Mod(U, D) == 0) dU++;
            var cur = U; bool okp = cur >= D; var bits = new List<int>(); for (int i = 0; i < k; i++) { for (int j = 0; j < r[i]; j++) bits.Add(1); for (int j = 0; j < d[i]; j++) bits.Add(0); }
            for (int j = 0; j < L && okp; j++) { if (bits[j] == 1) cur = (3 * cur + D) / 2; else cur = cur / 2; if (cur < D) okp = false; }
            if (okp) posc++;
          }
        }
      }
      var nf = N(L, A, k, h, o); var nk = Necklaces(L, A, k, h, o);
      Console.WriteLine($"SIG ({L},{A},{k},{h},{o}) D>0={D.Sign > 0} enum={enumd} formula={nf} necklaces={nk} 5|U={m0zero} v5hist={string.Join("/", vh)} positive={posc} D|U={dU}");
      if (!firstSig) sb.Append(",\n"); firstSig = false;
      sb.Append($"    {{\"L\":{L},\"A\":{A},\"k\":{k},\"h\":{h},\"o\":{o},\"D_positive\":{(D.Sign > 0 ? "true" : "false")},\"anchored_enumerated\":{enumd},\"anchored_formula\":{nf},\"necklaces\":{nk},\"signed_phase_zero_mod5\":{m0zero},\"v5_U_hist_0_to_4plus\":[{string.Join(",", vh)}],\"positive_all_values_ge_1\":{posc},\"D_divides_U\":{dU}}}");
    }
    sb.Append("\n  ]\n}\n");
    File.WriteAllText("mixed_signed_phase_regenerated.json", sb.ToString());
  }
}
