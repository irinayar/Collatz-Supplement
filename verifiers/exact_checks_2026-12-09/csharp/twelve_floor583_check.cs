// tau(n) = first j >= 0 with T^j(n) on the shortcut orbit of a smaller positive number (values below n included), n <= 2^23.
// Floor of an Explorer class (residue r mod m, m | 8192, inside 3 mod 4) = largest tau over its members n <= 2^23.
// Input: CSV with columns level,order,class_id,residue,modulus,... (583 indexed unresolved classes, levels 1-12).
// Compile: csc twelve_floor583_check.cs.txt   (C# 5)
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

class P {
  static void Main(string[] args) {
    int N = 1 << 23; long small = 1L << 28;
    BitArray seen = new BitArray((int)small); HashSet<long> big = new HashSet<long>();
    int[] best13 = new int[8192]; int[] arg13 = new int[8192];
    long[] walk = new long[4000]; long m3 = 0; int[] tauArr = new int[N + 1];
    for (int n = 1; n <= N; n++) {
      long v = n; int j = 0;
      while (true) {
        bool hit = v < small ? seen[(int)v] : big.Contains(v);
        if (hit) break;
        walk[j++] = v;
        if (v == 1) { seen[2] = true; break; }
        v = (v & 1) == 1 ? (3 * v + 1) >> 1 : v >> 1;
      }
      int tau = n == 1 ? 0 : j; tauArr[n] = tau;
      for (int i = 0; i < j; i++) { long u = walk[i]; if (u < small) seen[(int)u] = true; else big.Add(u); }
      if ((n & 3) == 3) { m3++; int r = n & 8191; if (tau > best13[r]) { best13[r] = tau; arg13[r] = n; } }
    }
    string[] lines = File.ReadAllLines(args[0]);
    int cnt = 0, above100 = 0, above150 = 0, upTo10 = 0, minAll = 1 << 30, minTo10 = 1 << 30, maxAll = 0; string atAll = "", atTo10 = "", atMax = "";
    int above100to10 = 0;
    for (int li = 1; li < lines.Length; li++) {
      string[] f = lines[li].Split(','); if (f.Length < 5) continue;
      int level = int.Parse(f[0]); int r = int.Parse(f[3]); int m = int.Parse(f[4]);
      int fl = 0, w = 0; for (int x = r; x < 8192; x += m) { if (best13[x] > fl) { fl = best13[x]; w = arg13[x]; } }
      // witness: largest n among the members attaining fl
      cnt++; if (fl > 100) above100++; if (fl > 150) above150++;
      if (fl < minAll) { minAll = fl; atAll = r + " mod " + m + " witness " + w; }
      if (fl > maxAll) { maxAll = fl; atMax = r + " mod " + m + " witness " + w; }
      if (level <= 10) { upTo10++; if (fl < minTo10) { minTo10 = fl; atTo10 = r + " mod " + m + " witness " + w; } if (fl > 100) above100to10++; }
    }
    Console.WriteLine("classes " + cnt + " (levels 1-10: " + upTo10 + "); members of 3 mod 4 up to 2^23: " + m3);
    Console.WriteLine("levels 1-10: smallest floor " + minTo10 + " at " + atTo10 + "; floors above 100: " + above100to10);
    Console.WriteLine("levels 1-12: smallest floor " + minAll + " at " + atAll + "; largest floor " + maxAll + " at " + atMax + "; above 100: " + above100 + ", above 150: " + above150);
    Console.WriteLine("tau(6387823) = " + tauArr[6387823] + "; 6387823 mod 8192 = " + (6387823 % 8192) + "; class 6255 mod 8192 floor " + best13[6255] + " first attained at " + arg13[6255]);
  }
}
