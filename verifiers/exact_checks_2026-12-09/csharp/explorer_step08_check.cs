// 2026-12-02 (Claude): independent check of explorer step 08 (descents inside 871 mod 589824).
using System; using System.Collections.Generic; using System.Numerics; using System.Text; using System.Text.RegularExpressions;
public static class Step08 {
  static long T(long x){ return (x&1)==1 ? (3*x+1)/2 : x/2; }
  static bool InitialC08(long n){ long m=n+1; int k=0; while((m&1)==0){ m>>=1; k++; } if(k>14) return false; return (m%4)==((k%2==0)?1:3); }
  static bool Pilot(long n){ return n%192==47 || n%576==175 || n%5184==303 || n%5184==1711; }
  static bool Old(long n){ return n%4==1 || n%16==3 || n%32==11 || n%32==23 || InitialC08(n) || n%3==2 || Pilot(n)
      || n%128==7 || n%128==59 || n%256==39 || n%2304==103 || n%20736==6247 || n%1024==615 || n%73728==12391 || n%73728==69991
      || n%589824==37735 || n%294912==56167 || n%589824==194407 || n%589824==203623 || n%589824==277351 || n%589824==314215; }
  const long S=871, M=589824;
  public static string Run(string tex){
    var sb=new StringBuilder();
    // common prefix
    var P=new long[17]; var Q=new long[17]; P[0]=S; Q[0]=M; var pre=""; int badPre=0;
    for(int j=0;j<16;j++){ if((Q[j]&1)!=0) badPre++; bool odd=(P[j]&1)==1; pre+=odd?"1":"0"; P[j+1]=odd?(3*P[j]+1)/2:P[j]/2; Q[j+1]=odd?3*Q[j]/2:Q[j]/2; if(P[j+1]<=S || Q[j+1]<=M) badPre++; }
    sb.AppendLine("prefix word "+pre+", end "+P[16]+"+"+Q[16]+"u, failures "+badPre);
    int badTab=0, rows=0; foreach(Match m in Regex.Matches(tex,@"(?m)^(\d+)&(\d+)&(\d+)\\\\")){ int j=int.Parse(m.Groups[1].Value); if(j>16) continue; rows++; if(P[j]!=long.Parse(m.Groups[2].Value)||Q[j]!=long.Parse(m.Groups[3].Value)) badTab++; }
    sb.AppendLine("printed prefix rows "+rows+", mismatches "+badTab);
    // all 256 refinements, steps 17..24
    var good=new List<string>(); int none=0, mixed=0;
    for(int u=0;u<256;u++){ long a0=S+M*u, b0=M*256; long a=a0,b=b0; int first=0; string w="";
      for(int i=1;i<=24;i++){ if((b&1)!=0){ return "odd slope at u="+u; } bool odd=(a&1)==1; w+=odd?"1":"0"; a=odd?(3*a+1)/2:a/2; b=odd?3*b/2:b/2;
        bool lo=a<a0, slo=b<=b0; if(lo&&slo){ first=i; break; } if(!(a>=a0 && b>=b0)) mixed++; }
      if(first>0) good.Add(u+"@"+first); else none++; }
    sb.AppendLine("u mod 256 with first descent: "+string.Join(" ",good)+"; none "+none+"; mixed cases "+mixed);
    // table rows
    long[] U0={15,47,55,164,185,207,223,227}; long[] St={8848231,27722599,32441191,96732007,109118311,122094439,131531623,133890919};
    long[] En={5045035,23710073,27745703,82731163,93324692,104422675,112493935,114511750};
    long[] Gc={3803196,4012526,4695488,14000844,15793619,17671764,19037688,19379169};
    long[] Un={6383441,21247475,19674611,19215859,19281395,23344627,20198899,19412467};
    int bad=0;
    for(int c=0;c<8;c++){ int k=c==0?23:24; long mod=c==0?75497472L:150994944L; int a=c==0?14:15; BigInteger D=BigInteger.Pow(2,k)-BigInteger.Pow(3,a);
      if(St[c]!=S+M*U0[c]) bad++; if(mod!=9L<<k) bad++;
      long ec=9*(long)BigInteger.Pow(3,a); long gc=mod-ec; if(gc!=(c==0?32450751L:21854781L)) bad++; if(St[c]-En[c]!=Gc[c]) bad++;
      for(long t=0;t<300;t++){ long n=St[c]+mod*t, x=n; int first=0, odd=0; for(int i=1;i<=k;i++){ if((x&1)==1) odd++; x=T(x); if(x<n && first==0) first=i; }
        if(first!=k || odd!=a || x!=En[c]+ec*t || BigInteger.Pow(2,k)*x!=BigInteger.Pow(3,a)*n+Un[c] || !(n*D>Un[c])) bad++; }
      if(tex.IndexOf(St[c]+"+"+mod+"t$&"+k+"&$"+En[c]+"+"+ec+"t$&$"+Gc[c]+"+"+gc+"t$&"+Un[c])<0) bad++; }
    sb.AppendLine("certificate failures: "+bad+"; D23="+((1L<<23)-4782969)+" D24="+((1L<<24)-14348907));
    // printed suffix paths
    int paths=0, badP=0;
    foreach(Match m in Regex.Matches(tex,@"For \$u=(\d+)\+(\d+)t\$, the full word is \$([01]+)\$ and the suffix is\s*\\begin\{gather\*\}(.*?)\\end\{gather\*\}",RegexOptions.Singleline)){
      paths++; long u0=long.Parse(m.Groups[1].Value), step=long.Parse(m.Groups[2].Value); string word=m.Groups[3].Value;
      var pr=Regex.Matches(m.Groups[4].Value,@"\((\d+),(\d+)\)");
      long a=P[16]+Q[16]*u0, b=Q[16]*step; if(!word.StartsWith(pre)) badP++; if(pr.Count!=word.Length-16+1) badP++;
      for(int i=0;i<pr.Count;i++){ if(long.Parse(pr[i].Groups[1].Value)!=a || long.Parse(pr[i].Groups[2].Value)!=b) badP++;
        if(i<pr.Count-1){ if((b&1)!=0) badP++; bool odd=(a&1)==1; if(word[16+i]!=(odd?'1':'0')) badP++; a=odd?(3*a+1)/2:a/2; b=odd?3*b/2:b/2; } } }
    sb.AppendLine("printed suffix paths "+paths+", failures "+badP);
    // accounting
    long per=5308416; long old=0;
    long[][] cls={ new long[]{32,7},new long[]{96,7},new long[]{768,103},new long[]{2304,871},new long[]{9216,871},new long[]{589824,871},new long[]{96,39},new long[]{96,71},new long[]{32,27},new long[]{64,47},new long[]{9216,3175},new long[]{9216,5479},new long[]{9216,7783} };
    var tot=new long[cls.Length]; var cov=new long[cls.Length];
    for(long n=1;n<per;n+=2){ bool o=Old(n); if(o) old++; for(int i=0;i<cls.Length;i++) if(n%cls[i][0]==cls[i][1]){ tot[i]++; if(o) cov[i]++; } }
    sb.AppendLine("old finite odd residues "+old+" of "+(per/2));
    long add=0; for(int c=0;c<8;c++) add+=(256*per)/(c==0?75497472L:150994944L);
    long num=old*256+add+54*256, den=(per/2)*256; sb.AppendLine("added "+add+", union "+num+"/"+den);
    for(int i=0;i<cls.Length;i++){ long isNew = (i<=5)?add:0; long x=cov[i]*256+isNew, y=tot[i]*256; long g=(long)BigInteger.GreatestCommonDivisor(x,y); sb.AppendLine("  "+cls[i][1]+" mod "+cls[i][0]+": "+(x/g)+"/"+(y/g)); }
    return sb.ToString();
  }
}
