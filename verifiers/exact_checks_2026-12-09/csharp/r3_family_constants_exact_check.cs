using System;
using System.Numerics;
class P {
  static void Main() {
    BigInteger a = BigInteger.Pow(59049, 9) * 5, b = BigInteger.Pow(65536, 9) * 2;
    Console.WriteLine("rho^9 < 2/5 (rho=59049/65536): " + (a < b) + "  rho^9=" + Math.Pow(59049.0 / 65536.0, 9));
    double ystar = 58025.0 / 6487.0; Console.WriteLine("y*=58025/6487=" + ystar + "  (c-1)/(64-c) check: " + ((Math.Pow(1.5, 10) - 1) / (64 - Math.Pow(1.5, 10))));
    double y0 = 0.6 * ystar; double a1 = (9 * y0 + 5) / 16; double u = Math.Min(a1, ystar); double a3 = (9 * u + 5) / 16;
    Console.WriteLine($"family2 chain lower bounds: y0>{y0:F4}, a1>{a1:F4}, u>{u:F4}, a3>{a3:F4}");
    Console.WriteLine("family1: 2*3^16 > 1025*2^16: " + (2 * BigInteger.Pow(3, 16) > 1025 * BigInteger.Pow(2, 16)) + "  y_g=" + (Math.Pow(1.5, 16) - 1) / (1024 - Math.Pow(1.5, 16)));
    // exact family-1 residues
    Console.WriteLine("3^10 mod 25=" + BigInteger.ModPow(3, 10, 25) + ", 3^16-2^16 mod 25=" + ((BigInteger.Pow(3, 16) - BigInteger.Pow(2, 16)) % 25) + ", ord_25(3/2)=10: 4^5 mod 25=" + BigInteger.ModPow(4, 5, 25));
    Console.WriteLine("log2 3 = " + Math.Log(3, 2) + "  (5-log2 3)/2 = " + (5 - Math.Log(3, 2)) / 2);
  }
}
