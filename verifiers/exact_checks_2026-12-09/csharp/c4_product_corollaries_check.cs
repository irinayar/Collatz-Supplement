// C4 = genuine first returns to [n,H] with at most ten odd steps or at most four resets. Direct check of the product corollaries.
using System; using System.Numerics; using System.Collections.Generic;
class P{ static long F(long x,out int e){ long y=3*x+1; e=0; while((y&1)==0){ y>>=1; e++; } return y; }
 static void Main(){ double maxS=0; int atS=0; var failC=new List<int>(); int failT=0; double mc=0, mt=0, m8=0; int amc=0,amt=0,am8=0;
  var cacheLo=new Dictionary<long,int>();
  for(long n=3;n<=65535;n+=2){ long H=(4*n-2)/3; double S=0;
   for(long u=n;u<=H;u+=2){ long x=u; int g=0,res=0,e; double G=1; do{ G*=1+1.0/(3*x); x=F(x,out e); g++; if(e>=2) res++; } while(x>H && g<100000);
     if(x<n) continue; if(!(g<=10||res<=4)) continue; double rho=G*(1+5.0/x)/(1+5.0/u); if(rho>1) S+=rho-1; }
   if(S>maxS){ maxS=S; atS=(int)n; }
   long h=H+1; while(h%2==0||h%3==0) h++;
   double comp=(double)(n+5)*H/((double)n*(H+5))/(1-S); double tail=(double)(n+5)/n*(9.0*H+5)/(9.0*(H+5))/((1-S)*(1-(n-2)/(3.0*h)));
   if(comp>=14.0/13) failC.Add((int)n); else if(comp>mc){ mc=comp; amc=(int)n; } if(tail>=23.0/16) failT++; if(tail>mt){ mt=tail; amt=(int)n; }
   if(n>=11&&n<=87){ double pr=(double)(n+5)*(9*H+5)/(9.0*n*(H+5)*(1-S))*(1+1.0/(3*h)); long need=8*n-3, got=0; for(long a=H+1;got<need;a++){ if(a%2==1&&a%3!=0){ int e; if(F(a,out e)>H){ pr*=1+1.0/(3*a); got++; } } } if(pr>m8){ m8=pr; am8=(int)n; } } }
  Console.WriteLine($"max genuine C4 source sum {maxS:F12} at n={atS}  (17741/439425 = {17741.0/439425:F12})");
  Console.WriteLine($"completed bound >= 14/13 at n: {string.Join(",",failC)}; largest other {mc:F6} at n={amc} (14/13={14.0/13:F6})");
  Console.WriteLine($"tail bound >= 23/16 count {failT}; largest {mt:F6} at n={amt} (23/16={23.0/16:F6})");
  Console.WriteLine($"8n tail, n=11..87: largest {m8:F6} at n={am8} (299/200={299.0/200:F6})");
  BigInteger num=BigInteger.Parse("5639408336538369783097928385"), two=BigInteger.Pow(2,96); BigInteger N=65535;
  void Chk(string name,BigInteger a,BigInteger b,string P,string Q,int p,int q){ BigInteger gg=BigInteger.GreatestCommonDivisor(a,b); a/=gg; b/=gg; bool same=a*BigInteger.Parse(Q)==b*BigInteger.Parse(P); Console.WriteLine($"{name}: exact value equals the stated fraction {same}; below {p}/{q}: {a*q<b*p}"); }
  Chk("completed at 65535",4*(N+5)*two,(4*N+15)*(two-num),"4154091016947907748704696404017152","3858331970292350218269495376912881",14,13);
  Chk("n-tail at 65535",4*(N+5)*two,3*N*(two-num),"4154091016947907748704696404017152","2893583403022362780274548029135271",23,16); } }
