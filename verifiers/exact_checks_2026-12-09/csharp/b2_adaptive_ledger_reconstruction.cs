using System; using System.Linq; using System.Collections.Generic; using System.Numerics;
// Reconstruction of the early adaptive ledger at M = 2075*2^60 (shortcut map)
BigInteger M=2075*BigInteger.Pow(2,60);
(int k,BigInteger res) Key(BigInteger n){ var x=n; int j=0; do{ x = x.IsEven? x/2 : (3*x+1)/2; j++;}while(x>=n); return (j, n%(BigInteger.One<<j)); }
bool Resid(BigInteger n)=> !n.IsEven && n%6!=5 && n%9!=4;
var keys=new HashSet<(int,BigInteger)>(); var first=new HashSet<(int,BigInteger)>();
(int,int)[] batches={(1,100000),(100001,110000),(110001,130000),(130079,130079),(130080,150000),(150127,150127),(150143,150143)};
int bi=0;
foreach(var (lo,hi) in batches){ int added=0,cand=0; for(int r=lo;r<=hi;r++){ var n=M+r; if(!Resid(n)) continue; var K=Key(n); if(K.k<=7) continue; cand++; if(keys.Add(K)) added++; } Console.WriteLine($"batch {lo}-{hi}: certificates {cand}, new keys {added}, total {keys.Count}"); if(bi++==0){first=new(keys); Report("first batch",keys);} }
Report("seven baseline ledgers",keys);
// elementary classes: all first-descent classes of depth <= 7
var elem=new HashSet<(int,BigInteger)>();
for(int r=1;r<=4096;r++){ var K=Key(M+r); if(K.k<=7) elem.Add(K); }
Console.WriteLine("elementary classes (depth<=7): "+string.Join(" ",elem.OrderBy(z=>z.Item1).ThenBy(z=>z.Item2).Select(z=>$"({z.Item1},{z.Item2})")));
Report("elementary",elem);
var all=new HashSet<(int,BigInteger)>(keys); all.UnionWith(elem);
var lens=all.Select(z=>z.Item1).Distinct().ToList();
int inL=0,neu=0,n5=0,n49=0,dir=0; int maxsteps=0;
for(int r=150175;r<=166558;r++){ var n=M+r; bool hit=false; foreach(var k in lens) if(all.Contains((k,n%(BigInteger.One<<k)))){hit=true;break;} if(hit){inL++;continue;} neu++; var K=Key(n); all.Add(K); keys.Add(K); if(!lens.Contains(K.k)) lens.Add(K.k);
  { var y=n; int j=0; string lab=""; while(lab==""){ if(j>0 && y<n) lab="d"; else if(!y.IsEven && y%6==5 && (2*y-1)/3<n) lab="a"; else if(!y.IsEven && y%9==4 && (8*y-5)/9<n) lab="b"; else { y = y.IsEven? y/2 : (3*y+1)/2; j++; } } if(lab=="a") n5++; else if(lab=="b") n49++; else dir++; } }
Console.WriteLine($"150175-166558: starts {166558-150175+1}, already in a class {inL}, new {neu} (first witness: 5 mod 6 ancestor {n5}, 4 mod 9 ancestor {n49}, forward descent {dir}), saved keys {keys.Count}");
Report("all saved keys",keys);
Report("saved keys plus elementary",all);
void Report(string tag, HashSet<(int,BigInteger)> S){ int K=S.Max(z=>z.Item1); BigInteger num=0; foreach(var z in S) num+=BigInteger.One<<(K-z.Item1); var dec=num*BigInteger.Pow(10,15)/(BigInteger.One<<K);
 var ls=S.Select(z=>z.Item1).Distinct().ToList(); int contained=0; foreach(var z in S) foreach(var k in ls) if(k<z.Item1 && S.Contains((k,z.Item2%(BigInteger.One<<k)))) contained++;
 int badEnd=0,badEarly=0; foreach(var (k,res) in S){ var x=res; var p3=BigInteger.One; for(int j=1;j<=k;j++){ if(x.IsEven)x/=2; else {x=(3*x+1)/2; p3*=3;} if(j<k && p3<=(BigInteger.One<<j)) {badEarly++; break;} } 
   var y=res; var q=BigInteger.One; for(int j=1;j<=k;j++){ if(y.IsEven)y/=2; else {y=(3*y+1)/2;q*=3;} } if(!(q<(BigInteger.One<<k)) || !(y<res || (res<=1))) badEnd++; }
 Console.WriteLine($"{tag}: keys {S.Count}, max depth {K}, sum 2^-k = {(double)dec/1e15:F15}; nested pairs {contained}; keys with coefficient <1 before depth k: {badEarly}; keys failing end test: {badEnd}"); }
