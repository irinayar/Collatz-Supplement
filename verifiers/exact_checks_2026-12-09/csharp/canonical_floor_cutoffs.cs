using System; using System.Numerics;
class P { static void Main(){
 BigInteger q1=193,q2=200;
 // 32 q^6 < (9q^3-3)^2 with q=193/200
 BigInteger lhs=32*BigInteger.Pow(q1,6), t=9*BigInteger.Pow(q1,3)-3*BigInteger.Pow(q2,3), rhs=t*t;
 Console.WriteLine($"r<193/200: rhs positive {t>0}, 32q^6<(9q^3-3)^2 {lhs<rhs}");
 foreach(var (L,sig,num,den) in new[]{(150,95,1,1),(163,103,3,4),(264,166,1,12)}){
   int s=1; while(!(2*BigInteger.Pow(3,s)>(BigInteger.One<<L))) s++;
   // (200/7) q^sig + (L+1)/2^(L-1) < num/den
   BigInteger a=200*BigInteger.Pow(q1,sig), b=7*BigInteger.Pow(q2,sig), c=L+1, d=BigInteger.One<<(L-1);
   bool ok=(a*d+c*b)*den < num*b*d;
   Console.WriteLine($"n=2^{L}: least s={s} (claimed {sig}); inequality below {num}/{den}: {ok}; value={(double)a/(double)b+(double)c/(double)d:F5}"); }
 Console.WriteLine($"e^(1/3)={Math.Exp(1.0/3):F5} e^(1/4)={Math.Exp(.25):F5} (<4/3) e^(1/36)={Math.Exp(1.0/36):F6} (<36/35={36.0/35:F6})");
}}
