// interruptions between high runs (odd states > 255) for all starts m <= 5e6; and the run-group bound examples
using System; using System.Numerics;
class P {
 static (int intr,int high,double recip,double logprod) Scan(ulong m){
  ulong u=m; while((u&1)==0) u>>=1; int high=0,intr=0; double rec=0,lp=0; bool inRun=false; int a=1;
  while(u>255){ high++; if(!inRun){ rec+=1.0/u; inRun=true; } lp+=Math.Log(1+1.0/(3.0*u));
    ulong y=checked(3*u+1); a=0; while((y&1)==0){y>>=1;a++;}
    if(a>=2 && y>255){ intr++; inRun=false; } u=y; }
  return (intr,high,rec,lp); }
 static void Main(){
  long nonempty=0,best=0,arg=0; double br=0; long argr=0; var bins=new long[8];
  for(long m=1;m<=5000000;m++){ var r=Scan((ulong)m); if(r.high>0) nonempty++; if(r.intr>best){best=r.intr;arg=m;} if(r.recip>br){br=r.recip;argr=m;}
   int i=r.intr; int b=i==0?0:i==1?1:i==2?2:i<=4?3:i<=9?4:i<=19?5:i<=46?6:7; bins[b]++; if(i>=100) Console.WriteLine("ge100 "+m); }
  var x=Scan((ulong)arg);
  Console.WriteLine($"nonempty={nonempty} maxIntr={best} at {arg} highInputs={x.high} recip={x.recip:F15} prod={Math.Exp(x.logprod):F12}");
  Console.WriteLine($"max recip={br:F17} at {argr}");
  Console.WriteLine("bins 0,1,2,3-4,5-9,10-19,20-46,47+: "+string.Join(",",bins));
  foreach(var s in new ulong[]{3542887,626331,438699}) Console.WriteLine($"{s}: {Scan(s).intr}");
  double q=Math.Pow(2,61)/(Math.Pow(3,32)*993); Console.WriteLine($"Q={q:F10} 3/(2Q)={1.5/q:F10} Q255={8192.0/6561}");
  foreach(var s in new ulong[]{27,703,871,993,1073741823}){ BigInteger u=s; double G=1,C=1; int n=0,g=0; BigInteger mn=u,mx=u; bool start=true; BigInteger a0=u;
    while(u!=1){ if(start){a0=u; g++; start=false; C*=(1+1.0/(double)a0)*(1+1.0/(3*(double)a0));} n++; G*=1+1.0/(3*(double)u); mn=BigInteger.Min(mn,u); mx=BigInteger.Max(mx,u);
      BigInteger y=3*u+1; int e=0; while(y.IsEven){y/=2;e++;} if(e>=2) start=true; u=y; }
    Console.WriteLine($"{s}: odd={n} groups={g} min={mn} max={mx} G={G:F10} bound={C:F10}"); }
 }
}
