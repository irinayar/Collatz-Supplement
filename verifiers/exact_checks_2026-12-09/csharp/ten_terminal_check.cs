using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Cert {
  public static string Classes(int K){ long p=1L<<K; int yes=0, tot=0;
    for(long r=1;r<p;r+=2){ tot++; long x0=r<5? r+p : r; BigInteger n=x0, s=p;
      for(int j=0;j<2000;j++){ if(!s.IsEven) break; if(n.IsEven){ n/=2; s/=2; } else { n=(3*n+1)/2; s=3*s/2; }
        bool terminal = 3*n < 2*x0+5 && 3*s <= 2*p; if(terminal){ yes++; break; }
        bool safe = (!n.IsEven && s.IsEven) || (n%3!=1 && s%3==0) || (n < 2*x0+6 && s<=2*p); if(!safe) break; } }
    return "K="+K+": "+yes+" of "+tot; }
  static void Norm(BigInteger v,int p,out BigInteger num,out BigInteger den){ BigInteger a=BigInteger.Abs(v); num=0; den=1; for(int j=1;;j++){ BigInteger N=BigInteger.Pow(p,j*j); BigInteger r=a%N; BigInteger d=BigInteger.Min(r,N-r); if(d*den>num*N){num=d;den=N;} if(2*a<N && a*den<=num*N) break; if(a.IsZero) break; } var g=BigInteger.GreatestCommonDivisor(num,den); if(g>1){num/=g;den/=g;} }
  static string N3(BigInteger t,int rad,out bool ok){ BigInteger z=223+128*t, x=283+162*t, y=850+486*t; BigInteger[] v={y-6,z-6,x-7}; int[] p={2,3,5}; var sb=new StringBuilder(); ok=true; for(int i=0;i<3;i++){ BigInteger n,d; Norm(v[i],p[i],out n,out d); sb.Append(" "+n+"/"+d); if(!(n*rad<d)) ok=false; } BigInteger m=((y%512)+512)%512; sb.Append(" y mod512="+m); return sb.ToString(); }
  static int Post(BigInteger t,int H){ BigInteger z=223+128*t, y=850+486*t, n=y; int j=0; for(;j<H;j++){ n=n.IsEven? n/2:(3*n+1)/2; if(!(n>z+2)) return j; } return j; }
  public static string Witness(){
    var sb=new StringBuilder(); bool ok;
    foreach(var w in new object[][]{ new object[]{"4100647942792896742",26}, new object[]{"63690514056351176422",27}, new object[]{"1527373328937078377471422",33}, new object[]{"11318130699180951520627942",27} }){
      BigInteger t=BigInteger.Parse((string)w[0]); int r=(int)w[1]; var s=N3(t,r,out ok); sb.AppendLine("t="+t+" r=1/"+r+" ok="+ok+" :"+s); }
    BigInteger y=164*BigInteger.Pow(2,100)-10; BigInteger tt=(y-850)/486; sb.AppendLine("102-example: onray "+((y-850)%486==0)+" t="+tt+" :"+N3(tt,31,out ok)); BigInteger nn,dd; Norm(y+10,2,out nn,out dd); sb.AppendLine(" P2(y+10)="+nn+"/"+dd);
    BigInteger t18=BigInteger.Parse("11318130699180951520627942"); BigInteger z18=223+128*t18, y18=850+486*t18, m=y18; int good=0, hit=0; for(int j=1;j<=18;j++){ m=m.IsEven? m/2:(3*m+1)/2; if(m>z18+2) good++; if(m.IsEven && m%3==1){ BigInteger x=(m-1)/3; if(!x.IsEven && x>z18 && 2*x<=3*z18+1) hit++; } } sb.AppendLine("18 poststeps above z+2: "+good+", targets "+hit);
    return sb.ToString(); }
}
