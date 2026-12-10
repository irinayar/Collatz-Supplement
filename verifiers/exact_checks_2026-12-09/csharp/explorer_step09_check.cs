// 2026-12-02 (Claude): independent check of explorer step 09 (descents inside 871 mod 150994944).
using System; using System.Collections.Generic; using System.Numerics; using System.Text; using System.Text.RegularExpressions;
public static class Step09b {
  static long T(long x){ return (x&1)==1 ? (3*x+1)/2 : x/2; }
  const long S=871, M=150994944;
  static string Frac(BigInteger a,BigInteger b){ var g=BigInteger.GreatestCommonDivisor(a,b); return (a/g)+"/"+(b/g); }
  public static string Run(string report){
    var sb=new StringBuilder();
    long a=S,b=M; var w=""; int bad=0; var pre=new List<string>{a+"+"+b+"u"};
    for(int i=1;i<=24;i++){ if((b&1)!=0) bad++; bool odd=(a&1)==1; w+=odd?"1":"0"; a=odd?(3*a+1)/2:a/2; b=odd?3*b/2:b/2; if(a<=S||b<=M) bad++; pre.Add(a+"+"+b+"u"); }
    sb.AppendLine("prefix "+w+" end "+a+"+"+b+"u, failures "+bad);
    sb.AppendLine("PREFIX "+string.Join(" ",pre));
    var good=new List<string>(); int none=0, mixed=0;
    for(int u=0;u<32;u++){ long a0=S+M*u,b0=M*32; long x=a0,y=b0; int first=0;
      for(int i=1;i<=29;i++){ if((y&1)!=0) return "odd slope u="+u; bool odd=(x&1)==1; x=odd?(3*x+1)/2:x/2; y=odd?3*y/2:y/2; if(x<a0&&y<b0){ first=i; break; } if(!(x>=a0&&y>=b0)) mixed++; }
      if(first>0) good.Add(u+"@"+first); else none++; }
    sb.AppendLine("u mod 32 with first descent: "+string.Join(" ",good)+"; none "+none+"; mixed "+mixed);
    long[] u0={7,14,27,29}; int[] k={27,29,29,29}; int[] odds={17,18,18,18};
    long[] st={1056965479,2113930087,4076864359,4378854247}; long[] md={1207959552,4831838208,4831838208,4831838208};
    long[] en={1016979623,1525468805,2941974968,3159898993}; long[] gp={39985856,588461282,1134889391,1218955254};
    long[] U={177923467,550547617,600879265,567324833};
    int cbad=0;
    for(int c=0;c<4;c++){ if(st[c]!=S+M*u0[c]) cbad++; if(md[c]!=9L<<k[c]) cbad++; long ec=9*(long)BigInteger.Pow(3,odds[c]); if(st[c]-en[c]!=gp[c]) cbad++;
      BigInteger D=BigInteger.Pow(2,k[c])-BigInteger.Pow(3,odds[c]); string word="";
      for(long t=0;t<300;t++){ long n=st[c]+md[c]*t,x=n; int first=0,o=0; for(int i=1;i<=k[c];i++){ if((x&1)==1){o++; if(t==0)word+="1";} else if(t==0)word+="0"; x=T(x); if(x<n&&first==0) first=i; }
        if(first!=k[c]||o!=odds[c]||x!=en[c]+ec*t||BigInteger.Pow(2,k[c])*x!=BigInteger.Pow(3,o)*n+U[c]||!(n*D>U[c])) cbad++; }
      // compare the printed full path
      long p=st[c],q=md[c]; var steps=new List<string>{p+"+"+q+"t"}; for(int i=0;i<k[c];i++){ bool odd=(p&1)==1; p=odd?(3*p+1)/2:p/2; q=odd?3*q/2:q/2; steps.Add(p+"+"+q+"t"); }
      if(report.IndexOf(string.Join(" "+(char)0x2192+" ",steps))<0) cbad++; if(report.IndexOf("Word "+word+";")<0) cbad++;
      sb.AppendLine("u="+u0[c]+" k="+k[c]+" D="+D+" endpoint "+en[c]+"+"+ec+"t gap "+gp[c]+"+"+(md[c]-ec)+"t U "+U[c]+" word "+word);
      sb.AppendLine("PATH"+c+" "+string.Join(" ",steps)); }
    sb.AppendLine("certificate failures "+cbad);
    // accounting by exact rationals: added density among integers = 1/md[0] + 3/md[1]
    BigInteger L=4831838208; BigInteger add=L/md[0]+3; // numerator over L
    sb.AppendLine("gain among odd "+Frac(2*add,L));
    long[][] par={ new long[]{2,1,616550225,679477248}, new long[]{32,7,8733979,14155776}, new long[]{96,7,2098459,4718592}, new long[]{768,103,328987,589824}, new long[]{2304,871,22281,65536}, new long[]{9216,871,1801,16384}, new long[]{589824,871,9,256}, new long[]{150994944,871,0,1} };
    foreach(var r in par){ BigInteger num=r[2]*L + add*r[0]*r[3], den=r[3]*L; if(S%r[0]!=r[1]%r[0]) sb.AppendLine("not containing "+r[0]); sb.AppendLine("  "+r[1]+" mod "+r[0]+": "+Frac(num,den)); }
    return sb.ToString();
  }
}
