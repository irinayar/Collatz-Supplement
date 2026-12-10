using System; using System.Numerics;
class P { static void Main() {
  foreach (int P0 in new[]{71, 88}) {
    BigInteger num = 0;   // numerator over 2^2048
    var row = new BigInteger[] { 1 };
    for (int k = 1; k <= 2048; k++) {
      var nr = new BigInteger[k + 1]; nr[0] = 1; nr[k] = 1; for (int j = 1; j < k; j++) nr[j] = row[j - 1] + row[j]; row = nr;
      if (k <= P0) continue;
      BigInteger tail = 0, best = BigInteger.One << k; var p3 = new BigInteger[k + 1]; p3[0] = 1; for (int b = 1; b <= k; b++) p3[b] = p3[b - 1] * 3;
      for (int b = k; b >= 0; b--) { BigInteger v = p3[b] + tail + k; if (v < best) best = v; tail += row[b]; }
      num += best << (2048 - k);
    }
    Console.WriteLine($"all members above 2^{P0}: head sum {(double)(num * 1000000 >> 2048) / 1000000}");
  }
} }