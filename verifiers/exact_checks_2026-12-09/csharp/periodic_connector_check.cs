// 2026-12-03 (Claude): second reading of the periodic reverse connector identities.
using System; using System.Numerics;
public static class Per {
  public static string Run(){
    var rnd=new Random(5); long cases=0,bad=0;
    for(int it=0;it<20000;it++){ int k=rnd.Next(1,5); var e=new int[k]; int E=0; BigInteger C=0,p3=1; for(int i=0;i<k;i++){ e[i]=rnd.Next(1,5); E+=e[i]; C=BigInteger.Pow(2,e[i])*C+p3; p3*=3; }
      BigInteger D=BigInteger.Pow(2,E)-p3; long y=rnd.Next(1,100000); if(y%3==0) y++; int d=rnd.Next(1,60), r=rnd.Next(0,4);
      BigInteger N=D*y*BigInteger.Pow(2,d)-(D+3*C);
      // v = F^r(a) as a fraction num/3^t
      BigInteger num=BigInteger.Pow(2,d)*y-1, den=3; for(int j=0;j<r;j++){ for(int i=0;i<k;i++){ num=BigInteger.Pow(2,e[i])*num-den; den*=3; } }
      cases++; if((D*num-C*den)*BigInteger.Pow(3,k*r+1)!=BigInteger.Pow(2,E*r)*N*den) bad++;
      bool integral=(num%den)==0; bool div=(N%BigInteger.Pow(3,k*r+1))==0; if(integral!=div) bad++;
      if((D+3*C)%3==0) bad++; }
    // special word (1), y=2^8: least d with 3^(r+1) dividing N
    string s=""; for(int r=1;r<=8;r++){ var m=BigInteger.Pow(3,r+1); for(int d=1;;d++){ if(BigInteger.ModPow(2,d+7,m)==m-1){ s+=" "+d; break; } } }
    int h=2; while(!(BigInteger.Pow(2,h-1)>=2*BigInteger.Parse("460000000000000")*h)) h++;
    return "identity and integrality: cases "+cases+", failures "+bad+"; least d for r=1..8:"+s+"; h="+h; }
}