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

// R9 part D: the earlier (29/30)^T bound for the depth-33..36 marginal B_T, exact check to T1, analytic tail beyond.
class P {
  static void Main(string[] args){
    var led=K.Ledger(args[0]); var pure=K.Pure(led); var ch=K.Children(pure);
    var unres=ch.Where(c=>!c.Succ).Select(c=>c.r).ToList(); var ext=Ext.Extend(unres,36);
    // alive new prefixes of depth 33..36 by (depth, odd count)
    var N=new Dictionary<(int,int),int>(); foreach(var d in new[]{33,34,35,36}) foreach(var q in ext.newPre[d]){ int a=Ext.CoefOdd(q.r,d); if(a<0) continue; N[(d,a)]=N.GetValueOrDefault((d,a))+1; }
    Console.WriteLine("alive new prefixes (d,a):count = "+string.Join(" ",N.OrderBy(kv=>kv.Key).Select(kv=>$"({kv.Key.Item1},{kv.Key.Item2}):{kv.Value}")));
    int Tmax=int.Parse(args[1]); BigInteger C=BigInteger.Parse("7874115549"); // C/2^53
    var cnt=new BigInteger[Tmax+2]; // cnt[a] at current level; level 0 empty
    var u=new BigInteger[Tmax+1];
    int lo=0; // first level with data = 33
    bool ok=true; double bestK=0; int bestT=0; BigInteger P30=1,P29=1; // 30^(T-36), 29^(T-36)
    var f=new List<string>();
    for(int j=33;j<=Tmax;j++){
      // inject prefixes of depth j
      if(j<=36) foreach(var kv in N) if(kv.Key.Item1==j) cnt[kv.Key.Item2]+=kv.Value;
      // survivors at level j
      BigInteger s=0; for(int a=0;a<=j;a++) s+=cnt[a]; u[j]=s;
      if(j>=36){ if(j>36){ P30*=30; P29*=29; }
        // check u_j/2^j <= C/2^53 (29/30)^(j-36)  <=>  u_j*2^53*30^(j-36) <= C*2^j*29^(j-36)
        if(u[j]*(BigInteger.One<<53)*P30 > C*(BigInteger.One<<j)*P29){ ok=false; f.Add("T="+j); }
        double lk=BigInteger.Log(u[j])-j*Math.Log(2)+(j-36)*Math.Log(30.0/29.0); if(j==36||lk>bestK){ bestK=lk; bestT=j; } }
      if(j==36) Console.WriteLine($"u_36 = {u[36]} (registered 47073)");
      if(j==100) Console.WriteLine($"u_100 = {u[100]} (registered 2956455797824362078264)");
      if(j==256||j==512) Console.WriteLine($"B_{j} = {Math.Exp(BigInteger.Log(u[j])-j*Math.Log(2)):E6}");
      // evolve to level j+1
      if(j<Tmax){ var nx=new BigInteger[Tmax+2]; int m=K.MinA[j+1]; for(int a=0;a<=j;a++){ if(cnt[a].IsZero) continue; if(a>=m) nx[a]+=cnt[a]; nx[a+1]+=cnt[a]; } cnt=nx; }
    }
    Console.WriteLine($"exact check B_T <= (7874115549/2^53)(29/30)^(T-36) for T=36..{Tmax}: {ok} {string.Join(",",f.Take(10))}");
    double Cd=7874115549.0/9007199254740992.0; Console.WriteLine($"C = {Cd:E6};  B_36 = {Math.Exp(BigInteger.Log(u[36])-36*Math.Log(2)):E6} (registered 6.850023e-7); sup_T B_T (30/29)^(T-36) = {Math.Exp(bestK):E6} at T={bestT}; ratio C/sup = {Cd/Math.Exp(bestK):F6}");
    // the supremum with exact value and the smallest numerator over 2^53 that works
    BigInteger bestNum=0; { // recompute sup as rational: maximize u_T*30^(T-36)/(29^(T-36)*2^T)
      }
    foreach(int T in new[]{36,37,40,50,60,80,100,150,200,300,500,1000}){ if(T<=Tmax) Console.WriteLine($"  T={T}: B_T={Math.Exp(BigInteger.Log(u[T])-T*Math.Log(2)):E5}  bound={Cd*Math.Pow(29.0/30.0,T-36):E5}  B_T/bound={Math.Exp(BigInteger.Log(u[T])-T*Math.Log(2))/(Cd*Math.Pow(29.0/30.0,T-36)):F5}"); }
    // ratio u_{T+1}/(2u_T): equals 1 unless the boundary a=MinA[T] is cut; report the number of T in 36..Tmax-1 with ratio above 29/30
    int above=0; for(int T=36;T<Tmax;T++){ if(u[T+1]*30>u[T]*58) above++; } Console.WriteLine($"steps T->T+1 with u_(T+1)/(2u_T) > 29/30: {above} of {Tmax-36}  (so the bound cannot come from a per-step ratio)");
    // Hoeffding tail beyond Tmax: B_T <= 2^-13 exp(-2 t^2/n), n=T-13, t=beta T-2.5 ; require <= C (29/30)^(T-36)
    double alpha=Math.Log(2)/Math.Log(3), beta=alpha-0.5, lam=Math.Log(30.0/29.0); int parentOnes=K.Pop(K.WordOf(103,13),13);
    Console.WriteLine($"parent word has {parentOnes} ones in 13 letters; beta=alpha-1/2={beta:R}; 2beta^2={2*beta*beta:R}; lambda=ln(30/29)={lam:R}");
    int firstOK=-1; bool stay=true; for(int T=20;T<=20000000;T+= (T<100000?1:1000)){ double n=T-13, t=(alpha*T)-parentOnes-n/2; if(t<=0) continue; double lhs=-13*Math.Log(2)-2*t*t/n; double rhs=Math.Log(Cd)-(T-36)*lam; bool good=lhs<=rhs; if(good&&firstOK<0) firstOK=T; if(firstOK>=0&&!good) {stay=false; Console.WriteLine("  fails again at T="+T);} }
    Console.WriteLine($"Hoeffding bound 2^-13 exp(-2t^2/n) <= C (29/30)^(T-36): first T = {firstOK}, holds for all later sampled T up to 2e7: {stay}");
    // ---------- per-family analysis: B_T = 5778 F(T,33,21)/2^T + 35517 F(T,36,23)/2^T ; constant reconstruction
    BigInteger[] Forward(int d0,int a0,int Tm){ var res=new BigInteger[Tm+1]; var c=new BigInteger[Tm+2]; c[a0]=1; res[d0]=1;
      for(int j=d0;j<Tm;j++){ var nx=new BigInteger[Tm+2]; int m=K.MinA[j+1]; BigInteger s=0; for(int a=0;a<=j;a++){ if(c[a].IsZero) continue; if(a>=m) nx[a]+=c[a]; nx[a+1]+=c[a]; } c=nx; for(int a=0;a<=j+1;a++) s+=c[a]; res[j+1]=s; } return res; }
    var u1=Forward(36,23,Tmax); var u2=Forward(33,21,Tmax);
    bool okB=true; for(int T=36;T<=Tmax;T++){ if(5778*u2[T]+35517*u1[T]!=u[T]){ okB=false; } }
    Console.WriteLine($"B_T numerator = 5778*F(T,33,21)+35517*F(T,36,23) for T=36..{Tmax}: {okB}  (F(36,33,21)={u2[36]}, F(37,33,21)={u2[37]})");
    BigInteger CC=BigInteger.Parse("7874115549"); // 2^53 * C
    Console.WriteLine($"2^36*C = 7874115549/2^17 = {(double)CC/131072.0:F4};  C0 = 35517 + 5778*17/4 = 60073.5 (per-family constants 1 and 17/32); C >= C0: {CC*2>=(BigInteger)120147*131072}; implied constant of the 33-family = {((double)CC/131072.0-35517)/(5778*8):F6}");
    bool f1ok=true,f2ok=true,f2half=true; double s1=0,s2=0; for(int T=36;T<=Tmax;T++){ var p30=BigInteger.Pow(30,T-36); var p29=BigInteger.Pow(29,T-36); var p2=BigInteger.One<<(T-36);
      if(u1[T]*p30>p2*p29) f1ok=false;
      if(u2[T]*p30*32>17*(BigInteger.One<<(T-33))*p29) f2ok=false;
      if(u2[T]*p30*4>(BigInteger.One<<(T-33))*p29) f2half=false;
      s1=Math.Max(s1,Math.Exp(BigInteger.Log(u1[T])-(T-36)*Math.Log(2)+(T-36)*Math.Log(30.0/29))); s2=Math.Max(s2,Math.Exp(BigInteger.Log(u2[T])-(T-33)*Math.Log(2)+(T-36)*Math.Log(30.0/29))); }
    Console.WriteLine($"per family, T=36..{Tmax}: F(T,36,23)/2^(T-36) <= (29/30)^(T-36): {f1ok} (sup of ratio {s1:F6});  F(T,33,21)/2^(T-33) <= (17/32)(29/30)^(T-36): {f2ok}; <= (1/4)(29/30)^(T-36): {f2half} (sup of ratio {s2:F6})");
    foreach(var fam in new[]{(36,23,1.0,"F(T,36,23)"),(33,21,17.0/32,"F(T,33,21)"),(33,21,0.25,"F(T,33,21)")}){ int first=-1; bool st=true; for(int T=fam.Item1+1;T<=20000000;T+=(T<100000?1:1000)){ double n=T-fam.Item1, t=alpha*T-fam.Item2-n/2; if(t<=0) continue; double lhs=-2*t*t/n, rhs=Math.Log(fam.Item3)-(T-36)*lam; bool good=lhs<=rhs; if(good&&first<0) first=T; if(first>=0&&!good) st=false; }
      Console.WriteLine($"Hoeffding for {fam.Item4}/2^(T-d) <= {fam.Item3}(29/30)^(T-36): holds from T={first} on (sampled to 2e7): {st}"); }
  }
}
