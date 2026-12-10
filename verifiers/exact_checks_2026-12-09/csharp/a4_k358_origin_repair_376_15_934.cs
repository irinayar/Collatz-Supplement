// A4: origin-changing repair: 376 whole removals, 15 partial overlaps, 934 candidates inside the normalized D12195 rule.
using System; using System.IO; using System.Linq; using System.Numerics; using System.Collections.Generic; using System.Text.Json;
class P {
 static void Rep(string name, string got, string exp){ Console.WriteLine($"{(got==exp?"MATCH":"MISMATCH")}  {name}: got {got}  expected {exp}"); }
 static BigInteger T(BigInteger x)=> x.IsEven? x/2 : (3*x+1)/2;
 static void Aff(string w,out int a,out BigInteger C){ a=0; C=0; for(int i=0;i<w.Length;i++) if(w[i]=='1'){a++; C=3*C+BigInteger.Pow(2,i);} }
 static BigInteger ModInv(BigInteger a,BigInteger m){ BigInteger r0=m,r1=a%m,s0=0,s1=1; while(r1!=0){ var q=r0/r1; (r0,r1)=(r1,r0-q*r1); (s0,s1)=(s1,s0-q*s1);} return ((s0%m)+m)%m; }
 static void Main(string[] args){
  string frontier=args[0], csv=args[1];
  // ---- normalized D12195 rule from the two words
  string u="111101", v="11111101110001111100"; Aff(u,out int au,out BigInteger cu); Aff(v,out int av,out BigInteger cv);
  Rep("source odd count, offset",$"{au},{cu}","5,227"); Rep("target odd count, length",$"{av},{v.Length}","14,20");
  BigInteger D=(cv-BigInteger.Pow(2,14)*cu)/BigInteger.Pow(3,5); Rep("offset D",D.ToString(),"12195"); Rep("divisible",((cv-BigInteger.Pow(2,14)*cu)%BigInteger.Pow(3,5)).ToString(),"0");
  // 19683 m = 16384 n - D ; n = 47 mod 64
  BigInteger rt=(D*ModInv(16384,19683))%19683; Rep("n residue mod 19683",rt.ToString(),"15300");
  BigInteger t3=((rt-47)*ModInv(64,19683))%19683; BigInteger n0=47+64*t3, per=64*19683; BigInteger m0=(16384*n0-D)/19683;
  Console.WriteLine($"n0={n0}, period={per}, m0={m0}, m step 2^20={BigInteger.Pow(2,20)}");
  Rep("n0,period,m0",$"{n0},{per},{m0}","507375,1259712,422335");
  bool ok=true; for(int t=0;t<300;t++){ BigInteger n=n0+per*t, m=m0+BigInteger.Pow(2,20)*t; BigInteger y=n; for(int i=0;i<6;i++){ if((y.IsEven?0:1)!=(u[i]-'0')) ok=false; y=T(y);} BigInteger z=m; for(int i=0;i<20;i++){ if((z.IsEven?0:1)!=(v[i]-'0')) ok=false; z=T(z);} if(y!=z||y!=1926443+4782969*(BigInteger)t) ok=false; if(!(m>0&&m<n)||n-m!=85040+211136*(BigInteger)t) ok=false; }
  Rep("D12195 normalized rule valid, endpoint 1926443+4782969t, n-m=85040+211136t, t<300",ok.ToString(),"True");
  Rep("published row n=8065647+322486272s is t=6+256s",$"{n0+6*per}/{per*256}","8065647/322486272");
  Rep("published m row 6713791+268435456s",$"{m0+6*BigInteger.Pow(2,20)}/{BigInteger.Pow(2,20)*256}","6713791/268435456");
  // ---- frontier and catalogue
  var states=JsonDocument.Parse(File.ReadAllText(frontier)).RootElement.GetProperty("states").EnumerateArray().Select(e=>(long)e[0].GetInt64()).ToList();
  Rep("frontier states",states.Count.ToString(),"4040"); Rep("distinct",states.Distinct().Count().ToString(),"4040");
  Console.WriteLine($"   h residues mod 16384: min {states.Min()}, max {states.Max()}");
  var lines=File.ReadAllLines(csv).Skip(1).Where(l=>l.Trim().Length>0).Select(l=>l.Split(',')).ToList();
  var cat=lines.Select(p=>(stage:p[0],a:int.Parse(p[1]),rb:BigInteger.Parse(p[2]),b:int.Parse(p[3]),rt:BigInteger.Parse(p[4]))).ToList();
  Rep("catalogue rows",cat.Count.ToString(),"10230"); Console.WriteLine($"   max a {cat.Max(c=>c.a)}, max b {cat.Max(c=>c.b)}, rows with a>20: {cat.Count(c=>c.a>20)}, rows with b>9: {cat.Count(c=>c.b>9)}");
  // source check: T^6(4527+5184h)=17192+19683h and word 111101
  { bool sok=true; for(int h=0;h<200;h++){ BigInteger n=4527+5184*(BigInteger)h, y=n; for(int i=0;i<6;i++){ if((y.IsEven?0:1)!=(u[i]-'0')) sok=false; y=T(y);} if(y!=17192+19683*(BigInteger)h) sok=false; } Rep("source n=4527+5184h has word 111101 and T^6=17192+19683h",sok.ToString(),"True"); }
  // whole-cylinder removal: n mod 2^a, n mod 3^b with a<=20, b<=4 (n=4527+5184h, 5184=2^6*3^4, period 2^20*3^4 in n)
  var covered=new List<long>(); var remaining=new List<long>(); var byRow=new Dictionary<string,int>();
  foreach(var h in states){ BigInteger n=4527+5184*(BigInteger)h; int hit=-1;
    for(int i=0;i<cat.Count;i++){ var c=cat[i]; if(c.a>20||c.b>4) continue; if(n%BigInteger.Pow(2,c.a)==c.rb && n%BigInteger.Pow(3,c.b)==c.rt){hit=i;break;} }
    if(hit>=0){ covered.Add(h); string k=cat[hit].stage+"/a"+cat[hit].a; byRow[k]=byRow.GetValueOrDefault(k)+1; } else remaining.Add(h); }
  Rep("cylinders wholly removed",covered.Count.ToString(),"376"); Rep("remaining",remaining.Count.ToString(),"3664");
  Console.WriteLine("   removed, by lowest matching catalogue row (stage/a): "+string.Join(", ",byRow.Select(kv=>$"{kv.Key}:{kv.Value}"))+"   (Codex: 226 stage3/a9, 90 stage3/a11, 60 stage7/a14)");
  // refine by h = 97 mod 243
  int full=0, partial=0, clean=0; var pexp=new Dictionary<string,int>(); int even=0, odd=0; var partialH=new List<long>();
  foreach(var h in remaining){ BigInteger s=(((97-h)%243+243)%243*ModInv(16384,243))%243; BigInteger hr=h+16384*s; BigInteger n=4527+5184*hr;
    bool isFull=false; bool isPart=false; var local=new List<(int a,int b)>();
    foreach(var c in cat){ int ea=Math.Min(c.a,20), eb=Math.Min(c.b,9); if(n%BigInteger.Pow(2,ea)!=c.rb%BigInteger.Pow(2,ea)||n%BigInteger.Pow(3,eb)!=c.rt%BigInteger.Pow(3,eb)) continue; if(c.a<=20&&c.b<=9){isFull=true;break;} isPart=true; local.Add((c.a,c.b)); }
    if(isFull) full++; else if(isPart){ partial++; partialH.Add(h); foreach(var x in local) pexp[$"({x.a},{x.b})"]=pexp.GetValueOrDefault($"({x.a},{x.b})")+1; } else clean++;
    if(h%2==0) even++; else odd++; }
  Rep("refined cylinders fully covered by the frozen ledger",full.ToString(),"0"); Rep("partial overlaps",partial.ToString(),"15"); Rep("no overlap",clean.ToString(),"3649");
  Console.WriteLine("   partial-overlap rows (a,b): "+string.Join(", ",pexp.Select(kv=>kv.Key+"x"+kv.Value))+"   (Codex: binary precisions 21,22,25,28; ternary precision 0)");
  Rep("even-h states among the 3664",even.ToString(),"934"); Rep("odd-h states",odd.ToString(),"2730");
  // 934 containment
  int bad=0; var tset=new HashSet<BigInteger>(); BigInteger step=5184*(BigInteger)16384*243;
  foreach(var h in remaining.Where(x=>x%2==0)){ BigInteger s0=(((97-h)%243+243)%243*ModInv(16384,243))%243; BigInteger h0=h+16384*s0; BigInteger n=4527+5184*h0; BigInteger d=n-n0; if(d<0||!(d%per).IsZero){bad++;continue;} BigInteger tt=d/per; if(tt.IsEven) bad++; tset.Add(tt);
    // step of the candidate cylinder in t is 16384; and n-step/per
    if(!(step%per).IsZero||step/per!=16384) bad++;
    BigInteger m=m0+BigInteger.Pow(2,20)*tt; if(19683*m!=16384*n-D||!(m>0&&m<n)) bad++; }
  Rep("934 candidates: failures of containment in n=507375+1259712t, t odd, 19683m=16384n-12195",bad.ToString(),"0"); Rep("distinct t0",tset.Count.ToString(),"934");
  // all 3664 are inside the rule as well (any h = 97 mod 243)
  int badAll=0; foreach(var h in remaining){ BigInteger s0=(((97-h)%243+243)%243*ModInv(16384,243))%243; BigInteger h0=h+16384*s0; BigInteger n=4527+5184*h0; if(!((n-n0)%per).IsZero) badAll++; }
  Rep("all 3664 (odd h too) lie in the same normalized progression",badAll.ToString(),"0");
  // does h=97 mod 243 give n = 507375 mod 1259712 for every h?
  { int b2=0; for(int h=97;h<100000;h+=243){ BigInteger n=4527+5184*(BigInteger)h; if(!((n-n0)%per).IsZero) b2++; } Rep("every h=97 mod 243 gives n in the progression",b2.ToString(),"0"); }
 }
}
