// smallest A (odd steps) with 0 < L log 2 - A log 3 <= A/(3M), L = ceil(A log2 3): the smallest denominator of a fraction L/A in (alpha, alpha + 1/(3 M ln 2)]
using System;
using System.Numerics;
class P {
 static BigInteger One = BigInteger.Pow(10, 90);
 static BigInteger Atanh(int x){ BigInteger term=One/x, sum=term, x2=x*x; for(int k=3;;k+=2){ term/=x2; if(term==0) break; sum+=term/k; } return sum; }
 // smallest-denominator fraction p/q with lo < p/q <= hi (lo,hi as big rationals n/d)
 static (BigInteger p, BigInteger q) Simplest(BigInteger ln, BigInteger ld, BigInteger hn, BigInteger hd){
  BigInteger fl = ln/ld;
  if ((fl+1)*hd <= hn) return (fl+1, 1);
  // both in (fl, fl+1): recurse on reciprocals of fractional parts
  BigInteger a = ln - fl*ld, b = hn - fl*hd;          // a/ld < x <= b/hd
  if (a == 0) { BigInteger q = (hd + b - 1)/b; return (fl*q+1, q); }
  var (p2, q2) = SimplestHalf(hd, b, ld, a);          // 1/x in [hd/b, ld/a)
  return (fl*p2 + q2, p2);
 }
 // smallest-denominator fraction with lo <= p/q < hi
 static (BigInteger p, BigInteger q) SimplestHalf(BigInteger ln, BigInteger ld, BigInteger hn, BigInteger hd){
  BigInteger fl = ln/ld;
  if (fl*ld == ln) return (fl, 1);
  if ((fl+1)*hd < hn) return (fl+1, 1);
  BigInteger a = ln - fl*ld, b = hn - fl*hd;          // a/ld <= x < b/hd
  var (p2, q2) = Simplest(hd, b, ld, a);              // 1/x in (hd/b, ld/a]
  return (fl*p2 + q2, p2);
 }
 static void Main(){
  BigInteger ln2 = 2*Atanh(3), ln3 = ln2 + 2*Atanh(5);
  foreach(var (name, M) in new (string, BigInteger)[]{("1e2",100),("1e3",1000),("1e4",10000),("1e6",1000000),("1e9",1000000000),("1e12",BigInteger.Pow(10,12)),("1e15",BigInteger.Pow(10,15)),("1e18",BigInteger.Pow(10,18)),("1e20",BigInteger.Pow(10,20)),("2^68",BigInteger.Pow(2,68))}){
   // alpha = ln3/ln2 ; hi = alpha + 1/(3 M ln2) = (3 M ln3 + 1*One... ) / (3 M ln2)
   BigInteger lon = ln3, lod = ln2, hin = 3*M*ln3 + One, hid = 3*M*ln2;
   var (L, A) = Simplest(lon, lod, hin, hid);
   Console.WriteLine($"M={name}: A={A} L={L}");
  }
 }
}
