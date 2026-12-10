// Greedy inverse positions from G_s(n), s=0..3, for the listed least members n.
using System; using System.IO; using System.Linq; using System.Numerics; using System.Text.RegularExpressions;
class P { static void Main(string[] a) {
  var list = Regex.Matches(File.ReadAllText(a[0]), "\"n_residue\"\\s*:\\s*(\\d+)").Select(m => long.Parse(m.Groups[1].Value)).ToList();
  long tests = 0, ended = 0, below = 0; int maxOdd = 0; var per = new long[4];
  foreach (var n in list) for (int s = 0; s < 4; s++) {
    tests++;
    BigInteger z = (BigInteger.Pow(4, s) * n) + (BigInteger.Pow(4, s) - 1) / 3; int t = 2 * s, j = 1, odd = 0;
    while (j <= 64) {
      int q = (int)BigInteger.Pow(3, j).GetBitLength(); int tj = Math.Max(q, t + 1);
      while (t < tj - 1) { z *= 2; t++; }
      if (z % 3 != 2) { ended++; break; }
      z = (2 * z - 1) / 3; t++; odd++; j++; per[s]++;
      if (z < n) below++;
    }
    maxOdd = Math.Max(maxOdd, odd);
  }
  Console.WriteLine($"members {list.Count}; tests {tests}; ended at an illegal move {ended}; legal odd moves by level {string.Join(",", per)} total {per.Sum()}; max in one test {maxOdd}; states below n {below}");
} }