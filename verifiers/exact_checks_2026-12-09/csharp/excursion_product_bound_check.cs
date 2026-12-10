// Check of the excursion bound 2^L/3^k <= (3z+1)/(3q) (1+3k/(x-3))^(1/9) on all successful normalized excursions, odd x<=20001.
using System;
class P { static void Main() {
  long found = 0, bad = 0, expanding = 0; double worst = double.NegativeInfinity, maxDelta = double.NegativeInfinity;
  for (long x = 5; x <= 20001; x += 2) {
    long q = 3 * x + 1;
    for (long z = (2 * x - 1 + 2) / 3; z < x; z++) {
      if ((z & 1) == 0) continue;
      long n = z; int L = 0, k = 0; bool ok = false;
      while (L < 100000) { if ((n & 1) == 1) { n = (3 * n + 1) / 2; k++; } else n >>= 1; L++; if (n == q) { ok = n >= x; break; } if (n < x) break; }
      if (!ok) continue;
      found++;
      double lr = L * Math.Log(2) - k * Math.Log(3);
      double rhs = Math.Log((3.0 * z + 1) / (3.0 * q)) + Math.Log(1 + 3.0 * k / (x - 3)) / 9;
      if (lr > rhs + 1e-9 || lr <= Math.Log((double)z / q) || L > 2 * k - 1) bad++;
      if (lr >= 0) expanding++;
      worst = Math.Max(worst, lr - rhs); maxDelta = Math.Max(maxDelta, lr / k);
    }
  }
  Console.WriteLine($"successful excursions {found}; violations {bad}; with 2^L>=3^k {expanding}; closest slack {worst:F5}; largest (L ln2-k ln3)/k {maxDelta:F6}");
} }