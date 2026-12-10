// 2026-12-03 (Claude): check of the contraction-block charge, of the two defect decoders, and of the example z=63.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class NineBlocks {
  static int V2(long v){ int k=0; while(v>0 && (v&1)==0){ v>>=1; k++; } return k; }
  static int V2B(BigInteger v){ v=BigInteger.Abs(v); int k=0; while(v>0 && v.IsEven){ v>>=1; k++; } return k; }
  static BigInteger T(int e,int clock,int b,int i){ return (BigInteger.Pow(2,e)-4)*(BigInteger.One<<clock)*BigInteger.Pow(3,b-i); }
  // signed whole-word decoder: recover the b exponents from D
  static int[] Signed(BigInteger D,int b){
    var e=new int[b]; int i=1, p=0;
    while(i<=b){
      if(D.IsZero){ while(i<=b){ e[i-1]=2; i++; } break; }
      int d=V2B(D)-p; if(d<1) return null; int k=(d%2==1)?(d-1)/2:(d-2)/2; int l=i+k; if(l>b) return null;
      for(int j=i;j<l;j++) e[j-1]=2;
      int t=p+2*k; BigInteger C=BigInteger.Pow(3,b-l); BigInteger N=D/(BigInteger.One<<t)+4*C; if(N.IsZero) return null;
      int el=V2B(N); if(el<1) return null; if(d%2==1 ? el!=1 : el<3) return null;
      e[l-1]=el; D-=T(el,t,b,l); p=t+el; i=l+1; }
    return D.IsZero? e : null; }
  public static string Run(){
    var sb=new StringBuilder(); long paths=0,blocks=0,interiors=0,positive=0,bad=0; var rnd=new Random(5);
    for(int x=5;x<=2001;x+=2){ long q=3*x+1; for(long z=(2*x-1+2)/3; z<x; z++){ if((z&1)==0) continue;
        var n=new List<long>{z}; var e=new List<int>(); long c=z; bool ok=false, fail=false; var seen=new HashSet<long>{z};
        while(!ok && !fail && e.Count<400){ long y=3*c+1; int k=0; while(true){ y>>=1; k++; if(y<x){ fail=true; break; } if(!seen.Add(y)){ fail=true; break; } if(y==q){ ok=true; break; } if((y&1)==1) break; } if(!fail){ c=y; e.Add(k); n.Add(y); } }
        if(!ok) continue; paths++; int b=e.Count; var P=new int[b+1]; for(int i=1;i<=b;i++) P[i]=P[i-1]+e[i-1]; int m=P[b];
        BigInteger b3=BigInteger.Pow(3,b);
        Func<int,BigInteger> A=i=>(BigInteger.One<<P[i])*(n[i]+1)*BigInteger.Pow(3,b-i);   // 3^b A_i
        Func<int,BigInteger> g=i=>(BigInteger.One<<P[i])*BigInteger.Pow(3,b-i);            // 3^b g_i
        for(int a=1;a<=b;){ if(e[a-1]<2){ a++; continue; } int u=a; while(u<b && e[u]>=2) u++; blocks++;
          BigInteger du=A(u)-A(u-1), L=A(u-1)-A(a-1), W=g(u-1)-g(a-1);
          if(!(W<=L && L<=2*W && 2*W<=3*du)) bad++; if(e[u-1]>=3 && !(2*W<=du)) bad++;
          if(u<b && V2(n[u]+1)<2) bad++;
          if(BigInteger.Pow(4,u-a)*(n[u-1]-1)>BigInteger.Pow(3,u-a)*(n[a-1]-1)) bad++;
          if(u>a){ interiors++; BigInteger D=0; for(int i=a;i<u;i++) D+=T(e[i-1],P[i-1],b,i); if(D!=2*W-L) bad++;
            if(D>0){ positive++; int t=a; while(e[t-1]==2) t++; if(t!=a+(V2B(D)-P[a-1]-2)/2 || (V2B(D)-P[a-1]-2)%2!=0) bad++; } }
          a=u+1; }
        // signed whole-word identity, sign and decoder on the actual path
        BigInteger S=0; for(int i=1;i<=b;i++) S+=T(e[i-1],P[i-1],b,i);
        if(S!=b3*(z-1)-(BigInteger.One<<m)*(q-1) || S>=0) bad++;
        var back=Signed(S,b); if(back==null) bad++; else for(int i=0;i<b;i++) if(back[i]!=e[i]) { bad++; break; }
      } }
    sb.AppendLine("normalized successes "+paths+", contraction blocks "+blocks+" (nonempty interiors "+interiors+", positive defect "+positive+"), failures "+bad);
    // formal words: signed decoder inverts D; joint decoder recovers selected exponents on intervals
    long words=0,wbad=0,jbad=0,jumps=0;
    for(int b=1;b<=6;b++){ int total=1; for(int i=0;i<b;i++) total*=5; for(int code=0;code<total;code++){ int c=code; var e=new int[b]; for(int i=0;i<b;i++){ e[i]=1+c%5; c/=5; } words++;
          BigInteger D=0; int p=0; for(int i=1;i<=b;i++){ D+=T(e[i-1],p,b,i); p+=e[i-1]; } var back=Signed(D,b); if(back==null) wbad++; else for(int i=0;i<b;i++) if(back[i]!=e[i]){ wbad++; break; }
          // joint decoder on all maximal runs of exponents >= 2
          var P=new int[b+1]; for(int i=1;i<=b;i++) P[i]=P[i-1]+e[i-1];
          var iv=new List<int[]>(); for(int a=1;a<=b;){ if(e[a-1]<2){a++;continue;} int u=a; while(u<b && e[u]>=2) u++; iv.Add(new[]{a,u}); a=u+1; }
          BigInteger DJ=0; foreach(var I in iv) for(int i=I[0];i<=I[1];i++) DJ+=T(e[i-1],P[i-1],b,i);
          foreach(var I in iv){ int i=I[0], u=I[1], clock=P[I[0]-1];
            while(i<=u){ int t=DJ.IsZero? int.MaxValue : V2B(DJ)-2;
              if(DJ.IsZero || t>=P[u]){ while(i<=u){ if(e[i-1]!=2) jbad++; clock+=2; i++; } break; }
              if(t<clock || (t-clock)%2!=0){ jbad++; break; } int l=i+(t-clock)/2; if(l>u){ jbad++; break; }
              for(int j=i;j<l;j++) if(e[j-1]!=2) jbad++;
              BigInteger C=BigInteger.Pow(3,b-l), N=DJ/(BigInteger.One<<t)+4*C; int el=V2B(N); jumps++; if(el!=e[l-1] || el<3 || ((N>>el)-C)%4!=0){ jbad++; break; }
              DJ-=T(el,t,b,l); clock=t+el; i=l+1; }
            if(clock!=P[u]) jbad++; }
          if(!DJ.IsZero) jbad++; } }
    sb.AppendLine("formal words b<=6, e<=5: "+words+", signed decoder failures "+wbad+", joint decoder jumps "+jumps+", failures "+jbad);
    // example z=63, x=81
    { long z=63,q=244; long y=z; var n=new List<long>{z}; var e=new List<int>(); while(y!=q){ long v=3*y+1; int k=0; while(true){ v>>=1; k++; if(v==q || (v&1)==1) break; } y=v; e.Add(k); n.Add(v); }
      int b=e.Count, m=0, r=0, Q=0, sum=0, ends=0; foreach(var k in e){ m+=k; if(k==1) r++; } for(int i=1;i<b;i++) if(e[i-1]>=2){ int h=V2(n[i]+1); sum+=h; Q+=h-1; if(h>=2) ends++; }
      sb.AppendLine("z=63: h0="+V2(z+1)+" b="+b+" m="+m+" r="+r+" Q="+Q+" sum of h_i="+sum+" ends with h_i>=2: "+ends); }
    // formal exceptional example
    { int[] e={2,1,7,1,1}; int b=5; var P=new int[b+1]; for(int i=1;i<=b;i++) P[i]=P[i-1]+e[i-1]; BigInteger C1=(BigInteger.Pow(2,e[0])-2)*(BigInteger.One<<P[0])*BigInteger.Pow(3,b-1), C3=(BigInteger.Pow(2,e[2])-2)*(BigInteger.One<<P[2])*BigInteger.Pow(3,b-3); BigInteger D=C1+C3; int v=0; var t=D; while(t%3==0){ t/=3; v++; }
      sb.AppendLine("formal example: C1="+C1+" C3="+C3+" D="+D+" v3="+v+" cofactor="+t); }
    return sb.ToString(); }
}
