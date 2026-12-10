// R2 redevelopment, part 1: C85 children, survivor accounting (E_T \ D), weight categories, signature theorem.
// Usage: r2p1 <finite_ledger_119.csv> <parents27.txt (comparison only)>
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Numerics; using System.Text;

class P {
  // ---------- parity words ----------
  static (ulong bits,int len) WordOf(BigInteger r,int d){ ulong w=0; BigInteger x=r; for(int j=0;j<d;j++){ if(!x.IsEven){ w|=1UL<<j; x=(3*x+1)/2; } else x/=2; } return (w,d); }
  // ---------- survivor DP: mass in units 2^-M of {E_T cylinder continuation} ----------
  static int T,M; static Dictionary<(int,int,int),BigInteger> memo=new();
  static BigInteger Pow3(int a)=>BigInteger.Pow(3,a);
  // free mass after a prefix of depth d with a odd letters and C08 state s (0 all ones, 1 first zero just now, 2 escaped)
  static BigInteger G(int d,int a,int s){
    if(d>=T){ BigInteger u=BigInteger.One<<(M-d); return s==2?u:u/2; }
    if(memo.TryGetValue((d,a,s),out var v)) return v; v=0;
    for(int b=0;b<2;b++){ int na=a+b; if(Pow3(na)<(BigInteger.One<<(d+1))) continue; if(s==1&&b==0) continue; int ns=s==0?(b==1?0:1):2; v+=G(d+1,na,ns); }
    memo[(d,a,s)]=v; return v; }
  static List<(ulong bits,int len,string id)> D;
  // mass of E_T \ D below the prefix (word w of length d); D words as prefix-covered; deeper D handled by recursion
  static BigInteger Mass(ulong w,int d,int a,int s){
    foreach(var c in D) if(c.len<=d && ((w^c.bits)&((1UL<<c.len)-1))==0) return 0;
    bool deeper=D.Any(c=>c.len>d && ((w^c.bits)&((1UL<<d)-1))==0);
    if(!deeper) return G(d,a,s);
    BigInteger v=0;
    for(int b=0;b<2;b++){ int na=a+b; int j=d+1; if(j<=T && Pow3(na)<(BigInteger.One<<j)) continue; if(s==1&&b==0) continue; int ns=s==0?(b==1?0:1):2; v+=Mass(w|((ulong)b<<d),d+1,na,ns); }
    return v; }
  static BigInteger Theta(int t,List<(ulong,int,string)> d){ T=t; M=Math.Max(t,60)+1; memo.Clear(); D=d.Select(x=>(x.Item1,x.Item2,x.Item3)).ToList(); return Mass(0,0,0,0); } // numerator over 2^M
  static string Frac(BigInteger num,int M){ var g=BigInteger.GreatestCommonDivisor(num,BigInteger.One<<M); return $"{num/g}/{(BigInteger.One<<M)/g}"; }
  static bool Same(BigInteger num,int Mx,BigInteger n2,int M2)=> num*(BigInteger.One<<M2)==n2*(BigInteger.One<<Mx);

  static void Main(string[] args){
    var rules=File.ReadAllLines(args[0]).Skip(1).Where(l=>l.Contains(',')).Select(l=>l.Split(',')).Select(q=>(id:q[0],r:BigInteger.Parse(q[1]),m:BigInteger.Parse(q[2]))).ToList();
    var pure=rules.Where(q=>(q.m&(q.m-1))==0).Select(q=>{ int dd=(int)q.m.GetBitLength()-1; var w=WordOf(q.r,dd); return (w.bits,w.len,q.id); }).ToList();
    Console.WriteLine($"pure binary rules: {pure.Count}: "+string.Join(" ",pure.Select(p=>p.id+"/d"+p.len)));
    // parent word
    var parent=WordOf(103,13); Console.WriteLine("parent 103 mod 8192 word (LSB first): "+string.Concat(Enumerable.Range(0,13).Select(j=>(parent.bits>>j&1UL)==1?'1':'0')));
    foreach(var p in pure){ int mnl=Math.Min(p.len,13); bool meet=((p.bits^parent.bits)&((1UL<<mnl)-1))==0; if(meet) Console.WriteLine($"  pure rule {p.id} (depth {p.len}) is prefix-compatible with the parent"); }
    // minimal antichain of pure words
    var anti=pure.Where(p=>!pure.Any(o=>o.len<p.len && ((p.bits^o.bits)&((1UL<<o.len)-1))==0) ).Select(p=>(p.bits,p.len)).Distinct().ToList(); Console.WriteLine($"antichain cylinders of the pure rules: {anti.Count}");
    // ---- A. survivor coefficients without / with C85
    var Dpure=pure.Select(p=>(p.bits,p.len,p.id)).ToList();
    foreach(int t in new[]{32,100}){ var th=Theta(t,Dpure); Console.WriteLine($"no-C85 theta_{t} = {Frac(th,M)}"); }
    var exp32=BigInteger.Parse("69610690838463"); var exp100=BigInteger.Parse("123535609611416127364426493");
    // ---- B. the 16384 children
    int N=16384; var okDesc=new bool[N]; var okMeet=new bool[N]; var coef=new bool[N]; var aa=new int[N]; var inPure=new bool[N]; var word=new ulong[N]; var r0s=new long[N];
    for(int i=0;i<N;i++){ long r0=103+8192L*i; r0s[i]=r0; long x=r0; long L27=1L<<27; int a=0; bool c=true; long p3=1,p2=1; ulong w=0;
      for(int j=1;j<=27;j++){ if((x&1)==1){ w|=1UL<<(j-1); x=(3*x+1)/2; a++; p3*=3; } else x/=2; p2*=2; long Lj=p3*(1L<<(27-j));
        if(x<r0 && Lj<L27) okDesc[i]=true; if(x%3==2){ long mm=(2*x-1)/3; if(mm>0&&mm<r0&&2*Lj<3*L27) okMeet[i]=true; } if(p3<p2) c=false; }
      coef[i]=c; aa[i]=a; word[i]=w;
      foreach(var p in pure) if(p.len<=27 && ((w^p.bits)&((1UL<<p.len)-1))==0){ inPure[i]=true; break; } }
    int dm=0,dn=0,mn=0,nn=0; for(int i=0;i<N;i++){ if(okDesc[i]&&okMeet[i])dm++; else if(okDesc[i])dn++; else if(okMeet[i])mn++; else nn++; }
    Console.WriteLine($"descent+meeting {dm}, descent only {dn}, meeting only {mn}, neither {nn}; certified {dm+dn+mn}");
    // compare with parents27.txt
    var par=File.ReadAllLines(args[1]).Where(l=>l.Trim()!="").Select(long.Parse).ToHashSet(); var mine=new HashSet<long>(); for(int i=0;i<N;i++) if(!okDesc[i]&&!okMeet[i]) mine.Add(r0s[i]);
    Console.WriteLine($"unresolved list equals writer's parents27.txt: {par.SetEquals(mine)} ({par.Count} vs {mine.Count})");
    int zeroSucc=0,descCross=0,pureCovered=0,posSucc=0; for(int i=0;i<N;i++){ bool succ=okDesc[i]||okMeet[i]; if(!succ) continue; bool alive=coef[i]&&!inPure[i]; if(!alive) zeroSucc++; else posSucc++; if(!coef[i]) descCross++; else if(inPure[i]) pureCovered++; }
    Console.WriteLine($"successful children: zero residual {zeroSucc} (coefficient-crossing {descCross}, pure-covered with no crossing {pureCovered}); positive residual {posSucc}");
    int descNoCross=0; for(int i=0;i<N;i++) if(okDesc[i]&&coef[i]) descNoCross++; Console.WriteLine($"descent children without a coefficient crossing in 27 steps: {descNoCross}");
    int failAlive=0; for(int i=0;i<N;i++) if(!(okDesc[i]||okMeet[i])&&coef[i]&&!inPure[i]) failAlive++; Console.WriteLine($"unsuccessful children alive (positive weight): {failAlive} of {nn}");
    // weights F_T(27,a) for T=32,100 over 2^T units: count of valid continuations (state 2)
    var aliveA=new SortedDictionary<int,(int total,int succ)>(); for(int i=0;i<N;i++) if(coef[i]&&!inPure[i]){ var t=aliveA.GetValueOrDefault(aa[i]); t.total++; if(okDesc[i]||okMeet[i]) t.succ++; aliveA[aa[i]]=t; }
    var w32=new Dictionary<int,BigInteger>(); var w100=new Dictionary<int,BigInteger>();
    foreach(int t in new[]{32,100}){ T=t; M=t; memo.Clear(); foreach(var a in aliveA.Keys){ var f=G(27,a,2); if(t==32) w32[a]=f; else w100[a]=f; } }
    Console.WriteLine("categories by odd count a among alive children: a, children, successes, w32 (units 2^-32), w100 (units 2^-100)");
    foreach(var kv in aliveA) Console.WriteLine($"  a={kv.Key}: children {kv.Value.total}, successes {kv.Value.succ}, w32={w32[kv.Key]}, w100={w100[kv.Key]}");
    int zeroTotal=N-aliveA.Values.Sum(v=>v.total); Console.WriteLine($"  zero-weight children: {zeroTotal} (all successful: {zeroTotal==zeroSucc})");
    // totals
    BigInteger sumSucc32=0,sumSucc100=0,sumFail32=0,sumFail100=0; foreach(var kv in aliveA){ sumSucc32+=kv.Value.succ*w32[kv.Key]; sumSucc100+=kv.Value.succ*w100[kv.Key]; sumFail32+=(kv.Value.total-kv.Value.succ)*w32[kv.Key]; sumFail100+=(kv.Value.total-kv.Value.succ)*w100[kv.Key]; }
    Console.WriteLine($"C85 correction from the roster: delta32 = {sumSucc32}/2^32, delta100 = {sumSucc100}/2^100; residual of the 1982: B32={sumFail32}/2^32, B100={sumFail100}/2^100");
    var th32=Theta(32,Dpure.Concat(Enumerable.Range(0,N).Where(i=>okDesc[i]||okMeet[i]).Select(i=>(word[i],27,"c85"))).ToList()); int M32=M;
    var th100=Theta(100,Dpure.Concat(Enumerable.Range(0,N).Where(i=>okDesc[i]||okMeet[i]).Select(i=>(word[i],27,"c85"))).ToList()); int M100=M;
    Console.WriteLine($"theta32 with C85 = {Frac(th32,M32)} ; published 69604644749247/2^53: {Same(th32,M32,BigInteger.Parse("69604644749247"),53)}");
    Console.WriteLine($"theta100 with C85 = {Frac(th100,M100)} ; published 123530673091948493683226661/2^99: {Same(th100,M100,BigInteger.Parse("123530673091948493683226661"),99)}");
    var nc32=Theta(32,Dpure); int Mn32=M; var nc100=Theta(100,Dpure); int Mn100=M;
    Console.WriteLine($"no-C85 theta32 matches 69610690838463/2^53: {Same(nc32,Mn32,exp32,53)}; theta100 matches 123535609611416127364426493/2^99: {Same(nc100,Mn100,exp100,99)}");
    // delta from coefficients: (noC85 - published)
    var d32=nc32*(BigInteger.One<<(32+0))*0; // placeholder to keep types simple
    BigInteger dd32n=BigInteger.Parse("69610690838463")-BigInteger.Parse("69604644749247"); // over 2^53
    Console.WriteLine($"delta32 from coefficients: {dd32n}/2^53 = {dd32n/(BigInteger.One<<21)}/2^32 remainder {dd32n%(BigInteger.One<<21)}");
    BigInteger dd100n=BigInteger.Parse("123535609611416127364426493")-BigInteger.Parse("123530673091948493683226661"); // over 2^99
    Console.WriteLine($"delta100 from coefficients: {dd100n}/2^99 = {2*dd100n}/2^100; equals roster delta100: {2*dd100n==sumSucc100}");
    // ---- interval from count alone
    var wl=new List<BigInteger>(); for(int i=0;i<N;i++){ if(coef[i]&&!inPure[i]) wl.Add(w32[aa[i]]); else wl.Add(0); } wl.Sort(); int K=14402;
    Console.WriteLine($"count-only interval for delta32: [{wl.Take(K).Aggregate(BigInteger.Zero,(s,x)=>s+x)}, {wl.Skip(N-K).Aggregate(BigInteger.Zero,(s,x)=>s+x)}]/2^32 ; target {sumSucc32}");
    var vl=new List<BigInteger>(); for(int i=0;i<N;i++){ if(coef[i]&&!inPure[i]) vl.Add(w100[aa[i]]); else vl.Add(0); } vl.Sort();
    BigInteger lo100=vl.Take(K).Aggregate(BigInteger.Zero,(s,x)=>s+x), hi100=vl.Skip(N-K).Aggregate(BigInteger.Zero,(s,x)=>s+x);
    Console.WriteLine($"count-only interval for delta100: [{lo100}, {hi100}]/2^100");
    // ---- signature enumeration. categories: zero weight + distinct positive (w32,w100) pairs
    var cat=new List<(BigInteger u,BigInteger v,int total)>(); var ck=new List<int>(); foreach(var kv in aliveA){ cat.Add((w32[kv.Key],w100[kv.Key],kv.Value.total)); ck.Add(kv.Key); }
    var cats=new List<(BigInteger u,BigInteger v,int total,int a)>(); for(int k=0;k<cat.Count;k++) cats.Add((cat[k].u,cat[k].v,cat[k].total,ck[k]));
    int n0=zeroTotal; Console.WriteLine($"categories: 1 zero ({n0} children) + {cats.Count} positive (distinct a); distinct (w32,w100) pairs {cats.Select(c=>(c.u,c.v)).Distinct().Count()}");
    BigInteger target32=sumSucc32, target100=2*dd100n; int Kc=14402;
    // enumerate all (s_1..s_m) with 0<=s_k<=N_k, sum s_k*u_k = target32, 167.. : s_0=Kc-sum in [0,n0]
    int m=cats.Count; long sol32=0, sol=0; var sols=new List<int[]>(); var cur=new int[m];
    BigInteger[] maxRest=new BigInteger[m+1]; // max possible additional u-weight from categories k..m-1
    for(int k=m-1;k>=0;k--) maxRest[k]=maxRest[k+1]+cats[k].u*cats[k].total;
    void Rec(int k,BigInteger remU,int cnt){ if(k==m){ if(remU!=0) return; int s0=Kc-cnt; if(s0<0||s0>n0) return; sol32++; BigInteger v=0; for(int q=0;q<m;q++) v+=cur[q]*cats[q].v; if(v==target100){ sol++; sols.Add((int[])cur.Clone()); } return; }
      if(remU>maxRest[k]) return; BigInteger umax=remU/cats[k].u; int top=(int)BigInteger.Min(umax,cats[k].total); for(int s=0;s<=top;s++){ cur[k]=s; Rec(k+1,remU-s*cats[k].u,cnt+s); } cur[k]=0; }
    Rec(0,target32,0);
    Console.WriteLine($"signatures satisfying count + depth-32 accounting: {sol32}; satisfying both depths: {sol}");
    foreach(var s in sols){ int s0=Kc-s.Sum(); Console.WriteLine("  unique solution: zero:"+s0+" "+string.Join(" ",Enumerable.Range(0,m).Select(q=>$"a={cats[q].a}:{s[q]}"))); }
    // depth-100 interval after fixing depth-32 (over the signatures that satisfy depth 32 alone)
    var lo=BigInteger.MinusOne; var hi=BigInteger.MinusOne; cur=new int[m]; long chk=0;
    void Rec2(int k,BigInteger remU,int cnt){ if(k==m){ if(remU!=0) return; int s0=Kc-cnt; if(s0<0||s0>n0) return; BigInteger v=0; for(int q=0;q<m;q++) v+=cur[q]*cats[q].v; if(lo<0||v<lo) lo=v; if(hi<0||v>hi) hi=v; chk++; return; }
      if(remU>maxRest[k]) return; BigInteger umax=remU/cats[k].u; int top=(int)BigInteger.Min(umax,cats[k].total); for(int s=0;s<=top;s++){ cur[k]=s; Rec2(k+1,remU-s*cats[k].u,cnt+s); } cur[k]=0; }
    Rec2(0,target32,0);
    Console.WriteLine($"depth-100 interval using depth 32 only: [{lo}, {hi}]/2^100 ({chk} signatures); width ratio vs count-only: {(double)(hi-lo)/(double)(hi100-lo100)}; reduction {(1-(double)(hi-lo)/(double)(hi100-lo100))*100:F4}%");
    Console.WriteLine($"  actual delta100 = {target100} inside: {lo<=target100&&target100<=hi}");
    // roster signature
    var sig=new List<string>(); sig.Add((zeroSucc).ToString()); foreach(var kv in aliveA) sig.Add($"a{kv.Key}:{kv.Value.succ}"); Console.WriteLine("roster signature: "+string.Join(" ",sig));
  }
}
