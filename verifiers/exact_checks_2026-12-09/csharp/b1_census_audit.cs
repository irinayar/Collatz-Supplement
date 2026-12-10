using System;
using System.Collections.Generic;
using System.Linq;
class P {
  static long Pow(long b,int e){long r=1;while(e-->0)r*=b;return r;}
  static long Gcd(long a,long b){while(b!=0){(a,b)=(b,a%b);}return a;}
  // letters: bit i of w is the parity of input i
  static (long A,int a) Num(long w,int k){long A=0;int a=0;for(int i=0;i<k;i++)if(((w>>i)&1)==1){A=3*A+(1L<<i);a++;}return (A,a);}
  static long Rot(long w,int k,int s){long m=(1L<<k)-1;return ((w>>s)|(w<<(k-s)))&m;}
  static string Str(long w,int k)=>new string(Enumerable.Range(0,k).Select(i=>((w>>i)&1)==1?'1':'0').ToArray());
  static void Main(){
    long words=0; var cyc=new List<(int k,long w,long n)>(); long itin=0;
    for(int k=1;k<=18;k++)for(long w=0;w<(1L<<k);w++){
      words++; var (A,a)=Num(w,k); long D=(1L<<k)-Pow(3,a);
      if(D==0||A%D!=0)continue; long n=A/D; if(n<=0)continue;
      long x=n; bool ok=true; for(int i=0;i<k;i++){if((x&1)!=((w>>i)&1)){ok=false;break;} x=(x&1)==1?(3*x+1)/2:x/2;}
      if(ok&&x==n)cyc.Add((k,w,n));
    }
    // independent: every residue mod 2^k follows exactly one word with the right numerator
    for(int k=1;k<=18;k++){var seen=new bool[1<<k];for(long r=0;r<(1L<<k);r++){long x=r;long w=0;for(int i=0;i<k;i++){long b=x&1;w|=b<<i;x=b==1?(3*x+1)/2:x/2;}
        var (A,a)=Num(w,k); if(seen[w]||(1L<<k)*x-Pow(3,a)*r!=A)throw new Exception("itin"); seen[w]=true; itin++;}}
    Console.WriteLine($"words={words} 2^19-2={(1<<19)-2} trajectoryChecks={itin}");
    var prof=new List<(int k,int a)>();for(int k=1;k<=18;k++)for(int a=1;a<=k;a++)if(Pow(3,a)<(1L<<k))prof.Add((k,a));
    Console.WriteLine($"admissible profiles k<=18: {prof.Count}; k<=11: {prof.Count(p=>p.k<=11)}; k<=8: {prof.Count(p=>p.k<=8)}");
    Console.WriteLine($"cycle words={cyc.Count} starts={string.Join(",",cyc.Select(c=>c.n).Distinct().OrderBy(v=>v))}");
    foreach(var c in cyc)Console.WriteLine($"  k={c.k} n={c.n} {Str(c.w,c.k)}");
    int prim=cyc.Count(c=>Enumerable.Range(1,c.k-1).All(s=>Rot(c.w,c.k,s)!=c.w));
    var orb=cyc.Select(c=>(c.k,Enumerable.Range(0,c.k).Min(s=>Rot(c.w,c.k,s)))).Distinct().Count();
    Console.WriteLine($"orbits={orb} primitive={prim}");
    // rotation actions
    int act=0,bad=0; foreach(var c in cyc){long x=c.n;for(int s=0;s<c.k;s++){long w2=Rot(c.w,c.k,s);var (A,a)=Num(w2,c.k);long D=(1L<<c.k)-Pow(3,a);if(A!=D*x)bad++;act++;x=(x&1)==1?(3*x+1)/2:x/2;}}
    Console.WriteLine($"rotation actions={act} bad={bad}");
    // histograms to length 11 and frequency count to length 8
    var h=prof.Where(p=>p.k<=11).ToList(); for(int k=1;k<=11;k++)h.Add((k,0));
    Console.WriteLine($"histogram profiles (k<=11, incl all-even) = {h.Count}");
    var f=prof.Where(p=>p.k<=8).ToList(); for(int k=1;k<=8;k++)f.Add((k,0));
    long freq=f.Sum(p=>(1L<<p.k)-Pow(3,p.a));
    Console.WriteLine($"profiles k<=8 incl all-even={f.Count}, sum of D={freq}");
    // histogram recurrence vs direct
    int cmp=0; foreach(var (k,a) in h){long D=(1L<<k)-Pow(3,a);var H=new Dictionary<(int,int),long[]>();
      var cur=new long[a+1][];for(int b=0;b<=a;b++)cur[b]=new long[D];cur[0][0]=1;
      for(int j=0;j<k;j++){var nx=new long[a+1][];for(int b=0;b<=a;b++){nx[b]=(long[])cur[b].Clone();}
        for(int b=1;b<=a;b++)for(long s=0;s<D;s++)nx[b][(3*s+(1L<<j))%D]+=cur[b-1][s];cur=nx;}
      var dir=new long[D];for(long w=0;w<(1L<<k);w++){var (A,aa)=Num(w,k);if(aa==a)dir[A%D]++;}
      for(long s=0;s<D;s++)if(dir[s]!=cur[a][s])throw new Exception("hist"); cmp++;}
    Console.WriteLine($"histograms agreeing (recurrence vs direct)={cmp}");
    // (12,3)
    var W=new List<long>();for(long w=0;w<(1<<12);w++)if(Num(w,12).a==3)W.Add(w);
    long D12=4096-27; Console.WriteLine($"(12,3): words={W.Count} D={D12}=13*313 {13*313}");
    foreach(long q in new long[]{13,313,4069}){var S=W.Where(w=>Num(w,12).A%q==0).ToList();
      int o=S.Select(w=>Enumerable.Range(0,12).Min(s=>Rot(w,12,s))).Distinct().Count();
      bool closed=S.All(w=>Enumerable.Range(0,12).All(s=>S.Contains(Rot(w,12,s))));
      Console.WriteLine($"  q={q}: survivors={S.Count} orbits={o} rotationClosed={closed}");}
    int ids=0,idbad=0; foreach(long w in W)for(int j=1;j<12;j++){long u=w&((1L<<j)-1),v=w>>j;var (Au,c)=Num(u,j);var (Auv,aa)=Num(w,12);var (Avu,_)=Num(v|(u<<(12-j)),12);
      if((1L<<j)*Avu-Pow(3,c)*Auv!=D12*Au)idbad++;ids++;}
    Console.WriteLine($"rotation-numerator identities={ids} bad={idbad}");
  }
}
