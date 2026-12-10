using System;
using System.Collections.Generic;
using System.Linq;
class P {
  static void Main() {
    foreach (var (L, A, k, s) in new[] { (58, 34, 5, 2), (46, 18, 5, 4) }) {
      int E = L - A, nLong = k - s;
      foreach (int variant in new[] { 0, 1, 2 }) {
        var layer = new Dictionary<(int,int,int,int), long>(); layer[(0, 0, 0, 0)] = 1; var sizes = new List<int>(); int total = 0;
        for (int j = 0; j < k; j++) {
          var nx = new Dictionary<(int,int,int,int), long>();
          foreach (var kv in layer) { var (su, on, ze, H) = kv.Key; int lu = j - su;
            if (su < s) for (int dd = 1; ze + dd + (k - j - 1) <= E; dd++) {
              int on2 = on + 2, su2 = su + 1; if (variant >= 1 && on2 + 2 * (s - su2) + 10 * (nLong - lu) > A) continue;
              int Hn = (H + (1 << (ze % 4))) % 5; var key = (su2, on2, ze + dd, Hn); nx[key] = nx.GetValueOrDefault(key) + kv.Value; }
            if (lu < nLong) for (int rr = 10; on + rr <= A; rr += 10) for (int dd = 1; ze + dd + (k - j - 1) <= E; dd++) {
              int on2 = on + rr; if (variant >= 1 && on2 + 2 * (s - su) + 10 * (nLong - lu - 1) > A) continue;
              var key = (su, on2, ze + dd, H); nx[key] = nx.GetValueOrDefault(key) + kv.Value; }
          }
          layer = nx; sizes.Add(layer.Count); total += layer.Count;
        }
        Console.WriteLine($"({L},{A},{k},{s}) variant {variant}: layers {string.Join(",", sizes)} max {sizes.Max()} sum {total}");
      }
    }
  }
}
