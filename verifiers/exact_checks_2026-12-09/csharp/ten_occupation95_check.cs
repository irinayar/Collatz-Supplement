using System; using System.Numerics; using System.Text;
public static class Occ {
  static BigInteger P(long b,int e){ return BigInteger.Pow(b,e); }
  public static string Run(){
    var sb=new StringBuilder(); var sw=System.Diagnostics.Stopwatch.StartNew();
    sb.AppendLine("3^6309<2^10000: "+(P(3,6309)<(BigInteger.One<<10000)));
    sb.AppendLine("(4/27)^(19/20)<163/1000: "+(P(4,19)*P(1000,20)<P(163,20)*P(27,19)));
    sb.AppendLine("3^(-19/20)<353/1000: "+(P(1000,20)<P(353,20)*P(3,19)));
    sb.AppendLine("163/647<253/1000: "+(163L*1000<253L*647));
    var lhs=P(10000,200000); var rhs=(BigInteger.One<<190000)*P(6309,20*6309)*P(3691,20*3691);
    sb.AppendLine("entropy comparison: "+(lhs<rhs));
    sb.AppendLine("t^3 2^d < 193/20: "+(BigInteger.Pow(P(6309,3)*20,20)*P(2,19)<BigInteger.Pow(193*P(3691,3),20)));
    sb.AppendLine("coefficient 13*0.253+9.65+0.05 = "+(13*253+9650+50)+"/1000");
    sb.AppendLine("2^16 step: 16^2<2^15 "+(256<32768)+", (17/16)^2<2 "+(289<512));
    // coefficient (13/3)*d*(1/d-1/(2(d+1))+1/(1-d)-1/(2(2-d))), d=19/20
    BigInteger[] n={20,-10,20,-10}, dd={19,39,1,21}; BigInteger a=0,b=1; for(int i=0;i<4;i++){ a=a*dd[i]+n[i]*b; b*=dd[i]; }
    a*=13*19; b*=3*20; var g=BigInteger.GreatestCommonDivisor(a,b); sb.AppendLine("integrated coefficient = "+(a/g)+"/"+(b/g));
    // exp(65/24) Taylor through degree 18 plus first omitted term/(1-(65/24)/20) < 151/10
    BigInteger sn=0, sd=1; BigInteger tn=1, td=1; for(int k=0;k<=18;k++){ sn=sn*td+tn*sd; sd*=td; var gg=BigInteger.GreatestCommonDivisor(sn,sd); sn/=gg; sd/=gg; tn*=65; td*=24*(k+1); }
    // tail term tn/td is x^19/19!, divided by 1-x/20 = (480-65)/480
    BigInteger un=tn*480, ud=td*415; BigInteger en=sn*ud+un*sd, ed=sd*ud;
    sb.AppendLine("exp(65/24) bound < 151/10: "+(en*10<151*ed));
    sb.AppendLine("151^9<2^37*9^9 (i.e. Gamma<2^15): "+(P(151,9)<(BigInteger.One<<37)*P(9,9))+"; direct (10/9)^9 (151/10)^9 2^98 < 2^135: "+(P(10,9)*P(151,9)*(BigInteger.One<<98)<(BigInteger.One<<135)*P(9,9)*P(10,9)));
    int d9=(int)Math.Floor(20*Math.Log(252.0*63*512,2))+1, d15=(int)Math.Floor(20*Math.Log(252.0*63*32768,2))+1;
    sb.AppendLine("threshold digits for z=63: "+d9+" and "+d15+"; ceiling digits F=1080: "+((int)Math.Floor(20*Math.Log(126.0*1080,2))+1)+" vs "+((int)Math.Floor(21*Math.Log(163*1.5*1080,2))+1));
    sb.AppendLine("seconds "+(int)sw.Elapsed.TotalSeconds);
    return sb.ToString(); }
}
