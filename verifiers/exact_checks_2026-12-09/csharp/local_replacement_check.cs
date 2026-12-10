// minimum origins H_k(x,r) by the inverse tree; test the local replacement classes
using System; using System.Collections.Generic; using System.Linq;
class P{ static void Main(){ long pairs=0, hit=0, bad=0, early=0; var cls=new HashSet<long>{21,42,45,69,84,85,90,93};
 for(long x=1;x<=600;x++){ var best=new Dictionary<(int,int),long>();
  void Rec(long z,int k,int r){ var key=(k,r); if(!best.TryGetValue(key,out var v)||z<v) best[key]=z; if(k<11) Rec(2*z,k+1,r); if(z%3==2 && r<14) Rec((2*z-1)/3,k,r+1); }
  Rec(x,0,0);
  foreach(var kv in best){ var (k,r)=kv.Key; if(!best.TryGetValue((k,r+1),out var next)) continue; long m=kv.Value; pairs++; if(m%6==4 || m%24==0 || cls.Contains(m%96)){ hit++; if(next>=m) bad++; } } }
 Console.WriteLine($"endpoints 1..600, k<=11, r<=14: feasible adjacent pairs {pairs}, with m in the excluded classes {hit}, failures {bad}"); } }
