using System; using System.Collections.Generic; using System.Text;
public static class Comp {
  static long x,q,qo; static int qv;
  static long P(long v){ long w=(3*v+1)/2; while(w!=q && (w&1)==0) w/=2; return w; }
  static long KeyL(long v){ long a=P(v); return a==q? -1 : P(a); }   // -1 = (1,q), else (2,t)
  static long Succ(long k){ if(k==-1) return long.MinValue; return k==q? -1 : P(k); }
  static IEnumerable<long> Fan(long t){ if(t%3==0) yield break; int emax=(t!=q && t==qo)? qv : 50; long m=1; for(int e=1;e<=emax;e++){ m*=2; if(m>(long.MaxValue/4)/t) yield break; long y=m*t; if(y%3!=1 || y%9==1) continue; long v=(y-1)/3; if((v&1)==1 && v%3!=0) yield return v; } }
  static bool Ret(long n,long F){ if((n&1)==0||n%3==0) return false; if(n%24==5 && n>=4*F+1) return false; if(n%96==85 && n>=16*F+5) return false; if(n>=16*F+5 && (n%48==35||n%192==13)) return false; return true; }
  static Dictionary<long,long> Build(long F,long L){ var K=new Dictionary<long,long>(); for(long n=F;n<L;n++) if(Ret(n,F)){ long k=KeyL(n); if(!K.ContainsKey(k)) K[k]=n; } return K; }
  // component id: root key or minimal key of cycle
  static void Components(Dictionary<long,long> K, out Dictionary<long,long> comp, out HashSet<long> cyclic){
    comp=new Dictionary<long,long>(); cyclic=new HashSet<long>();
    foreach(var s in K.Keys){ if(comp.ContainsKey(s)) continue; var path=new List<long>(); var on=new Dictionary<long,int>(); long c=s, id;
      while(true){ if(comp.ContainsKey(c)){ id=comp[c]; break; } if(on.ContainsKey(c)){ id=long.MaxValue; for(int i=on[c];i<path.Count;i++) id=Math.Min(id,path[i]); cyclic.Add(id); break; } on[c]=path.Count; path.Add(c); long n=Succ(c); if(n==long.MinValue || !K.ContainsKey(n)){ id=c; break; } c=n; }
      foreach(var p in path) comp[p]=id; } }
  public static string Run(){
    var sb=new StringBuilder();
    // example z=63, F=1000, L=16000
    x=81; q=244; qo=61; qv=2;
    { var K=Build(1000,16000); Dictionary<long,long> comp; HashSet<long> cyc; Components(K,out comp,out cyc);
      var size=new Dictionary<long,int>(); foreach(var v in comp.Values){ if(!size.ContainsKey(v)) size[v]=0; size[v]++; }
      int nontriv=0,cycKeys=0; foreach(var kv in size){ if(kv.Value>1) nontriv++; if(cyc.Contains(kv.Key)) cycKeys+=kv.Value; }
      sb.AppendLine("z=63: keys "+K.Count+", components "+size.Count+", nontrivial "+nontriv+", cyclic components "+cyc.Count+", keys in them "+cycKeys); }
    long paths=0,wins=0,highs=0,bad=0;
    for(x=5;x<=2001;x+=2){ for(long z=1;z<x;z+=2){ if(3*z<2*x-1) continue; q=3*x+1; qo=q; qv=0; while((qo&1)==0){qo/=2;qv++;}
      var odd=new List<long>(); long v=z; bool ok=false; for(int i=0;i<400&&!ok;i++){ if((v&1)==1){ odd.Add(v); v=(3*v+1)/2; } else v/=2; if(v==q) ok=true; else if(v<x) break; }
      if(!ok) continue; paths++;
      var Fs=new SortedSet<long>(); foreach(var o in odd) if(o>q) Fs.Add(o);
      int c=0; foreach(var F in Fs){ if(F>6000) break; if(++c>3) break; wins++; var K=Build(F,4*F); Dictionary<long,long> comp; HashSet<long> cyc; Components(K,out comp,out cyc);
        var perComp=new Dictionary<long,List<int>>();
        for(int i=0;i<odd.Count;i++){ long k=KeyL(odd[i]); if(K.ContainsKey(k)){ long id=comp[k]; if(cyc.Contains(id)) bad++; if(!perComp.ContainsKey(id)) perComp[id]=new List<int>(); perComp[id].Add(i); } }
        foreach(var kv in perComp){ var idx=kv.Value; // one chain: walking successors from the first reaches all later ones
          long k=KeyL(odd[idx[0]]); int pos=idx[0], m=1; while(m<idx.Count){ long n=Succ(k); if(n==long.MinValue||!K.ContainsKey(n)){ bad++; break; } k=n; pos++; if(pos==idx[m]) m++; if(pos>odd.Count) { bad++; break; } }
          // suffix from the earliest high input: inputs from the third on are endpoints of earlier keys
          int h=-1; foreach(var i in idx) if(odd[i]>=F){ h=i; break; } if(h<0) continue; highs++;
          long a=KeyL(odd[h]); var keys=new List<long>{a}; while(true){ long n=Succ(keys[keys.Count-1]); if(n==long.MinValue||!K.ContainsKey(n)||keys.Count>odd.Count) break; keys.Add(n); }
          foreach(var i in idx) if(odd[i]>=F && (i<h || i-h>=keys.Count)) bad++;
          for(int j=2;j<keys.Count && h+j<odd.Count;j++) if(odd[h+j]!=keys[j-2]) bad++; }
      } } }
    sb.AppendLine("successes "+paths+", windows "+wins+", components with a high input "+highs+", failures "+bad);
    return sb.ToString(); }
}
