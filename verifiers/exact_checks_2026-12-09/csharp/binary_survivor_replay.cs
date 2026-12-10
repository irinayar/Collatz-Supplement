// independent replay: binary survivor model of K360 (D = 181 cylinders), compressions, safe classes
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Numerics;
class P {
 static List<(BigInteger r,int d)> D; static List<(BigInteger r,int d)> Ex;
 static BigInteger M(int d)=>BigInteger.One<<d;
 static bool Inside(List<(BigInteger r,int d)> S,BigInteger r,int d)=>S.Any(c=>c.d<=d && r%M(c.d)==c.r);
 static bool Deeper(List<(BigInteger r,int d)> S,BigInteger r,int d)=>S.Any(c=>c.d>d && c.r%M(d)==r);
 // child with parity b; returns false if it violates the coefficient test or the 1^j00 family
 static bool Child((BigInteger r,int d,BigInteger x,int a,int s) n,int b,out (BigInteger r,int d,BigInteger x,int a,int s) c){
  var p3=BigInteger.Pow(3,n.a); int u=(int)((b-n.x)&1); var v=n.x+p3*u; var x=b==0?v/2:(3*v+1)/2; int a=n.a+b,d=n.d+1; c=(n.r+M(n.d)*u,d,x,a,n.s);
  if(BigInteger.Pow(3,a)<M(d)) return false; if(n.s==1&&b==0) return false;
  c.s=n.s==0?(b==1?0:1):n.s==1?2:2; return true; }
 static Dictionary<(int,int,int,int),BigInteger> memo=new();
 static BigInteger F(int T,int d,int a,int s){ if(d==T) return 1; if(memo.TryGetValue((T,d,a,s),out var v)) return v; v=0;
  foreach(int b in new[]{0,1}){ int na=a+b; if(BigInteger.Pow(3,na)<M(d+1)) continue; if(s==1&&b==0) continue; int ns=s==0?(b==1?0:1):2; v+=F(T,d+1,na,ns); } memo[(T,d,a,s)]=v; return v; }
 static BigInteger Theta(int T,(BigInteger r,int d,BigInteger x,int a,int s) n){ if(Inside(D,n.r,n.d)) return 0; if(!Deeper(D,n.r,n.d)||n.d==T){ return F(T,n.d,n.a,n.s)*1; } BigInteger t=0; foreach(int b in new[]{0,1}) if(Child(n,b,out var c)) t+=Theta(T,c); return t; }
 static void Main(string[] args){
  var dir=args[0];
  D=File.ReadAllLines(Path.Combine(dir,"projected181.csv")).Skip(1).Where(l=>l.Contains(',')).Select(l=>{var q=l.Split(',');return (r:BigInteger.Parse(q[0]),d:int.Parse(q[1]));}).ToList();
  var led=File.ReadAllLines(Path.Combine(dir,"finite_ledger_119.csv")).Skip(1).Select(l=>l.Split(',')).Select(q=>(r:BigInteger.Parse(q[1]),m:BigInteger.Parse(q[2]))).ToList();
  var pure=led.Where(q=>(q.m&(q.m-1))==0).Select(q=>(r:q.r,d:(int)q.m.GetBitLength()-1)).ToList();
  var parents=File.ReadAllLines(Path.Combine(dir,"parents27.txt")).Where(l=>l.Trim()!="").Select(BigInteger.Parse).ToList();
  var inParent=D.Count(c=>c.d>=13 && c.r%8192==103);
  Console.WriteLine($"D={D.Count} pure={pure.Count} parents={parents.Count} D inside parent={inParent} D with depth max={D.Max(c=>c.d)}");
  // (a) unconditional dyadic compression
  var set=new HashSet<(BigInteger,int)>(D.Where(c=>!D.Any(o=>o.d<c.d && c.r%M(o.d)==o.r)).Select(c=>(c.r,c.d)));
  for(bool again=true;again;){ again=false; foreach(var c in set.ToList()){ if(!set.Contains(c)||c.Item2==0) continue; var half=M(c.Item2-1); var sib=(c.Item1<half?c.Item1+half:c.Item1-half,c.Item2); if(set.Contains(sib)){ set.Remove(c); set.Remove(sib); set.Add((c.Item1%half,c.Item2-1)); again=true; } } }
  Console.WriteLine($"unconditional representation: {set.Count} cylinders");
  // (b) relative compression on the survivor event: short leaves to depth 27, deep leaves kept
  var shortD=D.Where(c=>c.d<=27).ToList(); var deep=D.Where(c=>c.d>27).ToList(); var keep=new List<(BigInteger r,int d)>();
  Func<(BigInteger r,int d,BigInteger x,int a,int s),(bool cov,List<(BigInteger,int)> L)> Rec=null;
  Rec=n=>{ if(Inside(shortD,n.r,n.d)) return (true,new(){(n.r,n.d)}); if(!Deeper(shortD,n.r,n.d)) return (false,new()); bool all=true; int viable=0; var L=new List<(BigInteger,int)>();
    foreach(int b in new[]{0,1}) if(Child(n,b,out var c)){ viable++; var q=Rec(c); all&=q.cov; L.AddRange(q.L); } if(viable>0&&all) return (true,new(){(n.r,n.d)}); return (false,L); };
  var root=(r:BigInteger.Zero,d:0,x:BigInteger.Zero,a:0,s:0); var R=Rec(root).L.Select(c=>(r:c.Item1,d:c.Item2)).ToList(); R.AddRange(deep);
  Console.WriteLine($"relative representation: {R.Count} = {R.Count-deep.Count} short + {deep.Count} deep; histogram "+string.Join(" ",R.GroupBy(c=>c.d).OrderBy(g=>g.Key).Select(g=>$"({g.Key},{g.Count()})")));
  // identity check through T=100: survivors outside D equal survivors outside R
  var keepD=D; var t100=Theta(100,root); memo.Clear(); var th53=Theta(53,root); D=R; var u100=Theta(100,root); var u53=Theta(53,root); var u27=Theta(27,root); D=keepD; var th27=Theta(27,root);
  Console.WriteLine($"theta(27),(53),(100) equal for D and R: {th27==u27} {th53==u53} {t100==u100}\ntheta100 numerator with pending at half weight={t100-1}  equals 2*123530673091948493683226661: {t100-1==2*BigInteger.Parse("123530673091948493683226661")}");
  // pairwise minimality: no dyadic cylinder may contain two members without containing a survivor outside D
  bool Outside((BigInteger r,int d,BigInteger x,int a,int s) n,int lim){ if(Inside(D,n.r,n.d)) return false; if(!Deeper(D,n.r,n.d)) return true; if(n.d>=lim) return false; foreach(int b in new[]{0,1}) if(Child(n,b,out var c)&&Outside(c,lim)) return true; return false; }
  var lcas=new HashSet<(BigInteger,int)>(); for(int i=0;i<R.Count;i++) for(int j=i+1;j<R.Count;j++){ int d=0; while(d<Math.Min(R[i].d,R[j].d) && ((R[i].r>>d)&1)==((R[j].r>>d)&1)) d++; lcas.Add((R[i].r%M(d),d)); }
  int bad=0; foreach(var l in lcas){ // walk to the node
    var n=root; bool ok=true; for(int k=0;k<l.Item2&&ok;k++){ bool found=false; foreach(int b in new[]{0,1}) if(Child(n,b,out var c) && ((c.r>>k)&1)==((l.Item1>>k)&1)){ n=c; found=true; break; } ok=found; }
    if(!ok||!Outside(n,60)) bad++; }
  Console.WriteLine($"distinct pair ancestors={lcas.Count}, ancestors without a survivor outside D: {bad}");
  // (c) safe classes off the parent
  Ex=pure.ToList(); Ex.Add((103,13));
  var safe=new List<(BigInteger r,int d,BigInteger x,int a,int s)>(); var pending=new List<(BigInteger r,int d,BigInteger x,int a,int s)>();
  void Walk((BigInteger r,int d,BigInteger x,int a,int s) n){ if(Inside(Ex,n.r,n.d)) return; if(n.d==21){ if(n.s==2&&!Deeper(Ex,n.r,n.d)) safe.Add(n); else pending.Add(n); return; } foreach(int b in new[]{0,1}) if(Child(n,b,out var c)) Walk(c); }
  Walk(root);
  var clean=pending.Where(n=>!Deeper(Ex,n.r,n.d)).Count();
  var open=pending.Where(n=>Deeper(Ex,n.r,n.d)).ToList();
  BigInteger safeMass=safe.Aggregate(BigInteger.Zero,(s,n)=>s+F(100,n.d,n.a,n.s));
  Console.WriteLine($"depth 21: safe={safe.Count}; by odd count "+string.Join(" ",safe.GroupBy(n=>n.a).OrderBy(g=>g.Key).Select(g=>$"{g.Key}:{g.Count()}"))+$"; unresolved with deeper exclusions={open.Count}; unresolved without={clean}");
  foreach(var n in pending) Console.WriteLine($"  branch r={n.r} a={n.a} s={n.s}");
  var extra=new List<(BigInteger r,int d,BigInteger x,int a,int s)>(); var left=new List<(BigInteger r,int d,BigInteger x,int a,int s)>();
  void Walk2((BigInteger r,int d,BigInteger x,int a,int s) n){ if(Inside(Ex,n.r,n.d)) return; if(n.s==2&&!Deeper(Ex,n.r,n.d)){ extra.Add(n); return; } if(n.d==100){ left.Add(n); return; } foreach(int b in new[]{0,1}) if(Child(n,b,out var c)) Walk2(c); }
  var all3=pending.ToList(); Console.WriteLine($"unresolved depth-21 branches: {all3.Count}"); foreach(var n in all3) Walk2(n);
  BigInteger extraMass=extra.Aggregate(BigInteger.Zero,(s,n)=>s+F(100,n.d,n.a,n.s));
  Console.WriteLine($"further safe classes to depth 100: {extra.Count}; pending at 100: {left.Count}");
  Console.WriteLine($"safe21 mass={safeMass}\nextra mass={extraMass}\noff-parent (the two pending words at half weight)={safeMass+extraMass+left.Count/2}");
  BigInteger parentMass=0; foreach(var res in parents){ var n=root; bool ok=true; for(int k=0;k<27&&ok;k++){ bool found=false; foreach(int b in new[]{0,1}) if(Child(n,b,out var c) && ((c.r>>k)&1)==((res>>k)&1)){ n=c; found=true; break; } ok=found; } if(ok) parentMass+=F(100,27,n.a,n.s); else Console.WriteLine("parent not viable "+res); }
  Console.WriteLine($"parent mass={parentMass}\noff+parent==theta100: {safeMass+extraMass+left.Count/2+parentMass==t100-1}");
 }
}