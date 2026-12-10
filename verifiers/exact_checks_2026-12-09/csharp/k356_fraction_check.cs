// 2026-12-02 (Claude): independent check of the crossing horizon (K356).
// Find the fraction of least denominator in (theta, theta + 1/(3*2^71*ln 2)), theta = log_2 3.
using System; using System.Numerics; using System.Text;
public static class K356 {
  static BigInteger S = BigInteger.Pow(10,150);
  static BigInteger Atanh(int x){ BigInteger p=S/x, sum=p; long x2=(long)x*x; for(int k=3;;k+=2){ p/=x2; if(p.IsZero) break; sum+=p/k; } return sum; }
  // simplest fraction strictly between a/b and c/d
  static void Simplest(BigInteger a,BigInteger b,BigInteger c,BigInteger d,out BigInteger p,out BigInteger q){
    BigInteger n=BigInteger.Divide(a,b);
    if((n+1)*d<c){ p=n+1; q=1; return; }
    BigInteger a2=a-n*b, c2=c-n*d; BigInteger pp,qq;
    if(a2.IsZero){ // interval (0, c2/d): take 1/m with m > d/c2
      BigInteger m=BigInteger.Divide(d,c2)+1; p=n*m+1; q=m; return; }
    Simplest(d,c2,b,a2,out pp,out qq); p=n*pp+qq; q=pp; }
  public static string Run(){
    BigInteger ln2=2*Atanh(3), ln3=ln2+2*Atanh(5);
    BigInteger theta=ln3*S/ln2;
    BigInteger eps=S*S/(3*BigInteger.Pow(2,71)*ln2);
    BigInteger p,q; Simplest(theta,S,theta+eps,S,out p,out q);
    var sb=new StringBuilder();
    sb.AppendLine("theta = "+theta.ToString().Substring(0,40));
    sb.AppendLine("least denominator fraction: "+p+" / "+q);
    // first crossing step at g = q is floor(q*theta)+1
    sb.AppendLine("floor(q*theta)+1 = "+(q*theta/S+1));
    sb.AppendLine("inside: "+(p*S>theta*q && p*S<(theta+eps)*q));
    return sb.ToString();
  }
}
