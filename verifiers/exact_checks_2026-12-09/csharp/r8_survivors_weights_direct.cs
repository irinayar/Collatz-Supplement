// R8 part 3: direct enumeration of the survivors (T=32, 36) inside the parent 103 mod 8192, grouping by first certified depth,
// per-child weights, count-only intervals, T=100 weights by exact DP, contributors per meeting prefix.
// Usage: r8p3 <finite_ledger_119.csv> <outdir>
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Numerics; using System.Text;
class P {
  static long[] P3=new long[40];
  static (bool desc,bool meet) Test(long r,int d){
    long x=r,M=1L<<d,p3=1; bool desc=false,meet=false;
    for(int j=1;j<=d;j++){ if((x&1)==1){ x=(3*x+1)/2; p3*=3; } else x>>=1; long L=p3*(1L<<(d-j));
      if(x<r&&L<M) desc=true; if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r&&2*L<3*M) meet=true; } if(desc&&meet) break; }
    return (desc,meet); }
  static int FirstDepth(long r,int maxd){ for(int d=13;d<=maxd;d++){ var t=Test(r&((1L<<d)-1),d); if(t.desc||t.meet) return d; } return 0; }
  static List<(ulong w,int len,string id)> pure=new();
  static ulong WordOf(BigInteger r,int d){ ulong w=0; BigInteger x=r; for(int j=0;j<d;j++){ if(!x.IsEven){ w|=1UL<<j; x=(3*x+1)/2; } else x/=2; } return w; }
  static bool InPure(ulong w,int d){ foreach(var p in pure) if(p.len<=d && ((w^p.w)&((1UL<<p.len)-1))==0) return true; return false; }
  static bool DeeperPure(ulong w,int d){ foreach(var p in pure) if(p.len>d && ((w^p.w)&((1UL<<d)-1))==0) return true; return false; }
  // survivors enumeration
  static long[] w32=new long[16384], w36=new long[16384]; static int[] a27=new int[16384]; static bool[] alive27=new bool[16384];
  static long[] g32=new long[4], g36=new long[4]; static long nodes=0;
  static void Dfs(long r,int d,int a,ulong w){
    nodes++;
    if(d==27){ int i=(int)((r-103)>>13); alive27[i]=true; a27[i]=a; }
    if(d==32){ int i=(int)(((r&((1L<<27)-1))-103)>>13); w32[i]++; int f=FirstDepth(r,32); g32[f==0?3:(f<=27?0:1)]++; }
    if(d==36){ int i=(int)(((r&((1L<<27)-1))-103)>>13); w36[i]++; int f=FirstDepth(r,36); g36[f==0?3:(f<=27?0:(f<=32?1:2))]++; return; }
    for(int u=0;u<2;u++){ long rr=r+((long)u<<d); long x=rr; for(int j=0;j<d;j++){ if((x&1)==1) x=(3*x+1)/2; else x>>=1; } int bit=(int)(x&1);
      int na=a+bit; if(P3[na]<(1L<<(d+1))) continue; ulong nw=w|((ulong)bit<<d); if(InPure(nw,d+1)) continue; Dfs(rr,d+1,na,nw); } }
  // exact DP
  static Dictionary<(int,int,int),BigInteger> memo=new();
  static BigInteger F(int T,int d,int a){ if(d>=T) return 1; if(memo.TryGetValue((T,d,a),out var v)) return v; v=0; for(int b=0;b<2;b++){ int na=a+b; if(BigInteger.Pow(3,na)<(BigInteger.One<<(d+1))) continue; v+=F(T,d+1,na); } memo[(T,d,a)]=v; return v; }
  static BigInteger Mass(int T,ulong w,int d,int a){
    if(InPure(w,d)) return 0; if(!DeeperPure(w,d)) return F(T,d,a);
    BigInteger s=0; for(int b=0;b<2;b++){ int na=a+b; if(BigInteger.Pow(3,na)<(BigInteger.One<<(d+1))) continue; s+=Mass(T,w|((ulong)b<<d),d+1,na); } return s; }
  static (ulong w,int a,bool alive) Prefix(long r,int d){ long x=r; ulong w=0; int a=0; bool alive=true; for(int j=1;j<=d;j++){ if((x&1)==1){ w|=1UL<<(j-1); x=(3*x+1)/2; a++; } else x>>=1; if(BigInteger.Pow(3,a)<(BigInteger.One<<j)) alive=false; } return (w,a,alive); }
  static List<(long r,int d,bool desc,bool meet)> prefixes=new();
  static void Pref(long r,int d){ var t=Test(r,d); if(t.desc||t.meet){ prefixes.Add((r,d,t.desc,t.meet)); return; } if(d>=36) return; Pref(r,d+1); Pref(r+(1L<<d),d+1); }
  static void Main(string[] args){
    P3[0]=1; for(int i=1;i<40;i++) P3[i]=P3[i-1]*3; string outDir=args[1];
    foreach(var line in File.ReadAllLines(args[0]).Skip(1)){ var q=line.Split(','); if(q.Length<3) continue; var m=BigInteger.Parse(q[2]); if((m&(m-1))==0){ int dd=(int)m.GetBitLength()-1; pure.Add((WordOf(BigInteger.Parse(q[1]),dd),dd,q[0])); } }
    var pw=Prefix(103,13); Console.WriteLine("pure binary rules: "+string.Join(" ",pure.Select(p=>p.id+"/"+p.len)));
    Console.WriteLine("parent word (13 bits, LSB first): "+string.Concat(Enumerable.Range(0,13).Select(j=>(pw.w>>j&1UL)==1?"1":"0"))+$"; odd count {pw.a}; no crossing through step 13: {pw.alive}");
    foreach(var p in pure){ int ml=Math.Min(p.len,13); if(((p.w^pw.w)&((1UL<<ml)-1))==0) Console.WriteLine($"  pure rule {p.id} (depth {p.len}) is prefix-compatible with the parent"); }
    { int k=0; while(k<13&&(pw.w>>k&1UL)==1) k++; bool c08 = k>=1 && k<12 && (pw.w>>(k+1)&1UL)==0; Console.WriteLine($"parent word starts with {k} ones then a zero; next letter is {(pw.w>>(k+1)&1UL)}; word of form 1^k00: {c08}"); }
    Dfs(103,13,pw.a,pw.w);
    Console.WriteLine($"survivor-trie nodes visited: {nodes}");
    int succ27=0; var succ=new bool[16384]; for(int i=0;i<16384;i++){ var t=Test(103+8192L*i,27); succ[i]=t.desc||t.meet; if(succ[i]) succ27++; }
    int nalive=alive27.Count(b=>b); Console.WriteLine($"depth-27 children: alive {nalive} of 16384; successful {succ27}; alive and successful {Enumerable.Range(0,16384).Count(i=>alive27[i]&&succ[i])}; alive and unsuccessful {Enumerable.Range(0,16384).Count(i=>alive27[i]&&!succ[i])}");
    Console.WriteLine("per odd-count category a: alive children, successful, w32 (min..max over children), w36 (min..max)");
    foreach(var g in Enumerable.Range(0,16384).Where(i=>alive27[i]).GroupBy(i=>a27[i]).OrderBy(g=>g.Key)){ Console.WriteLine($"  a={g.Key}: alive {g.Count()}, successful {g.Count(i=>succ[i])}, w32 {g.Min(i=>w32[i])}..{g.Max(i=>w32[i])}, w36 {g.Min(i=>w36[i])}..{g.Max(i=>w36[i])}"); }
    var wl=Enumerable.Range(0,16384).Select(i=>alive27[i]?w32[i]:0L).OrderBy(z=>z).ToList(); long lo=wl.Take(14402).Sum(), hi=wl.Skip(16384-14402).Sum();
    long dsucc32=Enumerable.Range(0,16384).Where(i=>succ[i]&&alive27[i]).Sum(i=>w32[i]);
    Console.WriteLine($"direct per-child weights at T=32: count-only interval [{lo}, {hi}]/2^32; roster value delta32 = {dsucc32}/2^32; share forced by the count = {(double)lo/dsucc32:F6}");
    long dsucc36=Enumerable.Range(0,16384).Where(i=>succ[i]&&alive27[i]).Sum(i=>w36[i]); long res36=Enumerable.Range(0,16384).Where(i=>!succ[i]&&alive27[i]).Sum(i=>w36[i]); long res32=Enumerable.Range(0,16384).Where(i=>!succ[i]&&alive27[i]).Sum(i=>w32[i]);
    Console.WriteLine($"T=36: C85 correction (survivors inside the 14402 children) {dsucc36}/2^36; residual of the 1982 children {res36}/2^36 (T=32: {res32}/2^32)");
    Console.WriteLine($"survivors at T=32 by first certified depth: <=27: {g32[0]}; 28-32: {g32[1]}; none: {g32[3]}");
    Console.WriteLine($"survivors at T=36 by first certified depth: <=27: {g36[0]}; 28-32: {g36[1]}; 33-36: {g36[2]}; none: {g36[3]}; total {g36.Sum()}");
    Console.WriteLine($"cumulative extension weight at T=36 (28-32 plus 33-36): {g36[1]}+{g36[2]} = {g36[1]+g36[2]}/2^36; residual unresolved {g36[3]} (= {res36}-{g36[1]+g36[2]} ? {g36[3]==res36-g36[1]-g36[2]})");
    Console.WriteLine($"identity check: classes unresolved at depth 36 (expected 479251) vs survivors with no certificate: {g36[3]}; at depth 32 expected 41934 vs {g32[3]}");
    Pref(103,13); Console.WriteLine($"first-certified prefixes found by pruned trie: {prefixes.Count}; <=27: {prefixes.Count(p=>p.d<=27)}, 28-32: {prefixes.Count(p=>p.d>=28&&p.d<=32)}, 33-36: {prefixes.Count(p=>p.d>=33)}");
    foreach(int T in new[]{32,36,100}){ BigInteger g0=0,g1=0,g2=0; foreach(var p in prefixes){ var px=Prefix(p.r,p.d); if(!px.alive) continue; var mass=Mass(T,px.w,p.d,px.a); if(p.d<=27) g0+=mass; else if(p.d<=32) g1+=mass; else g2+=mass; }
      Console.WriteLine($"T={T}: exact survivors (units 2^-{T}) inside prefixes of depth <=27: {g0}; depth 28-32: {g1}; depth 33-36: {g2}"); }
    BigInteger d100=0,r100=0; var v100=new SortedDictionary<int,BigInteger>(); for(int i=0;i<16384;i++) if(alive27[i]){ var f=F(100,27,a27[i]); v100[a27[i]]=f; if(succ[i]) d100+=f; else r100+=f; }
    foreach(var kv in v100) Console.WriteLine($"  F_100(27,{kv.Key}) = {kv.Value}");
    Console.WriteLine($"delta100 = {d100}/2^100; residual of the 1982 at T=100 = {r100}/2^100; delta100/16 = {d100/16} remainder {d100%16} (registered 617064933454210149979/2^96: {d100==BigInteger.Parse("617064933454210149979")*16})");
    Console.WriteLine("meeting-only prefixes of depth <=27: depth, number, alive-successful children per prefix (min..max), total");
    var mp=prefixes.Where(p=>p.d<=27&&!p.desc&&p.meet).ToList(); var dp=prefixes.Where(p=>p.d<=27&&p.desc).ToList();
    foreach(var g in mp.GroupBy(p=>p.d).OrderBy(g=>g.Key)){ var cs=g.Select(p=>Enumerable.Range(0,16384).Count(i=>succ[i]&&alive27[i]&&((103+8192L*i)&((1L<<p.d)-1))==p.r)).ToList(); Console.WriteLine($"  depth {g.Key}: {g.Count()} prefixes, contributors {cs.Min()}..{cs.Max()}, total {cs.Sum()}"); }
    int posInDesc=0; foreach(var p in dp) posInDesc+=Enumerable.Range(0,16384).Count(i=>succ[i]&&alive27[i]&&((103+8192L*i)&((1L<<p.d)-1))==p.r);
    Console.WriteLine($"alive successful children inside descent prefixes (descent test holds): {posInDesc}");
    long cov=mp.Sum(p=>1L<<(27-p.d)); Console.WriteLine($"children inside the 78 meeting-only prefixes: {cov}");
    using var w=new StreamWriter(Path.Combine(outDir,"first_certified_prefixes.csv")); w.WriteLine("residue,depth,descent,meeting"); foreach(var p in prefixes.OrderBy(p=>p.d).ThenBy(p=>p.r)) w.WriteLine($"{p.r},{p.d},{(p.desc?1:0)},{(p.meet?1:0)}");
  }
}
