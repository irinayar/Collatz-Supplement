using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class S34b {
  static BigInteger T(BigInteger n){ return n.IsEven? n/2 : (3*n+1)/2; }
  public static string Run(){
    var s=new StringBuilder(); BigInteger R=BigInteger.Parse("1306224645636967"), M=BigInteger.Parse("324259173170675712");
    BigInteger p=R,q=M; var word=new StringBuilder(); int odd=0; for(int j=0;j<53;j++){ word.Append(p.IsEven?'0':'1'); if(!q.IsEven) return "stride odd"; if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2; odd++;} }
    s.AppendLine("word "+word+" odd "+odd+"; z="+p+"+"+q+"t; m="+((p-1)/2)+"+"+(q/2)+"t; n-m="+(R-(p-1)/2)+"+"+(M-q/2)+"t");
    var prev="PPM-PDPDSP--P---PP--PDP-SP--P-D-PPD-PMPDSP--P--DPP--P-P-SP--P-D-PPD-PDPDSPD-P---PP--P-PDSP-DP-D-PPD-PDP-SP--PDD-PPD-P-P-SP--P---";
    var full=new List<int>(); var half=new List<int>(); int alone=0; int e=0;
    for(int h=0;h<128;h++){ BigInteger F=p+q*h+1, G=128*q; e=0; var g=G; while(g.IsEven){g/=2;e++;} int k=0; var f=F; while(f.IsEven && k<=e){f/=2;k++;}
      int status; if(k<e-1){ var v=F>>k; status = ((BigInteger.Pow(3,k)*v)%4==1)?2:0; } else status=1;
      alone+=status; if(prev[h]=='-'){ if(status==2) full.Add(h); else if(status==1) half.Add(h); } }
    s.AppendLine("e="+e+"; previously open: wholly covered "+string.Join(",",full)+"; half "+string.Join(",",half));
    s.AppendLine("test alone covers "+alone+"/256; new "+(2*full.Count+half.Count)+"/256");
    var rnd=new Random(3); int tests=0,bad=0; var all=new List<int>(full); all.AddRange(half);
    foreach(var h in all){ int c=0; for(int i=0;i<4000 && c<20;i++){ BigInteger t=h+128*(BigInteger)rnd.Next(0,1000000); BigInteger n=R+M*t; BigInteger z=n; for(int j=0;j<53;j++) z=T(z); BigInteger w=z+1; int k=0; while(w.IsEven){w/=2;k++;} bool cond=(BigInteger.Pow(3,k)*w)%4==1; if(!cond){ if(full.Contains(h)){bad++;c++;} continue; } c++; BigInteger m=(z-1)/2; BigInteger a=z; for(int j=0;j<k+2;j++) a=T(a); BigInteger b=m; for(int j=0;j<k+1;j++) b=T(b); tests++; if(a!=b || !(m<n) || m<=0) bad++; } }
    s.AppendLine("direct identity tests "+tests+", failures "+bad);
    BigInteger n1=BigInteger.Parse("84738017961861802103"), d1=BigInteger.Parse("93386641873154605056"), g2=BigInteger.Parse("20752587082923245568");
    BigInteger num=n1*g2+11*d1, den=d1*g2; var gg=BigInteger.GreatestCommonDivisor(num,den); s.AppendLine("64M matches "+(64*M==g2)+"; sum "+(num/gg)+"/"+(den/gg));
    return s.ToString();
  }
}
