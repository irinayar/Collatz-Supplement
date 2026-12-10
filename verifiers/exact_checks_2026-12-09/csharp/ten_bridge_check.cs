using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Bridge {
  static BigInteger P(int b,int e){ return BigInteger.Pow(b,e); }
  // returns L as fraction num/den for odd s, target t, floor x, tail from K
  public static void L(BigInteger s,BigInteger t,long x,int K,out BigInteger num,out BigInteger den){
    int e=0; BigInteger w=3*s+1; while(w.IsEven){ w/=2; e++; }
    int j=1; while(!(((P(2,j)*t)%3)==1 && P(2,j)*t>=3*x+1)) j++;
    num=3*s*P(3,K-1)+P(3,K-1)+P(2,e)*(P(3,K-1)-P(2,K-1)); den=3*s*P(3,K-1);
    for(int h=2;h<K;h++){ BigInteger H=P(3,h), cmin=P(3,h-1)+P(2,e)*(P(3,h-1)-P(2,h-1)); BigInteger B=H-P(2,h)-P(3,h-1)-2*P(3,h-2);
      int m=e+h-2+j; while(P(2,m)*t<H*s+cmin) m++;
      BigInteger C=P(2,m)*t-H*s; BigInteger cmaxScaled=(P(3,h-1)+P(2,e)*P(3,h-2))*P(2,j+h-1)+P(2,m)*B;
      if(C*P(2,j+h-1)>cmaxScaled) continue;
      BigInteger n2=P(2,m)*t, d2=H*s; if(n2*den<num*d2){ num=n2; den=d2; } }
  }
  public static string Run(){
    long paths=0,tests=0,bad=0,above=0,longc=0,bounds=0;
    for(long x=5;x<=401;x+=2) for(long z=1;z<x;z+=2){ if(3*z<2*x-1) continue; long q=3*x+1; var st=new List<long>{z}; long v=z; bool ok=false;
      for(int i=0;i<300;i++){ v=(v&1)==1?(3*v+1)/2:v/2; st.Add(v); if(v==q){ok=true;break;} if(v<x) break; }
      if(!ok) continue; paths++;
      var odd=new List<int>(); for(int i=0;i<st.Count-1;i++) if((st[i]&1)==1) odd.Add(i); var ends=new List<int>(odd); ends.Add(st.Count-1);
      for(int a=1;a<odd.Count;a++) for(int b=a+1;b<ends.Count;b++){ int i0=odd[a], i1=ends[b]; long s=st[i0], t=st[i1]; int m=i1-i0, h=b-a; if(h<2) continue;
        BigInteger Gn=P(2,m)*t, Gd=P(3,h)*s;
        // exact affine bounds
        int e=0; long w=3*s+1; while((w&1)==0){w/=2;e++;} int j=1; while(!(((P(2,j)*t)%3)==1 && P(2,j)*t>=q)) j++;
        BigInteger C=Gn-Gd, cmin=P(3,h-1)+P(2,e)*(P(3,h-1)-P(2,h-1)), B=P(3,h)-P(2,h)-P(3,h-1)-2*P(3,h-2);
        bounds++; if(C<cmin || C*P(2,j+h-1)>(P(3,h-1)+P(2,e)*P(3,h-2))*P(2,j+h-1)+P(2,m)*B || m<e+h-2+j) bad++;
        BigInteger pn=1,pd=1; for(int K=3;K<=9;K++){ BigInteger n,d; L(s,t,x,K,out n,out d); tests++; if(Gn*d<n*Gd) bad++; if(n*pd<pn*d) bad++; pn=n; pd=d; if(n*3*s>(3*s+1)*d) above++; if(h>=K) longc++; if(n*3*s<(3*s+1)*d) bad++; }
      }
    }
    BigInteger en,ed; L(3077,433,81,8,out en,out ed); var g=BigInteger.GreatestCommonDivisor(en,ed);
    return "normalized successes "+paths+", bridges "+bounds+", bridge/horizon tests "+tests+", failures "+bad+", above first factor "+above+", long cases "+longc+"; L(3077,433;8)="+(en/g)+"/"+(ed/g);
  }
}
