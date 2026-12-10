using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;
using System.Text.Json;

// Independent replay of the signed-transport bounds: martingale (no local masks), after masks through budget 8 and 9.
// The depth-53 census is rebuilt from the 119 ledger triples and the 181 projection cylinders, not read from the packet.
// args: ledger.csv projected181.csv certificates_e0to6.csv direct7.sorted martingale.json direct8.json direct9.json
class P {
 static BigInteger P2(int k)=>BigInteger.One<<k;
 static readonly BigInteger[] p3=Enumerable.Range(0,1200).Select(i=>BigInteger.Pow(3,i)).ToArray();
 static F Q(BigInteger a,BigInteger b)=>new F(a,b);
 static List<(BigInteger res,int j)> act;
 static F Unc(BigInteger pre,int d){
  bool deeper=false;
  foreach(var (res,j) in act){ if(j<=d){ if(pre%p3[j]==res) return new F(0,1); } else if(res%p3[d]==pre) deeper=true; }
  if(!deeper) return new F(1,1);
  F s=0; for(int c=0;c<3;c++) s+=Unc(pre+c*p3[d],d+1); return s/(F)3;
 }
 static readonly BigInteger L=10460353203;
 struct V3 { public BigInteger N,V,P; }
 static void Add(Dictionary<(int a,int s),V3> T,(int,int) k,V3 v,int sign=1){ T.TryGetValue(k,out var o); o.N+=sign*v.N; o.V+=sign*v.V; o.P+=sign*v.P; T[k]=o; }
 // next status: 1 all ones, 2 ones then one zero, 3 escaped; returns -1 if the word completes 1^j00
 static int Next(int s,int bit)=> s==3?3 : s==2?(bit==0?-1:3) : (bit==1?1:2);
 static Dictionary<(int,int),V3> Step(Dictionary<(int a,int s),V3> S,int d){
  var T=new Dictionary<(int,int),V3>();
  foreach(var kv in S) for(int bit=0;bit<2;bit++){ int a=kv.Key.a+bit; if(p3[a]<P2(d)) continue; int s=Next(kv.Key.s,bit); if(s<0) continue; Add(T,(a,s),kv.Value); }
  return T;
 }
 static List<int> Bits(BigInteger r,int e){ var w=new List<int>(); var x=r; for(int i=0;i<e;i++){ int b=x.IsEven?0:1; w.Add(b); x=b==1?(3*x+1)/2:x/2; } return w; }
 // walk a parity word; returns (alive,a,status)
 static (bool,int,int) Walk(List<int> w){ int a=0,s=1; for(int i=0;i<w.Count;i++){ a+=w[i]; if(p3[a]<=P2(i+1)) return (false,a,s); s = i==0 ? (w[0]==1?1:3) : Next(s,w[i]); if(s<0) return (false,a,s); } return (true,a,s); }

 static void Main(string[] args){
  var rows=File.ReadAllLines(args[0]).Skip(1).Select(l=>l.Split(',')).Select(f=>(res:BigInteger.Parse(f[1]),mod:BigInteger.Parse(f[2]))).ToList();
  var mixed=new List<(int i,BigInteger bres,int j,BigInteger tres)>();
  foreach(var (res,mod) in rows){ int i=0,j=0; var m=mod; while(m%2==0){m/=2;i++;} while(m%3==0){m/=3;j++;} if(j>0) mixed.Add((i,res%P2(i),j,res%p3[j])); }
  Chk.A(mixed.Count==103&&mixed.All(r=>r.i<=11),"103 mixed rules");
  var cache=new Dictionary<long,BigInteger>();
  BigInteger QL(long r11){ if(cache.TryGetValue(r11,out var v)) return v; act=mixed.Where(r=>(r11-r.bres)%P2(r.i)==0).Select(r=>(r.tres,r.j)).ToList(); var u=Unc(0,0); var s=u*(F)L; Chk.A(s.D.IsOne,"L*q integral"); cache[r11]=s.n; return s.n; }
  var cyl=File.ReadAllLines(args[1]).Skip(1).Select(l=>l.Split(',')).Select(f=>(res:BigInteger.Parse(f[0]),e:int.Parse(f[1]))).ToList();
  var words=cyl.Select(c=>Bits(c.res,c.e)).ToList();
  const int B0=13;
  var shortCyl=words.Where(w=>w.Count<=B0).ToList();
  // residue mod 2^13 -> parity word
  var tag=new Dictionary<int,(bool parent,BigInteger ql,int a,int s)>();
  var S=new Dictionary<(int,int),V3>();
  for(int r=0;r<(1<<B0);r++){
   var w=Bits(r==0?(1<<B0):r,B0);
   var (alive,a,s)=Walk(w); if(!alive) continue;
   if(shortCyl.Any(c=>c.SequenceEqual(w.Take(c.Count)))) continue;
   var ql=QL(r%2048); bool par=r==103;
   tag[r]=(par,ql,a,s); Add(S,(a,s),new V3{N=1,V=ql,P=par?1:0});
  }
  for(int d=B0+1;d<=53;d++) S=Step(S,d);
  // remove the longer projection cylinders
  int removed=0;
  foreach(var c in cyl.Where(c=>c.e>B0)){
   var w=Bits(c.res,c.e); var (alive,a,s)=Walk(w.Take(Math.Min(c.e,53)).ToList()); if(!alive) continue;
   int r13=(int)(c.res%(1<<B0)); if(!tag.ContainsKey(r13)) continue;
   var t=tag[r13];
   var one=new Dictionary<(int,int),V3>{{(a,s),new V3{N=1,V=t.ql,P=t.parent?1:0}}};
   Chk.A(c.e<=53,"exponent<=53");
   for(int d=c.e+1;d<=53;d++) one=Step(one,d);
   foreach(var kv in one) Add(S,kv.Key,kv.Value,-1);
   removed++;
  }
  // local masks by budget and odd count at depth 41
  var mask=new Dictionary<int,long>[10]; for(int e=0;e<10;e++) mask[e]=new();
  foreach(var f in File.ReadLines(args[2]).Skip(1).Select(l=>l.Split(','))){ int e=int.Parse(f[3]),a=int.Parse(f[2]); mask[e][a]=mask[e].GetValueOrDefault(a)+1; }
  foreach(var f in File.ReadLines(args[3]).Skip(1).Select(l=>l.Split(','))){ int a=int.Parse(f[2]); mask[7][a]=mask[7].GetValueOrDefault(a)+1; }
  mask[8][26]=16874; mask[8][27]=205211; mask[8][28]=417656; mask[9][26]=54314; mask[9][27]=443381;
  var Qf=Q(2519180,4782969); var QLpar=(Qf*(F)L).n;
  Console.WriteLine($"depth-53 states {S.Count}; projection cylinders applied beyond depth 13: {removed}; all counts nonnegative {S.Values.All(v=>v.N>=0&&v.P>=0)}");

  void Run(string name,int maxBudget,JsonElement cert){
   var T=new Dictionary<(int,int),V3>(); foreach(var kv in S) T[kv.Key]=kv.Value;
   if(maxBudget>=0){
    var M=new Dictionary<(int,int),V3>(); for(int e=0;e<=maxBudget;e++) foreach(var kv in mask[e]) Add(M,(kv.Key,3),new V3{N=kv.Value,V=kv.Value*QLpar,P=kv.Value});
    for(int d=42;d<=53;d++) M=Step(M,d);
    foreach(var kv in M) Add(T,kv.Key,kv.Value,-1);
    Chk.A(T.Values.All(v=>v.N>=0&&v.P>=0&&v.V>=0),"nonnegative after removal");
   }
   var up=cert.GetProperty("certificates").GetProperty("upper"); var lo=cert.GetProperty("certificates").GetProperty("parent_lower");
   F Target(JsonElement c){ var t=c.GetProperty("target"); return t.ValueKind==JsonValueKind.String?F.Of(t.GetString()):Q(t.GetInt64(),1000000000000); }
   F u=Target(up), p=Target(lo);
   bool finiteOk=true; F qlast=0, plast=0;
   for(int d=53;d<=512;d++){
    if(d>53) T=Step(T,d);
    BigInteger n=0,v=0,pp=0; foreach(var kv in T){ int w=kv.Key.Item2==3?2:1; n+=w*kv.Value.N; v+=w*kv.Value.V; pp+=w*kv.Value.P; }
    qlast=Q(v,n*L); plast=Q(pp,n);
    if(!(qlast<u&&plast>p)) finiteOk=false;
   }
   Chk.A(finiteOk,name+" finite ratios 53..512");
   const int D=512,K=256;
   var thr=new int[D+K+2]; { int a=0; for(int d=0;d<thr.Length;d++){ while(p3[a]<P2(d)) a++; thr[d]=a; } }
   var kern=new Dictionary<(int,int),F>();
   F Hyb(int a,int b){
    if(kern.TryGetValue((a,b),out var got)) return got;
    var act2=new Dictionary<int,BigInteger>{{0,1}}; BigInteger good=0;
    for(int l=1;l<=K;l++){
     var nx=new Dictionary<int,BigInteger>(); int lo2=thr[D+l]-a, hi=thr[l]+b-a;
     foreach(var kv in act2) for(int vv=kv.Key;vv<=kv.Key+1;vv++){ if(vv<lo2) continue; if(vv>=hi) good+=kv.Value<<(K-l); else nx[vv]=nx.GetValueOrDefault(vv)+kv.Value; }
     act2=nx;
    }
    var den=p3[b+1]*P2(K)-P2(D+K+1); BigInteger tail=0; foreach(var kv in act2) tail+=kv.Value*2*(p3[a+kv.Key]-P2(D+K));
    var h=F.Max(Q(good*den+tail,P2(K)*den),Q(1,BigInteger.Pow(8,b-a))); kern[(a,b)]=h; return h;
   }
   bool direct = cert.TryGetProperty("unit",out _);
   var U=P2(768);
   foreach(var (label,z0,isParent,c) in new[]{("upper",u,false,up),("parent_lower",p,true,lo)}){
    var coef=new Dictionary<int,F>();
    foreach(var kv in T){
     var val=kv.Value; F z = isParent ? (F)val.P - z0*(F)val.N : z0*(F)val.N - Q(val.V,L);
     if(kv.Key.Item2!=3) z=F.Min(z,z/(F)2);
     if(direct) z=z*(F)(2*L*1000000000000);
     coef[kv.Key.Item1]=(coef.ContainsKey(kv.Key.Item1)?coef[kv.Key.Item1]:(F)0)+z;
    }
    var rem=new Dictionary<int,F>(coef); int flows=0; bool ok=true;
    foreach(var fl in c.GetProperty("flows").EnumerateArray()){
     int a=fl[0].GetInt32(), b=fl[1].GetInt32();
     F x=F.Of(fl[2].ValueKind==JsonValueKind.String?fl[2].GetString():fl[2].GetRawText());
     F h=a<b?Hyb(a,b):(F)1;
     F y;
     if(direct){ var hf=h.n*U/h.D; Chk.A(x.D.IsOne,"integer allocation"); y=(F)(x.n*hf/U); } else y=x*h;
     if(!(x>0&&coef.ContainsKey(a)&&coef.ContainsKey(b)&&coef[a]>0&&coef[b]<0)) ok=false;
     rem[a]-=x; rem[b]+=y; flows++;
    }
    bool nonneg=rem.Values.All(v2=>v2>=0), strict=rem.Values.Any(v2=>v2>0);
    Chk.A(ok&&nonneg&&strict,name+" "+label+" certificate");
    Console.WriteLine($"{name} {label}: target {z0.ToDouble():F12}; allocations {flows}; signs ok {ok}; residual nonnegative {nonneg}, with a positive entry {strict}");
   }
   Console.WriteLine($"{name}: finite ratios 53..512 satisfy both targets {finiteOk}; depth-512 factor {qlast.ToDouble():F15}, parent share {plast.ToDouble():F15}; kernels {kern.Count}");
   var S42=(F)0; for(int s=5;s<=42;s++){ int r=2; while(!(p3[r+s]>P2(r+2*s+1))) r++; S42+=Q(1,p3[r+s]); }
   int r43=2; while(!(p3[r43+43]>P2(r43+86+1))) r43++;
   F gLo=(F)2*S42/u, gHi=(F)2*(S42+Q(3,2*p3[83]))/qlast;
   Console.WriteLine($"{name}: gain interval ({gLo.ToDouble():F17}, {gHi.ToDouble():F17})");
  }
  Run("martingale",-1,JsonDocument.Parse(File.ReadAllText(args[4])).RootElement);
  Run("through-eight",8,JsonDocument.Parse(File.ReadAllText(args[5])).RootElement);
  Run("through-nine",9,JsonDocument.Parse(File.ReadAllText(args[6])).RootElement);
  Console.WriteLine($"checks passed {Chk.pass}, failed {Chk.fail}");
 }
}
