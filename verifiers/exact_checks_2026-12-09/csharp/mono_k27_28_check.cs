// 2026-12-02 (Claude): independent check of the partial data for budgets k=20..28 at endpoints 1 and 2,
// and of the named first-descent witnesses of the two large searches.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Mono {
  public static string Run(){
    var sb=new StringBuilder(); const int M=1000000; const int K=30;
    // H[k][x][r] = least origin reaching x (1 or 2) with exactly k even and r odd shortcut inputs
    var H=new Dictionary<int,long>();
    for(long m=1;m<=M;m++){ long x=m; int even=0,odd=0; while(even<=K){ if(x==1||x==2){ int key=(even*3+(int)x)*100000+odd; if(!H.ContainsKey(key)) H[key]=m; } if((x&1)==1){ x=(3*x+1)/2; odd++; } else { x/=2; even++; } } }
    for(int k=20;k<=28;k++){ int keys=0,comp=0; var fails=new List<string>();
      foreach(int x in new[]{1,2}){ var rs=new SortedList<int,long>(); foreach(var kv in H){ int hi=kv.Key/100000; if(hi==k*3+x) rs.Add(kv.Key%100000,kv.Value); } keys+=rs.Count;
        for(int i=0;i+1<rs.Count;i++){ if(rs.Keys[i+1]!=rs.Keys[i]+1) fails.Add("gap at r="+rs.Keys[i]); comp++; if(rs.Values[i+1]>=rs.Values[i]) fails.Add("("+x+","+rs.Keys[i]+";"+rs.Values[i]+","+rs.Values[i+1]+")"); } }
      sb.AppendLine("k="+k+": keys "+keys+", comparisons "+comp+", failures "+fails.Count+": "+string.Join(" ",fails)); }
    // named witnesses: first strict descent, shortcut and ordinary steps
    var w=new[]{ new BigInteger[]{68,1}, new BigInteger[]{68,7365299839}, new BigInteger[]{68,13658232575}, new BigInteger[]{71,3036137813223}, new BigInteger[]{71,3325684324559} };
    foreach(var p in w){ var n=BigInteger.Pow(2,(int)p[0])+p[1]; var x=n; int s=0,o=0; while(x>=n && s<100000){ if(x.IsEven){ x>>=1; o+=1; } else { x=(3*x+1)>>1; o+=2; } s++; } sb.AppendLine("2^"+p[0]+"+"+p[1]+": shortcut "+s+", ordinary "+o); }
    var a=BigInteger.Pow(2,68)+1; sb.AppendLine("interval A1: "+a+" .. "+(a+2*BigInteger.Parse("29999999999")));
    return sb.ToString(); }
}
