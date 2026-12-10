using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

// Independent check of the seven-even inverse-prefix transfer and the all-length carry claims.
// args[0] = direct9.bin
class P {
 static BigInteger P2(int k)=>BigInteger.One<<k;
 static BigInteger P3(int k)=>BigInteger.Pow(3,k);
 static F Q(BigInteger a,BigInteger b)=>new F(a,b);
 static readonly UInt128 M=(UInt128)1<<41;
 static readonly long[] p3=Enumerable.Range(0,39).Select(i=>(long)Math.Round(Math.Pow(3,i))).ToArray();
 static UInt128[] u3=Make(); static UInt128[] Make(){ var a=new UInt128[60]; a[0]=1; for(int i=1;i<60;i++)a[i]=a[i-1]*3; return a; }
 static int Lab(byte[] c,long i)=>(i&1)==0? c[i>>1]&15 : c[i>>1]>>4;
 static Dictionary<(int h,int d),Dictionary<long,List<long>>> tails=new();
 static Dictionary<long,List<long>> Tails(int h,int d){
  if(tails.TryGetValue((h,d),out var t)) return t;
  t=new(); long mod=p3[d];
  void Go(int len,int k,long A){ if(len==h){ if(k==d){ long key=A%mod; if(!t.TryGetValue(key,out var l)) t[key]=l=new(); l.Add(A);} return; }
   if(len-k < h-d) Go(len+1,k,2*A); if(k<d) Go(len+1,k+1,2*A+p3[k]); }
  Go(0,0,0); tails[(h,d)]=t; return t;
 }
 static List<int> Word(long n,int L){ var w=new List<int>(); UInt128 x=(UInt128)n; for(int i=0;i<L;i++){ int b=(int)(x&1); w.Add(b); x=b==1?(3*x+1)/2:x/2; } return w; }

 static void Main(string[] args){
  var cls=File.ReadAllBytes(args[0]);
  // ---- A. completion census over the minimum-seven roster
  long roster=0; var rosterBy=new SortedDictionary<int,long>(); var srcBy=new SortedDictionary<int,long>(); var wordsBy=new SortedDictionary<int,long>(); var bBy=new SortedDictionary<int,HashSet<int>>();
  long sources=0,words=0,notSmaller=0,badReplay=0,only6=0,tri=0,other=0,multiB=0;
  var pairs=new List<(long r,long m)>();
  for(long i=0;i<(1L<<28);i++){
   if(Lab(cls,i)!=7) continue; roster++;
   long r=103+8192*i; UInt128 x=(UInt128)r; int a=0; for(int j=0;j<41;j++){ if((x&1)==1){a++; x=(3*x+1)/2;} else x/=2; }
   rosterBy[a]=rosterBy.GetValueOrDefault(a)+1;
   var found=new List<long>(); var bs=new HashSet<int>();
   void Dfs(UInt128 z,int b,int e){
    if(z>0 && z<(UInt128)r && (((UInt128)1<<(b+e))*u3[a-b])<M){
     // first strict prefix on this branch
     if(e==7){
      int d=a-b, f=41-a-7; if(f<0) return; int h=d+f; long mod=p3[d];
      var t=Tails(h,d); BigInteger big=(BigInteger)z<<h; long key=(long)(big%mod);
      if(t.TryGetValue(key,out var list)) foreach(var A in list){ long m=(long)((big-A)/mod); if(m>0){ found.Add(m); bs.Add(b); } }
     } else { Chk.A(false,"qualifying prefix below seven"); }
     return;
    }
    if(e<7) Dfs(2*z,b,e+1);
    if(b<a && z%3==2) Dfs((2*z-1)/3,b+1,e);
   }
   Dfs(x,0,0);
   if(found.Count==0) continue;
   sources++; words+=found.Count; srcBy[a]=srcBy.GetValueOrDefault(a)+1; wordsBy[a]=wordsBy.GetValueOrDefault(a)+found.Count;
   if(!bBy.ContainsKey(a)) bBy[a]=new(); foreach(var bb in bs) bBy[a].Add(bb); if(bs.Count>1) multiB++;
   var disp=new SortedSet<long>();
   foreach(var m in found){
    if(m>=r) notSmaller++;
    UInt128 y=(UInt128)m; int am=0; for(int j=0;j<41;j++){ if((y&1)==1){am++; y=(3*y+1)/2;} else y/=2; }
    if(y!=x||am!=a) badReplay++;
    disp.Add(r-m); pairs.Add((r,m));
   }
   if(disp.SetEquals(new long[]{6})) only6++; else if(disp.SetEquals(new long[]{14,16,17})) tri++; else other++;
  }
  Console.WriteLine($"roster {roster}; successful sources {sources} (claimed 2202); words {words} (claimed 6106); not below source {notSmaller}; replay failures {badReplay}");
  Console.WriteLine("by a: "+string.Join("  ",rosterBy.Keys.Select(a=>$"a={a}: roster {rosterBy[a]}, sources {srcBy.GetValueOrDefault(a)}, words {wordsBy.GetValueOrDefault(a)}, b {(bBy.ContainsKey(a)?string.Join(",",bBy[a]):"-")}")));
  Console.WriteLine($"displacement sets: only 6: {only6}; exactly 14,16,17: {tri}; other: {other}; sources with two b values: {multiB}");
  Chk.A(roster==522978&&sources==2202&&words==6106&&notSmaller==0&&badReplay==0&&only6==250&&tri==1952&&other==0,"completion census");
  // ---- B. cancellation of the shared terminal word
  var cyl=new Dictionary<(int L,long r0),HashSet<long>>();
  foreach(var (r,m) in pairs){
   var wr=Word(r,41); var wm=Word(m,41); int k=0; while(k<41&&wr[40-k]==wm[40-k]) k++; int L=41-k; long r0=r&((1L<<L)-1);
   if(!(r0>r-m)) Chk.A(false,"positivity threshold");
   if(!cyl.TryGetValue((L,r0),out var s)) cyl[(L,r0)]=s=new(); s.Add(r-m);
  }
  var byL=cyl.Keys.GroupBy(k=>k.L).OrderBy(g=>g.Key).ToDictionary(g=>g.Key,g=>g.Count());
  Console.WriteLine($"reduced cylinders {cyl.Count} (claimed 730): "+string.Join(" ",byL.Select(k=>k.Key+":"+k.Value)));
  Chk.A(cyl.Count==730 && string.Join(",",Enumerable.Range(31,11).Select(L=>byL.GetValueOrDefault(L)))=="1,3,5,18,28,38,81,113,128,193,122","cylinder distribution");
  int nested=0; foreach(var (L,r0) in cyl.Keys) for(int L2=31;L2<L;L2++) if(cyl.ContainsKey((L2,r0&((1L<<L2)-1)))) nested++;
  Chk.A(nested==0&&cyl.Keys.All(k=>(k.r0-103)%8192==0),"prefix-disjoint in parent");
  // refinements to depth 41
  var lifts=new HashSet<long>(); foreach(var (L,r0) in cyl.Keys) for(long t=0;t<(1L<<(41-L));t++) lifts.Add(r0+(t<<L));
  var lab=new SortedDictionary<int,long>(); long outside=0,cross=0,surv=0,revExcl=0; var survA=new SortedDictionary<int,long>(); var survivors=new List<long>();
  foreach(var r in lifts){
   long i=(r-103)/8192; int l=Lab(cls,i);
   if(l!=15){ lab[l]=lab.GetValueOrDefault(l)+1; continue; }
   outside++; UInt128 x=(UInt128)r; int a=0; bool crossed=false, one=false;
   for(int j=1;j<=41;j++){ if((x&1)==1){a++; x=(3*x+1)/2;} else x/=2; if(u3[a]<((UInt128)1<<j)) crossed=true; if(x%3==2){ var m=(2*x-1)/3; if(m<(UInt128)r && 2*u3[a]<3*((UInt128)1<<j)) one=true; } }
   if(crossed) cross++; else { surv++; survA[a]=survA.GetValueOrDefault(a)+1; if(one) revExcl++; survivors.Add(r); }
  }
  Console.WriteLine($"refinements {lifts.Count} (claimed 12372); certified labels "+string.Join(" ",lab.Select(k=>k.Key+":"+k.Value))+$"; outside U41 {outside} (crossing {cross}, surviving {surv}: "+string.Join(",",survA.Select(k=>k.Key+":"+k.Value))+$"; with one-step reverse exclusion {revExcl})");
  Chk.A(lifts.Count==12372&&outside==6533&&cross==5712&&surv==821&&revExcl==821&&survA.GetValueOrDefault(26)==655&&survA.GetValueOrDefault(27)==150&&survA.GetValueOrDefault(28)==16,"refinement partition");
  Chk.A(string.Join(",",Enumerable.Range(1,8).Select(l=>lab.GetValueOrDefault(l)))=="149,126,12,137,758,1889,2202,566"&&lab.Keys.All(l=>l>=1&&l<=8),"certified label counts");
  // ---- D. beta for the 821 masks
  Dictionary<(int a,int s),BigInteger> Pop(int depth){
   var S=new Dictionary<(int,int),BigInteger>{{(0,1),1}};
   for(int d=1;d<=depth;d++){ var T=new Dictionary<(int,int),BigInteger>(); foreach(var kv in S) for(int bit=0;bit<2;bit++){ int a=kv.Key.Item1+bit, s=kv.Key.Item2; if(P3(a)<=P2(d)) continue;
       int ns; if(s==0) ns=3; else if(s==3) ns=3; else if(s==2){ if(bit==0) continue; ns=3; } else ns= bit==1?1:2; if(d==1) ns = bit==1?1:3;
       T[(a,ns)]=T.GetValueOrDefault((a,ns))+kv.Value; } S=T; }
   return S;
  }
  var P41=new Dictionary<int,BigInteger>(); foreach(var kv in Pop(41)) P41[kv.Key.a]=P41.GetValueOrDefault(kv.Key.a)+kv.Value;
  BigInteger total41=0; foreach(var v in P41.Values) total41+=v;
  Func<int,int,int,F> K=(a,b,depth)=> a>=b? (F)1 : F.Max(Q(1,BigInteger.Pow(8,b-a)),Q(2*(P3(a)-P2(depth)),P3(b+1)-P2(depth+1)));
  F J=0; foreach(var kv in P41) J+= kv.Key<=27? (F)kv.Value : (F)kv.Value/K(27,kv.Key,41);
  F W=(F)655*K(26,27,41)+150+16; F beta=W/J; F u=Q(524683976718,1000000000000), Qt=Q(2519180,4782969);
  Console.WriteLine($"depth-41 envelope total {total41} (claimed 10603841581); W={W}; beta equals stated: {beta==F.Of("10760896696969605/18813788658454361558387936")}");
  Chk.A(total41==10603841581&&W==Q(1983,8)&&beta==F.Of("10760896696969605/18813788658454361558387936"),"beta");
  Chk.A(u-(Qt-u)*beta<Q(524683976717,1000000000000)&&Q(821,23772200960)>beta,"821 bound");
  // ---- E. infinite family
  int famBad=0;
  for(int j=10;j<=200;j++){
   var w=Enumerable.Repeat(1,j).Concat(new[]{0,1,0,0,0,0,0,1}).ToList(); int L=j+8;
   BigInteger C=0; int a=0; for(int i=0;i<L;i++) if(w[i]==1){ C=3*C+P2(i); a++; }
   BigInteger mod=P2(L); BigInteger inv=1; for(int it=0;it<12;it++) inv=((inv*(2-P3(a)*inv))%mod+mod)%mod; var n=((-C*inv)%mod+mod)%mod;
   BigInteger x=n; int ac=0; for(int i=0;i<L;i++){ int b=x.IsEven?0:1; if(b!=w[i]) famBad++; x=b==1?(3*x+1)/2:x/2; ac+=b; if(P3(ac)<=P2(i+1)) famBad++; }
   foreach(int d in new[]{1,2,3}){ var y=n-d; int ay=0; for(int i=0;i<L;i++){ int b=y.IsEven?0:1; y=b==1?(3*y+1)/2:y/2; ay+=b; } if(y!=x||ay!=a||n-d<=0) famBad++; }
  }
  Console.WriteLine($"family j=10..200: defects {famBad}"); Chk.A(famBad==0,"family");
  var P27=new Dictionary<int,BigInteger>(); foreach(var kv in Pop(27)) P27[kv.Key.a]=P27.GetValueOrDefault(kv.Key.a)+kv.Value;
  Console.WriteLine("depth-27 envelope b=18..27: "+string.Join(",",Enumerable.Range(18,10).Select(b=>P27.GetValueOrDefault(b))));
  var E=new Dictionary<int,int>();
  for(int j=15;j<=19;j++){ var st=new List<int>{j+2}; for(int d=j+9;d<=27;d++){ var nx=new List<int>(); foreach(var a in st) for(int bit=0;bit<2;bit++) if(P3(a+bit)>P2(d)) nx.Add(a+bit); st=nx; } foreach(var a in st) E[a]=E.GetValueOrDefault(a)+1; }
  Console.WriteLine("family extensions at 27: "+string.Join(" ",E.OrderBy(k=>k.Key).Select(k=>k.Key+":"+k.Value)));
  F num=0; foreach(var kv in E) num+=(F)kv.Value*K(kv.Key,20,27); F den=0; foreach(var kv in P27) den+= kv.Key<=20? (F)kv.Value : (F)kv.Value/K(20,kv.Key,27);
  F cc=num/den; var cs=F.Of("589956751523797734435/109260968913363125087668153");
  Console.WriteLine($"c equals stated: {cc==cs}"); Chk.A(cc==cs,"c");
  Chk.A(u-(Qt-u)*cc<Q(524683965844,1000000000000),"family bound");
  F z=beta+cs; var joint=u-(Qt-u)*z/((F)1-z);
  var S=(F)0; for(int s=5;s<=46;s++){ int r=2; while(!(P3(r+s)>P2(r+2*s+1))) r++; S+=Q(1,P3(r+s)); }
  Chk.A(joint<Q(524683965843,1000000000000),"joint bound");
  Chk.A(S==F.Of("3442126137756879465367893417111436/443426488243037769948249630619149892803")&&(F)2*S/Q(524683965843,1000000000000)>Q(2958948129282,100000000000000000),"gain");
  // ---- F. carry graph
  foreach(var filtered in new[]{0,1,2}){
   var line=new List<string>();
   for(int e=1;e<=8;e++){
    int Be=0; if(filtered>0){ while(!(P3(Be)>P2(Be+e))) Be++; }
    var ds=new List<int>();
    for(int d=1;d<=(1<<e)-1;d++){
     var seen=new HashSet<(int,int,int,int)>(); var stack=new Stack<(int,int,int,int)>(); stack.Push((0,0,d,0)); bool hit=false;
     while(stack.Count>0&&!hit){
      var (i,j,r,b)=stack.Pop();
      for(int I=i;I<=e&&!hit;I++){
       if(filtered>0){ if(b+I>0 && !(P3Small(b)>(1L<<Math.Min(62,b+I)))) continue; if(filtered==2&&i==0&&I>=2) continue; }
       for(int Jj=j;Jj<=e;Jj++){
        int c=((1<<Jj)-(1<<j))-((1<<I)-(1<<i)); int t=3*(r-c); if((t&1)!=0) continue; int R=t/2;
        if(R< -((1<<e)-(1<<I)) || R>(1<<e)-(1<<Jj)) continue;
        if(I==e&&Jj==e&&R==0){ hit=true; break; }
        int nb= filtered>0? Math.Min(b+1,Be) : 0;
        if(seen.Add((I,Jj,R,nb))) stack.Push((I,Jj,R,nb));
       }
      }
     }
     if(hit) ds.Add(d);
    }
    int V3(int n){int v=0; while(n%3==0){n/=3;v++;} return v;}
    if(filtered==0) line.Add($"e={e}: #{ds.Count} max {(ds.Count>0?ds.Max():0)} v3 {(ds.Count>0?ds.Max(V3):0)}");
    else line.Add($"e={e}: {{{string.Join(",",ds)}}}");
    if(filtered==0&&e==7){ var exp=Enumerable.Range(1,47).Concat(new[]{49,50,51,54,55,57,65,66,67,68,69,70,89}).ToList(); Chk.A(ds.SequenceEqual(exp),"seven-even set"); }
    if(filtered==0) Chk.A(ds.Count==new[]{0,0,1,2,5,11,28,60,129}[e] && (ds.Count==0||ds.Max()==new[]{0,0,1,2,5,17,35,89,203}[e]),"unfiltered counts e="+e);
    if(filtered==1){ string want = e==1?"": e<=5?"1": e==6?"1,2,3":"1,2,3,4,5,6,7"; Chk.A(string.Join(",",ds)==want,"survival e="+e); }
    if(filtered==2){ string want = e<=5?"": e==6?"1,2,3": e==7?"1,2,3,4,6":"1,2,3,4,5,6"; Chk.A(string.Join(",",ds)==want,"survival no C08 e="+e); }
   }
   Console.WriteLine((filtered==0?"unfiltered: ":filtered==1?"survival: ":"survival, no C08: ")+string.Join("; ",line));
  }
  // sharp lift examples
  foreach(var (n,m,end,k) in new[]{(3471L,3463L,206L,0),(51231L,51215L,5129L,0)}){
   long x=n,y=m; int ax=0,ay=0,t=0; bool ok=false; while(t<200){ if((x&1)==1){x=(3*x+1)/2;ax++;} else x/=2; if((y&1)==1){y=(3*y+1)/2;ay++;} else y/=2; t++; if(x==end&&y==end&&ax==ay){ok=true;break;} }
   Console.WriteLine($"example n={n}, m={m}: meet at {end} with equal odd counts: {ok} (time {t}, odd {ax})"); Chk.A(ok,"lift example");
  }
  Console.WriteLine($"checks passed {Chk.pass}, failed {Chk.fail}");
 }
 static long P3Small(int b){ long v=1; for(int i=0;i<b&&i<39;i++) v*=3; return v; }
}
