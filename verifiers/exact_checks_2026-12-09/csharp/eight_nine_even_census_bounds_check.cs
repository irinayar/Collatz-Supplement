using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;

// Independent check of the eight- and nine-even censuses, marginals and uniform parent-share bounds.
// args: dir with direct7.bin (labels 0..7 minimal budget, 8 unresolved, 9 excluded); dir with direct9.bin and direct9.sorted; certificates dir for e<=6; seven sorted dir.
class P {
 static readonly UInt128 M=(UInt128)1<<41;
 static readonly UInt128[] p3=Make();
 static UInt128[] Make(){ var a=new UInt128[60]; a[0]=1; for(int i=1;i<60;i++)a[i]=a[i-1]*3; return a; }
 static void Fwd(ulong r,out UInt128 x,out int a){ x=r;a=0; for(int j=1;j<=41;j++){ if((x&1)==1){a++; x=(3*x+1)/2;} else x/=2; } }
 // minimal even budget <= E satisfying (C), or E+1; optionally require gaps
 class S { public int best,E,A; public ulong R; public UInt128 minSlope; public ulong minGap; public bool gapFound; public int target; }
 static void Dfs(S s,UInt128 z,int b,int e){
  if(e<s.best){ UInt128 Q=((UInt128)1<<(b+e))*p3[s.A-b]; if(z<s.R && z>0 && Q<M) s.best=e; }
  if(e<s.E && e+1<s.best) Dfs(s,2*z,b,e+1);
  if(b<s.A && z%3==2) Dfs(s,(2*z-1)/3,b+1,e);
 }
 // does a witness with exactly 'target' evens and gaps at least (minGap,minSlope) exist?
 static void Gap(S s,UInt128 z,int b,int e){
  if(s.gapFound) return;
  if(e==s.target && z<s.R && z>0){ UInt128 Q=((UInt128)1<<(b+e))*p3[s.A-b]; if(Q<M && s.R-(ulong)z>=s.minGap && M-Q>=s.minSlope){ s.gapFound=true; return; } }
  if(e<s.target) Gap(s,2*z,b,e+1);
  if(b<s.A && z%3==2) Gap(s,(2*z-1)/3,b+1,e);
 }
 static int Lab(byte[] c,long i)=>(i&1)==0? c[i>>1]&15 : c[i>>1]>>4;

 static void Main(string[] args){
  var old=File.ReadAllBytes(Path.Combine(args[0],"direct7.bin"));
  var neu=File.ReadAllBytes(Path.Combine(args[1],"direct9.bin"));
  var cnt=new long[16]; var trans=new Dictionary<(int,int),long>();
  for(long i=0;i<(1L<<28);i++){ int o=Lab(old,i), n=Lab(neu,i); cnt[n]++; if(o!=n){ var k=(o,n); trans[k]=trans.GetValueOrDefault(k)+1; } }
  Console.WriteLine("labels: "+string.Join(" ",Enumerable.Range(0,16).Where(l=>cnt[l]>0).Select(l=>l+":"+cnt[l])));
  Console.WriteLine("changed old->new: "+string.Join(" ",trans.OrderBy(k=>k.Key).Select(k=>$"{k.Key.Item1}->{k.Key.Item2}:{k.Value}")));
  int unres=10;
  // every label-8 and label-9 mask: minimal budget by full-tree search
  var idx8=new List<long>(); var idx9=new List<long>(); var sample=new List<long>(); long u=0;
  for(long i=0;i<(1L<<28);i++){ int n=Lab(neu,i); if(n==8) idx8.Add(i); else if(n==9) idx9.Add(i); else if(n==unres){ if(u%400==0) sample.Add(i); u++; } }
  var J8=new long[64]; var J9=new long[64]; long bad8=0,bad9=0,badS=0,gap8=0;
  object lk=new object();
  void Check(List<long> list,int e,long[] J){
   Parallel.ForEach(list,new ParallelOptions{MaxDegreeOfParallelism=4},i=>{
    ulong r=103UL+8192UL*(ulong)i; Fwd(r,out var x,out int a);
    var s=new S{best=10,E=9,A=a,R=r}; Dfs(s,x,0,0);
    bool ok=s.best==e;
    bool g=true;
    if(e==8){ var t=new S{A=a,R=r,target=8,minGap=410312,minSlope=217667600384}; Gap(t,x,0,0); g=t.gapFound; }
    lock(lk){ if(!ok){ if(e==8)bad8++; else bad9++; } J[a]++; if(!g) gap8++; }
   });
  }
  Check(idx8,8,J8); Check(idx9,9,J9);
  Parallel.ForEach(sample,new ParallelOptions{MaxDegreeOfParallelism=4},i=>{ ulong r=103UL+8192UL*(ulong)i; Fwd(r,out var x,out int a); var s=new S{best=10,E=9,A=a,R=r}; Dfs(s,x,0,0); if(s.best<=9) lock(lk) badS++; });
  Console.WriteLine($"label 8: {idx8.Count} masks, minimal budget != 8: {bad8}; without a witness meeting the stated gaps: {gap8}");
  Console.WriteLine($"label 9: {idx9.Count} masks, minimal budget != 9: {bad9}");
  Console.WriteLine($"unresolved {u}; sampled {sample.Count}; with a certificate e<=9: {badS}");
  Console.WriteLine("strata e=8: "+string.Join(" ",Enumerable.Range(0,64).Where(a=>J8[a]>0).Select(a=>a+":"+J8[a])));
  Console.WriteLine("strata e=9: "+string.Join(" ",Enumerable.Range(0,64).Where(a=>J9[a]>0).Select(a=>a+":"+J9[a])));
  // nine-even retained rows: validity and minimal gaps
  long rows=0,badRow=0; ulong minR=ulong.MaxValue; UInt128 minS=UInt128.MaxValue;
  foreach(var f in File.ReadLines(Path.Combine(args[1],"direct9.sorted")).Skip(1).Select(l=>l.Split(','))){
   ulong r=ulong.Parse(f[0]),xr=ulong.Parse(f[1]); int a=int.Parse(f[2]),e=int.Parse(f[3]),b=int.Parse(f[4]); ulong wb=ulong.Parse(f[5]),org=ulong.Parse(f[6]); rows++;
   Fwd(r,out var x,out int aa); UInt128 z=x; int bo=0,ee=0; bool ok=x==xr&&aa==a&&e==9;
   for(int k=0;k<b+e&&ok;k++){ if(((wb>>k)&1)==1){ if(z%3!=2) ok=false; else { z=(2*z-1)/3; bo++; } } else { z*=2; ee++; } }
   UInt128 Q=((UInt128)1<<(b+e))*p3[a-b];
   if(!(ok&&bo==b&&ee==e&&z==org&&z>0&&z<r&&b<=a&&Q<M)){ badRow++; continue; }
   if(r-org<minR) minR=r-org; if(M-Q<minS) minS=M-Q;
  }
  Console.WriteLine($"nine-even rows {rows}; invalid {badRow}; min(n-m) {minR} (claimed 1084360); min(2^41-Q) {minS}");
  // marginals and uniform bounds
  BigInteger P2(int k)=>BigInteger.One<<k; BigInteger P3(int k)=>BigInteger.Pow(3,k);
  bool Alive(int a,int j)=>P3(a)>P2(j);
  Dictionary<int,BigInteger> Step(Dictionary<int,BigInteger> S0,int j){ var T=new Dictionary<int,BigInteger>(); foreach(var kv in S0) for(int bt=0;bt<2;bt++){ int a=kv.Key+bt; if(!Alive(a,j)) continue; T[a]=T.GetValueOrDefault(a)+kv.Value; } return T; }
  BigInteger Sum(Dictionary<int,BigInteger> S0){ BigInteger t=0; foreach(var v in S0.Values)t+=v; return t; }
  // parent words B_t from depth 27
  var base27=new Dictionary<int,BigInteger>();
  for(ulong r=103;r<(1UL<<27);r+=8192){ UInt128 x=r; int a=0; bool ex=false; for(int j=1;j<=27;j++){ if((x&1)==1){a++; x=(3*x+1)/2;} else x/=2; UInt128 pw=(UInt128)1<<j; if(p3[a]<pw){ex=true;break;} if(x%3==2){ UInt128 m=(2*x-1)/3; if(m<r&&2*p3[a]<3*pw){ex=true;break;} } } if(!ex) base27[a]=base27.GetValueOrDefault(a)+1; }
  var B=new Dictionary<int,Dictionary<int,BigInteger>>(); B[27]=base27; for(int j=28;j<=100;j++) B[j]=Step(B[j-1],j);
  var mask7=new long[64];
  foreach(var f in File.ReadLines(Path.Combine(args[2],"certificates.csv")).Skip(1).Select(l=>l.Split(','))) mask7[int.Parse(f[2])]++;
  foreach(var f in File.ReadLines(Path.Combine(args[3],"direct7.sorted")).Skip(1).Select(l=>l.Split(','))) mask7[int.Parse(f[2])]++;
  Dictionary<int,Dictionary<int,BigInteger>> Prop(long[] m){ var D=new Dictionary<int,Dictionary<int,BigInteger>>(); var s=new Dictionary<int,BigInteger>(); for(int a=0;a<64;a++) if(m[a]>0) s[a]=m[a]; D[41]=s; for(int j=42;j<=100;j++) D[j]=Step(D[j-1],j); return D; }
  var W7=Prop(mask7); var E8=Prop(J8); var E9=Prop(J9);
  var mask8=Enumerable.Range(0,64).Select(a=>mask7[a]+J8[a]).ToArray(); var mask9=Enumerable.Range(0,64).Select(a=>mask8[a]+J9[a]).ToArray();
  var W8=Prop(mask8); var W9=Prop(mask9);
  Console.WriteLine($"delta8(100) {Sum(E8[100])} ; delta9(100) {Sum(E9[100])}");
  var H=new Dictionary<int,(BigInteger n,BigInteger d)>(); int D0=53,K=128;
  for(int a=34;a<=52;a++){ var act=new Dictionary<int,BigInteger>{{0,1}}; BigInteger good=0;
   for(int l=1;l<=K;l++){ var nx=new Dictionary<int,BigInteger>(); foreach(var kv in act) for(int v=kv.Key;v<=kv.Key+1;v++){ if(!Alive(a+v,D0+l)) continue; if(P3(v)>=3*P2(l)) good+=kv.Value<<(K-l); else nx[v]=nx.GetValueOrDefault(v)+kv.Value; } act=nx; }
   BigInteger den=P3(a+2)*P2(K)-P2(D0+K+1), tail=0; foreach(var kv in act) tail+=kv.Value*2*(P3(a+kv.Key)-P2(D0+K));
   var hn=good*den+tail; var hd=P2(K)*den; if(hn*8<hd){hn=1;hd=8;} H[a]=(hn,hd); }
  void Cert(Dictionary<int,BigInteger> num,Dictionary<int,BigInteger> dn,string lb,string name){
   var parts=lb.Split('.'); var l=new F(BigInteger.Parse(parts[1]),BigInteger.Pow(10,parts[1].Length));
   F R=0; for(int a=53;a>=34;a--){ F c=(F)num.GetValueOrDefault(a)-l*(F)dn.GetValueOrDefault(a); if(a==53) R=c; else { var alt=R/new F(H[a].n,H[a].d); R=c+(R<alt?R:alt); } }
   F mx=0; foreach(var a in dn.Keys) if(dn[a]>0){ var q=new F(num.GetValueOrDefault(a),dn[a]); if(q>mx) mx=q; }
   Chk.A(R>0,name); Console.WriteLine($"{name} > {lb}: certified {R>0}; max statewise {mx}");
  }
  var Pm=B[53];
  Dictionary<int,BigInteger> Minus(Dictionary<int,BigInteger> a,Dictionary<int,BigInteger> b)=>a.ToDictionary(k=>k.Key,k=>k.Value-b.GetValueOrDefault(k.Key));
  Cert(E8[53],Pm,"0.006368028735","d8/B");
  Cert(E8[53],Minus(Pm,W7[53]),"0.007661842708","d8/(B-w7)");
  Cert(W8[53],Pm,"0.175232624715","w8/B");
  Cert(E9[53],Pm,"0.001505344477","d9/B");
  Cert(E9[53],Minus(Pm,W8[53]),"0.001825174616","d9/(B-w8)");
  Cert(W9[53],Pm,"0.176737969192","w9/B");
  F Mass(Dictionary<int,Dictionary<int,BigInteger>> Mm,int t)=> t>=41? new F(Sum(Mm[t]),P2(t)) : new F(Sum(Mm[41]),P2(41));
  foreach(var (num,sub,lb,from,name) in new[]{ (E8,(Dictionary<int,Dictionary<int,BigInteger>>)null,"0.006368028735",27,"d8/B"),(E8,W7,"0.007661842708",27,"d8/(B-w7)"),(W8,null,"0.175232624715",41,"w8/B"),(E9,null,"0.001505344477",27,"d9/B"),(E9,W8,"0.001825174616",27,"d9/(B-w8)"),(W9,null,"0.176737969192",41,"w9/B")}){
   var parts=lb.Split('.'); var l=new F(BigInteger.Parse(parts[1]),BigInteger.Pow(10,parts[1].Length)); bool ok=true;
   for(int t=from;t<=52;t++){ F den=new F(Sum(B[t]),P2(t)); if(sub!=null) den=den-Mass(sub,t); if(!(Mass(num,t)/den>l)) ok=false; }
   Chk.A(ok,"early "+name); Console.WriteLine($"{name} > {lb} for t={from}..52: {ok}");
  }
  Chk.A(bad8==0&&bad9==0&&badS==0&&gap8==0&&badRow==0,"census");
  Console.WriteLine($"checks passed {Chk.pass}, failed {Chk.fail}");
 }
}
