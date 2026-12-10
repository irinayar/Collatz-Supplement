// smallest g with some integer j: 0 < j/g - log2(3) <= 1/(3 ln2 2^71)
using System; using System.Numerics;
class P {
  static BigInteger S = BigInteger.Pow(10, 100);
  static BigInteger Atanh(BigInteger num, BigInteger den) {   // 2*atanh(num/den) * S = ln((den+num)/(den-num))
    BigInteger x = S * num / den, x2 = x * x / S, term = x, sum = 0; for (int k = 1; term != 0; k += 2) { sum += term / k; term = term * x2 / S; } return 2 * sum; }
  static (BigInteger p, BigInteger q) Simplest(BigInteger a, BigInteger b, BigInteger c, BigInteger d) {  // in [a/b, c/d]
    BigInteger n = BigInteger.Divide(a, b);
    if (n * b == a) return (n, 1);
    if ((n + 1) * d <= c) return (n + 1, 1);
    var (p, q) = Simplest(d, c - n * d, b, a - n * b);
    return (n * p + q, p);
  }
  static void Main() {
    BigInteger ln2 = Atanh(1, 3), ln3 = ln2 + Atanh(1, 5);           // ln2 = ln((3+1)/(3-1)), ln1.5 = ln((5+1)/(5-1))
    BigInteger alpha = ln3 * S / ln2;
    BigInteger eps = S * S / (3 * ln2 * BigInteger.Pow(2, 71));
    var (j, g) = Simplest(alpha + 1000, S, alpha + eps - 1000, S);
    var (j2, g2) = Simplest(alpha - 1000, S, alpha + eps + 1000, S);
    Console.WriteLine($"log2(3) ~ {alpha.ToString().Substring(0,20)} (x1e-100); smallest g = {g}, j = {j}; widened interval gives g = {g2}");
    Console.WriteLine($"check ceil: j*S-g*alpha>0: {j*S - g*alpha > 0}; gap<=eps*g: {j*S - g*alpha <= eps*g}; j == floor(g*alpha)+1: {j == g*alpha/S + 1}");
  }
}