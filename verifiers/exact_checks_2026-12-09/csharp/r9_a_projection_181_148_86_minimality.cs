// R9 common code: binary survivor model of Collatz K360 (parity words, cylinders, coefficient test, C08 family, C85 children)
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Numerics; using System.Text;
static class K {
  // MinA[j] = least a with 3^a >= 2^j  (the "coefficient test" 3^a >= 2^j  <=>  a >= MinA[j])
  public static int[] MinA = new int[20001];
  static K(){ BigInteger p2=1,p3=1; int a=0; for(int j=0;j<MinA.Length;j++){ while(p3<p2){p3*=3;a++;} MinA[j]=a; p2*=2; } }
  public static ulong Mask(int L)=> L==0?0UL:(L>=64?~0UL:((1UL<<L)-1));
  // parity word of the residue class r mod 2^d : bit j-1 = parity of T^(j-1)(r), LSB first
  public static ulong WordOf(BigInteger r,int d){ ulong w=0; var x=r; for(int j=0;j<d;j++){ if(!x.IsEven){ w|=1UL<<j; x=(3*x+1)/2; } else x/=2; } return w; }
  public static string Str(ulong w,int d){ var sb=new StringBuilder(); for(int j=0;j<d;j++) sb.Append(((w>>j)&1)==1?'1':'0'); return sb.ToString(); }
  public static int Pop(ulong w,int d)=>BitOperations.PopCount(w&Mask(d));
  public static List<(string id,BigInteger r,BigInteger m)> Ledger(string path)=>File.ReadAllLines(path).Skip(1).Where(l=>l.Contains(',')).Select(l=>l.Split(',')).Select(q=>(q[0],BigInteger.Parse(q[1]),BigInteger.Parse(q[2]))).ToList();
  public static List<(string id,ulong w,int len)> Pure(List<(string id,BigInteger r,BigInteger m)> led)=>led.Where(q=>(q.m&(q.m-1))==0).Select(q=>{ int d=(int)q.m.GetBitLength()-1; return (q.id,WordOf(q.r,d),d); }).ToList();
  // set of dyadic cylinders (word,len) with membership and "strictly deeper content" queries
  public class Cyl {
    public HashSet<ulong>[] at=new HashSet<ulong>[64], pre=new HashSet<ulong>[64]; public int Count; public int MaxLen;
    public Cyl(){ for(int i=0;i<64;i++){ at[i]=new(); pre[i]=new(); } }
    public Cyl(IEnumerable<(ulong w,int len)> cs):this(){ foreach(var c in cs) Add(c.w,c.len); }
    public void Add(ulong w,int len){ w&=Mask(len); if(at[len].Add(w)){ Count++; MaxLen=Math.Max(MaxLen,len); for(int L=0;L<len;L++) pre[L].Add(w&Mask(L)); } }
    public bool Inside(ulong w,int d){ for(int L=0;L<=Math.Min(d,MaxLen);L++) if(at[L].Count>0 && at[L].Contains(w&Mask(L))) return true; return false; }
    public bool Deeper(ulong w,int d)=> d<64 && pre[d].Contains(w&Mask(d));
    public IEnumerable<(ulong w,int len)> All(){ for(int L=0;L<64;L++) foreach(var w in at[L]) yield return (w,L); }
  }
  // maximal dyadic cylinders of the union of the given cylinders (canonical minimal disjoint representation)
  public static List<(ulong w,int len)> Maximal(IEnumerable<(ulong w,int len)> cs){
    var set=new HashSet<(ulong,int)>(cs.Select(c=>(c.w&Mask(c.len),c.len)));
    bool ch=true; while(ch){ ch=false;
      foreach(var c in set.ToList()){ if(!set.Contains(c)) continue; for(int L=0;L<c.Item2;L++) if(set.Contains((c.Item1&Mask(L),L))){ set.Remove(c); ch=true; break; } }
      foreach(var c in set.ToList()){ if(!set.Contains(c)||c.Item2==0) continue; var sib=(c.Item1^(1UL<<(c.Item2-1)),c.Item2); if(set.Contains(sib)){ set.Remove(c); set.Remove(sib); set.Add((c.Item1&Mask(c.Item2-1),c.Item2-1)); ch=true; } } }
    return set.Select(c=>(c.Item1,c.Item2)).OrderBy(c=>c.Item2).ThenBy(c=>c.Item1).ToList(); }
  // C85 children of the parent 103 mod 8192: classes 103+8192 i mod 2^27
  public class Child { public long r; public ulong w; public int a; public bool coef,inPure,desc,meet; public bool Succ=>desc||meet; public bool Alive=>coef&&!inPure; public int deeperPure; }
  static long[] P3=new long[40];
  public static List<Child> Children(List<(string id,ulong w,int len)> pure){
    P3[0]=1; for(int i=1;i<40;i++) P3[i]=P3[i-1]*3;
    var res=new List<Child>();
    for(int i=0;i<16384;i++){ long r0=103+8192L*i; long x=r0; int a=0; bool coef=true,desc=false,meet=false; ulong w=0;
      for(int j=1;j<=27;j++){ if((x&1)==1){ w|=1UL<<(j-1); x=(3*x+1)/2; a++; } else x/=2;
        long Lj=P3[a]*(1L<<(27-j));
        if(x<r0 && Lj<(1L<<27)) desc=true;
        if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r0&&2*Lj<3*(1L<<27)) meet=true; }
        if(a<MinA[j]) coef=false; }
      bool inP=false; int deeper=0; foreach(var p in pure){ int L=Math.Min(p.len,27); if(((w^p.w)&Mask(L))==0){ if(p.len<=27) inP=true; else deeper++; } }
      res.Add(new Child{r=r0,w=w,a=a,coef=coef,inPure=inP,desc=desc,meet=meet,deeperPure=deeper}); }
    return res; }
  // counts of continuations: number of words of length T extending a prefix (depth d, a odd letters, C08 state s) with a_j>=MinA[j] for d<j<=T.
  // s: 0 = all ones so far, 1 = first zero was the last letter, 2 = escaped.  Words 1^k00 (k>=1) are removed; the half-mass rule
  // for words that are still undecided at depth T is handled by returning doubled counts (D = 2*count).
  static Dictionary<(int,int,int,int),BigInteger> fm=new();
  public static BigInteger Fd(int T,int d,int a,int s){
    if(d>=T) return s==2?2:1;
    var key=(T,d,a,s); if(fm.TryGetValue(key,out var v)) return v; v=0;
    for(int b=0;b<2;b++){ int na=a+b; if(na<MinA[d+1]) continue; if(s==1&&b==0) continue; int ns=s==0?(b==1?0:1):2; v+=Fd(T,d+1,na,ns); }
    fm[key]=v; return v; }
  public static BigInteger F(int T,int d,int a)=>Fd(T,d,a,2)/2;     // escaped prefixes only
  // generic survivor mass of E_T minus a union X of cylinders: numerator over 2^M, M=max(T,60)+1 (doubled counts handled via the half rule)
  static int Tt,Mm; static Dictionary<(int,int,int),BigInteger> gm=new();
  static BigInteger GFree(int d,int a,int s){
    if(d>=Tt){ var u=BigInteger.One<<(Mm-d); return s==2?u:u/2; }
    var key=(d,a,s); if(gm.TryGetValue(key,out var v)) return v; v=0;
    for(int b=0;b<2;b++){ int na=a+b; if(na<MinA[d+1]) continue; if(s==1&&b==0) continue; int ns=s==0?(b==1?0:1):2; v+=GFree(d+1,na,ns); }
    gm[key]=v; return v; }
  static BigInteger MassRec(Cyl X,ulong w,int d,int a,int s){
    if(X.Inside(w,d)) return 0;
    if(!X.Deeper(w,d)) return GFree(d,a,s);
    BigInteger v=0;
    for(int b=0;b<2;b++){ int na=a+b,j=d+1; if(j<=Tt && na<MinA[j]) continue; if(s==1&&b==0) continue; int ns=s==0?(b==1?0:1):2; v+=MassRec(X,w|((ulong)b<<d),d+1,na,ns); }
    return v; }
  public static (BigInteger num,int M) Theta(int T,Cyl X){ Tt=T; Mm=Math.Max(T,60)+1; gm.Clear(); return (MassRec(X,0,0,0,0),Mm); }
  public static string Frac(BigInteger num,int M){ var g=BigInteger.GreatestCommonDivisor(num,BigInteger.One<<M); if(num.IsZero) return "0"; return $"{num/g}/{(BigInteger.One<<M)/g}"; }
  public static bool EqFrac(BigInteger n1,int m1,BigInteger n2,int m2)=> n1*(BigInteger.One<<m2)==n2*(BigInteger.One<<m1);
  public static double ToD(BigInteger num,int M){ return Math.Exp(BigInteger.Log(num)-M*Math.Log(2)); }
}

// R9 part A: 181 -> 148 projection, event-relative minimal representation (86), per-depth minimality, witnesses.
class P {
  static int T; static K.Cyl X;
  // node status for event E_T and union X: (hasOut: a point of E_T outside X exists in the node, hasIn: a point of E_T inside X exists)
  static (bool hasOut,bool hasIn,int f,List<(ulong,int)> lst) Node(ulong w,int d,int a,int s){
    if(X.Inside(w,d)) return (false,true,1,new(){(w,d)});
    if(!X.Deeper(w,d)) return (true,false,0,new());
    bool ho=false,hi=false; int f=0; var l=new List<(ulong,int)>();
    for(int b=0;b<2;b++){ int na=a+b,j=d+1; if(j<=T && na<K.MinA[j]) continue; if(s==1&&b==0) continue; int ns=s==0?(b==1?0:1):2;
      var r=Node(w|((ulong)b<<d),d+1,na,ns); ho|=r.hasOut; hi|=r.hasIn; f+=r.f; l.AddRange(r.lst); }
    if(!hi) return (ho,false,0,new());
    if(!ho) return (false,true,1,new(){(w,d)});
    return (ho,hi,f,l); }
  static List<(ulong w,int len)> Rmin(int t,K.Cyl x){ T=t; X=x; var r=Node(0,0,0,0); return r.lst.Select(c=>(c.Item1,c.Item2)).OrderBy(c=>c.Item2).ThenBy(c=>c.Item1).ToList(); }
  // witness search: a word of length 60 in the subtree of (w,d), passing the coefficient test through 60, not in the family 1^k00,
  // and (wantIn) inside X or (!wantIn) outside X.  Every such word extends by 1s forever (3^a/2^j only grows), so it lies in E_T for all T.
  static bool Find(K.Cyl x,ulong w,int d,int a,int s,bool wantIn,out ulong word){
    word=0; bool ins=x.Inside(w,d);
    if(!wantIn && ins) return false;
    if(wantIn && !ins && !x.Deeper(w,d)) return false;
    if(d==60) return wantIn?ins:!ins;
    for(int b=1;b>=0;b--){ int na=a+b; if(na<K.MinA[d+1]) continue; if(s==1&&b==0) continue; int ns=s==0?(b==1?0:1):2; if(Find(x,w|((ulong)b<<d),d+1,na,ns,wantIn,out word)) return true; }
    return false; }
  static (ulong w,int d,int a,int s)? Descend(ulong w,int d){ int a=0,s=0; for(int j=0;j<d;j++){ int b=(int)((w>>j)&1); a+=b; if(a<K.MinA[j+1]) return null; if(s==1&&b==0) return null; s=s==0?(b==1?0:1):2; } return (w,d,a,s); }
  static void Main(string[] args){
    var led=K.Ledger(args[0]); var pure=K.Pure(led);
    Console.WriteLine($"ledger rules {led.Count}, pure binary rules {pure.Count}: "+string.Join(" ",pure.OrderBy(p=>p.len).Select(p=>$"{p.id}/{p.len}")));
    var anti=K.Maximal(pure.Select(p=>(p.w,p.len))); Console.WriteLine($"minimal antichain of the pure rules: {anti.Count} cylinders, depths "+string.Join(",",anti.Select(c=>c.len)));
    // which pure cylinders have a coefficient crossing already (they lie outside E_T)
    foreach(var c in anti){ int a=0; bool cross=false; for(int j=0;j<c.len;j++){ a+=(int)((c.w>>j)&1); if(a<K.MinA[j+1]) cross=true; } if(cross) Console.WriteLine($"  pure cylinder depth {c.len} word {K.Str(c.w,c.len)} has a coefficient crossing -> outside every E_T"); }
    var ch=K.Children(pure);
    int cert=ch.Count(c=>c.Succ), alive=ch.Count(c=>c.Alive), aliveSucc=ch.Count(c=>c.Alive&&c.Succ);
    Console.WriteLine($"children 16384: certified {cert}; unresolved {16384-cert}; alive {alive}; alive and certified {aliveSucc}; alive and unresolved {ch.Count(c=>c.Alive&&!c.Succ)}; not alive {ch.Count(c=>!c.Alive)} (crossing {ch.Count(c=>!c.coef)}, pure-covered without crossing {ch.Count(c=>c.coef&&c.inPure)}); children touching a deeper pure rule: {ch.Count(c=>c.deeperPure>0)}");
    var pw=K.WordOf(103,13); Console.WriteLine("parent word "+K.Str(pw,13)+"; pure rules compatible with the parent: "+string.Join(",",pure.Where(p=>((p.w^pw)&K.Mask(Math.Min(p.len,13)))==0).Select(p=>p.id)));
    // ---------- 181 -> 148
    var P181=anti.Concat(ch.Where(c=>c.Alive&&c.Succ).Select(c=>(c.w,27))).ToList();
    var U=anti.Concat(ch.Where(c=>c.Succ).Select(c=>(c.w,27))).ToList();
    Console.WriteLine($"P181 as listed: {anti.Count} pure + {aliveSucc} certified alive children = {P181.Count} cylinders; pairwise disjoint: {Disjoint(P181)}");
    var m148=K.Maximal(P181); var mU=K.Maximal(U);
    Console.WriteLine($"maximal dyadic cylinders of the union P181: {m148.Count}  (depth histogram "+Hist(m148)+")");
    Console.WriteLine($"maximal dyadic cylinders of the full union U (14 pure + all 14402 certified children): {mU.Count}  ("+Hist(mU)+")");
    Console.WriteLine($"same union as dyadic sets? measure of P181 = {Meas(m148)} ; both fixed-depth-27 expansions have the same number of depth-27 leaves where depth<=27: ");
    // ---------- event-relative minimum
    var XU=new K.Cyl(U); var X181=new K.Cyl(P181);
    foreach(int t in new[]{27,28,32,40,47,53,54,60,100}){
      var rU=Rmin(t,XU); var r181=Rmin(t,X181);
      Console.WriteLine($"T={t}: exact minimum number of dyadic cylinders representing E_T∩U = {rU.Count}; for E_T∩P181 = {r181.Count}; same list: {rU.SequenceEqual(r181)}; depth histogram "+Hist(rU));
    }
    var R=Rmin(27,XU); bool allSame=true; var cnt=new List<string>(); for(int t=27;t<=300;t++){ var r=Rmin(t,XU); if(!r.SequenceEqual(R)) {allSame=false; cnt.Add($"T={t} differs ({r.Count})"); } }
    Console.WriteLine($"minimal list identical for all T in 27..300: {allSame} {string.Join(";",cnt)}");
    for(int t=5;t<27;t++){ var r=Rmin(t,XU); Console.Write($"T={t}:{r.Count} "); } Console.WriteLine("  (for information: smaller T)");
    // ---------- the 86 explicitly
    Console.WriteLine("R86 depth histogram: "+Hist(R)+"; of depth<=27: "+R.Count(c=>c.len<=27)+", deeper: "+R.Count(c=>c.len>27));
    var shortR=R.Where(c=>c.len<=27).ToList(); var pureMembers=R.Where(c=>X181.Inside(c.w,c.len)&&anti.Any(a=>a.len<=c.len&&((c.w^a.w)&K.Mask(a.len))==0)).ToList();
    Console.WriteLine($"members that lie inside a pure rule cylinder: {pureMembers.Count} (depths {string.Join(",",pureMembers.Select(c=>c.len))}); the other {R.Count-pureMembers.Count} are meeting prefixes");
    var meetFirst=R.Where(c=>!pureMembers.Contains(c)).ToList(); Console.WriteLine("non-pure members histogram: "+Hist(meetFirst));
    // each non-pure member is a certified prefix of the roster of 14402 children; count alive children inside each
    var aliveList=ch.Where(c=>c.Alive&&c.Succ).ToList(); int sumAlive=0; var perDepth=new SortedDictionary<int,(int pre,int ch)>();
    foreach(var c in R.Where(c=>c.len<=27&&!pureMembers.Contains(c))){ int n=aliveList.Count(q=>((q.w^c.w)&K.Mask(c.len))==0); sumAlive+=n; var t=perDepth.GetValueOrDefault(c.len); t.pre++; t.ch+=n; perDepth[c.len]=t; }
    Console.WriteLine($"alive certified children inside the non-pure short members: total {sumAlive} of {aliveList.Count}; by prefix depth (prefixes, alive children): "+string.Join(" ",perDepth.Select(kv=>$"d{kv.Key}:({kv.Value.pre},{kv.Value.ch})")));
    var desc=ch.Where(c=>c.Alive&&c.Succ&&!c.meet).Count(); Console.WriteLine($"alive certified children that have no meeting certificate (descent only): {desc}");
    // C79 member
    var c79=pure.First(p=>p.id=="C79"); Console.WriteLine($"C79 cylinder (depth {c79.len}) is a member of R86: {R.Contains((c79.w,c79.len))}");
    // ---------- identity of densities
    foreach(int t in new[]{27,32,53,100}){ var a=K.Theta(t,XU); var b=K.Theta(t,X181); var c=K.Theta(t,new K.Cyl(R)); var d=K.Theta(t,new K.Cyl(m148)); var e=K.Theta(t,new K.Cyl(anti));
      Console.WriteLine($"T={t}: theta(E_T\\U)={K.Frac(a.num,a.M)}; equal for P181: {K.EqFrac(a.num,a.M,b.num,b.M)}, R86: {K.EqFrac(a.num,a.M,c.num,c.M)}, 148-union: {K.EqFrac(a.num,a.M,d.num,d.M)}; without C85 (pure only) = {K.Frac(e.num,e.M)}"); }
    var th100=K.Theta(100,XU); Console.WriteLine("theta_100 = "+K.Frac(th100.num,th100.M)+"  published 123530673091948493683226661/2^99 equal: "+K.EqFrac(th100.num,th100.M,BigInteger.Parse("123530673091948493683226661"),99));
    // ---------- witnesses for the lower bound 86 (independent of T)
    var members=R; var memSet=new HashSet<(ulong,int)>(members);
    int posOk=0; foreach(var c in members){ var st=Descend(c.w,c.len); if(st==null){ Console.WriteLine("member without E points: "+K.Str(c.w,c.len)); continue; }
      ulong ww; var s0=st.Value; if(Find(XU,s0.w,s0.d,s0.a,s0.s,true,out ww)) posOk++; else Console.WriteLine("no positive witness in "+K.Str(c.w,c.len)); }
    Console.WriteLine($"positive witnesses (a point of E_T inside U, for every T) in every member: {posOk} of {members.Count}");
    // branching nodes of the trie spanned by the members
    var anc=new Dictionary<(ulong,int),HashSet<int>>(); foreach(var c in members) for(int L=0;L<c.len;L++){ var k=(c.w&K.Mask(L),L); if(!anc.ContainsKey(k)) anc[k]=new(); anc[k].Add((int)((c.w>>L)&1)); }
    var branching=anc.Where(kv=>kv.Value.Count==2).Select(kv=>kv.Key).OrderBy(k=>k.Item2).ToList();
    Console.WriteLine($"branching nodes (distinct pairwise common ancestors) of the {members.Count} members: {branching.Count}; depth histogram "+Hist(branching.Select(b=>(b.Item1,b.Item2)).ToList()));
    int negOk=0; var bad=new List<string>(); foreach(var b in branching){ var st=Descend(b.Item1,b.Item2); ulong ww; if(st!=null && Find(XU,st.Value.w,st.Value.d,st.Value.a,st.Value.s,false,out ww)) negOk++; else bad.Add(K.Str(b.Item1,b.Item2)); }
    Console.WriteLine($"lca method: branching nodes containing a point of E_T outside U (for every T): {negOk} of {branching.Count}"+(bad.Count>0?" ; failing: "+string.Join(" ",bad):""));
    // sibling method
    int sibOk=0; var sbad=new List<string>(); foreach(var c in members){ if(c.len==0) continue; var sib=(c.w^(1UL<<(c.len-1)),c.len); var st=Descend(sib.Item1,sib.Item2); ulong ww; bool ok=st!=null && !memSet.Contains(sib) && Find(XU,st.Value.w,st.Value.d,st.Value.a,st.Value.s,false,out ww); if(ok) sibOk++; else sbad.Add(K.Str(c.w,c.len)); }
    Console.WriteLine($"sibling method: members whose sibling node contains a point of E_T outside U: {sibOk} of {members.Count}"+(sbad.Count>0?" ; failing members: "+string.Join(" ",sbad):""));
    // ---------- the 78 meeting prefixes: all-parameter meeting identity T^j(r+2^d t)=T(m_t), m_t=m+(2L_j/3)t < r+2^d t
    { int tot=0,good=0; var hs=new SortedDictionary<int,int>(); foreach(var c in R.Where(c=>c.len>=17&&c.len<=27)){ tot++; hs[c.len]=hs.GetValueOrDefault(c.len)+1; BigInteger r=ResOf(c.w,c.len); int d=c.len; BigInteger x=r; int a=0; bool found=false;
        for(int j=1;j<=d&&!found;j++){ if(!x.IsEven){ x=(3*x+1)/2; a++; } else x/=2; BigInteger Lj=BigInteger.Pow(3,a)*(BigInteger.One<<(d-j));
          if(x%3==2){ var m=(2*x-1)/3; if(m>0&&m<r&&2*Lj<3*(BigInteger.One<<d)&&(2*Lj)%3==0){ found=true; bool all=true; var step=2*Lj/3;
              for(int t=0;t<=64&&all;t++){ BigInteger n=r+(BigInteger.One<<d)*t; BigInteger y=n; for(int q=0;q<j;q++) y=y.IsEven?y/2:(3*y+1)/2; BigInteger mt=m+step*t; BigInteger Tm=mt.IsEven?mt/2:(3*mt+1)/2; if(y!=Tm||mt.IsEven||mt>=n||mt<=0) all=false; }
              if(all) good++; } } } }
      Console.WriteLine($"meeting prefixes (members of depth 17..27): {tot} ({string.Join(" ",hs.Select(kv=>$"d{kv.Key}x{kv.Value}"))}); each has a step j with the meeting identity, verified for 65 parameters t: {good} of {tot}"); }
    // print the roster
    Console.WriteLine("ROSTER (word LSB first)"); foreach(var c in members) Console.WriteLine($"  d={c.len} {K.Str(c.w,c.len)} residue={ResOf(c.w,c.len)}");
  }
  static BigInteger ResOf(ulong w,int d){ // residue class r mod 2^d with parity word w: solve bit by bit
    BigInteger r=0; for(int k=0;k<d;k++){ // choose bit k of r so that parity of T^k(r) equals w bit k
      foreach(int bit in new[]{0,1}){ var cand=r+((BigInteger)bit<<k); if(K.WordOf(cand,k+1)==(w&K.Mask(k+1))){ r=cand; break; } } } return r; }
  static string Hist(List<(ulong w,int len)> l)=>string.Join(" ",l.GroupBy(c=>c.len).OrderBy(g=>g.Key).Select(g=>$"d{g.Key}x{g.Count()}"));
  static string Meas(List<(ulong w,int len)> l){ BigInteger n=0; foreach(var c in l) n+=BigInteger.One<<(60-c.len); return K.Frac(n,60); }
  static bool Disjoint(List<(ulong w,int len)> l){ for(int i=0;i<l.Count;i++) for(int j=i+1;j<l.Count;j++){ int L=Math.Min(l[i].len,l[j].len); if(((l[i].w^l[j].w)&K.Mask(L))==0) return false; } return true; }
}
