// R8 part 5: direct enumeration (no dynamic programming) of the pre-C85 survivor density theta^0_32 = 69610690838463/2^53.
// Words of length 32 with 3^(a_j) >= 2^j for all j<=32, avoiding the 14 pure binary cylinders D and the family 1^k00 (k>=1).
// Words 1^32 and 1^31 0 keep half their mass (the family is decided only by later letters). Pure rules of depth 47 and 53 are subtracted afterwards.
// Usage: r8p5 <finite_ledger_119.csv>
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Numerics;
class P {
  static long[] P3=new long[40]; static List<(ulong w,int len,string id)> pure=new(); static List<(ulong w,int len,string id)>[] byLen=new List<(ulong,int,string)>[64];
  static ulong WordOf(BigInteger r,int d){ ulong w=0; BigInteger x=r; for(int j=0;j<d;j++){ if(!x.IsEven){ w|=1UL<<j; x=(3*x+1)/2; } else x/=2; } return w; }
  static long full=0, half=0, nodes=0;
  // s: 0 = all ones so far, 1 = 1^k 0 (k>=1) exactly, 2 = escaped (word cannot start with 1^k 0 0 any more... i.e. has a 1 after the first zero)
  static void Dfs(int d,int a,ulong w,int s,int T){
    nodes++;
    if(d==T){ if(s==2) full++; else half++; return; }
    for(int b=0;b<2;b++){ int na=a+b; if(P3[na]<(1L<<(d+1))) continue; if(s==1&&b==0) continue; ulong nw=w|((ulong)b<<d); int ns=s==0?(b==1?0:1):2;
      bool dead=false; foreach(var p in byLen[d+1]) if(((nw^p.w)&((1UL<<p.len)-1))==0){ dead=true; break; } if(dead) continue; Dfs(d+1,na,nw,ns,T); } }
  static void Main(string[] args){
    P3[0]=1; for(int i=1;i<40;i++) P3[i]=P3[i-1]*3; for(int i=0;i<64;i++) byLen[i]=new();
    foreach(var line in File.ReadAllLines(args[0]).Skip(1)){ var q=line.Split(','); if(q.Length<3) continue; var m=BigInteger.Parse(q[2]); if((m&(m-1))==0){ int dd=(int)m.GetBitLength()-1; var e=(WordOf(BigInteger.Parse(q[1]),dd),dd,q[0]); pure.Add(e); byLen[dd].Add(e); } }
    int T=32;
    // antichain check: a pure rule contained in a shorter pure rule is redundant (does not change the union)
    int redundant=pure.Count(p=>pure.Any(o=>o.len<p.len&&((p.w^o.w)&((1UL<<o.len)-1))==0)); Console.WriteLine($"pure rules {pure.Count}, redundant (inside a shorter one) {redundant}");
    Dfs(0,0,0,0,T);
    Console.WriteLine($"nodes {nodes}; leaves of full mass {full}; leaves of half mass {half}");
    BigInteger num=((BigInteger)full*2+half)*(BigInteger.One<<20); // units 2^-53: leaf unit 2^-33 -> 2^20
    // subtract the deeper pure cylinders (depth 47 and 53) intersected with E_32: mass 2^-depth if the 32-bit prefix survives (checked below)
    foreach(var p in pure.Where(p=>p.len>T)){
      // prefix of length 32 must satisfy coefficient tests, avoid shorter pure rules, and be escaped from the C08 family
      int a=0; bool ok=true; ulong w=p.w; for(int j=1;j<=T;j++){ if((w>>(j-1)&1UL)==1) a++; if(P3[a]<(1L<<j)) ok=false; }
      foreach(var o in pure.Where(o=>o.len<=T)) if(((w^o.w)&((1UL<<o.len)-1))==0) ok=false;
      int k=0; while(k<T&&(w>>k&1UL)==1) k++; bool c08=k>=1&&k<T-1&&(w>>(k+1)&1UL)==0; if(c08) ok=false; // inside the C08 family anyway
      Console.WriteLine($"  deep pure rule {p.id} (depth {p.len}): 32-bit prefix survives E_32 and escapes C08: {ok}");
      if(ok) num-=BigInteger.One<<(53-p.len); }
    Console.WriteLine($"theta0_32 numerator over 2^53 = {num}; registered 69610690838463: {num==BigInteger.Parse("69610690838463")}");
    // theta_32 after C85: subtract delta32 = 2883/2^32
    BigInteger th=num-BigInteger.Parse("2883")*(BigInteger.One<<21); Console.WriteLine($"theta0_32 - 2883/2^32 = {th}/2^53; published 69604644749247: {th==BigInteger.Parse("69604644749247")}");
  }
}
