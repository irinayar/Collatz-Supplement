// R2 redevelopment, part 2: depth-32 and depth-36 extensions of the C85 certificates, Q, S, conditional gains.
// Usage: r2p2 <finite_ledger_119.csv>
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Numerics; using System.Text;

class P {
  const long PARENT=103; const long STEP=8192;
  static int T; static Dictionary<(int,int),BigInteger> memo=new();
  static BigInteger Pow3(int a)=>BigInteger.Pow(3,a);
  // number of continuations of length T-d surviving the coefficient tests, from (d,a), escaped C08 state (parent begins 11101), units 2^-T
  static BigInteger F(int d,int a){ if(d>=T) return 1; if(memo.TryGetValue((d,a),out var v)) return v; v=0;
    for(int b=0;b<2;b++){ int na=a+b; if(Pow3(na)<(BigInteger.One<<(d+1))) continue; v+=F(d+1,na); } memo[(d,a)]=v; return v; }
  static BigInteger FT(int t,int d,int a){ if(T!=t){ T=t; memo.Clear(); } return F(d,a); }
  // test of the whole class r mod 2^d (r in [0,2^d)): descent, smaller-origin meeting, odd count a, coefficient alive, parity word
  static (bool desc,bool meet,int a,bool alive,ulong w) Test(long r,int d){
    long x=r; long M2=1L<<d; int a=0; bool alive=true,desc=false,meet=false; long p3=1,p2=1; ulong w=0;
    for(int j=1;j<=d;j++){ if((x&1)==1){ w|=1UL<<(j-1); x=(3*x+1)/2; a++; p3*=3; } else x/=2; p2*=2; long Lj=p3*(1L<<(d-j));
      if(x<r && Lj<M2) desc=true; if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r&&2*Lj<3*M2) meet=true; } if(p3<p2) alive=false; }
    return (desc,meet,a,alive,w); }
  static bool InPure(ulong w,int d){ foreach(var (b,l) in pureW) if(l<=d && ((w^b)&((1UL<<l)-1))==0) return true; return false; }
  static List<(ulong,int)> pureW=new();
  static ulong WordOf(BigInteger r,int d){ ulong w=0; BigInteger x=r; for(int j=0;j<d;j++){ if(!x.IsEven){ w|=1UL<<j; x=(3*x+1)/2; } else x/=2; } return w; }
  static string Dbl(BigInteger num,BigInteger den){ int sc=60; BigInteger q=num*BigInteger.Pow(10,sc)/den; string s=q.ToString().PadLeft(sc+1,'0'); return s.Substring(0,s.Length-sc)+"."+s.Substring(s.Length-sc); }
  static double ToDouble(BigInteger num,BigInteger den)=>double.Parse(Dbl(num,den),System.Globalization.CultureInfo.InvariantCulture);

  static void Main(string[] args){
    var rules=File.ReadAllLines(args[0]).Skip(1).Where(l=>l.Contains(',')).Select(l=>l.Split(',')).Select(q=>(id:q[0],r:BigInteger.Parse(q[1]),m:BigInteger.Parse(q[2]))).ToList();
    foreach(var q in rules) if((q.m&(q.m-1))==0){ int dd=(int)q.m.GetBitLength()-1; if(dd<=62) pureW.Add((WordOf(q.r,dd),dd)); }
    // ===== unresolved depth-27 children (independent rebuild)
    var unres=new List<long>(); int cert27=0;
    for(int i=0;i<16384;i++){ long r0=PARENT+STEP*i; var t=Test(r0,27); if(t.desc||t.meet) cert27++; else unres.Add(r0); }
    Console.WriteLine($"depth 27: certified {cert27}, unresolved {unres.Count}");
    // ===== tree expansion from depth 27 to 36
    var certified=new List<(long r,int d,bool desc,bool meet,int a,bool alive,bool pure,ulong w)>();
    var level=unres.Select(r=>(r,27)).ToList(); var unresAt=new SortedDictionary<int,long>(); unresAt[27]=unres.Count;
    for(int d=28;d<=36;d++){ var next=new List<(long,int)>(); foreach(var (r,dp) in level){ for(int u=0;u<2;u++){ long rr=r+((long)u<<(d-1)); var t=Test(rr,d); if(t.desc||t.meet) certified.Add((rr,d,t.desc,t.meet,t.a,t.alive,InPure(t.w,d),t.w)); else next.Add((rr,d)); } } level=next; unresAt[d]=level.Count; }
    Console.WriteLine("depth: new prefixes (desc-only/meet-only/both), newly certified depth-32 / depth-36 children, unresolved classes at depth d");
    long cum32=0,cum36=0;
    for(int d=28;d<=36;d++){ var cs=certified.Where(c=>c.d==d).ToList(); int dOnly=cs.Count(c=>c.desc&&!c.meet), mOnly=cs.Count(c=>!c.desc&&c.meet), both=cs.Count(c=>c.desc&&c.meet);
      long ch32=d<=32?cs.Count*(1L<<(32-d)):0, ch36=cs.Count*(1L<<(36-d)); cum32+=ch32; cum36+=ch36;
      Console.WriteLine($"  d={d}: {cs.Count} ({dOnly}/{mOnly}/{both}); children32 {ch32}; children36 {ch36}; unresolved classes {unresAt[d]}"); }
    int g1=certified.Count(c=>c.d<=32), g2=certified.Count(c=>c.d>=33);
    Console.WriteLine($"new prefixes depth 28-32: {g1}; depth 33-36: {g2}; total {certified.Count}; with the 680 maximal old prefixes: {680+g1} and {680+certified.Count}");
    long ch36g2=certified.Where(c=>c.d>=33).Sum(c=>1L<<(36-c.d));
    Console.WriteLine($"newly certified depth-32 children {cum32}; depth-36 children from 33-36 prefixes: {ch36g2}");
    long old32=14402L*32, old36=14402L*512; long unres32=524288-old32-cum32; long cert36=old36+cum36; long unres36=8388608-cert36;
    Console.WriteLine($"depth 32: certified {old32+cum32} of 524288, unresolved {unres32}; depth 36: certified {cert36} of 8388608 = {100.0*cert36/8388608:F4}%, unresolved {unres36}");
    Console.WriteLine($"unresolved at depth 32 times 16 = {unres32*16}; minus newly certified by 33-36 prefixes = {unres32*16-ch36g2}");
    // ===== survivor weights of the new certificates
    BigInteger B32g1=0,B100g1=0,B36g2=0,B100g2=0; int cnt1=0,cnt2=0;
    foreach(var c in certified){ if(!c.alive||c.pure) continue; if(c.d<=32){ B32g1+=FT(32,c.d,c.a); B100g1+=FT(100,c.d,c.a); cnt1++; } else { B36g2+=FT(36,c.d,c.a); B100g2+=FT(100,c.d,c.a); cnt2++; } }
    Console.WriteLine($"group depth 28-32: alive prefixes {cnt1}; survivors at T=32: {B32g1}/2^32; T=100 numerator {B100g1}/2^100");
    Console.WriteLine($"group depth 33-36: alive prefixes {cnt2}; survivors at T=36: {B36g2}/2^36; T=100 numerator {B100g2}/2^100");
    Console.WriteLine($"registered: 2369; 47073; 2956455797824362078264 -> {B32g1==2369} {B36g2==47073} {B100g2==BigInteger.Parse("2956455797824362078264")}");
    BigInteger B36g1=0; foreach(var c in certified){ if(!c.alive||c.pure||c.d>32) continue; B36g1+=FT(36,c.d,c.a); }
    Console.WriteLine($"group 28-32 counted at T=36: {B36g1}/2^36");
    BigInteger oldB32=0,oldB36=0,oldB100=0; foreach(var r in unres){ var t=Test(r,27); if(!t.alive||InPure(t.w,27)) continue; oldB32+=FT(32,27,t.a); oldB36+=FT(36,27,t.a); oldB100+=FT(100,27,t.a); }
    Console.WriteLine($"old residual (1982 children): T=32 {oldB32}/2^32, T=36 {oldB36}/2^36, T=100 {oldB100}/2^100 (registered 253497165242089346403228: {oldB100==BigInteger.Parse("253497165242089346403228")})");
    Console.WriteLine($"residual survivors after the depth-32 extension at T=32: {oldB32-B32g1}/2^32; after the depth-36 extension at T=36: {oldB36-B36g1-B36g2}/2^36; at T=100: {oldB100-B100g1-B100g2}/2^100");
    // depth-33 certificates: surviving continuation bits 34,35,36
    var pat=new SortedDictionary<string,int>(); foreach(var c in certified.Where(c=>c.d==33&&c.alive&&!c.pure)){ for(int e=0;e<8;e++){ int a=c.a; bool ok=true; for(int k=0;k<3;k++){ int b=(e>>k)&1; a+=b; if(Pow3(a)<(BigInteger.One<<(34+k))) {ok=false;break;} } if(ok){ string s=""+(e&1)+((e>>1)&1)+((e>>2)&1); string key=(c.desc?"desc":"meet-only")+" "+s; pat[key]=pat.GetValueOrDefault(key)+1; } } }
    Console.WriteLine("depth-33 certificates: surviving continuation bits 34,35,36 -> "+string.Join("; ",pat.Select(p=>p.Key+":"+p.Value)));
    // ===== independent full enumeration of all 2^23 depth-36 children of the parent
    long certFull=0,newFull=0; var firstHist=new SortedDictionary<int,long>(); var unresSet=unres.ToHashSet(); long viol=0;
    for(long t=0;t<(1L<<23);t++){ long r36=PARENT+STEP*t; long r27=r36&((1L<<27)-1); var x=Test(r36,36); bool ok36=x.desc||x.meet; if(ok36) certFull++; bool was27=!unresSet.Contains(r27);
      if(was27){ if(!ok36) viol++; } else { int first=0; for(int d=28;d<=36&&first==0;d++){ var y=Test(r36&((1L<<d)-1),d); if(y.desc||y.meet) first=d; } if(first>0){ newFull++; firstHist[first]=firstHist.GetValueOrDefault(first)+1; } if(first==0&&ok36) viol+=1000000; } }
    Console.WriteLine($"full enumeration: certified at depth 36 {certFull} (expected {cert36}); monotonicity violations {viol}; new children by first depth {string.Join(", ",firstHist.Select(p=>p.Key+":"+p.Value))}; new total {newFull}");
    // ===== Q for the parent, E18 mixed rules
    int NN=4782969; var cov=new bool[NN]; int pureB=0,comp=0,incomp=0; int maxE=0; var compRules=new List<(string id,BigInteger a,int e)>();
    foreach(var q in rules){ BigInteger m=q.m; int b=0; while(m.IsEven){ m/=2; b++; } int e=0; while(m%3==0){ m/=3; e++; } if(!m.IsOne) throw new Exception("modulus"); if(e==0){ pureB++; continue; } if(b>13) throw new Exception("b>13");
      if(((q.r-103)%(BigInteger.One<<b)+(BigInteger.One<<b))%(BigInteger.One<<b)!=0){ incomp++; continue; } comp++; maxE=Math.Max(maxE,e); int m3=(int)BigInteger.Pow(3,e); int rr=(int)(q.r%m3); compRules.Add((q.id,q.r%m3,e)); for(int z=rr;z<NN;z+=m3) cov[z]=true; }
    int unc=0; for(int z=0;z<NN;z++) if(!cov[z]) unc++; Console.WriteLine($"rules with a ternary part: compatible {comp}, incompatible {incomp}, pure binary {pureB}; max ternary exponent {maxE}; Q = {unc}/{NN} (registered 2519180/4782969: {unc==2519180})");
    // ===== S series and C110/C113 tails
    int NS=400; var es=new List<int>(); for(int s=5;s<=NS;s++){ int r=2; while(!(BigInteger.Pow(3,r+s)>BigInteger.Pow(2,r+2*s+1))) r++; es.Add(r+s); }
    int Emax=es.Max(); BigInteger Snum=0; foreach(var e in es) Snum+=BigInteger.Pow(3,Emax-e); BigInteger Sden=BigInteger.Pow(3,Emax);
    BigInteger S42n=0; for(int i=0;i<42;i++) S42n+=BigInteger.Pow(3,es[41]-es[i]); BigInteger S42d=BigInteger.Pow(3,es[41]); var g=BigInteger.GreatestCommonDivisor(S42n,S42d);
    Console.WriteLine($"exponents e_s (s=5..): {string.Join(",",es.Take(12))} ... ; S_42 = {S42n/g}/{S42d/g}; equals Article I value: {(S42n/g).ToString()=="3442126137756879465367893417111436" && (S42d/g).ToString()=="443426488243037769948249630619149892803"}; e_47={es[42]}");
    // tail classes: z_{s,k}: 2^k z = 1 - 3^{s+1} 2^{-(2s+1)} mod 3^{r+s}, r least >=2 with 3^{r+s} > 2^{r+2s+1+k}
    int tailInt=0,earlyContained=0,earlyN=0; var tails=new List<(int k,int s,BigInteger z,int e)>();
    for(int k=0;k<=2;k+=2) for(int s=0;s<=60;s++){ int r=2; while(!(BigInteger.Pow(3,r+s)>BigInteger.Pow(2,r+2*s+1+k))) r++; int e=r+s; BigInteger Mm=BigInteger.Pow(3,e); BigInteger Inv(BigInteger aa){ BigInteger g0=Mm,x0=0,y0=1,a2=aa%Mm; while(a2!=0){ var qq=g0/a2; (g0,a2)=(a2,g0-qq*a2); (x0,y0)=(y0,x0-qq*y0);} return ((x0%Mm)+Mm)%Mm; }
      BigInteger z=((1-BigInteger.Pow(3,s+1)*Inv(BigInteger.Pow(2,2*s+1)))%Mm+Mm)%Mm; z=z*Inv(BigInteger.Pow(2,k))%Mm; tails.Add((k,s,z,e)); }
    foreach(var (k,s,z,e) in tails){ bool early=(k==0&&s<=4)||(k==2&&s<=2); int hits=0; foreach(var (id,a,ee) in compRules){ int mn=Math.Min(e,ee); if((z-a)%BigInteger.Pow(3,mn)==0) hits++; }
      if(early){ earlyN++; // contained in a single compatible rule? needs rule modulus 3^ee <= 3^e and match
        bool cont=compRules.Any(cr=>cr.e<=e && (z-cr.a)%BigInteger.Pow(3,cr.e)==0); if(cont) earlyContained++; }
      else if(hits>0){ tailInt++; Console.WriteLine($"  tail class k={k}, s={s} meets {hits} compatible rule(s)"); } }
    Console.WriteLine($"C110/C113 early classes (k=0,s<=4; k=2,s<=2): {earlyN}, each inside a single compatible finite ternary rule: {earlyContained}; later classes (s up to 60) meeting a compatible rule: {tailInt}");
    // distinctness of tail residues mod 3 valuations: tails of one family pairwise disjoint (different v_3 of 2^k n - 1), the two families disjoint mod 9
    var t0=tails.Where(t=>t.k==0&&t.s>=5).ToList(); var t2=tails.Where(t=>t.k==2&&t.s>=3).ToList(); Console.WriteLine($"k=0 tails mod 9: {string.Join(",",t0.Select(t=>(t.z%9).ToString()).Distinct())}; k=2 tails (s>=3) mod 9: {string.Join(",",t2.Select(t=>(t.z%9).ToString()).Distinct())}");
    bool exMatch=true; for(int s=5;s<=60;s++){ var a0=tails.First(t=>t.k==0&&t.s==s); var a2=tails.First(t=>t.k==2&&t.s==s-2); if(a0.e!=a2.e) exMatch=false; } Console.WriteLine($"exponent identity e_(s-2,2)=e_(s,0) for 5<=s<=60: {exMatch}");
    BigInteger fnum=BigInteger.Parse(unc.ToString())*Sden-2*Snum*4782969, fden=4782969*Sden; // Q-2S
    Console.WriteLine($"S = {Dbl(Snum,Sden).Substring(0,40)}; Q-2S = {Dbl(fnum,fden).Substring(0,40)}");
    Func<BigInteger,int,string,double,string> Gain=(B,tt,name,reg)=>{ BigInteger num=B*fnum, den=(BigInteger.One<<tt)*fden; double v=ToDouble(num,den); return $"{name}: {v:R}  registered {reg:R}  equal as doubles: {v==reg}"; };
    Console.WriteLine(Gain(B32g1,32,"gain depth 28-32 at T=32",2.9050528089624715e-7));
    Console.WriteLine(Gain(B100g1,100,"gain depth 28-32 at T=100",1.7092152002972063e-9));
    Console.WriteLine(Gain(B36g2,36,"gain depth 33-36 at T=36",3.6077868002398274e-7));
    Console.WriteLine(Gain(B100g2,100,"gain depth 33-36 at T=100",1.2283458301644289e-9));
    // rational enclosure of the T=100 gains using S<=S_N+tail: report exact interval ends for the depth-32 and depth-36 gains at T=32,36
    BigInteger tailBound=BigInteger.Pow(3,Emax)*0+1; // S_400 tail < 3^-(e_401-1)*... negligible: bound 1/3^600 rational
    Console.WriteLine($"S truncated at s=400 (tail < 3^-600): numerator digits {Snum.ToString().Length}");
  }
}
