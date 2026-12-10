// A4: small checks: (a) h-ranges 443/443/279 of Proposition five:base-pairs; (b) the 9-versus-15 compact row reduces to C121 by cancelling suffix 110.
using System; using System.Numerics; using System.Linq;
class P {
 static BigInteger T(BigInteger x)=> x.IsEven? x/2 : (3*x+1)/2;
 static void Rep(string name, string got, string exp){ Console.WriteLine($"{(got==exp?"MATCH":"MISMATCH")}  {name}: got {got}  expected {exp}"); }
 static string Word(BigInteger x,int k,out BigInteger end){ var s=new System.Text.StringBuilder(); for(int i=0;i<k;i++){ s.Append(x.IsEven?'0':'1'); x=T(x);} end=x; return s.ToString(); }
 static void Main(){
  BigInteger M0=2075*BigInteger.Pow(2,60);
  (string name,BigInteger x0,BigInteger xs,BigInteger m0,BigInteger ms,int lo,int hi)[] rows={
   ("1^6 0 1^6 0 C_A",BigInteger.Parse("7494017986539367"),BigInteger.Pow(2,19)*BigInteger.Pow(3,24),BigInteger.Parse("7293642174989759"),BigInteger.Pow(2,57),16157,16599),
   ("1^9 0 1^3 0 C_A",BigInteger.Parse("7569247584071527"),BigInteger.Pow(2,19)*BigInteger.Pow(3,24),BigInteger.Parse("7366860275927551"),BigInteger.Pow(2,57),16157,16599),
   ("1^14 C_46",BigInteger.Parse("94250461629460327"),BigInteger.Pow(2,19)*BigInteger.Pow(3,26),BigInteger.Parse("81538118440321023"),BigInteger.Pow(2,60),1796,2074)};
  foreach(var r in rows){
   // exact h-range with m<M0<x<2M0
   BigInteger hmin=-1,hmax=-1; // search by arithmetic: x>M0 <=> h>=ceil((M0+1-x0)/xs); m<M0 <=> h<=floor((M0-1-m0)/ms); x<2M0
   BigInteger a=(M0+1-r.x0+r.xs-1)/r.xs; BigInteger b=(M0-1-r.m0)/r.ms; BigInteger c=(2*M0-1-r.x0)/r.xs; hmin=a; hmax=BigInteger.Min(b,c);
   Console.WriteLine($"   {r.name}: computed h range {hmin}..{hmax}, count {hmax-hmin+1}; printed {r.lo}..{r.hi}, count {r.hi-r.lo+1}");
   Rep(r.name+" range",$"{hmin}..{hmax}",$"{r.lo}..{r.hi}");
   // x-m>0 at the ends and slope bound
   bool ok=true; for(int h=r.lo;h<=r.hi;h++){ BigInteger x=r.x0+r.xs*h, m=r.m0+r.ms*h; if(!(m<M0&&M0<x&&x<2*M0&&m>0)) ok=false; } Rep(r.name+" m<M0<x<2M0 for all h in the printed range",ok.ToString(),"True");
  }
  Rep("443+443+279",(443+443+279).ToString(),"1165");
  // second part: n=15853+41472h, m=12527+32768h
  bool good=true; string wordSrc="", wordTgt="";
  for(int h=0;h<300;h++){
    BigInteger n=15853+41472*(BigInteger)h, x=n+2, m=12527+32768*(BigInteger)h;
    string ws=Word(x,9,out BigInteger e1), wt=Word(m,15,out BigInteger e2);
    if(e1!=e2||!(m<n)) good=false;
    if(ws.Substring(6)!="110"||wt.Substring(12)!="110") good=false;
    if(ws.Substring(0,6)!="111101") good=false;
    // reduction to C121 at h'=3+8h
    BigInteger hp=3+8*(BigInteger)h; if(x!=303+5184*hp||m!=239+4096*hp) good=false;
    string ws6=Word(x,6,out BigInteger y1), wt12=Word(m,12,out BigInteger y2); if(y1!=y2||wt12!="111101111100") good=false;
    if(h==0){wordSrc=ws;wordTgt=wt;}
  }
  Rep("T^9(n+2)=T^15(m), m<n, common suffix 110, cancels to C121 (T^6(x)=T^12(m), target 111101111100) for h<300",good.ToString(),"True");
  Console.WriteLine($"   h=0 words: source {wordSrc} (9 letters), target {wordTgt} (15 letters)");
 }
}
