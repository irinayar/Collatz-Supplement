using System; using System.Collections.Generic; using System.Text;
public static class TwoSucc {
  static long P(long n,long q){ long v=(3*n+1)/2; while(v!=q && (v&1)==0) v/=2; return v; }
  static string Key(long n,long q){ long a=P(n,q); return a==q? "1" : "2:"+P(a,q); }
  public static string Run(){
    var sb=new StringBuilder(); long checks=0,bad=0,windows=0; var rnd=new Random(11);
    for(int w=0;w<200;w++){ long x=2*(2+rnd.Next(200))+1; long q=3*x+1; long F=q+1+rnd.Next(2000); long B=F+1+rnd.Next(80000); long A=16*F+5; windows++;
      for(long n=A;n<Math.Max(A,B)+60000;n+=2){ if(n%3==0) continue; long m=0; if(n%48==35) m=(n-1)/2; else if(n%192==13) m=(n-5)/8; else continue; checks++;
        if(m<2*F || m>=n || m%3==0 || (m&1)==0 || Key(n,q)!=Key(m,q) || (m%24==5) || (m%96==85) || m%48==35 || m%192==13) bad++; } }
    sb.AppendLine("windows "+windows+", removal checks "+checks+", failures "+bad);
    int r1=0,r2=0; for(int r=1;r<192;r+=2){ if(r%3==0) continue; bool a=(r%24==5)||(r%96==85); if(!a){ r1++; if(!(r%48==35||r==13)) r2++; } }
    sb.AppendLine("retained residues mod 192: "+r1+" then "+r2);
    double F0=1e14, A0=16*F0+5, R=49; double logB=20*Math.Log(R);
    double c=1.0/(3*(F0-1)), tail=84.0/R; double lowpart=Math.Log(A0/(F0-1))/9;
    double nw=lowpart+(49.0/576)*(logB-Math.Log(A0))+c+49.0/(3*A0)+tail, old=lowpart+(3.0/32)*(logB-Math.Log(A0))+c+9.0/A0+tail;
    sb.AppendLine("F=1e14, B=1+49^20: new "+Math.Exp(nw).ToString("F3")+"  old "+Math.Exp(old).ToString("F3"));
    sb.AppendLine("63 path keys: 433 -> "+Key(433,244)+" , 325 -> "+Key(325,244)+" , p(433)="+P(433,244)+", p(325)="+P(325,244));
    return sb.ToString(); }
}
