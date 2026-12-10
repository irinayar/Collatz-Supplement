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

// R9 common code 2: certificate tests for classes r mod 2^d (descent / smaller-origin meeting) and the extension of the C85 roster beyond depth 27
static class Ext {
  static long[] P3=new long[40]; static Ext(){ P3[0]=1; for(int i=1;i<40;i++) P3[i]=P3[i-1]*3; }
  // class r mod 2^d (r the least representative): certified if for some j<=d  either  x_j<r and L_j<2^d   (descent)
  //   or  x_j=2 mod 3, m=(2x_j-1)/3, 0<m<r and 2L_j<3*2^d   (one-step smaller-origin meeting);  L_j=3^(a_j)*2^(d-j)
  public static (bool desc,bool meet) Cert(long r,int d){ long x=r; int a=0; bool desc=false,meet=false; long M=1L<<d;
    for(int j=1;j<=d;j++){ if((x&1)==1){ x=(3*x+1)/2; a++; } else x/=2; long Lj=P3[a]*(1L<<(d-j));
      if(x<r && Lj<M) desc=true; if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r&&2*Lj<3*M) meet=true; } }
    return (desc,meet); }
  // new certified prefixes found at depths 28..maxD by splitting the unresolved classes; returns per depth the list of (r,desc,meet) and final unresolved
  public static (Dictionary<int,List<(long r,bool desc,bool meet)>> newPre,List<long> unresolved) Extend(List<long> unres27,int maxD){
    var newPre=new Dictionary<int,List<(long,bool,bool)>>(); var cur=unres27.ToList();
    for(int d=28;d<=maxD;d++){ var next=new List<long>(); var lst=new List<(long,bool,bool)>();
      foreach(var r in cur) for(int u=0;u<2;u++){ long r2=r+((long)u<<(d-1)); var c=Cert(r2,d); if(c.desc||c.meet) lst.Add((r2,c.desc,c.meet)); else next.Add(r2); }
      newPre[d]=lst; cur=next; }
    return (newPre.ToDictionary(kv=>kv.Key,kv=>kv.Value),cur); }
  // coefficient test of a prefix (class r mod 2^d): a_j >= MinA[j] for all j<=d; returns odd count or -1
  public static int CoefOdd(long r,int d){ long x=r; int a=0; for(int j=1;j<=d;j++){ if((x&1)==1){ x=(3*x+1)/2; a++; } else x/=2; if(a<K.MinA[j]) return -1; } return a; }
}

// R9 part C: safe depth-21 classes outside the parent, off-parent frontier (134 classes), exact residual decomposition.
class P {
  static K.Cyl X;   // sixteen pure rules and the parent 103 mod 8192
  static BigInteger ResOf(ulong w,int d){ BigInteger r=0; for(int k=0;k<d;k++){ foreach(int bit in new[]{0,1}){ var cand=r+((BigInteger)bit<<k); if(K.WordOf(cand,k+1)==(w&K.Mask(k+1))){ r=cand; break; } } } return r; }
  static void Expand(ulong w,int d,int a,int s,int T,List<(ulong w,int d,int a)> safe,List<(ulong w,int d,int a,int s)> left){
    if(X.Inside(w,d)) return;
    if(s==2 && !X.Deeper(w,d)){ safe.Add((w,d,a)); return; }
    if(d==T){ left.Add((w,d,a,s)); return; }
    for(int b=0;b<2;b++){ int na=a+b; if(na<K.MinA[d+1]) continue; if(s==1&&b==0) continue; int ns=s==0?(b==1?0:1):2; Expand(w|((ulong)b<<d),d+1,na,ns,T,safe,left); } }
  static void Main(string[] args){
    var led=K.Ledger(args[0]); var pure=K.Pure(led);
    X=new K.Cyl(pure.Select(p=>(p.w,p.len))); X.Add(K.WordOf(103,13),13);
    // ---- brute force over all 2^21 words of length 21
    var safeBy=new SortedDictionary<int,int>(); int safe=0; var pending=new List<(ulong w,int a,int s)>(); int cohort=0,coefFail=0,inside=0;
    for(ulong w=0; w<(1UL<<21); w++){ int a=0,s=0; bool ok=true; for(int j=0;j<21;j++){ int b=(int)((w>>j)&1); a+=b; if(a<K.MinA[j+1]){ok=false;break;} if(s==1&&b==0){ok=false;break;} s=s==0?(b==1?0:1):2; }
      if(!ok){ coefFail++; continue; } cohort++;
      if(X.Inside(w,21)){ inside++; continue; }
      if(s==2 && !X.Deeper(w,21)){ safe++; safeBy[a]=safeBy.GetValueOrDefault(a)+1; } else pending.Add((w,a,s)); }
    Console.WriteLine($"depth-21 words passing coefficient test and not in family 1^k00: {cohort}; of these inside the parent or a pure rule: {inside}");
    Console.WriteLine($"SAFE depth-21 classes: {safe}; by odd count: "+string.Join(" ",safeBy.Select(kv=>$"{kv.Key}:{kv.Value}")));
    Console.WriteLine($"pending (not safe, not covered): {pending.Count}");
    foreach(var p in pending) Console.WriteLine($"  word {K.Str(p.w,21)} residue mod 2^21 = {ResOf(p.w,21)} odd count {p.a} state {p.s} deeperPure={X.Deeper(p.w,21)}");
    BigInteger safeMass=0; foreach(var kv in safeBy) safeMass+=kv.Value*K.F(100,21,kv.Key);
    var th=BigInteger.Parse("123530673091948493683226661")*2; // theta_100 numerator over 2^100
    Console.WriteLine($"safe-21 bound numerator over 2^100 = {safeMass}  registered 246670083686958982542444267 equal: {safeMass==BigInteger.Parse("246670083686958982542444267")}  value {K.ToD(safeMass,100):R}");
    Console.WriteLine($"safe-21 / theta_100 = {(double)safeMass/(double)th*100:F4}%");
    // ---- frontier refinement
    BigInteger extraMass100=0; int extra100=0;
    foreach(int T in new[]{53,54,55,60,64,80,100,120}){ var sf=new List<(ulong,int,int)>(); var lf=new List<(ulong,int,int,int)>();
      foreach(var p in pending) Expand(p.w,21,p.a,p.s,T,sf,lf);
      BigInteger em=0; foreach(var c in sf) em+=K.F(T,c.Item2,c.Item3);
      BigInteger sm=0; foreach(var kv in safeBy) sm+=kv.Value*K.F(T,21,kv.Key);
      Console.WriteLine($"T={T}: extra safe classes {sf.Count} (T+34={T+34}); still undecided at depth T: {lf.Count} words ({string.Join(",",lf.Select(l=>K.Str(l.Item1,l.Item2).Substring(Math.Max(0,l.Item2-4))+"/s"+l.Item4))}); max depth of an extra class {sf.Max(c=>c.Item2)}");
      if(T==100){ extraMass100=em; extra100=sf.Count; var hist=sf.GroupBy(c=>c.Item2).OrderBy(g=>g.Key).Select(g=>$"d{g.Key}x{g.Count()}"); Console.WriteLine("   extra classes by depth: "+string.Join(" ",hist)); }
    }
    bool allT=true; for(int T=53;T<=140;T++){ var sf=new List<(ulong,int,int)>(); var lf=new List<(ulong,int,int,int)>(); foreach(var p in pending) Expand(p.w,21,p.a,p.s,T,sf,lf); if(sf.Count!=T+34||lf.Count!=2) {allT=false; Console.WriteLine($"  T={T}: {sf.Count} extra, {lf.Count} left"); } }
    Console.WriteLine($"number of extra safe classes equals T+34 and exactly 2 undecided words for every T in 53..140: {allT}");
    BigInteger safe21=safeMass; BigInteger off=safe21+extraMass100+1; // two undecided words, each half mass (2^-101) -> numerator 1 over 2^100
    Console.WriteLine($"extra mass (134 classes) numerator = {extraMass100}; off-parent L_100 = safe21 + extra + 1 = {off}  registered 246807849018654898020050094 equal: {off==BigInteger.Parse("246807849018654898020050094")}");
    Console.WriteLine($"improvement over the 21-bit bound = {off-safe21}; registered 137765331695915477605827 equal: {off-safe21==BigInteger.Parse("137765331695915477605827")}; as a fraction {K.ToD(off-safe21,100):E5}");
    Console.WriteLine($"L_100 / theta_100 = {(double)off/(double)th*100:F4}%  ;  L_100/2^100 = {K.ToD(off,100):R}");
    // ---- parent part: the 1982 unresolved children
    var pure2=K.Pure(led); var ch=K.Children(pure2);
    var unres=ch.Where(c=>!c.Succ).ToList(); Console.WriteLine($"unresolved children {unres.Count}, all alive: {unres.All(c=>c.Alive)}, odd counts at depth 27: "+string.Join(" ",unres.GroupBy(c=>c.a).OrderBy(g=>g.Key).Select(g=>$"{g.Key}:{g.Count()}")));
    foreach(int T in new[]{53,54,64,100}){ var sf=new List<(ulong,int,int)>(); var lf=new List<(ulong,int,int,int)>(); foreach(var p in pending) Expand(p.w,21,p.a,p.s,T,sf,lf);
      BigInteger offT=0; foreach(var kv in safeBy) offT+=kv.Value*K.F(T,21,kv.Key); foreach(var c in sf) offT+=K.F(T,c.Item2,c.Item3); offT+=lf.Count/2;
      BigInteger parT=0; foreach(var c in unres) parT+=K.F(T,27,c.a);
      var X2=new K.Cyl(pure2.Select(p=>(p.w,p.len))); foreach(var c in ch.Where(c=>c.Succ)) X2.Add(c.w,27);
      var thT=K.Theta(T,X2); // numerator over 2^M, M=max(T,60)+1
      bool eq=K.EqFrac(offT+parT,T,thT.num,thT.M);
      Console.WriteLine($"T={T}: off-parent {offT}, parent part {parT}; sum equals theta_T computed by the trie method: {eq}"+(T==100?$"\n   parent part (1982 children) = {parT}  registered 253497165242089346403228 equal: {parT==BigInteger.Parse("253497165242089346403228")}; theta_100 numerator = off+parent = {offT+parT} = 2*123530673091948493683226661: {offT+parT==th}":"")); }
    Console.WriteLine($"percent of theta_100: safe-21 {(double)safeMass/(double)th*100:F4}, L_100 {(double)off/(double)th*100:F4}, parent {(double)BigInteger.Parse("253497165242089346403228")/(double)th*100:F4}");
  }
}
