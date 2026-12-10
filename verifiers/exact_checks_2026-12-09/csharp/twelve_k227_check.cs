// Own check of K227-K234 explicit items, the terminal-slot capacities and the horizon-scope control. Data only.
// Compile: csc /r:System.Numerics.dll twelve_k227_check.cs.txt   (C# 5)
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class P {
  static BigInteger T(BigInteger n) { return n.IsEven ? n / 2 : (3 * n + 1) / 2; }
  static BigInteger Mod(BigInteger a, BigInteger m) { BigInteger r = a % m; if (r < 0) r += m; return r; }
  static BigInteger Inv(BigInteger a, BigInteger m) { BigInteger r0 = Mod(a, m), r1 = m, s0 = 1, s1 = 0; while (r1 != 0) { BigInteger q = r0 / r1; BigInteger t = r0 - q * r1; r0 = r1; r1 = t; t = s0 - q * s1; s0 = s1; s1 = t; } return Mod(s0, m); }
  static BigInteger Iter(BigInteger n, int k) { for (int i = 0; i < k; i++) n = T(n); return n; }
  static int MeetAny(BigInteger a, BigInteger b, int lim, out BigInteger val, out int ia) {
    BigInteger[] pa = new BigInteger[lim + 1]; BigInteger x = a; for (int i = 0; i <= lim; i++) { pa[i] = x; x = T(x); }
    BigInteger y = b; for (int j = 0; j <= lim; j++) { for (int i = 0; i <= lim; i++) if (pa[i] == y) { val = y; ia = i; return j; } y = T(y); }
    val = 0; ia = -1; return -1; }
  static string Par(BigInteger n, int k) { StringBuilder sb = new StringBuilder(); for (int i = 0; i < k; i++) { sb.Append(n.IsEven ? '0' : '1'); n = T(n); } return sb.ToString(); }

  static void Main() {
    // ---- terminal slot capacities
    int W = 48; long[] I = new long[300]; for (int k = 1; k <= 290; k++) I[k] = Math.Min(W - 1, (k - 1) / 16);
    foreach (int[] rt in new int[][] { new int[]{32,200}, new int[]{32,290}, new int[]{64,290}, new int[]{128,290}, new int[]{256,200}, new int[]{256,290} }) {
      long R = rt[0]; int Tt = rt[1]; long old = 0, neu = 0; for (int k = 1; k <= Tt; k++) { old += R * (I[k] + 1); neu += Math.Max(0, R + I[k] - W + 1); }
      Console.WriteLine("R=" + R + " T=" + Tt + ": separate offset cap " + old + ", terminal slot cap " + neu); }
    { long old = 0, neu = 0; for (int k = 1; k <= 290; k++) { old += 256 * (I[k] + 1); neu += Math.Max(0, 256 + I[k] - W + 1); } Console.WriteLine("decrease at R=256,T=290: " + (100.0 * (old - neu) / old) + " %"); }
    // ---- horizon-scope control: Y=62, X=81, m=8, r=1, x=81, q=244, d=61, v=63
    { BigInteger y = T(63); BigInteger z = y; int steps = 0; BigInteger mn = y; while (z != 244 && steps < 1000) { z = T(z); steps++; if (z != 244 && z < mn) mn = z; }
      Console.WriteLine("horizon control: T(63)=" + y + "; reaches q=244 after " + steps + " steps; min proper input before q = " + mn + "; q/2=" + (244 / 2) + ", d=" + (244 / 4) + " < Y=62; 3X+1=" + (3 * 81 + 1) + " < 4Y=" + (4 * 62) + "; x mod 8 = " + (81 % 8) + "; v=63<x=81: " + (63 < 81)); }
    // ---- K232
    { bool ok = true; for (int h = 0; h < 2000; h++) { BigInteger x = 411 + 512 * h, m = 231 + 288 * h; if (Iter(x, 9) != Iter(m, 5)) ok = false; if (m >= x) ok = false; } Console.WriteLine("K232 x=411+512h, m=231+288h, T^9(x)=T^5(m) for h<2000, m<x: " + ok); }
    // ---- K229
    { BigInteger M0 = 2075 * BigInteger.Pow(2, 60); bool ok = true; for (int t = 0; t < 3000; t++) { BigInteger x = 50847 + 93312 * t, m = 17855 + 32768 * t, e = 289595 + 531441 * t; if (Iter(x, 7) != e || Iter(m, 15) != e || m >= x) ok = false; }
      Console.WriteLine("K229 T^7(x)=T^15(m)=289595+531441t, m<x for t<3000: " + ok);
      BigInteger tmax = (M0 - 17855) / 32768; Console.WriteLine("  largest t with m<=M0: " + tmax + " (printed 73007572084326399)");
      BigInteger t64 = BigInteger.Parse("25796364029293828"), t65 = BigInteger.Parse("169911552105149700");
      Console.WriteLine("  H=64: 2^57 | 289596+531441 t at t=25796364029293828: " + ((289596 + 531441 * t64) % BigInteger.Pow(2, 57) == 0) + "; 2^58 divides: " + ((289596 + 531441 * t64) % BigInteger.Pow(2, 58) == 0));
      BigInteger per = BigInteger.Pow(2, 57); BigInteger sol = Mod(-289596 * Inv(531441, per), per); Console.WriteLine("  H=64 least solution of 2^57 | 289596+531441t: " + sol + "; count <= tmax: " + ((tmax - sol) / per + 1));
      BigInteger per2 = BigInteger.Pow(2, 58); BigInteger sol2 = Mod(-289596 * Inv(531441, per2), per2); Console.WriteLine("  H=65 least solution: " + sol2 + " (printed 169911552105149700), > tmax: " + (sol2 > tmax)); }
    // ---- K228
    { bool ok = true; int cnt = 0; for (int k = 2; k <= 64; k++) { BigInteger p3 = BigInteger.Pow(3, k); for (int u = 1; u < 40; u += 2) { if ((p3 * u) % 4 != 1) continue; BigInteger x = BigInteger.Pow(2, k) * u - 1; if (x % 4 != 3) continue; BigInteger tgt = (p3 * u - 1) / 4; BigInteger a = Iter(x, k + 2), b = Iter(x - 1, k + 2); if (a != tgt || b != tgt) ok = false; cnt++; } }
      Console.WriteLine("K228 x=2^k u-1 and x-1 both reach (3^k u-1)/4 at step k+2 (k=2..64, odd u<40, 3^k u=1 mod 4): " + ok + " (" + cnt + " cases)"); }
    // ---- K233
    { BigInteger X = BigInteger.Pow(2, 19) * BigInteger.Pow(3, 12); BigInteger x0 = BigInteger.Parse("35559780199");
      BigInteger[] v0 = { BigInteger.Parse("1122597077243"), BigInteger.Parse("2245194154411") }; int[] Ls = { 43, 44 };
      Console.WriteLine("  T^19(x(0)) = " + Iter(x0, 19) + " (printed 8758918402310); T^19(x(1)) - T^19(x(0)) = " + (Iter(x0 + X, 19) - Iter(x0, 19)) + " (3^29=" + BigInteger.Pow(3, 29) + ")");
      List<BigInteger> cellMod = new List<BigInteger>(), cellRes = new List<BigInteger>(); BigInteger den = BigInteger.Pow(3, 52); BigInteger sum = 0; bool allok = true; int[] kk0 = new int[2];
      for (int core = 0; core < 2; core++) { int L = Ls[core]; for (int e = 0; e <= 24; e++) {
          int k = 1; while (BigInteger.Pow(2, L + e + k) >= X * BigInteger.Pow(3, k)) k++; if (e == 0) kk0[core] = k;
          BigInteger M3 = BigInteger.Pow(3, k); BigInteger a = BigInteger.Pow(2, e); BigInteger rhs = -(a * v0[core] + 1); // 2^e(v0+2^L c)+1 = 0 mod 3^k
          BigInteger c = Mod(rhs * Inv(a * BigInteger.Pow(2, L), M3), M3);
          cellMod.Add(M3); cellRes.Add(c); sum += den / M3;
          for (int h = 0; h < 2; h++) { BigInteger t = c + M3 * h; BigInteger x = x0 + X * t; BigInteger num = (a * (v0[core] + BigInteger.Pow(2, L) * c) + 1); if (num % M3 != 0) { allok = false; continue; }
            BigInteger m = BigInteger.Pow(2, k) * (num / M3 + a * h * 0) - 1 + BigInteger.Pow(2, L + e + k) * h; // m = 2^k[(...)/3^k] - 1 + 2^(L+e+k) h
            if (m <= 0 || m >= x) allok = false;
            BigInteger vv; int ia; int j = MeetAny(x, m, 400, out vv, out ia); if (j < 0) allok = false; } } }
      Console.WriteLine("K233: k_0 = " + kk0[0] + ", " + kk0[1] + " (printed 9, 11); 50 cells; congruence/positivity/m<x/meeting for h<2: " + allok);
      bool disj = true; for (int i = 0; i < cellMod.Count; i++) for (int j = i + 1; j < cellMod.Count; j++) { BigInteger mm = BigInteger.Min(cellMod[i], cellMod[j]); if (cellRes[i] % mm == cellRes[j] % mm) disj = false; }
      Console.WriteLine("  50 cells pairwise disjoint: " + disj);
      BigInteger g = BigInteger.GreatestCommonDivisor(sum, den); Console.WriteLine("  S = " + (sum / g) + "/" + (den / g) + " (printed 428566080353550621688/6461081889226673298932241)");
      // tail: sum_{e>=25} bounded by (3/2)(3^-34 + 3^-36)
      int k24a = 0, k24b = 0; { int L = 43; int e = 24; int k = 1; while (BigInteger.Pow(2, L + e + k) >= X * BigInteger.Pow(3, k)) k++; k24a = k; L = 44; k = 1; while (BigInteger.Pow(2, L + e + k) >= X * BigInteger.Pow(3, k)) k++; k24b = k; }
      Console.WriteLine("  k_24 = " + k24a + ", " + k24b);
      BigInteger tn = 3 * (BigInteger.Pow(3, 2) + 1), td = 2 * BigInteger.Pow(3, 36); // (3/2)(3^-34+3^-36) = 3(3^2+1)/(2*3^36)
      BigInteger g2 = BigInteger.GreatestCommonDivisor(tn, td); Console.WriteLine("  tail bound (3/2)(3^-34+3^-36) = " + (tn / g2) + "/" + (td / g2) + " (printed 5/50031545098999707)");
      BigInteger Sn = sum / g, Sd = den / g; BigInteger tn2 = tn / g2, td2 = td / g2; BigInteger tot_n = Sn * td2 + tn2 * Sd, tot_d = Sd * td2; BigInteger g3 = BigInteger.GreatestCommonDivisor(tot_n, tot_d);
      Console.WriteLine("  S+tail = " + (tot_n / g3) + "/" + (tot_d / g3) + " (printed 428566080354196322503/6461081889226673298932241)");
      Console.WriteLine("  S+tail ~ " + ((double)(tot_n / g3 * BigInteger.Pow(10, 25) / (tot_d / g3)) / 1e25) + " ; 5/59049 = " + (5.0 / 59049) + "; ratio " + (((double)(tot_n / g3 * BigInteger.Pow(10, 25) / (tot_d / g3)) / 1e25) / (5.0 / 59049))); }
  }
}
