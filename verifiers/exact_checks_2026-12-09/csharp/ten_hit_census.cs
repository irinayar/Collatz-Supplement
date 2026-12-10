using System; using System.Collections.Generic; using System.Text;
public static class Census {
  public static string Run(long limit){
    double c=Math.Log(1.5)/Math.Log(9); var earliest=new int[40]; var leastAt=new long[40]; var dist=new long[12]; long pairs=0, steps=0, early=0; int longest=0; long strict=0, twoH2=0, ascending=0;
    var seen=new HashSet<long>(); var hx=new List<long>(); var ht=new List<int>();
    for(long z=3;z<=limit;z+=2){ long n=z, mn=long.MaxValue, top=(3*z+1)/2; seen.Clear(); hx.Clear(); ht.Clear(); int s=0;
      while(true){ s++; n=(n&1)==0? n/2 : (3*n+1)/2; steps++; if(n<mn) mn=n; if(mn<z+2) break; bool first=seen.Add(n);
        if((n&1)==0 && n%3==1 && first){ long x=(n-1)/3; if((x&1)==1 && x>=5 && x>z && x<=top && mn>=x){ hx.Add(x); ht.Add(s); } } }
      if(s>longest) longest=s;
      dist[hx.Count]++; pairs+=hx.Count; int h2=0;
      for(int i=0;i<hx.Count;i++){ int k=i+1; if(earliest[k]==0||ht[i]<earliest[k]){ earliest[k]=ht[i]; leastAt[k]=z; } if(ht[i] < k/c) early++;
        long y=3*hx[i]+1; if((y&3)==0) h2++;
        long d=y-6; bool ok=true; long a=Math.Abs(d); for(int j=1;j<=7;j++){ long N=1L<<(j*j); long r=a%N; long dd=Math.Min(r,N-r); if(!(32*dd<N)){ ok=false; break; } if(32*a<N) break; } if(ok) strict++;
        for(int g=i+1;g<hx.Count;g++) if(hx[i]<hx[g]) ascending++; }
      if(h2>=2) twoH2++;
    }
    var sb=new StringBuilder(); sb.Append("limit "+limit+": counts"); for(int i=0;i<8;i++) sb.Append(" "+dist[i]); sb.AppendLine();
    sb.AppendLine("pairs "+pairs+" steps "+steps+" longest "+longest+" early hits "+early+" strict-1/32 "+strict+" ascending pairs "+ascending+" sources with two 4|y "+twoH2);
    for(int k=1;k<40;k++) if(earliest[k]>0) sb.Append(" k="+k+": earliest "+earliest[k]+" (ceil "+Math.Ceiling(k/c)+", first z "+leastAt[k]+");"); sb.AppendLine();
    return sb.ToString(); }
}
