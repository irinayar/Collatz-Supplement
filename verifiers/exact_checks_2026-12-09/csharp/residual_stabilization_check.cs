using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;

// Independent check of the residual stabilization claim: depth-53 joint rows, order, six polynomial certificates,
// recurrence versus closed formulas, ratios through 512, the first non-monotone step and the limit enclosures.
// args: ledger.csv projected181.csv certificates_e0to6.csv direct7.sorted residual821.csv
class P {
 static BigInteger P2(int k)=>BigInteger.One<<k;
 static readonly BigInteger[] p3=Enumerable.Range(0,1100).Select(i=>BigInteger.Pow(3,i)).ToArray();
 static F Q(BigInteger a,BigInteger b)=>new F(a,b);
 static List<(BigInteger res,int j)> act;
 static F Unc(BigInteger pre,int d){
  bool deeper=false;
  foreach(var (res,j) in act){ if(j<=d){ if(pre%p3[j]==res) return new F(0,1); } else if(res%p3[d]==pre) deeper=true; }
  if(!deeper) return new F(1,1);
  F s=0; for(int c=0;c<3;c++) s+=Unc(pre+c*p3[d],d+1); return s/(F)3;
 }
 static readonly BigInteger L0=10460353203;
 struct V3 { public BigInteger N,V,P; }
 static void Add(Dictionary<(int a,int s),V3> T,(int,int) k,V3 v,int sign=1){ T.TryGetValue(k,out var o); o.N+=sign*v.N; o.V+=sign*v.V; o.P+=sign*v.P; T[k]=o; }
 static int Next(int s,int bit)=> s==3?3 : s==2?(bit==0?-1:3) : (bit==1?1:2);
 static Dictionary<(int,int),V3> Step(Dictionary<(int a,int s),V3> S,int d){
  var T=new Dictionary<(int,int),V3>();
  foreach(var kv in S) for(int bit=0;bit<2;bit++){ int a=kv.Key.a+bit; if(p3[a]<P2(d)) continue; int s=Next(kv.Key.s,bit); if(s<0) continue; Add(T,(a,s),kv.Value); }
  return T;
 }
 static List<int> Bits(BigInteger r,int e){ var w=new List<int>(); var x=r; for(int i=0;i<e;i++){ int b=x.IsEven?0:1; w.Add(b); x=b==1?(3*x+1)/2:x/2; } return w; }
 static (bool,int,int) Walk(List<int> w){ int a=0,s=1; for(int i=0;i<w.Count;i++){ a+=w[i]; if(p3[a]<=P2(i+1)) return (false,a,s); s= i==0?(w[0]==1?1:3):Next(s,w[i]); if(s<0) return (false,a,s); } return (true,a,s); }

 static void Main(string[] args){
  var rows=File.ReadAllLines(args[0]).Skip(1).Select(l=>l.Split(',')).Select(f=>(res:BigInteger.Parse(f[1]),mod:BigInteger.Parse(f[2]))).ToList();
  var mixed=new List<(int i,BigInteger bres,int j,BigInteger tres)>();
  foreach(var (res,mod) in rows){ int i=0,j=0; var m=mod; while(m%2==0){m/=2;i++;} while(m%3==0){m/=3;j++;} if(j>0) mixed.Add((i,res%P2(i),j,res%p3[j])); }
  var cache=new Dictionary<long,BigInteger>();
  BigInteger QL(long r11){ if(cache.TryGetValue(r11,out var v)) return v; act=mixed.Where(r=>(r11-r.bres)%P2(r.i)==0).Select(r=>(r.tres,r.j)).ToList(); var s=Unc(0,0)*(F)L0; cache[r11]=s.n; return s.n; }
  var cyl=File.ReadAllLines(args[1]).Skip(1).Select(l=>l.Split(',')).Select(f=>(res:BigInteger.Parse(f[0]),e:int.Parse(f[1]))).ToList();
  var words=cyl.Select(c=>Bits(c.res,c.e)).ToList();
  const int B0=13;
  var shortCyl=words.Where(w=>w.Count<=B0).ToList();
  var tag=new Dictionary<int,(bool parent,BigInteger ql)>();
  var S=new Dictionary<(int,int),V3>();
  for(int r=0;r<(1<<B0);r++){
   var w=Bits(r==0?(1<<B0):r,B0); var (alive,a,s)=Walk(w); if(!alive) continue;
   if(shortCyl.Any(c=>c.SequenceEqual(w.Take(c.Count)))) continue;
   var ql=QL(r%2048); tag[r]=(r==103,ql); Add(S,(a,s),new V3{N=1,V=ql,P=r==103?1:0});
  }
  for(int d=B0+1;d<=53;d++) S=Step(S,d);
  void Remove(Dictionary<(int,int),V3> T,List<int> w,int r13){
   var (alive,a,s)=Walk(w); if(!alive||!tag.ContainsKey(r13)) return; var t=tag[r13];
   var one=new Dictionary<(int,int),V3>{{(a,s),new V3{N=1,V=t.ql,P=t.parent?1:0}}};
   for(int d=w.Count+1;d<=53;d++) one=Step(one,d);
   foreach(var kv in one) Add(T,kv.Key,kv.Value,-1);
  }
  foreach(var c in cyl.Where(c=>c.e>B0)){ var w=Bits(c.res,c.e); if(w.Count>53) w=w.Take(53).ToList(); Remove(S,w,(int)(c.res%(1<<B0))); }
  // cumulative local masks, budgets 0..9
  var mask=new Dictionary<int,long>();
  foreach(var f in File.ReadLines(args[2]).Skip(1).Select(l=>l.Split(','))) mask[int.Parse(f[2])]=mask.GetValueOrDefault(int.Parse(f[2]))+1;
  foreach(var f in File.ReadLines(args[3]).Skip(1).Select(l=>l.Split(','))) mask[int.Parse(f[2])]=mask.GetValueOrDefault(int.Parse(f[2]))+1;
  foreach(var (a,n) in new[]{(26,16874L),(27,205211L),(28,417656L),(26,54314L),(27,443381L)}) mask[a]=mask.GetValueOrDefault(a)+n;
  var QLpar=(Q(2519180,4782969)*(F)L0).n;
  var M=new Dictionary<(int,int),V3>(); foreach(var kv in mask) Add(M,(kv.Key,3),new V3{N=kv.Value,V=kv.Value*QLpar,P=kv.Value});
  for(int d=42;d<=53;d++) M=Step(M,d);
  foreach(var kv in M) Add(S,kv.Key,kv.Value,-1);
  // the 149 equal-count cylinders
  var hits=Hits149(); Chk.A(hits.Count==149,"149");
  foreach(var (L,r) in hits) Remove(S,Bits(r,L),(int)(r%(1<<B0)));
  var S149=new Dictionary<(int,int),V3>(S);
  // 821 survivors
  var s821=File.ReadAllLines(args[4]).Skip(1).Where(l=>l.Length>0).Select(l=>long.Parse(l.Split(',')[0])).ToList(); Chk.A(s821.Count==821,"821");
  var R=new Dictionary<(int,int),V3>(); foreach(var kv in S149) R[kv.Key]=kv.Value;
  foreach(var r in s821) Remove(S,Bits(r,41),(int)(r%(1<<B0)));
  var ratio=Q(0,1); foreach(var kv in R){ if(kv.Value.P>0){ var rem=kv.Value.P-(S.ContainsKey(kv.Key)?S[kv.Key].P:0); var fr=Q(rem,kv.Value.P); if(fr>ratio) ratio=fr; } }
  Console.WriteLine($"max parent fraction removed by the 821: {ratio}"); Chk.A(ratio==Q(131587,4098305534),"821 parent fraction");
  // family j=15..45
  for(int j=15;j<=45;j++){ var w=Enumerable.Repeat(1,j).Concat(new[]{0,1,0,0,0,0,0,1}).ToList(); int a=j+2;
   BigInteger C=0; for(int i=0;i<w.Count;i++) if(w[i]==1) C=3*C+P2(i);
   BigInteger mod=P2(B0), inv=1; for(int it=0;it<8;it++) inv=((inv*(2-p3[a]*inv))%mod+mod)%mod; int r13=(int)(((-C*inv)%mod+mod)%mod);
   Remove(S,w,r13); }
  // base rows and order
  var base7=new (BigInteger N,BigInteger H,BigInteger P)[8];
  var esc=S.Where(k=>k.Key.Item2==3).ToDictionary(k=>k.Key.Item1,k=>(N:k.Value.N,H:QLpar*k.Value.N-k.Value.V,P:k.Value.P));
  for(int e=1;e<=7;e++){ var x=esc[53-e]; base7[e]=(x.N,x.H,x.P); }
  var claimed=new (long N,long H,long P)[]{(0,0,0),(50,129140163,0),(1224,6199790716,0),(19542,145072233188,0),(228715,2205344110942,1),(2091187,24490943127370,40),(15544260,211801631162230,752),(96514513,1484661329575208,9119)};
  bool tableOk=Enumerable.Range(1,7).All(e=>base7[e].N==claimed[e].N&&base7[e].H==claimed[e].H&&base7[e].P==claimed[e].P);
  Console.WriteLine($"top-seven depth-53 rows equal the stated table: {tableOk}; escaped counts a={esc.Keys.Min()}..{esc.Keys.Max()}"); Chk.A(tableOk,"table");
  var keys=esc.Keys.OrderBy(a=>a).ToList(); bool order=keys.Count==19&&keys[0]==34&&keys[^1]==52;
  foreach(var a in keys){ var x=esc[a]; order&=x.N>x.P&&x.P>=0&&x.H>0; }
  for(int i=0;i+1<keys.Count;i++){ var x=esc[keys[i]]; var y=esc[keys[i+1]];
   order&= y.H*x.N < x.H*y.N;                      // global factor strictly increases
   order&= y.H*(x.N-x.P) < x.H*(y.N-y.P);          // off-parent factor strictly increases
   order&= y.P*x.N <= x.P*y.N; }                   // parent share nonincreasing
  order&=esc[34].P>0&&esc[52].P==0;
  Console.WriteLine($"statewise order at depth 53: {order}"); Chk.A(order,"order");
  // closed formulas and polynomial certificates
  BigInteger Bin(int k,int r){ if(r<0||k<r) return 0; BigInteger v=1; for(int i=0;i<r;i++) v=v*(k-i)/(i+1); return v; }
  (BigInteger N,BigInteger H,BigInteger P) Row(int e,int k){ BigInteger N=0,H=0,Pp=0; for(int i=1;i<=e;i++){ var b=Bin(k,e-i); N+=base7[i].N*b; H+=base7[i].H*b; Pp+=base7[i].P*b; } N+=Bin(k,e); if(e>=6) N-=Bin(k,e-5); return (N,H,Pp); }
  foreach(int e in new[]{5,6}){
   foreach(var (name,f) in new (string,Func<int,BigInteger>)[]{
     ("A",k=>{var x=Row(e,k);var y=Row(e+1,k);return y.H*x.N-x.H*y.N;}),
     ("B",k=>{var x=Row(e,k);var y=Row(e+1,k);return y.H*(x.N-x.P)-x.H*(y.N-y.P);}),
     ("C",k=>{var x=Row(e,k);var y=Row(e+1,k);return y.P*x.N-x.P*y.N;})}){
    int deg=2*e; var v=Enumerable.Range(0,deg+1).Select(f).ToArray(); var coef=new List<BigInteger>(); var cur=v.ToList();
    while(cur.Count>0){ coef.Add(cur[0]); cur=Enumerable.Range(0,cur.Count-1).Select(i=>cur[i+1]-cur[i]).ToList(); }
    bool poly=Enumerable.Range(deg+1,12).All(k=>{ BigInteger s=0; for(int r=0;r<=deg;r++) s+=coef[r]*Bin(k,r); return s==f(k); });
    int pos=coef.Count(c=>c>0), zero=coef.Count(c=>c==0), neg=coef.Count(c=>c<0);
    Console.WriteLine($"e={e} {name}: positive {pos}, zero {zero}, negative {neg}; constant term positive {coef[0]>0}; Newton form agrees at 12 further points {poly}");
    Chk.A(neg==0&&coef[0]>0&&poly,"poly");
   }
  }
  // recurrence with the growing family, ratios, closed formulas, enclosures
  var T=new Dictionary<(int,int),V3>(S); bool formulaOk=true; var q=new Dictionary<int,F>(); var pp=new Dictionary<int,F>(); var qo=new Dictionary<int,F>(); var Md=new Dictionary<int,BigInteger>();
  for(int d=53;d<=512;d++){
   if(d>53){ T=Step(T,d); Add(T,(d-6,3),new V3{N=1,V=QLpar,P=0},-1); }
   BigInteger n=0,v=0,par=0; foreach(var kv in T){ int w=kv.Key.Item2==3?2:1; n+=w*kv.Value.N; v+=w*kv.Value.V; par+=w*kv.Value.P; }
   q[d]=Q(v,n*L0); pp[d]=Q(par,n); qo[d]=Q(v-QLpar*par,(n-par)*L0);
   if(d<=75) for(int e=1;e<=7;e++){ var x=T[(d-e,3)]; var y=Row(e,d-53); formulaOk&= x.N==y.N && QLpar*x.N-x.V==y.H && x.P==y.P; }
   if(d==53||d==100||d==256||d==512){ BigInteger m=0; foreach(var kv in T) if(kv.Key.Item2==3 && d-kv.Key.Item1>=8 && 3*p3[kv.Key.Item1]>4*P2(d)) m+=kv.Value.N-kv.Value.P; Md[d]=m;
     Console.WriteLine($"depth {d}: q={q[d].ToDouble():F15} qoff={qo[d].ToDouble():F15} p={pp[d].ToDouble():F15} 6/M={6.0/(double)m:E5}"); }
  }
  Console.WriteLine($"closed formulas equal the direct recurrence for depths 53..75: {formulaOk}"); Chk.A(formulaOk,"formulas");
  var drop=q[54]-q[55];
  Console.WriteLine($"q54-q55 = {drop.ToDouble():E12}; positive (q decreases on that step) {drop>0}; equals stated fraction {drop==F.Of("441417134651201345011/13286547805110106215996473540246287884")}");
  Chk.A(drop==F.Of("441417134651201345011/13286547805110106215996473540246287884"),"first drop");
  var U=Q(524683965843,1000000000000); var lo=q[512]-Q(6,Md[512]);
  Chk.A(lo>Q(524451722745,1000000000000),"q lower"); Chk.A(qo[512]-Q(6,Md[512])>Q(524450130271,1000000000000),"qoff lower"); Chk.A(pp[512]+Q(6,Md[512])<Q(708450627,1000000000000),"p upper");
  var plow=((F)1-Q(131587,4098305534))*Q(484469695,1000000000000); Chk.A(plow==F.Of("397088216432007233/819661106800000000000")&&plow>Q(4844541398,10000000000000),"p lower");
  var S42=F.Of("3442126137756879465367893417111436/443426488243037769948249630619149892803");
  F Sx=0; for(int s=5;s<=46;s++){ int r=2; while(!(p3[r+s]>P2(r+2*s+1))) r++; Sx+=Q(1,p3[r+s]); } Chk.A(Sx==S42,"S[5,46]");
  int r47=2; while(!(p3[r47+47]>P2(r47+95))) r47++; var Shi=S42+Q(3,2*p3[r47+47]);
  var gLo=(F)2*S42/U; var gHi=(F)2*Shi/lo;
  Console.WriteLine($"gain at the limit in ({gLo.ToDouble():F17}, {gHi.ToDouble():F17})");
  Chk.A(gLo>Q(2958948129282,100000000000000000)&&gHi<Q(2960258441080,100000000000000000),"gain interval");
  Console.WriteLine($"checks passed {Chk.pass}, failed {Chk.fail}");
 }
 static List<(int L,long r)> Hits149(){
  var hits=new List<(int,long)>(); var q3=new long[24]; q3[0]=1; for(int i=1;i<24;i++)q3[i]=q3[i-1]*3;
  var Cp=new long[1]{0}; var ap=new byte[1]{0}; var okp=new bool[1]{true}; var dp=new bool[1]{false};
  for(int L=1;L<=22;L++){ int n=1<<L; var C=new long[n]; var a=new byte[n]; var ok=new bool[n]; var dead=new bool[n]; long half=1L<<(L-1);
   for(int w=0;w<n;w++){ int pre=w&(int)(half-1), bit=w>>(L-1); a[w]=(byte)(ap[pre]+bit); C[w]=bit==1?3*Cp[pre]+half:Cp[pre];
    bool al=okp[pre]&&q3[a[w]]>(1L<<L); if(al){ int t=0; while(t<L&&((w>>t)&1)==1)t++; if(t>=1&&t+1<L&&((w>>t)&3)==0) al=false; } ok[w]=al; dead[w]=dp[pre]; }
   var max=new Dictionary<(int,long),long>();
   for(int w=0;w<n;w++){ var k=((int)a[w],C[w]%q3[a[w]]); if(!max.TryGetValue(k,out var m)||C[w]>m) max[k]=C[w]; }
   for(int w=0;w<n;w++){ if(!ok[w]||dead[w]) continue; if(max[((int)a[w],C[w]%q3[a[w]])]>C[w]){ long mod=1L<<L; BigInteger inv=1; for(int it=0;it<6;it++) inv=(inv*(2-(BigInteger)q3[a[w]]*inv))%mod; inv=(inv+mod)%mod;
       hits.Add((L,(long)(((-(BigInteger)C[w]*inv)%mod+mod)%mod))); dead[w]=true; } }
   Cp=C; ap=a; okp=ok; dp=dead; }
  return hits;
 }
}
