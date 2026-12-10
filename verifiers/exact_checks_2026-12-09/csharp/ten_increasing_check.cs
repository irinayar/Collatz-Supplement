using System; using System.Collections.Generic; using System.Text;
public static class Inc {
  public static string Run(long limit){
    // longest chain of hits (in time order) with increasing floors, over odd sources up to limit
    int best=0; long bz=0; var firstTime=new int[12]; long violations=0, pairsChecked=0;
    var seen=new HashSet<long>(); var hx=new List<long>(); var ht=new List<int>(); var ev=new List<int>();
    for(long z=3;z<=limit;z+=2){ long n=z, mn=long.MaxValue, top=(3*z+1)/2; seen.Clear(); hx.Clear(); ht.Clear(); ev.Clear(); int s=0, evens=0;
      while(true){ s++; if((n&1)==0) evens++; n=(n&1)==0? n/2 : (3*n+1)/2; if(n<mn) mn=n; if(mn<z+2) break; bool f=seen.Add(n);
        if((n&1)==0 && n%3==1 && f){ long x=(n-1)/3; if((x&1)==1 && x>z && x<=top && mn>=x){ hx.Add(x); ht.Add(s); ev.Add(evens); } } }
      if(hx.Count<2) continue;
      var len=new int[hx.Count]; for(int i=0;i<hx.Count;i++){ len[i]=1; for(int j=0;j<i;j++) if(hx[j]<hx[i] && len[j]+1>len[i]) len[i]=len[j]+1; if(len[i]>best){best=len[i];bz=z;} if(len[i]<12 && (firstTime[len[i]]==0||ht[i]<firstTime[len[i]])) firstTime[len[i]]=ht[i]; }
      for(int i=0;i+2<hx.Count;i++){ if(hx[i]<hx[i+1] && hx[i+1]<hx[i+2]){ pairsChecked++; if(ev[i+1]-ev[i]==2 && ev[i+2]-ev[i+1]==2) violations++; } }
    }
    var sb=new StringBuilder("up to "+limit+": longest increasing chain "+best+" (z="+bz+"); earliest steps:"); for(int k=2;k<12;k++) if(firstTime[k]>0) sb.Append(" "+k+"@"+firstTime[k]); sb.AppendLine("; consecutive increasing triples "+pairsChecked+", with two two-even pieces "+violations);
    return sb.ToString(); }
}

