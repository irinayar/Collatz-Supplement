using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public struct R { public BigInteger n,d; public R(BigInteger a,BigInteger b){ var g=BigInteger.GreatestCommonDivisor(a,b); if(g.IsZero) g=1; n=a/g; d=b/g; if(d<0){n=-n;d=-d;} }
 public static R operator*(R a,R b){return new R(a.n*b.n,a.d*b.d);} public static R operator+(R a,R b){return new R(a.n*b.d+b.n*a.d,a.d*b.d);} public static R operator-(R a,R b){return new R(a.n*b.d-b.n*a.d,a.d*b.d);} public static R operator/(R a,R b){return new R(a.n*b.d,a.d*b.n);}
 public static bool Lt(R a,R b){return a.n*b.d<b.n*a.d;} public override string ToString(){return n+"/"+d;} }
public static class Conc {
  static R F(BigInteger a){ return new R(3*a+1,3*a); }
  static R G(long y,int e,int h){ BigInteger p3=BigInteger.Pow(3,h-1), p2=BigInteger.Pow(2,h-1); return new R(1,1)+ new R(p3+BigInteger.Pow(2,e)*(p3-p2), p3*3*y); }
  static R Rp(int k){ return new R(BigInteger.Pow(2,k),BigInteger.Pow(3,k)); }
  public static string Run(){
    var sb=new StringBuilder(); long paths=0,wins=0,runs=0,bad=0,cut=0;
    var one=new R(1,1);
    for(long x=5;x<=2001;x+=2) for(long z=1;z<x;z+=2){ if(3*z<2*x-1) continue; long q=3*x+1; var odd=new List<long>(); var ex=new List<int>(); long v=z; bool ok=false;
      for(int i=0;i<400&&!ok;i++){ if((v&1)==1){ odd.Add(v); long w=3*v+1; int e=0; while((w&1)==0){w/=2;e++;} ex.Add(e); v=(3*v+1)/2; } else v/=2; if(v==q) ok=true; else if(v<x) break; }
      if(!ok) continue; paths++;
      long mx=0; foreach(var a in odd) mx=Math.Max(mx,a);
      var Hs=new SortedSet<long>(); foreach(var a in odd) if(a>q && a>z) Hs.Add(a);
      foreach(var H in Hs){ wins++;
        var rs=new List<int[]>(); for(int i=0;i<odd.Count;){ if(odd[i]>=H){ int j=i; while(j<odd.Count&&odd[j]>=H) j++; rs.Add(new int[]{i,j-i}); i=j; } else i++; }
        R GH=one, P0=one; R a=new R(0,1); bool first=true; int N=0, sumd=0;
        foreach(var r in rs){ int i0=r[0],h=r[1]; long y=odd[i0]; int e=ex[i0]; R Gi=one; for(int k=0;k<h;k++) Gi=Gi*F(odd[i0+k]); runs++;
          if(R.Lt(Gi,G(y,e,h))) bad++;
          int d=(h>=2)?2:1; // lower count 2 only when the first complete piece stays high
          R gd=G(y,e,d); R ai=new R(BigInteger.Pow(2,e)*BigInteger.Pow(2,d-1), BigInteger.Pow(3,d-1)*3*y)/gd;
          if((G(y,e,d+3)/gd - (one+ai*(one-Rp(3)))).n!=0) bad++;
          GH=GH*Gi; P0=P0*gd; if(first||R.Lt(ai,a)){a=ai;first=false;} N+=h-d; sumd+=d; }
        R Phi=P0*(one+a*(one-Rp(N))); if(R.Lt(GH,Phi)) bad++;
        // brute minimum over allocations for small cases
        if(rs.Count==2 && N<=12){ R best=new R(0,1); bool f2=true; for(int k=0;k<=N;k++){ R p=one; int[] ks={k,N-k}; for(int t=0;t<2;t++){ var r=rs[t]; long y=odd[r[0]]; int d=r[1]>=2?2:1; p=p*G(y,ex[r[0]],d+ks[t]); } if(f2||R.Lt(p,best)){best=p;f2=false;} } if(R.Lt(best,Phi)) bad++; }
        // cutoff with a retrospective cap
        R U=GH+new R(1,1000000000); R delta=U/P0-one; if(R.Lt(delta,a)){ int k=1; while(R.Lt(one-delta/a,Rp(k))) k++; cut++; if(!(N<k)) bad++; }
      }
    }
    sb.AppendLine("successes "+paths+", high windows "+wins+", high runs "+runs+", retrospective cutoffs "+cut+", failures "+bad);
    // worked example
    { long[] A={1079,1619,2429}, B={1367,2051,3077}; R GH=one; foreach(var t in A) GH=GH*F(t); foreach(var t in B) GH=GH*F(t);
      R g1=G(1079,1,2), g2=G(1367,1,2), P0=g1*g2; R a1=new R(2*2,3*3*1079)/g1, a2=new R(2*2,3*3*1367)/g2; R a=R.Lt(a1,a2)?a1:a2;
      R U=GH+new R(1,1000000); R p3=P0*(one+a*(one-Rp(3))), p4=P0*(one+a*(one-Rp(4)));
      sb.AppendLine("G_H="+GH+" P0="+P0+" limit="+(P0*(one+a))+" Phi3="+p3+" Phi4="+p4+" Phi3<U<=Phi4: "+(R.Lt(p3,U)&&!R.Lt(p4,U))); }
    return sb.ToString(); }
}
