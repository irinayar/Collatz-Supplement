// 2026-12-02 (Claude): permanent failures of monotonicity at endpoints 1 and 2.
// mu(x,d) = least origin whose visits to x have (odd - even) = d; eps = even count at its first visit.
using System; using System.Collections.Generic; using System.Text;
public static class Perm2 {
  public static string Run(long M){
    var sb=new StringBuilder();
    for(int x=1;x<=2;x++){
      var mu=new SortedDictionary<int,long>(); var eps=new Dictionary<int,int>();
      for(long m=1;m<=M;m++){ long y=m; int e=0,o=0; while(y!=x){ if((y&1)==1){ y=(3*y+1)/2; o++; } else { y/=2; e++; } if(o+e>5000) break; } if(y!=x) continue; int d=o-e; if(!mu.ContainsKey(d)){ mu[d]=m; eps[d]=e; } }
      int dmax=int.MinValue, dmin=int.MaxValue; foreach(var k in mu.Keys){ dmax=Math.Max(dmax,k); dmin=Math.Min(dmin,k); }
      // every offset below an attained one is attained (m -> 2m lowers it by one), so an unfound mu(d+1) exceeds M
      var asc=new List<string>(); var th=new List<int>(); var missing=new List<int>();
      for(int d=dmin; d<dmax; d++){ if(!mu.ContainsKey(d)){ missing.Add(d); continue; } long next; bool found=mu.TryGetValue(d+1,out next); if(!found || next>mu[d]){ int t=Math.Max(eps[d], found?eps[d+1]:0); th.Add(t); asc.Add(d+":"+mu[d]+"<"+(found?next.ToString():">M")+(found?" k>="+t:"")); } }
      sb.AppendLine("endpoint "+x+": offsets "+dmin+".."+dmax+", not found below "+M+": "+missing.Count+"; ascents "+asc.Count);
      sb.AppendLine("  "+string.Join("; ",asc));
    }
    return sb.ToString(); }
  // direct control: failures of H_k(x,r) for one k, from origins up to M
  public static string Direct(int k,long M){ var sb=new StringBuilder("k="+k+":");
    for(int x=1;x<=2;x++){ var H=new SortedDictionary<int,long>(); for(long m=1;m<=M;m++){ long y=m; int e=0,o=0; while(e<=k){ if(y==x && e==k){ if(!H.ContainsKey(o)) H[o]=m; } if((y&1)==1){ y=(3*y+1)/2; o++; } else { y/=2; e++; } if(o+e>6000) break; } }
      int f=0, comp=0; foreach(var r in H.Keys){ long next; if(H.TryGetValue(r+1,out next)){ comp++; if(next>=H[r]) f++; } } sb.Append(" endpoint "+x+": "+f+" failures in "+comp+" comparisons;"); }
    return sb.ToString(); }
}
