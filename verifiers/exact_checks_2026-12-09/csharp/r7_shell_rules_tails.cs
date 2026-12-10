// R7 p1: C110/C113 shells from the 119 rules: early absorption, high-tail exclusion, shift, three-step tail bound, binary union
using System; using System.IO; using System.Linq; using System.Numerics; using System.Collections.Generic; using System.Text.Json;
class P{
 static (int b,int v) Dec(long m){ int b=0,v=0; while(m%2==0){m/=2;b++;} while(m%3==0){m/=3;v++;} if(m!=1) throw new Exception("modulus"); return (b,v);}
 static BigInteger Inv(BigInteger a, BigInteger M){ BigInteger g=M,x=0,y=1,aa=((a%M)+M)%M; while(aa!=0){ var q=g/aa; (g,aa)=(aa,g-q*aa); (x,y)=(y,x-q*y);} if(g!=1) throw new Exception("noninvertible"); return ((x%M)+M)%M; }
 static int R(int s,int k){ int r=2; while(!(BigInteger.Pow(3,r+s)>BigInteger.Pow(2,r+2*s+1+k))) r++; return r; }
 static BigInteger Z(int s,int k,int e){ BigInteger M=BigInteger.Pow(3,e); var z=((1-BigInteger.Pow(3,s+1)*Inv(BigInteger.Pow(2,2*s+1),M))%M+M)%M; return z*Inv(BigInteger.Pow(2,k),M)%M; }
 static int V3(long x){ x=Math.Abs(x); int v=0; while(x%3==0){x/=3;v++;} return v; }
 static BigInteger Md(BigInteger a, BigInteger m){ return ((a%m)+m)%m; }
 static void Main(string[] args){
  var doc=JsonDocument.Parse(File.ReadAllText(args[0]));
  var rules=doc.RootElement.GetProperty("finite_ledger").EnumerateArray().Select(e=>(id:e.GetProperty("id").GetString(), r:e.GetProperty("residue").GetInt64(), m:e.GetProperty("modulus").GetInt64())).ToList();
  var tern=new List<(string id,long a,int b,int v)>(); var bin=new List<(string id,long r,int L)>();
  foreach(var x in rules){ var (b,v)=Dec(x.m); if(v==0) bin.Add((x.id,x.r,b)); else tern.Add((x.id,x.r,b,v)); }
  Console.WriteLine($"rules {rules.Count}; pure binary {bin.Count}; with ternary part {tern.Count} (pure ternary {tern.Count(t=>t.b==0)}, mixed {tern.Count(t=>t.b>0)}); max ternary exponent {tern.Max(t=>t.v)}");
  // 1. shell identity
  Console.WriteLine("\n[1] classes (k,s): r, e=r+s, residue z mod 3^e, v3(2^k z-1)");
  bool allv=true;
  foreach(var k in new[]{0,2}) for(int s=0;s<=60;s++){ int r=R(s,k), e=r+s; var z=Z(s,k,e); var M=BigInteger.Pow(3,e); var t=Md(BigInteger.Pow(2,k)*z-1,M);
    int vv=0; var q=t; if(q==0) vv=e; else while(q%3==0){q/=3;vv++;}
    if(vv!=s+1) allv=false; if(s<=6||(k==2&&s<=4)) Console.WriteLine($"  k={k} s={s}: r={r} e={e} z={z} mod 3^{e}; v3={vv}"); }
  Console.WriteLine("  v3(2^k z - 1) = s+1 for all s<=60,k in {0,2}: "+allv);
  // 2. early containment
  Console.WriteLine("\n[2] early classes: rows that contain the whole class (pure ternary row, v<=e, a = z mod 3^v)");
  foreach(var (k,s) in new[]{(0,0),(0,1),(0,2),(0,3),(0,4),(2,0),(2,1),(2,2)}){ int r=R(s,k), e=r+s; var z=Z(s,k,e); var cont=new List<string>();
    foreach(var t in tern){ if(t.b!=0||t.v>e) continue; var M3=BigInteger.Pow(3,t.v); if(Md(z-t.a,M3)==0) cont.Add($"{t.id} ({t.a} mod 3^{t.v})"); }
    Console.WriteLine($"  {(k==0?"C110":"C113")} s={s}: z={z} mod 3^{e} -> {(cont.Count==0?"NONE":string.Join("; ",cont))}"); }
  // 3. high-tail exclusion
  Console.WriteLine("\n[3] high tails: exact intersection with every ledger row having a ternary part");
  foreach(var (k,s0) in new[]{(0,5),(2,3)}){ int hits=0; var passNec=new HashSet<string>();
    for(int s=s0;s<=1500;s++){ int r=R(s,k), e=r+s; var z=Z(s,k,e);
      foreach(var t in tern){ int m=Math.Min(t.v,e); var M3=BigInteger.Pow(3,m); bool inter=Md(z-t.a,M3)==0; if(inter){hits++; if(hits<=5) Console.WriteLine($"   INTERSECTION k={k} s={s} row {t.id}");}
        int mm=Math.Min(t.v,k==0?6:4); var M4=BigInteger.Pow(3,mm); bool nec = k==0 ? Md(t.a-1,M4)==0 : Md(4*t.a-1,M4)==0; if(nec && s==s0){ passNec.Add($"{t.id}(a={t.a},v={t.v},b={t.b})"); } }
    }
    Console.WriteLine($"  k={k}, s={s0}..1500: intersections with the 103 rows = {hits}; rows passing the printed necessary test: {(passNec.Count==0?"none":string.Join(", ",passNec))}"); }
  { var t=tern.First(x=>x.id=="C109-38"); Console.WriteLine($"  C109-38: a={t.a}, v={t.v}, b={t.b}; 4a-1={4*t.a-1}; v3={V3(4*t.a-1)}");
    for(int s=3;s<=6;s++){ int r=R(s,2), e=r+s; var z=Z(s,2,e); Console.WriteLine($"   k=2 s={s}: z={z} mod 3^{e}; z mod 3^9={z%BigInteger.Pow(3,9)} vs a={t.a}; equal? {z%BigInteger.Pow(3,9)==t.a}"); } }
  // 4. shift and Beatty
  Console.WriteLine("\n[4] shift r(s-2,2)=r(s,0)+2 and Beatty formula, exact integer arithmetic");
  int bad1=0,bad2=0;
  for(int s=2;s<=400;s++){ if(R(s-2,2)!=R(s,0)+2) bad1++; }
  Console.WriteLine($"  shift violations for 2<=s<=400: {bad1}");
  for(int k=0;k<=5;k++) for(int s=0;s<=300;s++){ int r=R(s,k); int m=s+k+1; int n=0; while(BigInteger.Pow(3,n+1)<BigInteger.Pow(2,m+n+1)) n++; if(r+s!=n+1) bad2++; }
  Console.WriteLine($"  r(s,k)+s = floor((s+k+1)alpha)+1 violations for k=0..5, s=0..300: {bad2}");
  bool active=false; for(int s=0;s<=300;s++) foreach(var k in new[]{0,2}){ int r=0; while(!(BigInteger.Pow(3,r+s)>BigInteger.Pow(2,r+2*s+1+k))) r++; if(r<2) active=true; }
  Console.WriteLine($"  constraint r>=2 ever active (unconstrained minimum <2), s<=300, k=0,2: {active}");
  // 5. S_42
  Console.WriteLine("\n[5] S_42 = sum_{s=5}^{46} 3^-e_s");
  var e0=new List<int>(); for(int s=0;s<=2000;s++) e0.Add(R(s,0)+s);
  BigInteger num=0; int E=e0[46]; for(int s=5;s<=46;s++) num+=BigInteger.Pow(3,E-e0[s]); var den=BigInteger.Pow(3,E); var g=BigInteger.GreatestCommonDivisor(num,den);
  Console.WriteLine($"  e_5..e_46 = {string.Join(",",e0.Skip(5).Take(42))}; e_47={e0[47]}");
  Console.WriteLine($"  S42 = {num/g}/{den/g}"); Console.WriteLine($"  printed numerator match: {num/g==BigInteger.Parse("3442126137756879465367893417111436")}; printed denominator match: {den/g==BigInteger.Parse("443426488243037769948249630619149892803")}");
  // 6. gaps
  var d1=new HashSet<int>(); var d2=new HashSet<int>(); var d3=new HashSet<int>(); var d4=new HashSet<int>();
  for(int s=0;s+4<=2000;s++){ d1.Add(e0[s+1]-e0[s]); d2.Add(e0[s+2]-e0[s]); d3.Add(e0[s+3]-e0[s]); d4.Add(e0[s+4]-e0[s]); }
  Console.WriteLine($"\n[6] e gaps (k=0, s=0..2000): one step {string.Join(",",d1.OrderBy(x=>x))}; two steps {string.Join(",",d2.OrderBy(x=>x))}; three steps {string.Join(",",d3.OrderBy(x=>x))}; four steps {string.Join(",",d4.OrderBy(x=>x))}");
  int e1012=R(101,2)+101; Console.WriteLine($"  e_(101,2)={e1012}; e_(101,0)={R(101,0)+101}; e_(103,0)={R(103,0)+103}");
  { BigInteger sum=0; int Ee=R(400,2)+400; for(int s=101;s<=400;s++) sum+=BigInteger.Pow(3,Ee-(R(s,2)+s));
    bool ok = sum*242 < 333*BigInteger.Pow(3,Ee-178); Console.WriteLine($"  partial sum_(101..400) 3^-e_(s,2) < 333/242*3^-178 ? {ok}");
    Console.WriteLine($"  width ratio new/old for C113 = (333/242-1)/(3/2) = {(333.0/242-1)/1.5:F6}; improvement {(1-(333.0/242-1)/1.5)*100:F3}%");
    Console.WriteLine($"  C110: (91/242)/(3/2)/27 = {(91.0/242)/1.5/27:E6} vs 91/9801 = {91.0/9801:E6}; improvement {(1-91.0/9801)*100:F3}%"); }
  // 7. replays
  Console.WriteLine("\n[7] parity-word replays of the zero-tail families (s=0..100, k=0,2), three members each");
  int rep=0,repbad=0;
  foreach(var k in new[]{0,2}) for(int s=0;s<=100;s++){ int r=R(s,k), e=r+s; var q=BigInteger.Pow(3,e); var p=BigInteger.Pow(2,r+2*s+1+k); var U=q+BigInteger.Pow(2,r+2*s+1)-BigInteger.Pow(2,r)*BigInteger.Pow(3,s+1); var z=Z(s,k,e);
    for(int tt=0;tt<3;tt++){ var n=z+q*tt; if(n<=0) n+=q;
      var mnum=p*n-U; if(mnum%q!=0){repbad++;continue;} var m=mnum/q; if(m<=0||m>=n){repbad++;continue;}
      var x=m; var w=new System.Text.StringBuilder(); for(int i=0;i<r+2*s+k+1;i++){ if(!x.IsEven){x=(3*x+1)/2; w.Append('1');} else {x/=2; w.Append('0');} }
      string want=new string('1',r)+string.Concat(Enumerable.Repeat("01",s))+new string('0',k+1);
      if(x!=n||w.ToString()!=want) repbad++; rep++; } }
  Console.WriteLine($"  replays {rep}, failures {repbad}");
  // 8. binary union of the 16 pure binary rules
  Console.WriteLine("\n[8] the 16 pure binary rules: union density");
  { var cyl=bin.Select(x=>(x.r,x.L)).ToList(); int Lmax=cyl.Max(c=>c.L);
    BigInteger A=0; var terms=new HashSet<string>(); foreach(var c in cyl){ var sb=new System.Text.StringBuilder(); for(int i=0;i<c.L;i++) sb.Append(((c.r>>i)&1)==1?'1':'0'); terms.Add(sb.ToString()); }
    var minimal=terms.Where(t=>!terms.Any(u=>u!=t&&t.StartsWith(u))).ToList();
    var disjoint=minimal.ToList();
    // union of cylinders: disjointify minimal antichain is already a union of cylinders that are pairwise either nested (removed) or disjoint? no: LSB-first prefix-free means disjoint
    foreach(var t in minimal) A+=BigInteger.Pow(2,Lmax-t.Length);
    BigInteger B=0; int n=cyl.Count;
    for(int mask=1;mask<(1<<n);mask++){ long r=0; int L=0; bool ok=true; int cnt=0; for(int i=0;i<n&&ok;i++) if((mask>>i&1)==1){ cnt++; var c=cyl[i]; int lo=Math.Min(L,c.L); if(L>0&&((r-c.r)&((1L<<lo)-1))!=0){ok=false;break;} if(c.L>L){ r=c.r; L=c.L; } }
      if(!ok) continue; BigInteger term=BigInteger.Pow(2,Lmax-L); B+=(cnt%2==1)?term:-term; }
    Console.WriteLine($"  maximal cylinders {minimal.Count}; max precision {Lmax}; union numerator over 2^{Lmax}: trie={A}, inclusion-exclusion={B}; equal {A==B}");
    Console.WriteLine($"  printed 7925898288300097/9007199254740992: match {A==BigInteger.Parse("7925898288300097")&&Lmax==53}; complement numerator {BigInteger.Pow(2,Lmax)-A}"); }
 }
}
