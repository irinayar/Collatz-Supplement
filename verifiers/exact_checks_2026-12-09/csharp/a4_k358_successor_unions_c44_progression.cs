// A4 audit of K358 successor unions (CollatzSeven, section "Intermediate results"): independent recomputation.
using System; using System.IO; using System.Linq; using System.Numerics; using System.Collections.Generic; using System.Text.Json;
class P {
 static BigInteger T(BigInteger x)=> x.IsEven? x/2 : (3*x+1)/2;
 static long Tl(long x)=> (x&1)==0? x/2 : (3*x+1)/2;
 static long TTl(long x,int k){for(int i=0;i<k;i++)x=Tl(x);return x;}
 static void Rep(string name, string got, string exp){ Console.WriteLine($"{(got==exp?"MATCH":"MISMATCH")}  {name}: got {got}  expected {exp}"); }
 static long Gcd(long a,long b){while(b!=0){var r=a%b;a=b;b=r;}return a;}
 // certificates, each verified numerically for a given parameter t of n=6+32t, x=n+1
 static bool B1(long t){ if(t%4!=0) return false; long n=6+32*t,x=n+1; return TTl(x,7)<n; }
 static bool B2(long t){ if(t%8!=1) return false; long n=6+32*t,x=n+1; return TTl(x,8)<=n; }
 static bool B3(long t){ if(t%8!=6) return false; long n=6+32*t,x=n+1; return TTl(x,8)<n; }
 static bool A1(long t){ if(t%3!=2) return false; long n=6+32*t,x=n+1; if((2*n+1)%3!=0) return false; long m=(2*n+1)/3; return m>0&&m%2==1&&m<n&&Tl(m)==x; }
 static bool A2(long t){ if(t%9!=3) return false; long n=6+32*t,x=n+1; if((n-3)%9!=0) return false; long h=(n-3)/9; long m=3+8*h; return m>0&&m<n&&TTl(m,3)==x; }
 static bool A3(long t){ if(t%81!=33) return false; long n=6+32*t,x=n+1; if((n-9)%81!=0) return false; long h=(n-9)/81; long m=7+64*h; return m>0&&m<n&&TTl(m,6)==x; }
 static bool C130(long t){ if(t%81!=70) return false; long n=6+32*t,x=n+1; long h=(t-70)/81; long m=1775+2048*h; return m>0&&m<n&&TTl(x,5)==TTl(m,11); }
 static bool C74(long t){ if(t%512!=26) return false; long n=6+32*t,x=n+1; long s=(t-26)/512; long m=673+13122*s; return m>0&&m<n&&TTl(x,14)==Tl(m); }
 static bool Desc(long t,int H,bool strictBelowN){ long n=6+32*t,x=n+1; long y=x; for(int j=1;j<=H;j++){ y=Tl(y); if(strictBelowN? y<n : y<x) return true; } return false; }
 static BigInteger ModInv(BigInteger a,BigInteger m){ if(m==1) return 0; BigInteger r0=m,r1=a%m,s0=0,s1=1; while(r1!=0){ var qq=r0/r1; (r0,r1)=(r1,r0-qq*r1); (s0,s1)=(s1,s0-qq*s1);} if(r0!=1) throw new Exception("no inverse"); return ((s0%m)+m)%m; }
 static void Main(string[] args){
  string jsonPath=args[0];
  // ---------- 1. five rules, period 648
  var five=new Func<long,bool>[]{B1,B2,A1,A2,A3};
  int[] first=new int[6]; int pend=0; bool[] app=new bool[648];
  for(int t=0;t<648;t++){ int f=-1; for(int i=0;i<5;i++) if(five[i](t)){f=i;break;} if(f<0){pend++;first[5]++;} else {first[f]++; app[t]=true;} }
  Console.WriteLine("first-rule counts mod 648 (B1,B2,A1,A2,A3,pending): "+string.Join(",",first)+"   expected 162,81,135,45,5,220");
  Rep("five rules handled residues mod 648",(648-pend).ToString(),"428"); Rep("pending residues mod 648",pend.ToString(),"220");
  Console.WriteLine("   428/648 reduces to "+(428/Gcd(428,648))+"/"+(648/Gcd(428,648)));
  int per=0; for(int t=0;t<648;t++) for(int j=0;j<2000;j++){ long tt=t+648L*j; bool a=false; for(int i=0;i<5;i++) if(five[i](tt)){a=true;break;} if(a!=app[t]) per++; }
  Rep("five-rule applicability periodic mod 648 (violations over 2000 lifts)",per.ToString(),"0");
  // ---------- 2. add B3 and C130
  var seven=new Func<long,bool>[]{B1,B2,B3,A1,A2,A3,C130};
  int c648=0; for(int t=0;t<648;t++){ if(seven.Any(f=>f(t))) c648++; }
  Rep("B1,B2,B3,A1,A2,A3,C130 handled mod 648 (119/162*648=476)",c648.ToString(),"476");
  int bad=0; for(long t=0;t<200000;t++){ if(t%8==6 && !B3(t)) bad++; if(t%81==70 && !C130(t)) bad++; if(t%4==0&&!B1(t))bad++; if(t%8==1&&!B2(t))bad++; if(t%3==2&&!A1(t))bad++; if(t%9==3&&!A2(t))bad++; if(t%81==33&&!A3(t))bad++; if(t%512==26&&!C74(t))bad++; }
  Rep("certificate failures (condition true but certificate false), t<200000, 8 rules",bad.ToString(),"0");
  // ---------- 3. add C74
  var eight=new Func<long,bool>[]{B1,B2,B3,A1,A2,A3,C130,C74};
  int c3=0; for(int t=0;t<41472;t++){ if(eight.Any(f=>f(t))) c3++; }
  Console.WriteLine($"union with C74: {c3}/41472 = {c3/Gcd(c3,41472)}/{41472/Gcd(c3,41472)}");
  Rep("10169/13824",$"{c3/Gcd(c3,41472)}/{41472/Gcd(c3,41472)}","10169/13824");
  // ---------- 4. direct descent through 16 on t mod 2048
  var dbin=new bool[2048]; int[] depthCount=new int[18]; int noCross=0; int exc=0; int d16N=0; int diffFirst=0;
  for(int r=0;r<2048;r++){
    bool d0=Desc(r,16,false); dbin[r]=d0; if(Desc(r,16,true)) d16N++;
    for(int s=1;s<=64;s++){ long t=r+2048L*s; if(Desc(t,16,false)!=d0) exc++; }
    long x=7+32L*r, y=x; int a=0; int fc=-1, fd=-1;
    for(int j=1;j<=16;j++){ if((y&1)==1){a++;} y=Tl(y); if(fc<0 && BigInteger.Pow(3,a)<BigInteger.Pow(2,j)) fc=j; if(fd<0 && y<x) fd=j; }
    if(fc<0) noCross++; else depthCount[fc]++;
    if(fc!=fd) diffFirst++;
  }
  Console.WriteLine("first coefficient crossing depth counts: "+string.Join(", ",Enumerable.Range(1,16).Where(j=>depthCount[j]>0).Select(j=>$"{j}:{depthCount[j]}"))+$"; no crossing {noCross}");
  int d16=dbin.Count(b=>b);
  Rep("direct descent (T^j(x)<x, j<=16) residues mod 2048",d16.ToString(),"1653");
  Console.WriteLine($"   variant T^j(x)<n: {d16N} residues; lifts s<=64 with threshold exceptions: {exc}; residues where first crossing depth != first descent depth: {diffFirst}");
  Rep("depth7",depthCount[7].ToString(),"512"); Rep("depth8",depthCount[8].ToString(),"512"); Rep("depth10",depthCount[10].ToString(),"192"); Rep("depth12",depthCount[12].ToString(),"112");
  Rep("depth13",depthCount[13].ToString(),"152"); Rep("depth15",depthCount[15].ToString(),"74"); Rep("depth16",depthCount[16].ToString(),"99"); Rep("no crossing",noCross.ToString(),"395");
  var c74res=new List<int>(); for(int r=0;r<2048;r++) if(r%512==26) c74res.Add(r);
  Console.WriteLine("C74 residues mod 2048: "+string.Join(",",c74res)+"; already direct-descent: "+string.Join(",",c74res.Where(r=>dbin[r])));
  var union=new bool[2048]; for(int r=0;r<2048;r++) union[r]=dbin[r]||r%512==26; int u2048=union.Count(b=>b);
  Rep("binary union (direct16 + C74) mod 2048",u2048.ToString(),"1654");
  var tern=new bool[81]; int tbad=0;
  for(int r=0;r<81;r++){ bool any=A1(r)||A2(r)||A3(r)||C130(r); tern[r]=any; for(int j=1;j<500;j++){ long t=r+81L*j; bool a=A1(t)||A2(t)||A3(t)||C130(t); if(a!=any) tbad++; } }
  Rep("four ternary rules cover residues mod 81",tern.Count(b=>b).ToString(),"38"); Rep("periodicity violations of ternary rules",tbad.ToString(),"0");
  long direct=0; for(long t=0;t<165888;t++){ bool a=union[t%2048]||A1(t)||A2(t)||A3(t)||C130(t); if(a)direct++; }
  Console.WriteLine($"union direct16+C74+4 ternary, direct enumeration t<165888: {direct}; fraction {direct/Gcd(direct,165888)}/{165888/Gcd(direct,165888)}");
  Rep("74473/82944",$"{direct/Gcd(direct,165888)}/{165888/Gcd(direct,165888)}","74473/82944");
  // ---------- 5. C44 3171 rows
  var doc=JsonDocument.Parse(File.ReadAllText(jsonPath)); var certs=doc.RootElement.GetProperty("certificates").EnumerateArray().ToList();
  Rep("rows",certs.Count.ToString(),"3171");
  const int G=531441; var grid=new byte[G]; int maxEll=0; int rowFail=0; int overlap=0; int dmax=0;
  foreach(var c in certs){
    int ell=c.GetProperty("ell").GetInt32(), b=c.GetProperty("b").GetInt32(), d=c.GetProperty("d").GetInt32(); long U=c.GetProperty("U").GetInt64(), res=c.GetProperty("residue").GetInt64(); string v=c.GetProperty("v").GetString();
    maxEll=Math.Max(maxEll,ell); dmax=Math.Max(dmax,d);
    bool ok=v.Length==ell && v.Count(ch=>ch=='1')==b;
    BigInteger UU=0; for(int i=0;i<v.Length;i++) if(v[i]=='1') UU=3*UU+BigInteger.Pow(2,i);
    ok&= UU==U;
    BigInteger q=BigInteger.Pow(3,d), num=BigInteger.Pow(2,ell)*(20+81*(BigInteger)res)-UU, three_b=BigInteger.Pow(3,b);
    ok&= (num%three_b).IsZero; BigInteger m0=num/three_b; BigInteger stepnum=BigInteger.Pow(2,ell)*81*q; ok&=(stepnum%three_b).IsZero; BigInteger step=stepnum/three_b;
    ok&= m0>0 && m0<7+32*(BigInteger)res && step>0 && step<32*q && (step%BigInteger.Pow(2,ell)).IsZero;
    foreach(var s in new BigInteger[]{0,1,2,7,BigInteger.Pow(10,20)}){ BigInteger t=res+q*s, x=7+32*t, m=m0+step*s;
      BigInteger y=m; for(int i=0;i<v.Length;i++){ if((y.IsEven?0:1)!=(v[i]-'0')) ok=false; y=T(y);}
      BigInteger z=x; string src="11101"; for(int i=0;i<5;i++){ if((z.IsEven?0:1)!=(src[i]-'0')) ok=false; z=T(z);}
      ok&= y==z && m>0 && m<x; }
    if(!ok) rowFail++;
    long q1=(long)q; for(long t=res;t<G;t+=q1){ if(grid[t]!=0) overlap++; grid[t]=1; }
  }
  int covered=grid.Count(x=>x!=0);
  Rep("rows failing an independent check",rowFail.ToString(),"0"); Console.WriteLine($"   max target length {maxEll} (claim: <=24), max d {dmax}");
  Rep("overlaps between rows (3^12 grid)",overlap.ToString(),"0"); Rep("covered residues mod 3^12",covered.ToString(),"268711");
  Rep("t=0 mod 3^12 uncovered",(grid[0]==0).ToString(),"True");
  int contained=0; for(int r=0;r<81;r++) if(tern[r]){ bool all=true; for(int t=r;t<G;t+=81) if(grid[t]==0) all=false; if(all) contained++; }
  Rep("four-ternary-rule residues mod 81 wholly inside the C44 union",contained.ToString(),"38");
  BigInteger unc=(BigInteger)(2048-u2048)*(G-covered), den=(BigInteger)2048*G; BigInteger handled=den-unc; BigInteger g=BigInteger.GreatestCommonDivisor(handled,den);
  Rep("union with 3171 rows",$"{handled/g}/{den/g}","246218887/272097792");
  BigInteger g2=BigInteger.GreatestCommonDivisor(unc,den); Console.WriteLine($"   pending {unc/g2}/{den/g2} = {(double)unc/(double)den:F6}; handled {(double)handled/(double)den:F6}");
  long pairs=0; for(int a=0;a<2048;a++){ pairs+= union[a]? G : covered; }
  Rep("CRT pair count handled",pairs.ToString(),handled.ToString());
  // ---------- 6. arbitrary-horizon progression
  int hfail=0; for(int H=6;H<=200;H++){
    BigInteger dd=BigInteger.Pow(2,H-5), c315=BigInteger.Pow(3,15), q12=BigInteger.Pow(3,12);
    BigInteger inv=ModInv(c315,dd); BigInteger sH=((-7*inv)%dd+dd)%dd;
    BigInteger t0=q12*sH, per2=q12*dd;
    for(int l=0;l<4;l++){ BigInteger t=t0+per2*l, x=7+32*t, y=x;
      for(int j=1;j<=H;j++){ y=T(y); if(!(y>x)) hfail++; }
      if(t.IsEven) hfail++; if(t%512==26) hfail++; if(!(t%q12).IsZero) hfail++; if(grid[0]!=0) hfail++;
      if(!((7+27*t)%dd).IsZero) hfail++; }
    if(H==16){ Console.WriteLine($"H=16: s_H={sH}, t0={t0}, n0={6+32*t0}, n period={32*per2}"); Rep("H=16 n0",(6+32*t0).ToString(),"731262822"); Rep("H=16 n period",(32*per2).ToString(),"34828517376"); }
  }
  Rep("H=6..200 progression failures (4 lifts each: ascent through H, t odd, t!=26 mod 512, t=0 mod 3^12)",hfail.ToString(),"0");
  { long best=-1; for(long t=0;t<=22851963;t+=531441){ if(((7+27*t)%2048)==0){best=t;break;} } Rep("H=16 least t with t=0 mod 3^12 and 2^11 | 7+27t",best.ToString(),"22851963"); }
  for(int l=0;l<3;l++){ long t=22851963L+1088391168L*l; bool anyRule=A1(t)||A2(t)||A3(t)||C130(t)||C74(t)||B1(t)||B2(t)||B3(t)||Desc(t,16,false); Console.WriteLine($"   H=16 lift {l}: t={t}, n={6+32*t}, applies any earlier rule or 16-step descent: {anyRule}"); }
  { int ch=0; for(int t=0;t<G;t+=81) if(grid[t]!=0) ch++; Console.WriteLine($"   progression t=0 mod 81 meets the C44 union in {ch}/6561 residues"); Rep("26/2187 = 78/6561",ch.ToString(),"78"); }
  // H=6 sanity: which earlier descent rules (depth 7,8) the H=6 progression falls into
  { BigInteger dd=BigInteger.Pow(2,1); BigInteger sH=((-7*ModInv(BigInteger.Pow(3,15),dd))%dd+dd)%dd; long t=(long)(531441*sH); Console.WriteLine($"   H=6 first member t={t}: descent within 16 steps? {Desc(t,16,false)}  (t mod 8={t%8})"); }
 }
}
