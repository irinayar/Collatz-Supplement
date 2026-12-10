using System;
using System.Numerics;
using System.Linq;
// word 1110100: orbit, excursion types, w, rho, exact
static class P {
  static void Main(string[] a) {
    string word = a[0]; int L = word.Length; int[] e = word.Select(ch => ch - '0').ToArray(); int A = e.Sum();
    BigInteger p2 = BigInteger.Pow(2, L), p3 = BigInteger.Pow(3, A), D = p2 - p3;
    BigInteger U = 0; for (int i = 0; i < L; i++) if (e[i] == 1) U = 3 * U + BigInteger.Pow(2, i);
    // x_0 = U/D rational; keep numerators over D
    var N = new BigInteger[L + 1]; N[0] = U;
    // use scaled by 2 each: represent x_i = N_i / (D * 2^L)
    BigInteger sc = D * p2; var M = new BigInteger[L + 1]; M[0] = U * p2;
    for (int i = 0; i < L; i++) M[i + 1] = e[i] == 1 ? (3 * M[i] + sc) / 2 : M[i] / 2;
    Console.WriteLine($"L={L} A={A} D={D}  closed: {M[L] == M[0]}");
    for (int i = 0; i < L; i++) { var g = BigInteger.GreatestCommonDivisor(M[i], sc); Console.WriteLine($"x_{i} = {M[i]/g}/{sc/g}  parity letter {e[i]}  ({(double)M[i]/(double)sc:F4})"); }
    var c = M.Take(L).Min(); var H = M.Take(L).Max(); var S = c + H;
    Console.WriteLine($"c={(double)c/(double)sc:F4} H={(double)H/(double)sc:F4} S={(double)S/(double)sc:F4}");
    for (int a0 = 0; a0 < L; a0++) if (e[a0] == 1 && e[(a0 + 1) % L] == 0) {
      int len = 0, q = a0; while (e[q] == 1) { len++; q = (q + L - 1) % L; }
      int pp = (a0 + 1) % L; bool PL = M[a0] + M[pp] < S; int b = pp; while (e[(b + 1) % L] == 0) b = (b + 1) % L; bool VR = 3 * M[b] > 2 * S;
      Console.WriteLine($"excursion ending at position {a0}: odd run length {len}, a={(double)M[a0]/(double)sc:F4}, p={(double)M[pp]/(double)sc:F4}, b={(double)M[b]/(double)sc:F4}; a+p vs S: {(double)(M[a0]+M[pp])/(double)sc:F4} vs {(double)S/(double)sc:F4} -> P_{(PL?"L":"R")}; 3b/2={(double)(3*M[b])/2/(double)sc:F4} -> V_{(VR?"R":"L")}");
    }
  }
}
