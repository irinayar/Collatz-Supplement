// 2026-12-03 (Claude): second reading of the finite-path occupation bound and the terminal-clock gap.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Clock {
  static BigInteger P(int b,int e){ return BigInteger.Pow(b,e); }
  public static string Run(){
    var sb=new StringBuilder();
    sb.AppendLine("3^63<2^100: "+(P(3,63)<P(2,100))+"; 100^2100<2^2000*63^1323*37^777: "+(P(100,2100)<P(2,2000)*P(63,1323)*P(37,777))+"; 63^3<5*37^3: "+(P(63,3)<5*P(37,3)));
    sb.AppendLine("3^1170<2^1856: "+(P(3,1170)<P(2,1856))+"; 39^1170*25^750>2^9664: "+(P(39,1170)*P(25,750)>P(2,9664)));
    double d=20.0/21; sb.AppendLine("(4/27)^d/(1-3^-d)="+(Math.Pow(4.0/27,d)/(1-Math.Pow(3,-d))).ToString("F4")+"; 5*2^d="+(5*Math.Pow(2,d)).ToString("F4")+"; log2((100/37)/(63/37)^0.63)="+(Math.Log((100.0/37)/Math.Pow(63.0/37,0.63))/Math.Log(2)).ToString("F6")+" < "+d.ToString("F6"));
    // the recursion W(H) <= L + sum min(binom, 2*3^a) steps on actual normalized successes, and the odd-count identity
    long paths=0,idn=0,bad=0;
    for(int x=5;x<=401;x+=2){ long q=3*x+1; for(long z=(2*x-1+2)/3; z<x; z++){ if((z&1)==0) continue; var v=new List<long>{z}; long c=z; bool ok=false; for(int i=0;i<2000;i++){ c=(c&1)==1?(3*c+1)/2:c/2; if(c<x) break; v.Add(c); if(c==q){ ok=true; break; } } if(!ok) continue; paths++;
        if(new HashSet<long>(v).Count!=v.Count) bad++;
        int b=0; for(int i=0;i<v.Count-1;i++) if((v[i]&1)==1) b++; if(!(v.Count-1<2*b)) bad++; long peak=0; foreach(var s in v) peak=Math.Max(peak,s); if(BigInteger.Pow(2,b)*z<peak) bad++;
        // rho_r*q = y_r*G_r exactly
        BigInteger gn=1,gd=1; int r=0; for(int i=v.Count-2;i>=0;i--){ if((v[i]&1)==1){ r++; gn*=3*v[i]+1; gd*=3*v[i]; int s=v.Count-1-i; idn++; if((BigInteger)q*BigInteger.Pow(2,s)*gd != BigInteger.Pow(3,r)*v[i]*gn) bad++; } }
        if(2*x>3*z+1) bad++; } }
    sb.AppendLine("normalized successes (x<=401): "+paths+", suffix identities "+idn+", failures "+bad);
    // U_L < 3*2^(29L/30), L<=600
    int bu=0; for(int L=1;L<=600;L++){ BigInteger U=0, binom=1; for(int a=1;a<=L;a++){ BigInteger M=P(3,a)+(P(3,a)/P(2,a))-1; BigInteger val=M-M/3; U+=BigInteger.Min(binom,val); binom=binom*(L-a)/a; } if(!(BigInteger.Pow(U,30)<BigInteger.Pow(3,30)*P(2,29*L))) bu++; }
    sb.AppendLine("U_L < 3*2^(29L/30) for L<=600, failures "+bu);
    sb.AppendLine("24*H^d < H first for log10(H) > "+(21*Math.Log10(24)).ToString("F1"));
    return sb.ToString(); }
}
