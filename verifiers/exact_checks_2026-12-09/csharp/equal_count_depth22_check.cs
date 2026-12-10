using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

// Independent check of the equal-count depth-22 census and the all-depth residual bound (Article III rec:equal22).
class P {
 static BigInteger P2(int k)=>BigInteger.One<<k;
 static BigInteger P3(int k)=>BigInteger.Pow(3,k);
 static F Q(BigInteger a,BigInteger b)=>new F(a,b);
 static List<(BigInteger res,int j,int i,long bin)> rules=new();
 static List<(BigInteger res,int j)> act;
 static Dictionary<(BigInteger,int),F> memo=new();
 static F Unc(BigInteger pre,int d){
  bool deeper=false;
  foreach(var (res,j) in act){ if(j<=d){ if(pre%P3(j)==res) return new F(0,1); } else if(res%P3(d)==pre) deeper=true; }
  if(!deeper) return new F(1,1);
  F s=0; for(int c=0;c<3;c++) s+=Unc(pre+c*P3(d),d+1); return s/(F)3;
 }

 static void Main(string[] args){
  const int LM=22;
  var p3=new long[23]; p3[0]=1; for(int i=1;i<23;i++)p3[i]=p3[i-1]*3;
  // words encoded by bits (bit i = parity of input i)
  var hitPrefix=new HashSet<(int len,int word)>();
  var hits=new List<(int L,int word,int a,long C,long d,long r)>();
  var counts=new int[LM+1];
  var Cprev=new long[1]{0}; var aPrev=new byte[1]{0}; var okPrev=new bool[1]{true}; var deadPrev=new bool[1]{false};
  for(int L=1;L<=LM;L++){
   int n=1<<L; var C=new long[n]; var a=new byte[n]; var ok=new bool[n]; var hitAnc=new bool[n];
   long half=1L<<(L-1);
   for(int w=0;w<n;w++){
    int pre=w&(int)(half-1); int bit=w>>(L-1);
    a[w]=(byte)(aPrev[pre]+bit);
    C[w]= bit==1 ? 3*Cprev[pre]+half : Cprev[pre];
    // coefficient survival and avoidance of the initial pattern 1^j 0 0
    bool alive=okPrev[pre] && p3[a[w]]>(1L<<L);
    if(alive){ int t=0; while(t<L && ((w>>t)&1)==1) t++; if(t>=1 && t+1<L && ((w>>t)&3)==0) alive=false; }
    ok[w]=alive; hitAnc[w]=deadPrev[pre];
   }
   var max=new Dictionary<(int,long),long>();
   for(int w=0;w<n;w++){ var key=((int)a[w], C[w]%p3[a[w]]); if(!max.TryGetValue(key,out var m)||C[w]>m) max[key]=C[w]; }
   for(int w=0;w<n;w++){
    if(!ok[w]||hitAnc[w]) continue;
    long D=max[((int)a[w],C[w]%p3[a[w]])];
    if(D>C[w]){
     long d=(D-C[w])/p3[a[w]];
     long mod=1L<<L;
     long inv=1; for(int it=0;it<6;it++) inv=(long)((BigInteger)inv*(2-(BigInteger)p3[a[w]]*inv)%mod); inv=((inv%mod)+mod)%mod;
     long r=(long)(((-(BigInteger)C[w]*inv)%mod+mod)%mod); if(r==0) r=mod;
     hits.Add((L,w,a[w],C[w],d,r)); counts[L]++; hitAnc[w]=true;
    }
   }
   Cprev=C; aPrev=a; okPrev=ok; deadPrev=hitAnc;
  }
  Console.WriteLine("first-hit counts by depth: "+string.Join(" ",Enumerable.Range(1,LM).Where(L=>counts[L]>0).Select(L=>L+":"+counts[L]))+"; total "+hits.Count);
  Chk.A(counts[18]==6&&counts[19]==13&&counts[20]==27&&counts[21]==35&&counts[22]==68&&hits.Count==149&&Enumerable.Range(1,17).All(L=>counts[L]==0),"depth counts");
  var ds=hits.Select(h=>h.d).Distinct().OrderBy(x=>x).ToList();
  Console.WriteLine("displacements d: "+string.Join(",",ds));
  Chk.A(ds.SequenceEqual(new long[]{2,3,4,6}),"d set");
  F dens=0, dens19=0; foreach(var h in hits){ dens+=Q(1,P2(h.L)); if(h.L>=19) dens19+=Q(1,P2(h.L)); }
  Chk.A(dens==Q(223,P2(21))&&dens19==Q(175,P2(21)),"densities");
  Console.WriteLine($"density*2^21: all {dens*(F)P2(21)}, depths19-22 {dens19*(F)P2(21)}");
  // replay each witness by direct iteration
  int bad=0;
  foreach(var h in hits){
   long x=h.r, y=h.r-h.d; if(y<=0){bad++;continue;} int ax=0, ay=0;
   for(int i=0;i<h.L;i++){ if(((x&1)==1)!=(((h.word>>i)&1)==1)) bad++; if((x&1)==1){x=(3*x+1)/2;ax++;} else x/=2; if((y&1)==1){y=(3*y+1)/2;ay++;} else y/=2; if(x<=h.r) bad++; }
   if(x!=y||ax!=h.a||ay!=h.a) bad++;
   if(!(ValV3(h.d)<=1 && h.d<=6 && h.a>=12)) bad++;
  }
  Console.WriteLine($"witness replays with a defect: {bad}"); Chk.A(bad==0,"witnesses");
  // ledger rules
  var rows=File.ReadAllLines(args[0]).Skip(1).Select(l=>l.Split(',')).Select(f=>(res:BigInteger.Parse(f[1]),mod:BigInteger.Parse(f[2]))).ToList();
  var all=new List<(int i,long bres,int j,BigInteger tres)>();
  foreach(var (res,mod) in rows){ int i=0,j=0; var m=mod; while(m%2==0){m/=2;i++;} while(m%3==0){m/=3;j++;} all.Add((i,(long)(res%P2(i)),j,j==0?0:res%P3(j))); }
  int clash=0;
  foreach(var h in hits){
   long mod=1L<<h.L;
   if((h.r-103)%(1L<<Math.Min(13,h.L))==0) clash++;
   foreach(var ru in all) if(ru.j==0 && (h.r-ru.bres)%(1L<<Math.Min(ru.i,h.L))==0) clash++;
  }
  Console.WriteLine($"overlaps with parent 103 mod 8192 or pure binary rules: {clash}"); Chk.A(clash==0,"disjointness");
  // depth-22 descendants: (b, N_b, X_b)
  Func<long,F> q=r11=>{ if(memo.TryGetValue((r11,0),out var v)) return v; act=all.Where(ru=>ru.j>0 && (r11-ru.bres)%(1L<<Math.Min(ru.i,11))==0).Select(ru=>(ru.tres,ru.j)).ToList(); v=Unc(0,0); memo[(r11,0)]=v; return v; };
  Chk.A(all.Where(ru=>ru.j>0).All(ru=>ru.i<=11),"mixed precision <=11");
  var N=new Dictionary<int,long>(); var X=new Dictionary<int,F>();
  foreach(var h in hits){
   var stack=new Stack<(int len,int word,int a)>(); stack.Push((h.L,h.word,h.a));
   while(stack.Count>0){
    var (len,word,a)=stack.Pop();
    if(len==LM){
     long c=0; int cnt=0; for(int i=0;i<LM;i++) if(((word>>i)&1)==1){ c=3*c+(1L<<i); cnt++; }
     long mod=1L<<LM; long inv=1; for(int it=0;it<6;it++) inv=(long)((BigInteger)inv*(2-(BigInteger)p3[cnt]*inv)%mod);
     long r=(long)(((-(BigInteger)c*inv)%mod+mod)%mod);
     N[a]=N.GetValueOrDefault(a)+1; X[a]=(X.ContainsKey(a)?X[a]:(F)0)+q(r%2048); continue;
    }
    for(int bit=0;bit<2;bit++){ int na=a+bit; if(p3[na]>(1L<<(len+1))) stack.Push((len+1,word|(bit<<len),na)); }
   }
  }
  foreach(var b in N.Keys.OrderBy(x=>x)) Console.WriteLine($"b={b}: N={N[b]}, X={X[b]}");
  Chk.A(N.Count==3&&N[14]==114&&N[15]==154&&N[16]==50&&X[14]==Q(95532010,1594323)&&X[15]==Q(386890838,4782969)&&X[16]==Q(125959000,4782969),"(b,N,X) table");
  // population P_b
  var pop=new long[LM+1]; for(int w=0;w<(1<<LM);w++) if(okPrev[w]) pop[aPrev[w]]++;
  var Pb=Enumerable.Range(14,9).Select(b=>pop[b]).ToArray();
  Console.WriteLine("P_14..22: "+string.Join(",",Pb));
  Chk.A(Pb.SequenceEqual(new long[]{14250,27093,20091,10086,3631,945,170,20,1}),"population");
  // all-depth bound
  F u=Q(524684466700,1000000000000);
  Func<int,int,F> K=(a,b)=>F.Max(Q(1,BigInteger.Pow(8,b-a)),Q(2*(P3(a)-P2(22)),P3(b+1)-P2(23)));
  F J=0; for(int b=14;b<=22;b++) J+= b<=16 ? (F)pop[b] : (F)pop[b]/K(16,b);
  F s=0; foreach(var b in N.Keys){ F term=X[b]-u*(F)N[b]; Chk.A(term>0,"X-uN>0"); s+=term*(b<16?K(b,16):(F)1); }
  F bound=s/J;
  var claimed=F.Of("280301305395304073547678267838709/572063529264358394534806260000000000000");
  Console.WriteLine($"(V-uE)/D >= {bound.ToDouble():E12}; stated fraction {claimed.ToDouble():E12}; stated <= mine: {claimed<=bound}; u - stated = {(u-claimed).ToDouble():F12}");
  Chk.A(claimed<=bound,"residual fraction"); Chk.A(u-claimed<Q(524683976718,1000000000000),"0.524683976718");
  Console.WriteLine($"checks passed {Chk.pass}, failed {Chk.fail}");
 }
 static int ValV3(long d){ int v=0; while(d%3==0){d/=3;v++;} return v; }
}
