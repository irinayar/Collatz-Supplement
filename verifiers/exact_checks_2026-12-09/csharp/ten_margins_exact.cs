using System; using System.Numerics;
public static class Marg {
  public static string Run(){
    var p3=new BigInteger[1001]; var p2=new BigInteger[1001]; p3[0]=1; p2[0]=1; for(int i=1;i<=1000;i++){ p3[i]=p3[i-1]*3; p2[i]=p2[i-1]*2; }
    long pairs=0, bad=0; BigInteger Fn=18000, Fd=17999;
    for(int l=1;l<=1000;l++) for(int a=0;a<=l;a++){ pairs++; BigInteger A=p3[a], B=p2[l];
      if(A<B && !(A*Fn<B*Fd)) bad++;
      if(A<3*B && !(A*Fn<3*B*Fd)) bad++;
      // q>9/2 => q > 9/2 + 5/12000000
      if(2*A>9*B && !(A*12000000 > B*(54000000+5))) bad++; }
    // (1+1/18000000)^1000 <= 18000/17999
    BigInteger x=BigInteger.Pow(18000001,1000)*17999, y=BigInteger.Pow(18000000,1000)*18000;
    return "pairs "+pairs+", failures "+bad+", correction bound ok "+(x<=y); }
}
