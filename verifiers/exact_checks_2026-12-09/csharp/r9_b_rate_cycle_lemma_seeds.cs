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

// R9 part B: sharp exponential rate, cycle lemma, short seeds (6 bits, 33 bits, earlier 55/53 bits).
class P {
  static BigInteger[] Gm;   // G(m): words of length m with a_j>=MinA[j] for all j<=m
  static BigInteger ResOf(ulong w,int d){ BigInteger r=0; for(int k=0;k<d;k++){ foreach(int bit in new[]{0,1}){ var cand=r+((BigInteger)bit<<k); if(K.WordOf(cand,k+1)==(w&K.Mask(k+1))){ r=cand; break; } } } return r; }
  static ulong WordOfLong(long r,int d){ return K.WordOf(r,d); }
  static void Main(string[] args){
    var led=K.Ledger(args[0]); var pure=K.Pure(led);
    double alpha=Math.Log(2)/Math.Log(3); double H=-(alpha*Math.Log(alpha,2)+(1-alpha)*Math.Log(1-alpha,2)); double rho=Math.Pow(2,H-1);
    double D=alpha*Math.Log(alpha/0.5)+(1-alpha)*Math.Log((1-alpha)/0.5);
    Console.WriteLine($"alpha=log_3 2={alpha:R}, H_2(alpha)={H:R}, rho=2^(H-1)={rho:R}, exp(-D(alpha||1/2))={Math.Exp(-D):R}, registered 0.9659065532334377");
    // G(m) by DP
    int MM=700; Gm=new BigInteger[MM+1]; var cnt=new Dictionary<int,BigInteger>{{0,1}}; Gm[0]=1;
    for(int j=1;j<=MM;j++){ var nx=new Dictionary<int,BigInteger>(); foreach(var kv in cnt){ foreach(int b in new[]{0,1}){ int na=kv.Key+b; if(na<K.MinA[j]) continue; nx[na]=nx.GetValueOrDefault(na)+kv.Value; } } cnt=nx; Gm[j]=cnt.Values.Aggregate(BigInteger.Zero,(s,v)=>s+v); }
    Console.WriteLine("G(m) for m=0..12: "+string.Join(" ",Enumerable.Range(0,13).Select(m=>Gm[m].ToString())));
    // ---- exact binomial tail vs Chernoff:  P(Bin(T,1/2)>=MinA[T]) <= rho^T
    BigInteger[] row=new BigInteger[1]{1}; bool chernoff=true; double worst=0; int worstT=0;
    var tail=new double[MM+1];
    for(int T=1;T<=MM;T++){ var nr=new BigInteger[T+1]; for(int k=0;k<=T;k++){ nr[k]=(k<T?row[k]:0)+(k>0?row[k-1]:0); } row=nr; BigInteger t=0; for(int k=K.MinA[T];k<=T;k++) t+=row[k]; double lt=BigInteger.Log(t)-T*Math.Log(2); tail[T]=lt; double lr=T*Math.Log(rho); if(lt>lr+1e-12){ chernoff=false; Console.WriteLine($"  Chernoff violated at T={T}"); } if(lt-lr>worst||T==1){ worst=lt-lr; worstT=T; } }
    Console.WriteLine($"exact tail P(Bin(T,1/2) >= ceil(alpha T)) <= rho^T checked for T=1..{MM}: {chernoff} (largest log ratio {worst:F6} at T={worstT})");
    // ---- survivor density theta_T for T up to 100 and its bounds
    var ch=K.Children(pure); var U=new K.Cyl(pure.Select(p=>(p.w,p.len))); foreach(var c in ch.Where(c=>c.Succ)) U.Add(c.w,27);
    bool upOK=true,loOK=true; var th=new Dictionary<int,(BigInteger num,int M)>();
    for(int T=6;T<=100;T++){ var t=K.Theta(T,U); th[T]=t; double lth=BigInteger.Log(t.num)-t.M*Math.Log(2); if(lth>T*Math.Log(rho)+1e-12) upOK=false;
      // lower bound G(T-6)/2^T : t.num/2^M >= G(T-6)/2^T  <=>  t.num*2^T >= G(T-6)*2^M
      if(t.num*(BigInteger.One<<T) < Gm[T-6]*(BigInteger.One<<t.M)) loOK=false; }
    Console.WriteLine($"theta_T <= rho^T for T=6..100: {upOK};  theta_T >= G(T-6)/2^T for T=6..100: {loOK}");
    Console.WriteLine($"theta_100 = {K.ToD(th[100].num,th[100].M):R};  G(94)/2^100 = {K.ToD(Gm[94],100):R} (registered about 5.07e-6);  rho^100={Math.Pow(rho,100):R}");
    foreach(int T in new[]{27,32,53,100}) Console.WriteLine($"  T={T}: theta_T^(1/T)={Math.Exp((BigInteger.Log(th[T].num)-th[T].M*Math.Log(2))/T):F6}");
    // rate of G(m)/2^m and of the explicit lower bound
    foreach(int m in new[]{50,100,200,400,700}){ double lg=BigInteger.Log(Gm[m])-m*Math.Log(2); Console.WriteLine($"  m={m}: (G(m)/2^m)^(1/m)={Math.Exp(lg/m):F6}  G(m)/2^m={Math.Exp(lg):E4}  rho^m={Math.Pow(rho,m):E4}  ratio={Math.Exp(lg)/Math.Pow(rho,m):E4}"); }
    // cycle-lemma lower bound  G(m) >= #{words with >= MinA[m] ones}/m
    bool cyc=true; BigInteger[] r2=new BigInteger[1]{1}; for(int m=1;m<=MM;m++){ var nr=new BigInteger[m+1]; for(int k=0;k<=m;k++) nr[k]=(k<m?r2[k]:0)+(k>0?r2[k-1]:0); r2=nr; BigInteger tt=0; for(int k=K.MinA[m];k<=m;k++) tt+=r2[k]; if(Gm[m]*m<tt){ cyc=false; Console.WriteLine("cycle bound fails at "+m); } }
    Console.WriteLine($"G(m) >= (1/m)*#{{words with >=ceil(alpha m) ones}} for m=1..{MM}: {cyc}");
    // brute-force cycle lemma for m<=22: every word with a_m>=MinA[m] has a rotation in the good set
    bool rot=true; for(int m=1;m<=22&&rot;m++){ for(ulong w=0;w<(1UL<<m);w++){ int tot=BitOperations.PopCount(w); if(tot<K.MinA[m]) continue; bool found=false; for(int sh=0;sh<m&&!found;sh++){ ulong rw=((w>>sh)|(w<<(m-sh)))&K.Mask(m); int a=0; bool ok=true; for(int j=0;j<m;j++){ a+=(int)((rw>>j)&1); if(a<K.MinA[j+1]){ok=false;break;} } if(ok) found=true; } if(!found){ rot=false; Console.WriteLine("no good rotation for word "+K.Str(w,m)); break; } } }
    Console.WriteLine($"cycle lemma (every word of length m<=22 with a_m>=ceil(alpha m) has a good rotation) by brute force: {rot}");
    // ---- seed 47 mod 64 and the four conditions
    var pw=K.WordOf(103,13);
    bool Meets(ulong w,int d,List<(string id,ulong w,int len)> rules)=>rules.Any(p=>((w^p.w)&K.Mask(Math.Min(d,p.len)))==0);
    Func<ulong,int,(bool esc,bool coef,bool disjParent,bool noPure)> Cond=(w,d)=>{ int a=0,s=0; bool coef=true,fam=false; for(int j=0;j<d;j++){ int b=(int)((w>>j)&1); a+=b; if(a<K.MinA[j+1]) coef=false; if(s==1&&b==0) fam=true; s=s==0?(b==1?0:1):2; }
      return (s==2&&!fam, coef, ((w^pw)&K.Mask(Math.Min(d,13)))!=0, !Meets(w,d,pure)); };
    var w47=K.WordOf(47,6); Console.WriteLine($"class 47 mod 64: word {K.Str(w47,6)} conditions {Cond(w47,6)} ; parent mod 64 = {103%64}");
    for(int d=1;d<=9;d++){ var ok=new List<string>(); for(ulong w=0;w<(1UL<<d);w++){ var c=Cond(w,d); if(c.esc&&c.coef&&c.disjParent&&c.noPure) ok.Add(K.Str(w,d)+"=res"+ResOf(w,d)); } Console.WriteLine($"  length {d}: prefixes meeting all four conditions: {ok.Count} {(ok.Count>0&&ok.Count<=6?string.Join(" ",ok):"")}"); }
    // pairwise detail for length-6 candidates: which condition fails for each of the 64 words
    { var fails=new Dictionary<string,int>(); for(ulong w=0;w<64;w++){ var c=Cond(w,6); string k=$"esc={(c.esc?1:0)} coef={(c.coef?1:0)} disjParent={(c.disjParent?1:0)} noPure={(c.noPure?1:0)}"; fails[k]=fails.GetValueOrDefault(k)+1; } foreach(var kv in fails.OrderBy(k=>k.Key)) Console.WriteLine("   length-6 words with "+kv.Key+": "+kv.Value); }
    // seed 2^53-1 mod 2^55 (the first form)
    var w55=K.WordOf(BigInteger.Pow(2,53)-1,55); Console.WriteLine($"class 2^53-1 mod 2^55: word {K.Str(w55,55)} conditions {Cond(w55,55)}");
    Console.WriteLine($"bound from the 55-bit seed at T=100: G(45)/2^100 = {K.ToD(Gm[45],100):E4} (registered about 1.13e-20); from the 6-bit seed: G(94)/2^100 = {K.ToD(Gm[94],100):E4}");
    // ---- depth 33 meeting certificate 2441319 mod 2^33 and the marginal B_T
    long seed33=2441319; var w33=K.WordOf(seed33,33); var cert=Ext.Cert(seed33,33); int a33=Ext.CoefOdd(seed33,33);
    Console.WriteLine($"class 2441319 mod 2^33: word {K.Str(w33,33)} odd count {a33} (needs >= {K.MinA[33]}); parent prefix equal: {((w33^pw)&K.Mask(13))==0}; certificate at depth 33: descent={cert.desc} meeting={cert.meet}");
    var unres=ch.Where(c=>!c.Succ).Select(c=>c.r).ToList(); var ext=Ext.Extend(unres,36);
    foreach(var d in ext.newPre.Keys.OrderBy(k=>k)) Console.WriteLine($"  new prefixes of depth {d}: {ext.newPre[d].Count}");
    bool isNew33=ext.newPre[33].Any(q=>q.r==seed33); var q33=ext.newPre[33].First(q=>q.r==seed33);
    Console.WriteLine($"2441319 is one of the new depth-33 prefixes: {isNew33} (descent {q33.desc}, meeting {q33.meet}); its depth-27 prefix is an unresolved child: {unres.Contains(seed33&((1L<<27)-1))}");
    // is the seed's prefix at lower depth uncertified?
    bool earlier=false; for(int d=14;d<=32;d++){ var c=Ext.Cert(seed33&((1L<<d)-1),d); if(c.desc||c.meet) earlier=true; } Console.WriteLine($"any certified prefix of the seed at depth 14..32: {earlier}");
    foreach(int T in new[]{36,53,67,100}){ if(T>=33){ Console.WriteLine($"  T={T}: G(T-33)/2^T = {K.ToD(Gm[T-33],T):E4}"); } }
    // B_T exact (survivors in the new prefixes of depth 33..36)
    var N=new Dictionary<(int,int),int>(); foreach(var d in new[]{33,34,35,36}) foreach(var q in ext.newPre[d]){ int a=Ext.CoefOdd(q.r,d); if(a<0) continue; N[(d,a)]=N.GetValueOrDefault((d,a))+1; }
    Func<int,BigInteger> B=T=>{ BigInteger s=0; foreach(var kv in N) s+=kv.Value*K.F(T,kv.Key.Item1,kv.Key.Item2); return s; };
    Console.WriteLine($"B_36 numerator over 2^36 = {B(36)} (registered 47073); B_100 numerator over 2^100 = {B(100)} (registered 2956455797824362078264)");
    BigInteger b100=B(100); Console.WriteLine($"B_100 = {K.ToD(b100,100):E6}; seed bound G(67)/2^100 = {K.ToD(Gm[67],100):E6} (registered 1.44e-13); B_100 >= bound: {b100*(BigInteger.One<<0)>=Gm[67]}");
    bool bOK=true; for(int T=36;T<=140;T++){ if(B(T)<Gm[T-33]) {bOK=false; Console.WriteLine("  B_T < G(T-33) at T="+T);} } Console.WriteLine($"B_T >= G(T-33)/2^T for T=36..140: {bOK}");
    // what 53-bit seed would give 4.60e-20 at T=100 ?
    for(int m=40;m<=60;m++){ double v=K.ToD(Gm[100-m],100); if(v>1e-20 && v<1e-19) Console.WriteLine($"  seed of {m} bits would give G({100-m})/2^100 = {v:E4}"); }
    // all-odd extension: the 33-bit seed extended by ones to 53 bits
    Console.WriteLine($"B_T lower bound from a 53-bit seed (33-bit certificate followed by twenty 1s): G(47)/2^100 = {K.ToD(Gm[47],100):E4}");
    // minimal seeds for the marginal: shortest certified prefix inside the new group having a_d >= MinA[d] and escaped
    int shortestNew=ext.newPre.Where(kv=>kv.Value.Any(q=>Ext.CoefOdd(q.r,kv.Key)>=0)).Min(kv=>kv.Key);
    Console.WriteLine($"shortest depth among new prefixes with no coefficient crossing: {shortestNew}; number of such 33-prefixes {ext.newPre[33].Count(q=>Ext.CoefOdd(q.r,33)>=0)}");
  }
}
