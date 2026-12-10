// A4: meeting layer n=47+64t (source word 111101), targets of length 12 with 9 odd letters; and residues of t mod 81.
using System; using System.Linq; using System.Numerics; using System.Collections.Generic;
class P {
 static BigInteger T(BigInteger x)=> x.IsEven? x/2 : (3*x+1)/2;
 static void Rep(string name, string got, string exp){ Console.WriteLine($"{(got==exp?"MATCH":"MISMATCH")}  {name}: got {got}  expected {exp}"); }
 static BigInteger Cof(string w){ BigInteger C=0; for(int i=0;i<w.Length;i++) if(w[i]=='1') C=3*C+BigInteger.Pow(2,i); return C; }
 static bool Legal(BigInteger m,string w,out BigInteger end){ BigInteger y=m; for(int i=0;i<w.Length;i++){ if((y.IsEven?0:1)!=(w[i]-'0')) {end=0;return false;} y=T(y);} end=y; return true; }
 static void Main(){
  string u="111101"; Rep("C_u",Cof(u).ToString(),"227");
  // all 220 words of length 12 with exactly 3 zeros
  var words=new List<string>(); for(int mask=0;mask<4096;mask++){ if(System.Numerics.BitOperations.PopCount((uint)mask)==9){ var s=new char[12]; for(int i=0;i<12;i++) s[i]=((mask>>i)&1)==1?'1':'0'; words.Add(new string(s)); } }
  Rep("number of words",words.Count.ToString(),"220");
  var Ds=new SortedDictionary<long,string>(); var resOfD=new Dictionary<string,long>();
  foreach(var w in words){ BigInteger Cv=Cof(w); BigInteger num=Cv-64*227; if((num%243)!=0) continue; BigInteger D=num/243; Ds[(long)D]=w; }
  Console.WriteLine("integral D count "+Ds.Count+": "+string.Join(",",Ds.Keys));
  Rep("integral D count",Ds.Count.ToString(),"21"); Rep("D list",string.Join(",",Ds.Keys),"33,41,49,53,65,71,73,85,89,98,101,103,119,125,130,143,146,170,179,206,260");
  // independent check: for every residue r of t mod 81 and lifts h=0,1,2, invert each word from the actual source endpoint
  var inc=new Dictionary<int,List<string>>(); bool lifts_ok=true; int pairsFail=0;
  for(int r=0;r<81;r++){
    var perLift=new List<HashSet<string>>();
    for(int h=0;h<3;h++){ BigInteger t=r+81*h, n=47+64*t; BigInteger y; if(!Legal(n,u,out y)) throw new Exception("source word not legal");
      var set=new HashSet<string>();
      foreach(var w in words){ BigInteger Cv=Cof(w); int b=w.Count(c=>c=='1'); BigInteger num=BigInteger.Pow(2,12)*y-Cv, den=BigInteger.Pow(3,b); if(!(num%den).IsZero) continue; BigInteger m=num/den; if(m<=0) continue; BigInteger e2; if(!Legal(m,w,out e2)) continue; if(e2!=y) continue; if(!(m<n)) pairsFail++; set.Add(w); }
      perLift.Add(set); }
    if(!(perLift[0].SetEquals(perLift[1])&&perLift[0].SetEquals(perLift[2]))) lifts_ok=false;
    if(perLift[0].Count>0) inc[r]=perLift[0].OrderBy(s=>s).ToList(); }
  Rep("incidence pattern identical on lifts h=0,1,2",lifts_ok.ToString(),"True"); Rep("incidences with m not smaller than n",pairsFail.ToString(),"0");
  int total=inc.Values.Sum(l=>l.Count); Rep("incidences (word,residue)",total.ToString(),"21"); Rep("residues with an incidence",inc.Count.ToString(),"15");
  Rep("multiplicities singles/doubles/triples",$"{inc.Values.Count(l=>l.Count==1)}/{inc.Values.Count(l=>l.Count==2)}/{inc.Values.Count(l=>l.Count==3)}","10/4/1");
  // closed-form residue of each D
  foreach(var kv in Ds){ BigInteger D=kv.Key; BigInteger r=(((D-64*47)*ModInv(4096,81))%81+81)%81; if(!inc.ContainsKey((int)r)||!inc[(int)r].Contains(kv.Value)) Console.WriteLine("  residue formula mismatch for D="+D); }
  // exclusions: C61: n=2 mod 3; C110 s=0: n=4 mod 9 (n=47+64t)
  var remaining=new List<int>(); int excluded=0; for(int r=0;r<81;r++){ long n=47+64L*r; if(n%3==2 || n%9==4) {excluded++; continue;} remaining.Add(r); }
  Rep("residues removed by n=2 mod 3 and n=4 mod 9",excluded.ToString(),"36"); Rep("residues left",remaining.Count.ToString(),"45");
  int incLeft=remaining.Where(r=>inc.ContainsKey(r)).Sum(r=>inc[r].Count); Rep("incidences left",incLeft.ToString(),"2");
  Console.WriteLine("  left incidences: "+string.Join("; ",remaining.Where(r=>inc.ContainsKey(r)).Select(r=>$"t={r} words {string.Join(",",inc[r])}")));
  var rem2=remaining.Where(r=>!inc.ContainsKey(r)).ToList(); Rep("residues left after also removing the two",rem2.Count.ToString(),"43");
  // the two surviving families: A_h=(1711+5184h,1351+4096h), B_h=(303+5184h,239+4096h)
  foreach(var (n0,m0,w) in new[]{(1711L,1351L,"111010111101"),(303L,239L,"111101111100")}){ bool ok=true; for(int h=0;h<200;h++){ BigInteger n=n0+5184*(BigInteger)h, m=m0+4096*(BigInteger)h; BigInteger e1,e2; BigInteger sy; if(!Legal(n,u,out sy)) ok=false; if(!Legal(m,w,out e2)||e2!=sy||!(m<n)) ok=false; } Console.WriteLine($"  family n={n0}+5184h, m={m0}+4096h with word {w}: valid for h<200: {ok}"); }
  // the extra claim: candidate P_h=3A-2B fails
  { bool fail=true; for(int h=0;h<50;h++){ BigInteger n=4527+5184*(BigInteger)h; BigInteger m=3575+4096*(BigInteger)h; BigInteger y; Legal(n,u,out y); BigInteger e; Legal(m,"111001011100",out e); if(!(y>e) || y!=17192+19683*(BigInteger)h || e!=1910+2187*(BigInteger)h) fail=false; } Console.WriteLine("  P_h: T^6(n)=17192+19683h > T^12(m)=1910+2187h for h<50: "+fail); }
 }
 static BigInteger ModInv(BigInteger a,BigInteger m){ BigInteger r0=m,r1=a%m,s0=0,s1=1; while(r1!=0){ var q=r0/r1; (r0,r1)=(r1,r0-q*r1); (s0,s1)=(s1,s0-q*s1);} return ((s0%m)+m)%m; }
}
