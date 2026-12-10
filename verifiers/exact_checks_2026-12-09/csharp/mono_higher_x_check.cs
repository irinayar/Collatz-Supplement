// 2026-12-03 (Claude): second check of extended monotonicity data: failures at endpoints x>=3 for k=27,28.
using System; using System.Collections.Generic;
public static class HigherX {
  struct Key : IEquatable<Key> { public long x; public int r; public Key(long x,int r){this.x=x;this.r=r;} public bool Equals(Key o){ return x==o.x&&r==o.r; } public override int GetHashCode(){ return unchecked((int)(x*1000003L)^(int)(x>>32)^(r*7919)); } }
  public static string Run(int k,long M){
    var H=new Dictionary<Key,int>(1<<21);
    for(long m=1;m<=M;m++){ long y=m; int e=0,o=0; int guard=0; while(e<=k){ if(e==k && y>=3){ var key=new Key(y,o); if(!H.ContainsKey(key)) H.Add(key,(int)m); } if((y&1)==1){ if(y>(long.MaxValue-1)/3) return "overflow"; y=(3*y+1)/2; o++; } else { y/=2; e++; } if(++guard>6000) break; } }
    var ends=new HashSet<long>(); long comp=0, fail=0;
    foreach(var kv in H){ ends.Add(kv.Key.x); int next; if(H.TryGetValue(new Key(kv.Key.x,kv.Key.r+1),out next)){ comp++; if(next>=kv.Value) fail++; } }
    return "k="+k+" origins<="+M+": endpoints x>=3 "+ends.Count+", keys "+H.Count+", comparisons "+comp+", failures "+fail; }
}
