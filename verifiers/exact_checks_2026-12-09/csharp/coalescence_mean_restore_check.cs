// exact d_k, k<=15, from one period 3*2^j (j=k-1) of the minimality indicator beyond 2^j/12; then the rational bounds for E[tau]
using System; using System.Collections.Generic; using System.Numerics;
class P{ static BigInteger G(BigInteger a,BigInteger b)=>BigInteger.GreatestCommonDivisor(a,b);
 static void Main(){ BigInteger sn=0, sd=1;
  for(int k=1;k<=15;k++){ int j=k-1; long per=3L<<j; long start=(1L<<j); long end=start+2*per; var seen=new HashSet<long>(); long c1=0,c2=0;
   for(long n=1;n<end;n++){ long x=n; for(int i=0;i<j;i++) x=(x&1)==1?(3*x+1)/2:x/2; bool min=seen.Add(x); if(n>=start && min){ if(n<start+per) c1++; else c2++; } }
   BigInteger num=c1, den=per; var g=G(num,den); num/=g; den/=g; sn=sn*den+num*sd; sd*=den; var h=G(sn,sd); sn/=h; sd/=h;
   Console.Write($"d_{k}={num}/{den}{(c1==c2?"":"(!)")} "); }
  Console.WriteLine(); Console.WriteLine($"sum d_1..d_15 = {sn}/{sd}; 1+sum = {sn+sd}/{sd} = {(double)(sn+sd)/(double)sd:F10}");
  // upper certificate: 1+sum + sum_{j=15}^{800} b_j + (5/2)*51*(50/51)^801
  BigInteger acc=0; // sum_j (sum_a min(C(j,a),3^a)) * 2^(800-j)
  for(int j=15;j<=800;j++){ BigInteger c=1,p=1,s=0; for(int a=0;a<=j;a++){ s+=BigInteger.Min(c,p); c=c*(j-a)/(a+1); p*=3; } acc+=s<<(800-j); }
  BigInteger two=BigInteger.Pow(2,800); BigInteger tn=5*51*BigInteger.Pow(50,801), td=2*BigInteger.Pow(51,801);
  BigInteger un=(sn+sd)*two*td + acc*sd*td + tn*sd*two, ud=sd*two*td;
  Console.WriteLine($"upper certificate = {(double)(un*10000000000/ud)/1e10:F10}; below 26.62: {un*100<ud*2662}; lower above 7.836: {(sn+sd)*1000>sd*7836}"); } }
