using System; using System.Numerics;
class P { static void Main() {
  // a_r = 3^r/2^l_r, S_r = (1/3) sum_{i<=r} 3^i/2^l_i, l_i = bit length of 3^i
  BigInteger p3 = 1, sumN = 0; int lPrev = 0; double crude = 0, refined = 0; int rc = 0, rf = 0, lc = 0, lf = 0;
  for (int r = 1; r <= 4096; r++) {
    p3 *= 3; int l = (int)p3.GetBitLength();
    sumN = (sumN << (l - lPrev)) + p3; lPrev = l;                 // sumN / 2^l = sum 3^i / 2^l_i
    BigInteger two = BigInteger.One << l, gap = two - p3;
    double c = (double)((BigInteger)r * two * 1000000 / (3 * gap)) / 1e6;
    double f = (double)((sumN - 3 * p3) * 1000000 / (3 * gap)) / 1e6;
    if (c > crude) { crude = c; rc = r; lc = l; } if (f > refined) { refined = f; rf = r; lf = l; }
    if (r == 14 || r == 100 || r == 4096) Console.WriteLine($"through r={r}: crude {Math.Floor(crude)} at (r,L)=({rc},{lc}); refined {Math.Floor(refined)} at ({rf},{lf})");
  }
} }