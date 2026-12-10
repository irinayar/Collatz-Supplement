using System;
using System.Collections.Generic;
using System.Numerics;
class P {
  static void Main() {
    // H_k = floor((E_k-1)/(2^q_k - 3^k)), E_k = 2^(q_k-q_{k-1}) E_{k-1} + 3^(k-1)
    BigInteger E = 0, t = 1, best = 0; int q = 0, bk = 0, bq = 0, viol = 0;
    for (int k = 1; k <= 700; k++) {
      t *= 3; int qk = q; while (BigInteger.Pow(2, qk) <= t) qk++;
      if (qk > 1024) break;
      E = E * BigInteger.Pow(2, qk - q) + t / 3; q = qk;
      var den = BigInteger.Pow(2, qk) - t; var H = (E - 1) / den;
      if (H > best) { best = H; bk = k; bq = qk; }
      // compare with the cruder ceiling h_k = k 2^q/(2(2^q-3^k)) : E <= k 2^q / 3
      if (3 * E > k * BigInteger.Pow(2, qk)) viol++;
    }
    Console.WriteLine($"max H_k for q_k<=1024: {best} at (q,k)=({bq},{bk}); E_k <= k 2^q/3 violations: {viol}");
    var h306 = 306.0 * Math.Pow(2, 1) ; // placeholder
    // brute check of the lemma on actual non-contracting first-step partners, x < 20000
    long found = 0, bad = 0; var H_ = new Dictionary<int, BigInteger>(); { BigInteger e = 0, tt = 1; int qq = 0; for (int k = 1; k <= 200; k++) { tt *= 3; int qk = qq; while (BigInteger.Pow(2, qk) <= tt) qk++; e = e * BigInteger.Pow(2, qk - qq) + tt / 3; qq = qk; H_[k] = (e - 1) / (BigInteger.Pow(2, qk) - tt); } }
    for (long x = 3; x < 20000; x += 2) {
      // backward from y = T(x): reverse moves with coefficient 2^p/3^k >= 1 at every prefix, state must reach below x
      long y = (3 * x + 1) / 2;
      var st = new Stack<(long w, int p, int k, int s)>();
      // last odd input is G_s(x), followed by 2s even inputs
      long G = x; for (int s = 0; s <= 6; s++) { st.Push((G, 2 * s, 0, s)); G = 4 * G + 1; if (G > 4000000000L) break; }
      while (st.Count > 0) {
        var (w, p, k, s) = st.Pop();
        if (w < x) { found++; if (k == 0 || !H_.ContainsKey(k) || x > H_[k]) bad++; continue; }
        if (p >= 40) continue;
        // inverse even
        if (w < 1000000000000L) st.Push((2 * w, p + 1, k, s));
        if (w % 3 == 2) { long o = (2 * w - 1) / 3; if (Math.Pow(2, p + 1) >= Math.Pow(3, k + 1)) st.Push((o, p + 1, k + 1, s)); }
      }
    }
    Console.WriteLine($"non-crossing partners found for x<20000 (p<=40): {found}, violations of x <= H_k: {bad}");
    // x = 201967: is T(x) on the orbit of any smaller m?
    long X = 201967, Y = (3 * X + 1) / 2; long hit = 0;
    var seen = new bool[X];
    for (long m = 1; m < X; m++) { long v = m; int guard = 0; while (v != 1 && guard++ < 100000) { if (v == Y) { hit = m; break; } if (v < m) break; v = v % 2 == 0 ? v / 2 : (3 * v + 1) / 2; } if (hit != 0) break; }
    Console.WriteLine($"x=201967: T(x) found on an orbit of a smaller m (tracked until it drops below m): {(hit == 0 ? "none" : hit.ToString())}");
  }
}