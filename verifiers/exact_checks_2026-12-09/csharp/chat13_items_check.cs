// checks: (a) S09 987-input bound; (b) maximal odd-orbit correction product for starts <= 524285; (c) fivefold band constant; (d) pure (2,1)^N
using System; using System.Numerics; using System.Collections.Generic;
class P{ static long F(long u,out int e){ long y=3*u+1; e=0; while((y&1)==0){ y>>=1; e++; } return y; }
 static void Main(){
  // (a) small odd states only
  BigInteger bn=1,bd=1; long at=0; for(long s=3;s<=1001;s+=2){ BigInteger n=1,d=1; long u=s; int g=0; while(u!=1){ if(u<=1001){ n*=3*u+1; d*=3*u; } u=F(u,out _); if(++g>10000) throw new Exception(); } if(n*bd>bn*d){ var gc=BigInteger.GreatestCommonDivisor(n,d); bn=n/gc; bd=d/gc; at=s; } }
  BigInteger pn=1,pd=1; for(int j=0;j<987;j++){ long v=1003+2*j; pn*=3*v+1; pd*=3*v; }
  Console.WriteLine($"C_low at u={at}, equals stated fraction: {bn==BigInteger.Parse("177188497839357952")&&bd==BigInteger.Parse("141628527511444665")}; C_low*P_high<3/2: {2*bn*pn<3*bd*pd}; (3010/3009)^987<3/2: {2*BigInteger.Pow(3010,987)<3*BigInteger.Pow(3009,987)}");
  // (b) max full product to 1
  double best=0; long bu=0; for(long s=3;s<=524285;s+=2){ double g=0; long u=s; while(u!=1){ g+=Math.Log(1+1.0/(3*u)); u=F(u,out _); } if(g>best){best=g;bu=s;} }
  double Q=Math.Pow(2,61)/(Math.Pow(3,32)*993); Console.WriteLine($"max product start<=524285: {Math.Exp(best):F10} first at u={bu}; Q=2^61/(3^32*993)={Q:F10}");
  double h=524287; Console.WriteLine($"Q*exp(1/h+ln5/9)={Q*Math.Exp(1/h+Math.Log(5)/9):F9} < 1.498527");
  // (d) (2,1)^N
  bool ok=true; for(int N=1;N<=60;N++){ BigInteger u=BigInteger.Pow(2,3*N+1)-7, x=u; for(int i=0;i<2*N;i++){ BigInteger y=3*x+1; int e=0; while(y.IsEven){ y/=2; e++; } if(e!=(i%2==0?2:1)) ok=false; x=y; } if(x!=2*BigInteger.Pow(9,N)-7) ok=false; }
  Console.WriteLine($"(2,1)^N pattern and endpoint, N<=60: {ok}"); } }
