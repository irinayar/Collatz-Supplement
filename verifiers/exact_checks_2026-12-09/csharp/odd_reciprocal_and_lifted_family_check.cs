using System; using System.Numerics;
class P { static void Main() {
  // odd members of one orbit: U_D = D + min_b [2*3^(b-1) + sum_{j=b}^{D-1} C(D-1,j)]; sum_{D=72}^{599} U_D/2^D
  BigInteger num = 0; // numerator over 2^600
  for (int D = 72; D <= 599; D++) {
    int n = D - 1; var C = new BigInteger[n + 1]; C[0] = 1; for (int j = 1; j <= n; j++) C[j] = C[j - 1] * (n - j + 1) / j;
    var tail = new BigInteger[n + 2]; for (int j = n; j >= 0; j--) tail[j] = tail[j + 1] + C[j];
    BigInteger best = -1, p = 1; for (int b = 1; b <= D; b++) { BigInteger v = 2 * p + (b <= n ? tail[b] : 0); if (best < 0 || v < best) best = v; p *= 3; }
    num += (best + D) << (600 - D);
  }
  Console.WriteLine($"head sum < 205669/100000: {num * 100000 < new BigInteger(205669) << 600}; value {(double)(num * 1000000 >> 600) / 1000000}");
  // lifted negative family
  BigInteger r = BigInteger.Parse("2392312122061173204251"), s = BigInteger.Parse("1744475495882389014868");
  BigInteger u = r; int k = 0; bool floor = true, target = true;
  for (int j = 1; j <= 449; j++) {
    if (!u.IsEven) { u = (3 * u + 1) / 2; k++; } else u /= 2;
    if (j < 449 && !(u >= r + 2 && BigInteger.Pow(3, k) >= BigInteger.One << j)) floor = false;
    if (!((u - (3 * r + 7)).Sign * (BigInteger.Pow(3, k) - 3 * (BigInteger.One << j)).Sign > 0)) target = false;
  }
  Console.WriteLine($"family: odd steps {k}; floor conditions {floor}; target never {target}; end matches {u == s}; s<r {s < r}; 3^k<2^449 {BigInteger.Pow(3, k) < BigInteger.One << 449}");
} }