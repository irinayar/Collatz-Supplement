using System; using System.Numerics;
public static class Comp41 {
  static readonly BigInteger A=BigInteger.Parse("1306224645636967"), B=BigInteger.Parse("324259173170675712");
  public static string Run(){
    BigInteger zc=BigInteger.Parse("2418526018995763"), zs=BigInteger.Parse("600378541187996484"); int total=0, red=0;
    for(int t=3;t<(1<<19);t+=128){ BigInteger F=zc+zs*t+1; int k=0; while(F.IsEven){F/=2;k++;} if(k<9||k>12) continue; if((BigInteger.ModPow(3,k,4)*(F%4))%4!=3) continue; total++;
      BigInteger p0=A+B*t, q0=B<<19, p=p0, q=q0; bool hit=false;
      for(int j=1;j<=74 && !hit;j++){ if(!q.IsEven) break; if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;}
        if(p<p0 && q<=q0) hit=true;
        if(p%3==2 && q%3==0){ BigInteger a=(2*p-1)/3,b=2*q/3; if(a>0 && !a.IsEven && b.IsEven && a<p0 && b<=q0) hit=true; }
        if(!p.IsEven && q.IsEven){ BigInteger G=p+1; int g=0; while(G.IsEven){G/=2;g++;} BigInteger qq=q; int e=0; while(qq.IsEven){qq/=2;e++;} if(g>=2 && g+1<e){ if((BigInteger.ModPow(3,g,4)*(G%4))%4==1){ BigInteger a=(p-1)/2,b=q/2; if(a>0 && a<p0 && b<=q0) hit=true; } } } }
      if(hit) red++; }
    BigInteger w=BigInteger.Pow(2,71)+1+2*BigInteger.Parse("877507370719"), x=w; int s=0,o=0; while(x>=w){ if(x.IsEven) x/=2; else { x=(3*x+1)/2; o++; } s++; }
    return "cylinders "+total+", reduced "+red+", remaining "+(total-red)+"\nblock41 "+w+" -> "+x+" "+s+"/"+(s+o)+"\n416*2^31="+(416L*2147483648L)+" survivors "+(416L*41347483L); }
}
