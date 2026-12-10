// 2026-12-03 (Claude): check of the run decomposition and of the two-sided restrictions on high resets.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class NineResets {
  static int V2(long v){ int k=0; while(v>0 && (v&1)==0){ v>>=1; k++; } return k; }
  static int V2B(BigInteger v){ int k=0; while(v>0 && v.IsEven){ v>>=1; k++; } return k; }
  static int V3(BigInteger v){ int k=0; while(v>0 && v%3==0){ v/=3; k++; } return k; }
  public static string Run(){
    var sb=new StringBuilder(); long paths=0,pieces=0,runbad=0,subsets=0,regular=0,exceptional=0,pairs=0,single=0,bad=0,unique=0; var rnd=new Random(11);
    for(int x=5;x<=2001;x+=2){ long q=3*x+1; for(long z=(2*x-1+2)/3; z<x; z++){ if((z&1)==0) continue;
        var n=new List<long>{z}; var e=new List<int>(); long c=z; bool ok=false, fail=false; var seen=new HashSet<long>{z};
        while(!ok && !fail && e.Count<400){ long y=3*c+1; int k=0; while(true){ y>>=1; k++; if(y<x){ fail=true; break; } if(!seen.Add(y)){ fail=true; break; } if(y==q){ ok=true; break; } if((y&1)==1) break; } if(!fail){ c=y; e.Add(k); n.Add(y); } }
        if(!ok) continue; paths++; int b=e.Count; pieces+=b; var P=new int[b+1]; for(int i=1;i<=b;i++) P[i]=P[i-1]+e[i-1]; int m=P[b];
        // run decomposition
        int h0=V2(z+1), sum=h0, Q=0, r=0; for(int i=1;i<=b;i++){ if(e[i-1]==1) r++; if(i<b && e[i-1]>=2){ sum+=V2(n[i]+1); Q+=V2(n[i]+1)-1; } }
        if(sum!=b || r!=h0-1+Q || !(b<4*r) || !(m<2*b) || e[b-1]%2!=0) runbad++;
        var C=new BigInteger[b+1]; BigInteger N=0; for(int i=1;i<=b;i++){ C[i]=(BigInteger.Pow(2,e[i-1])-2)*(BigInteger.One<<P[i-1])*BigInteger.Pow(3,b-i); N+=C[i]; }
        if(N!=(BigInteger.One<<m)*(q+1)-BigInteger.Pow(3,b)*(z+1)) bad++;
        int E=m-b;
        for(int R=2;R<=8;R++){ var high=new List<int>(); for(int i=1;i<b;i++) if(e[i-1]>=2 && V2(n[i]+1)>=R) high.Add(i); if(high.Count==0) continue;
          for(int trial=0;trial<16;trial++){ var J=new List<int>(); foreach(var i in high) if(trial==0 || rnd.Next(2)==0) J.Add(i); if(J.Count==0) continue; subsets++;
            for(int a=1;a<J.Count;a++) if(J[a]-J[a-1]<R) bad++;
            BigInteger D=0; foreach(var i in J) D+=C[i];
            int t=J[0], u=J[J.Count-1], eu=e[u-1], p=P[u-1]; if(b-u<R) bad++;
            int s=V3(BigInteger.Pow(2,eu)-2); int want= (eu%2==0)?0:1+V3((eu-1)/2); if(s!=want) bad++;
            if(!(p>=u-1 && p<=m-eu-(b-u))) bad++;
            if(s<R){ regular++; int v=V3(D); if(v!=b-u+s) bad++; BigInteger mod=BigInteger.Pow(3,R-s);
              BigInteger lhs=BigInteger.ModPow(2,p,mod)*(((BigInteger.Pow(2,eu)-2)/BigInteger.Pow(3,s))%mod)%mod; if(lhs!=(D/BigInteger.Pow(3,v))%mod) bad++; }
            else { exceptional++; if(V3(D)<b-u+R) bad++; }
            if(E>=1 && 4*BigInteger.Pow(3,R-2)>(BigInteger)E*E){ if(!(s<R && 2*BigInteger.Pow(3,R-s-1)>E)) bad++; }
            BigInteger cap=(BigInteger.One<<m)*(q+1)*(20*R+139)/(BigInteger.One<<R); if(D>cap) bad++;
            if(t<u){ pairs++; BigInteger A=BigInteger.One<<(P[t]+R), B=BigInteger.Pow(3,b-u+R);
              if((D-C[t])%A!=0 || (D-C[u])%B!=0) bad++;
              BigInteger L0=C[t]+C[u], U0=BigInteger.Min(N,cap); if(!(D>=L0 && D<=U0)) bad++;
              if(U0-L0<A*B) unique++; }
            else { single++; if(D!=C[t]) bad++; } } } } }
    sb.AppendLine("normalized successes "+paths+", pieces "+pieces+", run-decomposition failures "+runbad);
    sb.AppendLine("sets "+subsets+" (regular last term "+regular+", exceptional "+exceptional+"; with two boundaries "+pairs+", singletons "+single+", intervals narrower than the modulus "+unique+"), failures "+bad);
    // exceptional exponents: s=v3(2^e-2) formula for e<=600
    int sbad=0; for(int e1=2;e1<=600;e1++){ int s=V3(BigInteger.Pow(2,e1)-2); int want=(e1%2==0)?0:1+V3((e1-1)/2); if(s!=want) sbad++; }
    sb.AppendLine("valuation formula e<=600 failures "+sbad);
    return sb.ToString(); }
}
