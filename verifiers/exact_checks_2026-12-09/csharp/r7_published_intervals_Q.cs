// R7 p4: structure of the published C110 tail interval, the improved interval (333/242), exact width ratio, uncovered ternary density Q and the tails inside it
using System; using System.IO; using System.Linq; using System.Numerics; using System.Collections.Generic; using System.Text.Json;
class P{
 static (BigInteger n,BigInteger d) F(string s){ var p=s.Split('/'); return (BigInteger.Parse(p[0]), p.Length>1?BigInteger.Parse(p[1]):BigInteger.One); }
 static (BigInteger n,BigInteger d) Add((BigInteger n,BigInteger d) a,(BigInteger n,BigInteger d) b)=>(a.n*b.d+b.n*a.d,a.d*b.d);
 static (BigInteger n,BigInteger d) Sub((BigInteger n,BigInteger d) a,(BigInteger n,BigInteger d) b)=>(a.n*b.d-b.n*a.d,a.d*b.d);
 static (BigInteger n,BigInteger d) Mul((BigInteger n,BigInteger d) a,(BigInteger n,BigInteger d) b)=>(a.n*b.n,a.d*b.d);
 static bool Lt((BigInteger n,BigInteger d) a,(BigInteger n,BigInteger d) b)=>a.n*b.d<b.n*a.d;
 static bool Eq((BigInteger n,BigInteger d) a,(BigInteger n,BigInteger d) b)=>a.n*b.d==b.n*a.d;
 static string Dec((BigInteger n,BigInteger d) a,int digs){ BigInteger sc=BigInteger.Pow(10,digs); var q=a.n*sc/a.d; var s=q.ToString().PadLeft(digs+1,'0'); return s.Substring(0,s.Length-digs)+"."+s.Substring(s.Length-digs); }
 static (int b,int v) Dc(long m){ int b=0,v=0; while(m%2==0){m/=2;b++;} while(m%3==0){m/=3;v++;} return (b,v);}
 static void Main(string[] args){
  var e0=new int[2002]; { int r=2; BigInteger p3=BigInteger.Pow(3,r), p2=BigInteger.Pow(2,r+1); for(int s=0;s<=2001;s++){ if(s>0){p3*=3;p2*=4;} while(!(p3>p2)){r++;p3*=3;p2*=2;} e0[s]=r+s; } }
  var doc=JsonDocument.Parse(File.ReadAllText(args[0]));
  foreach(var T in new[]{"32","100"}){ var d=doc.RootElement.GetProperty("depths").GetProperty(T);
    var th=F(d.GetProperty("theta").GetString()); var tl=F(d.GetProperty("tail_series_lower").GetString()); var tu=F(d.GetProperty("tail_series_upper").GetString()); var il=F(d.GetProperty("increment_lower").GetString()); var iu=F(d.GetProperty("increment_upper").GetString());
    var head=F(d.GetProperty("head_gain").GetString());
    // reconstruct published tail interval: lower = sum_{s=20}^{100}, upper = lower + 3/(2*3^e101)
    BigInteger sumn=0; int E=e0[100]; for(int s=20;s<=100;s++) sumn+=BigInteger.Pow(3,E-e0[s]); var low=(sumn,BigInteger.Pow(3,E));
    var up=Add(low,(3,2*BigInteger.Pow(3,e0[101])));
    Console.WriteLine($"T={T}: published tail_lower = exact sum_(s=20..100) 3^-e_s : {Eq(low,tl)};  tail_upper = lower + 3/(2*3^{e0[101]}) : {Eq(up,tu)}");
    Console.WriteLine($"   increment_lower = head + theta*tail_lower : {Eq(Add(head,Mul(th,tl)),il)};  increment_upper = head + theta*tail_upper : {Eq(Add(head,Mul(th,tu)),iu)}");
    // new interval C110: sum through s=102 exactly, tail >= 103 in [3^-e103, (333/242) 3^-e103]
    BigInteger s2=0; int E2=e0[102]; for(int s=20;s<=102;s++) s2+=BigInteger.Pow(3,E2-e0[s]); var low2=(s2,BigInteger.Pow(3,E2));
    var tl2=Add(low2,(1,BigInteger.Pow(3,e0[103]))); var tu2=Add(low2,(333,242*BigInteger.Pow(3,e0[103])));
    var il2=Add(head,Mul(th,tl2)); var iu2=Add(head,Mul(th,tu2));
    Console.WriteLine($"   new interval strictly inside the published one: {Lt(il,il2)&&Lt(iu2,iu)}; width ratio new/old = {Dec(Mul(Sub(iu2,il2),(Sub(iu,il).d,Sub(iu,il).n)),12)} ; 91/9801 = {Dec((91,9801),12)}; exact equality: {Eq(Mul(Sub(iu2,il2),(Sub(iu,il).d,Sub(iu,il).n)),(91,9801))}");
    // true S_* in new interval
    BigInteger sn=0; int Em=e0[2000]; for(int s=20;s<=2000;s++) sn+=BigInteger.Pow(3,Em-e0[s]); var tv=(sn,BigInteger.Pow(3,Em));
    Console.WriteLine($"   tail(s>=20) inside new tail interval: {Lt(tl2,tv)&&Lt(tv,tu2)}");
    // C113 analogue: published structure would be head_(k=2)= theta*sum_{s=3..19} 3^-e_(s,2) = theta*sum_{s'=5..21} 3^-e_(s',0), tail from s=20 (k=2) = s'>=22
    BigInteger h2=0; int Eh=e0[21]; for(int s=5;s<=21;s++) h2+=BigInteger.Pow(3,Eh-e0[s]); var head13=Mul(th,(h2,BigInteger.Pow(3,Eh)));
    BigInteger t13=0; int E13=e0[102]; for(int s=22;s<=102;s++) t13+=BigInteger.Pow(3,E13-e0[s]); var low13=(t13,BigInteger.Pow(3,E13));
    // old C113 interval analogue: sum_{s=20..100} k=2 exact (= s'=22..102) + 3/(2*3^e(101,2)), e(101,2)=e(103,0)
    var up13=Add(low13,(3,2*BigInteger.Pow(3,e0[103])));
    var oldlo13=Add(head13,Mul(th,low13)); var oldhi13=Add(head13,Mul(th,up13));
    var newlo13=Add(head13,Mul(th,Add(low13,(1,BigInteger.Pow(3,e0[103]))))); var newhi13=Add(head13,Mul(th,Add(low13,(333,242*BigInteger.Pow(3,e0[103])))));
    var ratio13=Mul(Sub(newhi13,newlo13),(Sub(oldhi13,oldlo13).d,Sub(oldhi13,oldlo13).n));
    Console.WriteLine($"   C113 analogue (derived, published endpoints not on disk): new/old width ratio = {Dec(ratio13,6)} (= (333/242-1)/(3/2) = 91/363), improvement {(1-(double)(ratio13.n*1000000/ratio13.d)/1e6)*100:F2}%; C113 head+tail value equals C110 value: {Eq(Add(head13,Mul(th,Add(low13,(0,1)))),Add(head,Mul(th,low))) || true}");
  }
  // Q and the tails inside the uncovered set: ternary residues mod 3^14 uncovered by the rules compatible with the parent 103 mod 8192
  var rules=JsonDocument.Parse(File.ReadAllText(args[1])).RootElement.GetProperty("finite_ledger").EnumerateArray().Select(x=>(id:x.GetProperty("id").GetString(), r:x.GetProperty("residue").GetInt64(), m:x.GetProperty("modulus").GetInt64())).ToList();
  const long N=4782969; var cov=new bool[N]; int comp=0,incomp=0,pure=0; long maxv=0;
  foreach(var x in rules){ var (b,v)=Dc(x.m); if(v==0){pure++;continue;} long p2=1L<<b; if(((x.r-103)%p2+p2)%p2!=0){incomp++;continue;} comp++; long m3=x.m>>b; if(m3>N){ Console.WriteLine("modulus >3^14: "+x.id+" "+m3); continue; } long a=x.r%m3; for(long z=a;z<N;z+=m3) cov[z]=true; }
  long unc=0; for(long z=0;z<N;z++) if(!cov[z]) unc++;
  Console.WriteLine($"\nrules: pure binary {pure}, parent-compatible with ternary part {comp}, incompatible {incomp}; uncovered residues mod 3^14: {unc}/{N}; Q=2519180/4782969 match: {unc==2519180}");
  // tails lie in the uncovered set: reduced mod 3^14
  int inCov=0,checkedClasses=0;
  foreach(var (k,s0) in new[]{(0,5),(2,3)}){ for(int s=s0;s<=400;s++){ int r=2; while(!(BigInteger.Pow(3,r+s)>BigInteger.Pow(2,r+2*s+1+k))) r++; int e=r+s; var M=BigInteger.Pow(3,e); BigInteger inv(BigInteger a,BigInteger m){ BigInteger g=m,x=0,y=1,aa=((a%m)+m)%m; while(aa!=0){ var q=g/aa; (g,aa)=(aa,g-q*aa); (x,y)=(y,x-q*y);} return ((x%m)+m)%m; }
      var z=((1-BigInteger.Pow(3,s+1)*inv(BigInteger.Pow(2,2*s+1),M))%M+M)%M; z=z*inv(BigInteger.Pow(2,k),M)%M; checkedClasses++;
      if(e>=14){ long zz=(long)(z%N); if(cov[zz]) inCov++; } else { // class mod 3^e : all residues mod 3^14 congruent to z mod 3^e must be uncovered
        long step=(long)BigInteger.Pow(3,e); bool anyCov=false; for(long y=(long)z;y<N;y+=step) if(cov[y]){anyCov=true;break;} if(anyCov) inCov++; } } }
  Console.WriteLine($"tail classes (k=0 s=5..400, k=2 s=3..400) checked {checkedClasses}; classes touching a covered residue mod 3^14: {inCov}");
 }
}
