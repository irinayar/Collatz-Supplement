// 2026-12-02 (Claude): independent check of explorer step 07 (descents inside 871 mod 9216).
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Step07 {
  static long T(long x){ return (x&1)==1 ? (3*x+1)/2 : x/2; }
  static bool InitialC08(long n){ long m=n+1; int k=0; while((m&1)==0){ m>>=1; k++; } if(k>14) return false; return (m%4)==((k%2==0)?1:3); }
  static bool Pilot(long n){ return n%192==47 || n%576==175 || n%5184==303 || n%5184==1711; }
  static bool Old(long n){ return n%4==1 || n%16==3 || n%32==11 || n%32==23 || InitialC08(n) || n%3==2 || Pilot(n)
      || n%128==7 || n%128==59 || n%256==39 || n%2304==103 || n%20736==6247 || n%1024==615 || n%73728==12391 || n%73728==69991; }
  static bool New(long n){ return n%589824==37735 || n%294912==56167 || n%589824==194407 || n%589824==203623 || n%589824==277351 || n%589824==314215; }
  public static string Run(){
    var sb=new StringBuilder();
    // which j mod 64 descend by step 16 (first descent, slope not increasing)
    var found=new List<string>(); var js=new List<int>();
    for(int j=0;j<64;j++){ long r=871+9216L*j; long a=r, b=589824; var w=""; int first=0; for(int i=1;i<=16;i++){ if((b&1)!=0) return "odd slope"; w+=(a&1); if((a&1)==1){ a=(3*a+1)/2; b=3*b/2; } else { a/=2; b/=2; } if(a<r && b<=589824){ first=i; break; } }
      if(first>0){ js.Add(j); found.Add("j="+j+" r="+r+" step "+first+" word "+w+" end "+a+"+"+b+"t"); } }
    sb.AppendLine("j with first descent by 16: "+string.Join(",",js)); foreach(var f in found) sb.AppendLine("  "+f);
    long[] st={37735,56167,194407,203623,277351,314215}; long[] mod={589824,294912,589824,589824,589824,589824}; int[] len={16,15,16,16,16,16}; long[] U={75521,24491,74497,89857,81665,77569}; long[] D={6487,13085,6487,6487,6487,6487};
    int bad=0; for(int c=0;c<6;c++){ for(long t=0;t<400;t++){ long n=st[c]+mod[c]*t, x=n; int first=0; int odd=0; for(int i=1;i<=len[c];i++){ if((x&1)==1) odd++; x=T(x); if(x<n && first==0) first=i; }
          BigInteger p2=BigInteger.Pow(2,len[c]), p3=BigInteger.Pow(3,odd); if(first!=len[c] || p2*x!=p3*n+U[c] || p2-p3!=D[c] || !(n*D[c]>U[c])) bad++; } }
    sb.AppendLine("path failures: "+bad);
    long P=5308416; long old=0,neu=0,ov=0; var cls=new long[][]{ new long[]{32,7}, new long[]{96,7}, new long[]{96,39}, new long[]{32,27}, new long[]{64,47}, new long[]{768,103}, new long[]{2304,871}, new long[]{9216,871}, new long[]{9216,3175}, new long[]{9216,5479} };
    var tot=new long[cls.Length]; var cov=new long[cls.Length];
    for(long n=1;n<P;n+=2){ bool o=Old(n), s=New(n); if(o) old++; if(s&&!o) neu++; if(s&&o) ov++; bool u=o||s;
      for(int i=0;i<cls.Length;i++) if(n%cls[i][0]==cls[i][1]){ tot[i]++; if(u) cov[i]++; } }
    // C08 tail k>=15 beyond C61, counted in odd residues of this period
    sb.AppendLine("odd residues "+(P/2)+": old "+old+", new "+neu+", overlap "+ov+"; with tail 54: "+(old+54)+" -> "+(old+neu+54));
    for(int i=0;i<cls.Length;i++) sb.AppendLine("  "+cls[i][1]+" mod "+cls[i][0]+": "+cov[i]+"/"+tot[i]);
    return sb.ToString();
  }
}
