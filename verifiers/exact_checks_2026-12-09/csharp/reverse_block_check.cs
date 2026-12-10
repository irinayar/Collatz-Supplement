// 2026-12-02 (Claude): independent check of the reverse-block lifting and the terminal sieve.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class RevBlock {
  static BigInteger Mod(BigInteger a,BigInteger m){ var r=a%m; return r<0?r+m:r; }
  // t with 2^t*y = target (mod 3^N), lifted one ternary level at a time
  static BigInteger DLog(BigInteger y,BigInteger target,int N){
    BigInteger t=0, per=2; for(int s=0;s<2;s++) if(Mod(BigInteger.ModPow(2,s,3)*y-target,3)==0){ t=s; break; }
    for(int lev=2;lev<=N;lev++){ var m=BigInteger.Pow(3,lev); bool ok=false;
      for(int j=0;j<3;j++){ var c=t+j*per; if(Mod(BigInteger.ModPow(2,c,m)*y-target,m)==0){ t=c; ok=true; break; } }
      if(!ok) throw new Exception("dlog"); per*=3; }
    return t; }
  // bridge from unit root y, then compressed inverse steps d, final residue r mod 3^m, all new odd states > H
  public static List<BigInteger> Build(BigInteger y,int[] d,int m,BigInteger r,BigInteger H,out int tExp){
    int k=d.Length; var C=BigInteger.Zero; int D=0; for(int i=0;i<k;i++){ C=BigInteger.Pow(2,d[i])*C+BigInteger.Pow(3,i); D+=d[i]; }
    var M=BigInteger.Pow(3,k+m); var a0=Mod((C+BigInteger.Pow(3,k)*r)*BigInteger.ModPow(BigInteger.ModPow(2,D,M),M/3*2-1,M),M);
    var big=BigInteger.Pow(3,k+m+1);
    var t=DLog(y,Mod(3*a0+1,big),k+m+1); var period=2*BigInteger.Pow(3,k+m);
    while(true){
      if(t>=2){ var a=(BigInteger.Pow(2,(int)t)*y-1)/3; var list=new List<BigInteger>{a}; bool high=a>H; var cur=a;
        for(int i=0;i<k && high;i++){ var num=BigInteger.Pow(2,d[i])*cur-1; if(num%3!=0) throw new Exception("integrality"); cur=num/3; list.Add(cur); if(cur<=H) high=false; }
        if(high){ if(Mod(cur-r,BigInteger.Pow(3,m))!=0) throw new Exception("residue"); tExp=(int)t; return list; } }
      t+=period; } }
  public static string Run(){
    var sb=new StringBuilder(); var rnd=new Random(7); int sieveBad=0, blocks=0, bad=0;
    for(int x=5;x<=101;x+=2){ long q=3*x+1; int excluded=0;
      for(int t=2;t<=6;t+=2){ if((q*(1L<<t))%9==1) excluded++; }
      if(excluded!=1) sieveBad++;
      for(int e=1;e<=25;e+=2){ var w=(q*BigInteger.Pow(2,e+1)-1)/3; bool zero=w%3==0; bool pred=(q*BigInteger.ModPow(2,e+1,9))%9==1; if(zero!=pred || w<=x) sieveBad++; } }
    for(int trial=0;trial<200;trial++){
      int x=5+2*rnd.Next(0,40); BigInteger q=3*x+1; int k=rnd.Next(0,5); var d=new int[k]; for(int i=0;i<k;i++) d[i]=1+rnd.Next(0,3);
      int m=1+rnd.Next(0,2); int r; do{ r=rnd.Next(1,(int)Math.Pow(3,m)); }while(r%3==0);
      BigInteger H=1000*q; int tE; var ys=Build(q,d,m,r,H,out tE); blocks++;
      // forward replay from the last endpoint to q
      var cur=ys[ys.Count-1]; var target=q; int guard=0; bool ok=true;
      while(cur!=target && guard++<200000){ cur= cur.IsEven ? cur/2 : (3*cur+1)/2; if(cur<target) ok=false; }
      if(cur!=target || !ok) bad++;
    }
    sb.AppendLine("sieve failures "+sieveBad+"; blocks built "+blocks+", forward failures "+bad);
    // worked example: q=16, block of three contractions
    int tx; var ex=Build(16,new int[]{1,1,1},1,1,16,out tx);
    var parts=new List<string>(); foreach(var v in ex) parts.Add(v.ToString());
    sb.AppendLine("q=16, d=(1,1,1), final residue 1 mod 3: t="+tx+", odd states "+string.Join(", ",parts));
    var w1=(16*BigInteger.Pow(2,2)-1)/3; sb.AppendLine("q=16 tails: e=1 w="+w1+", e=3 w="+((16*BigInteger.Pow(2,4)-1)/3)+", e=5 w="+((16*BigInteger.Pow(2,6)-1)/3));
    return sb.ToString();
  }
}
