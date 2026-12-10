using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Excl {
  static readonly BigInteger A=BigInteger.Parse("1306224645636967"), B=BigInteger.Parse("324259173170675712");
  public static string Run(){
    var sb=new StringBuilder();
    // z = T^53(n) on t = 3 + 128 s
    BigInteger p=A+3*B, q=128*B; BigInteger p0=p,q0=q; var cand=new List<string>(); bool descentOrMeet=false;
    BigInteger zp=0,zq=0;
    for(int j=0;j<=53;j++){
      if(j>0){ if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;} if(!(p>p0 && q>=q0)) descentOrMeet=true; }
      if(p%3==2 && q%3==0){ BigInteger a=(2*p-1)/3,b=2*q/3; if(!a.IsEven && b.IsEven && a<p0 && b<=q0) descentOrMeet=true; }
      if(j<53 && !p.IsEven && q.IsEven){ BigInteger F=p+1; int k=0; while(F.IsEven){F/=2;k++;} BigInteger g=q; int e=0; while(g.IsEven){g/=2;e++;}
        BigInteger a=(p-1)/2,b=q/2; if(k>=2 && !(a>=p0 && b>=q0)){ bool det = e>=k+2; int res = det? (int)((BigInteger.ModPow(3,k,4)*(F%4))%4) : -1; cand.Add(j+":k="+k+":"+res); } } }
    zp=p; zq=q;
    sb.AppendLine("prefix reductions found: "+descentOrMeet+"; shifted candidates "+string.Join(" ",cand));
    // T(z) - (2n+1) and 13(z+1) - 12(2n+2)
    BigInteger tp=(3*zp+1)/2, tq=3*zq/2; sb.AppendLine("T(z)-(2n+1): "+(tp-2*p0-1)+" , "+(tq-2*q0));
    sb.AppendLine("13(z+1)-12(2n+2): "+(13*(zp+1)-12*(2*p0+2))+" , "+(13*zq-24*q0));
    foreach(int k in new int[]{9,12,13,16,20,21,22}){ int L=0; for(int l=2;l<200;l++) if(12*BigInteger.Pow(3,k+1)>=13*BigInteger.Pow(2,k+l)) L=l; sb.Append(" k="+k+" L="+L+" thru "+(53+k+L)+";"); }
    sb.AppendLine();
    // t class for k>=22
    BigInteger zc=BigInteger.Parse("2418526018995763"), zs=BigInteger.Parse("600378541187996484"); BigInteger t=461315; BigInteger v=zc+zs*t+1; int c=0; while(v.IsEven){v/=2;c++;} int cc=0; BigInteger w=zc+zs*(t+1048576)+1; while(w.IsEven){w/=2;cc++;}
    sb.AppendLine("t=461315: v2(z+1)="+c+", t+2^20: "+cc+", t mod 128="+(t%128));
    return sb.ToString(); }
}
