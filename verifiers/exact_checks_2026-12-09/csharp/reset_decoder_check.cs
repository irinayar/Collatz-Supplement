// 2026-12-03 (Claude): second reading of the reset numerator decoder.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Decoder {
  static int V2(long v){ int k=0; while(v>0 && (v&1)==0){ v>>=1; k++; } return k; }
  static int V2(BigInteger v){ int k=0; while(v>0 && v.IsEven){ v>>=1; k++; } return k; }
  public static string Run(){
    var sb=new StringBuilder(); long paths=0,subsets=0,terms=0,bad=0; var rnd=new Random(7);
    for(int x=5;x<=2001;x+=2){ long q=3*x+1; for(long z=(2*x-1+2)/3; z<x; z++){ if((z&1)==0) continue;
        var n=new List<long>{z}; var e=new List<int>(); long c=z; bool ok=false, fail=false; var seen=new HashSet<long>{z};
        while(!ok && !fail && e.Count<400){ long y=3*c+1; int k=0; while(true){ y>>=1; k++; if(y<x){ fail=true; break; } if(!seen.Add(y)){ fail=true; break; } if(y==q){ ok=true; break; } if((y&1)==1) break; } if(!fail){ c=y; e.Add(k); n.Add(y); } }
        if(!ok) continue; paths++; int b=e.Count; var P=new int[b+1]; for(int i=1;i<=b;i++) P[i]=P[i-1]+e[i-1]; int m=P[b];
        for(int R=2;R<=8;R++){ var high=new List<int>(); for(int i=1;i<b;i++) if(e[i-1]>=2 && V2(n[i]+1)>=R) high.Add(i); if(high.Count==0) continue;
          for(int trial=0;trial<12;trial++){ var J=new List<int>(); foreach(var i in high) if(trial==0 || rnd.Next(2)==0) J.Add(i); if(J.Count==0) continue; subsets++;
            BigInteger D=0; foreach(var i in J) D+=(BigInteger.Pow(2,e[i-1])-2)*(BigInteger.One<<P[i-1])*BigInteger.Pow(3,b-i);
            foreach(var t in J){ terms++; int p=V2(D)-1; if(p!=P[t-1]){ bad++; break; } var C=BigInteger.Pow(3,b-t); var N=(D>>p)+2*C; int et=V2(N); if(et!=e[t-1]) bad++;
              if((((N>>et)-C)%(BigInteger.One<<R))!=0) bad++; if(b-t<R || m<p+et+Math.Max(R,b-t)) bad++; if(((3*n[t-1]+1+(1L<<et))%(1L<<(et+R)))!=0) bad++;
              D-=(BigInteger.Pow(2,et)-2)*(BigInteger.One<<p)*C; if(D<0 || (D>0 && V2(D)<p+et+R)) bad++; }
            if(D!=0) bad++; } } } }
    sb.AppendLine("normalized successes "+paths+", subsets "+subsets+", decoded terms "+terms+", failures "+bad);
    // density formula by counting residues
    int dbad=0; for(int R=2;R<=5;R++) for(int E=2;E<=7;E++){ int mod=1<<(E+R); var seen=new bool[mod]; long C=27; for(int et=2;et<=E;et++){ long step=1L<<(et+R); long start=(((1L<<et)-2)*C)%step; for(long v=start;v<mod;v+=step){ if(seen[v]) dbad++; seen[v]=true; } } int cnt=0; foreach(var v in seen) if(v) cnt++; double want=Math.Pow(2,-R-1)*(1-Math.Pow(2,1-E)); if(Math.Abs((double)cnt/mod-want)>1e-12) dbad++; }
    sb.AppendLine("residue disjointness and density formula: failures "+dbad);
    // example
    { long z=63,q=244; var n=new List<long>{z}; var e=new List<int>(); long c=z; while(c!=q){ long y=3*c+1; int k=0; while(true){ y>>=1; k++; if(y==q||(y&1)==1) break; } c=y; e.Add(k); n.Add(y); }
      int b=e.Count; var P=new int[b+1]; for(int i=1;i<=b;i++) P[i]=P[i-1]+e[i-1]; BigInteger D=0; int t=-1; for(int i=1;i<b;i++) if(e[i-1]>=2 && V2(n[i]+1)>=3){ if(t<0) t=i; D+=(BigInteger.Pow(2,e[i-1])-2)*(BigInteger.One<<P[i-1])*BigInteger.Pow(3,b-i); }
      sb.AppendLine("example: b="+b+" m="+P[b]+" R=3: t="+t+" p="+P[t-1]+" e="+e[t-1]+" n_t="+n[t]+" D="+D); }
    return sb.ToString(); }
}
