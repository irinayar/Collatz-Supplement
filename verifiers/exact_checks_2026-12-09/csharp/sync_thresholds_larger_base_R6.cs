using System;using System.Numerics;
static class P{
 static BigInteger Largest(BigInteger S,BigInteger D,BigInteger X){var S9=BigInteger.Pow(S,9);return ((X+1)*(BigInteger.Pow(3*D,9)-S9)-1)/(6*S9);}
 static void Main(){
  BigInteger p=BigInteger.Pow(2,61),q=BigInteger.Pow(3,32)*993;
  foreach(var Xs in new string[]{"4999997","1073741819"}){
   BigInteger X=BigInteger.Parse(Xs); Console.WriteLine($"X={X} mod 6={(int)(X%6)}");
   var Rc=Largest(p*(3*(X+2)+1),q*(3*(X+2)),X); var Rn=Largest(3*(X+4)+1,3*(X+4),X);
   Console.WriteLine($"  convergent b>={2*Rc+1}; nonperiodic b>={2*Rn+1}");}
 }}
