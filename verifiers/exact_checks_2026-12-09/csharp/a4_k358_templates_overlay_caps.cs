// A4: ternary overlay: 961 templates 1^k 0^e 1 0^(2s), tail bound, positive 3-adic complement (49.961%), V_{L,r} and caps.
using System; using System.IO; using System.Linq; using System.Numerics; using System.Collections.Generic; using System.Text.Json;
class P {
 static void Rep(string name, string got, string exp){ Console.WriteLine($"{(got==exp?"MATCH":"MISMATCH")}  {name}: got {got}  expected {exp}"); }
 static BigInteger T(BigInteger x)=> x.IsEven? x/2 : (3*x+1)/2;
 static BigInteger ModInv(BigInteger a,BigInteger m){ BigInteger r0=m,r1=((a%m)+m)%m,s0=0,s1=1; while(r1!=0){ var q=r0/r1; (r0,r1)=(r1,r0-q*r1); (s0,s1)=(s1,s0-q*s1);} if(r0!=1) throw new Exception("noinv"); return ((s0%m)+m)%m; }
 static int Kc(int c){ int k=1; while(!(BigInteger.Pow(2,c+k)<BigInteger.Pow(3,k))) k++; return k; }
 // measure of the union of ternary cylinders {x : x = r mod 3^k} (x in Z_3), as (numerator of union mass, denominator 3^B): use reversed digits -> intervals
 static (BigInteger mass,BigInteger den) UnionMass(IEnumerable<(int k,BigInteger r)> cells){
  var list=cells.Distinct().ToList(); int B=list.Max(c=>c.k); BigInteger den=BigInteger.Pow(3,B);
  var iv=new List<(BigInteger lo,BigInteger hi)>();
  foreach(var (k,r0) in list){ BigInteger r=r0, rev=0; for(int i=0;i<k;i++){ rev=3*rev+(r%3); r/=3; } iv.Add((rev*BigInteger.Pow(3,B-k),(rev+1)*BigInteger.Pow(3,B-k))); }
  iv.Sort((a,b)=>a.lo.CompareTo(b.lo)); BigInteger mass=0,right=0; foreach(var (lo,hi) in iv){ if(hi>right){ mass+=hi-BigInteger.Max(lo,right); right=hi; } }
  return (mass,den);
 }
 static string Pct(BigInteger num,BigInteger den,int digits){ BigInteger scaled=num*BigInteger.Pow(10,digits+2)/den; string s=scaled.ToString().PadLeft(digits+3,'0'); return s.Substring(0,s.Length-digits)+"."+s.Substring(s.Length-digits); }
 static void Main(string[] args){
  string dir=args[0];
  // ---- templates
  var tmpl=new List<(int c,int s,int e,int k,BigInteger r)>();
  for(int c=0;c<=60;c++) for(int s=0;2*s<=c;s++){ int e=c-2*s; BigInteger A=BigInteger.Pow(2,c), C=BigInteger.Pow(2,e)*(BigInteger.Pow(4,s)-1)/3+1; int k=Kc(c); BigInteger m3=BigInteger.Pow(3,k); BigInteger r=((-C*ModInv(A,m3))%m3+m3)%m3; tmpl.Add((c,s,e,k,r)); }
  Rep("number of templates with 2s+e<=60 (s,e>=0)",tmpl.Count.ToString(),"961");
  // compare with Codex's c143_head.json
  var head=JsonDocument.Parse(File.ReadAllText(Path.Combine(dir,"c143_head.json"))).RootElement.EnumerateArray().Select(e=>(c:e.GetProperty("cost").GetInt32(),s:e.GetProperty("s").GetInt32(),ee:e.GetProperty("e").GetInt32(),k:e.GetProperty("k").GetInt32(),r:BigInteger.Parse(e.GetProperty("r").ToString()))).ToList();
  Rep("c143_head.json entries",head.Count.ToString(),"961");
  var mine=new HashSet<(int,int,int,BigInteger)>(tmpl.Select(t=>(t.s,t.e,t.k,t.r))); int diff=head.Count(h=>!mine.Contains((h.s,h.ee,h.k,h.r)));
  Rep("templates of the saved file not equal to my independently generated (s,e,k,phase)",diff.ToString(),"0");
  // template identity numerically: for odd n = phase mod 3^k, n large enough
  int badId=0; int tested=0;
  foreach(var t in tmpl.Where(x=>x.c<=14)){ BigInteger A=BigInteger.Pow(2,t.c), C=BigInteger.Pow(2,t.e)*(BigInteger.Pow(4,t.s)-1)/3+1; BigInteger m3=BigInteger.Pow(3,t.k);
    for(int j=0;j<40;j++){ BigInteger n=t.r+m3*j; if(n.IsEven||n<3) continue; BigInteger num=A*n+C; if(!(num%m3).IsZero){badId++;continue;} BigInteger m=BigInteger.Pow(2,t.k)*(num/m3)-1; tested++;
      if(m.IsEven||m<=0){badId++;continue;} // legal parity word 1^k 0^e 1 0^2s
      string w=new string('1',t.k)+new string('0',t.e)+"1"+new string('0',2*t.s); BigInteger y=m; bool ok=true; for(int i=0;i<w.Length;i++){ if((y.IsEven?0:1)!=(w[i]-'0')) ok=false; y=T(y);} if(!ok||y!=T(n)) badId++;
      if(!(m<n)) { /* record small-n exceptions */ } } }
  Rep($"template identity T^(k+e+2s+1)(m)=T(n) with legal word (odd n in the phase, c<=14, tested {tested})",badId.ToString(),"0");
  // m<n for the phase representatives beyond the least one: check m<n for all odd n in phase with n>=? (report exceptions)
  int exc=0; foreach(var t in tmpl.Where(x=>x.c<=20)){ BigInteger A=BigInteger.Pow(2,t.c), C=BigInteger.Pow(2,t.e)*(BigInteger.Pow(4,t.s)-1)/3+1; BigInteger m3=BigInteger.Pow(3,t.k); for(int j=0;j<30;j++){ BigInteger n=t.r+m3*j; if(n.IsEven||n<3) continue; BigInteger m=BigInteger.Pow(2,t.k)*((A*n+C)/m3)-1; if(!(m<n)) exc++; } }
  Console.WriteLine($"   template instances with m>=n (c<=20, 30 lifts of the phase, odd n): {exc}");
  // ---- k(c)
  Rep("k(61)",Kc(61).ToString(),"105"); bool mono=true; for(int c=0;c<200;c++) if(Kc(c+1)<Kc(c)+1) mono=false; Rep("k(c+1)>=k(c)+1 for c<200",mono.ToString(),"True");
  // tail bound (6H+21)/(8*3^k(H+1)), H=60
  BigInteger tailNum=6*60+21, tailDen=8*BigInteger.Pow(3,105);
  Console.WriteLine($"   tail bound = {tailNum}/(8*3^105) = {(double)tailNum/(double)tailDen:E4}");
  Rep("127/333964633434343342511626812088122584710965674256648 equals 381/(8*3^105)? (381=3*127)", ((BigInteger.Parse("127")*tailDen)==(tailNum*BigInteger.Parse("333964633434343342511626812088122584710965674256648"))).ToString(),"True");
  // direct sum of the template measures beyond cost 60 (tail), numerically to verify the bound: sum_{c=61}^{400} (floor(c/2)+1) 3^-k(c)
  { double tail=0; for(int c=61;c<=400;c++){ tail+=((c/2)+1)*Math.Pow(3,-Kc(c)); } Console.WriteLine($"   numeric sum over c=61..400 of #templates*3^-k(c) = {tail:E4} (<= bound {(double)tailNum/(double)tailDen:E4})"); }
  // ---- union masses
  var baseCells=JsonDocument.Parse(File.ReadAllText(Path.Combine(dir,"baseline_cells.json"))).RootElement.GetProperty("0").EnumerateArray().Select(e=>(k:e[0].GetInt32(),r:BigInteger.Parse(e[1].ToString()))).ToList();
  var fams=JsonDocument.Parse(File.ReadAllText(Path.Combine(dir,"families.json"))).RootElement.EnumerateArray().Select(e=>(k:e.GetProperty("k").GetInt32(),r:BigInteger.Parse(e.GetProperty("r").ToString()))).ToList();
  Console.WriteLine($"   baseline cells {baseCells.Count}, families {fams.Count}");
  var common=baseCells.ToList();
  var u0=UnionMass(common); var rem0=u0.den-u0.mass; Console.WriteLine("   retained baseline remaining %: "+Pct(rem0,u0.den,40));
  var u1=UnionMass(common.Concat(fams.Take(48))); Console.WriteLine("   + 48 C132 families: "+Pct(u1.den-u1.mass,u1.den,40));
  var u2=UnionMass(common.Concat(fams)); Console.WriteLine("   + 54 families: "+Pct(u2.den-u2.mass,u2.den,40));
  var tcells=tmpl.Select(t=>(t.k,t.r)).ToList();
  var u3=UnionMass(common.Concat(fams).Concat(tcells.Where((x,i)=>tmpl[i].c<=30))); Console.WriteLine("   + templates cost<=30: "+Pct(u3.den-u3.mass,u3.den,40));
  var u4=UnionMass(common.Concat(fams).Concat(tcells)); BigInteger rem4=u4.den-u4.mass; Console.WriteLine("   + 961 templates: "+Pct(rem4,u4.den,60));
  Rep("remaining after baseline+54 families+961 templates, first 20 digits of percent",Pct(rem4,u4.den,18),"49.960897314958970036");
  Rep("rounds to 49.961 (three decimals)",Pct(rem4,u4.den,3),"49.961");
  Rep("claimed value 49.96089731495897003658506147...(head60) agrees to 40 digits",Pct(rem4,u4.den,40),"49.9608973149589700365850614700055987524431");
  // upper/lower bounds with tail
  BigInteger lowNum=rem4*tailDen-u4.den*tailNum, lowDen=u4.den*tailDen; Console.WriteLine("   lower bound with tail %: "+Pct(lowNum,lowDen,60));
  Rep("lower bound equals 166851727578411409729855668879955793179574550913289/333964633434343342511626812088122584710965674256648?", (lowNum*BigInteger.Parse("333964633434343342511626812088122584710965674256648")==BigInteger.Parse("166851727578411409729855668879955793179574550913289")*lowDen).ToString(),"True");
  // template alone: measure of the union of the 961 templates only (3-adic), and density check of the claim 'dense'
  var uT=UnionMass(tcells); Console.WriteLine("   961 templates alone cover % of Z_3: "+Pct(uT.mass,uT.den,12));
  // ---- V_{L,r}
  { // V_{L,r} = (3^r-1)/2^L + 2000/77*(1923/2000)^(r+1) + (L+1) 2^(1-L), exact rational, scaled to 10^40
    BigInteger S=BigInteger.Pow(10,40);
    Func<int,int,BigInteger> V=(L,r)=>{ BigInteger t1=(BigInteger.Pow(3,r)-1)*S/BigInteger.Pow(2,L); BigInteger t2=2000*S*BigInteger.Pow(1923,r+1)/(77*BigInteger.Pow(2000,r+1)); BigInteger t3=(L+1)*2*S/BigInteger.Pow(2,L); return t1+t2+t3; };
    BigInteger best=-1; int br=-1; for(int r=0;r<=600;r++){ var v=V(256,r); if(best<0||v<best){best=v;br=r;} }
    Rep("argmin_r V_{256,r}",br.ToString(),"156"); string s=best.ToString().PadLeft(41,'0'); Console.WriteLine("   min V_{256,r} = "+s.Substring(0,s.Length-40)+"."+s.Substring(s.Length-40));
    Rep("min V_{256,156} first 19 decimals",s.Substring(s.Length-40,19),"0569777770436815743");
    // V >= rho^L for all L<=1500, r<=3000 (rho=1923/2000): compare rho^L * S as integers
    int viol=0; for(int L=0;L<=400;L++){ BigInteger rhoL=BigInteger.Pow(1923,L)*S/BigInteger.Pow(2000,L); for(int r=0;r<=700;r++){ if(V(L,r)<rhoL) viol++; } }
    Rep("V_{L,r} < rho^L violations (L<=400,r<=700)",viol.ToString(),"0");
    // caps
    double p=Math.Log(2)/Math.Log(3); double gamma=-(p*Math.Log(p,2)+(1-p)*Math.Log(1-p,2)); double cap=28/(1-gamma)*Math.Pow(2,256*(gamma-1));
    Console.WriteLine($"   gamma={gamma:F6}, combined cap at L=256: {cap:F5}, 2^(gamma-1)={Math.Pow(2,gamma-1):F4}, rho={1923.0/2000:F4}");
  }
 }
}
