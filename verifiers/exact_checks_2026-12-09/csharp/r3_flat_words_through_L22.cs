using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;

class P {
  static int minR;
  static double[] classL = new double[40]; static long[] cntByL = new long[40], cntD = new long[40], cntFlatAnch = new long[40], cntFlatPrim = new long[40], cntPW = new long[40];
  static long intClosures = 0;
  static void Eval(List<int> r, List<int> d) {
    int k = r.Count; int A = r.Sum(), L = A + d.Sum();
    cntByL[L]++;
    BigInteger D = BigInteger.Pow(2, L) - BigInteger.Pow(3, A);
    if (D.Sign <= 0) return; cntD[L]++;
    BigInteger U = 0; int pos = 0; var bits = new List<int>(); var starts = new List<int>();
    for (int i = 0; i < k; i++) { starts.Add(pos); for (int j = 0; j < r[i]; j++) { U = 3 * U + BigInteger.Pow(2, pos); pos++; bits.Add(1);} for (int j = 0; j < d[i]; j++) { pos++; bits.Add(0);} }
    var N = new BigInteger[L + 1]; N[0] = U;
    for (int j = 0; j < L; j++) N[j + 1] = bits[j] == 1 ? (3 * N[j] + D) / 2 : N[j] / 2;
    if (N[L] != N[0]) throw new Exception("orbit");
    if (U % D == 0) intClosures++;
    BigInteger mn = N.Take(L).Min(), mx = N.Take(L).Max(), S = mn + mx;
    bool posv = mn >= D;
    bool flat = posv;
    for (int i = 0; i < k && flat; i++) {
      int s = starts[i]; var a = N[s + r[i] - 1]; var p = N[s + r[i]]; int mi = s + r[i] + d[i]; var m = N[mi == L ? 0 : mi];
      if (!(a + p > S) || !(3 * m < S)) flat = false;
    }
    if (flat) {
      cntFlatAnch[L]++;
      // primitive: block sequence has no proper period
      bool prim = true;
      for (int per = 1; per < k; per++) { if (k % per != 0) continue; bool ok = true; for (int i = 0; i < k; i++) if (r[i] != r[i % per] || d[i] != d[i % per]) { ok = false; break; } if (ok) { prim = false; break; } }
      if (prim) { cntFlatPrim[L]++; classL[L] += 1.0 / k; }
    }
  }
  static void Rec(List<int> r, List<int> d, int Lcur, int maxL) {
    if (r.Count > 0) Eval(r, d);
    for (int rr = minR; Lcur + rr + 1 <= maxL; rr++)
      for (int dd = 1; Lcur + rr + dd <= maxL; dd++) { r.Add(rr); d.Add(dd); Rec(r, d, Lcur + rr + dd, maxL); r.RemoveAt(r.Count - 1); d.RemoveAt(d.Count - 1); }
  }
  static void Main(string[] args) {
    minR = int.Parse(args[0]); int maxL = int.Parse(args[1]);
    Rec(new List<int>(), new List<int>(), 0, maxL);
    long t = 0, tD = 0, f = 0, fp = 0; 
    for (int L = 1; L <= maxL; L++) { t += cntByL[L]; tD += cntD[L]; f += cntFlatAnch[L]; fp += cntFlatPrim[L]; }
    Console.WriteLine($"minR={minR} maxL={maxL}: anchored total={t}, with D>0={tD}, flat&pos anchored={f}, of which primitive={fp}, D|U closures among all D>0 words={intClosures}");
    Console.WriteLine("flat anchored by L: " + string.Join(",", Enumerable.Range(1, maxL).Select(L => cntFlatAnch[L])));
    Console.WriteLine("D>0 anchored by L: " + string.Join(",", Enumerable.Range(1, maxL).Select(L => cntD[L])));
    Console.WriteLine("flat classes up to rotation by L=5..: " + string.Join(",", Enumerable.Range(5, maxL-4).Select(L => Math.Round(classL[L],6))));
    Console.WriteLine("flat primitive anchored by L: " + string.Join(",", Enumerable.Range(1, maxL).Select(L => cntFlatPrim[L])));
  }
}
