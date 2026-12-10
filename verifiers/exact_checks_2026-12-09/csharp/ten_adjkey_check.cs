using System; using System.Collections.Generic; using System.Text;
public static class AdjKey {
  static long x,q,qo; static int qv;
  static long P(long v){ long w=(3*v+1)/2; while(w!=q && (w&1)==0) w/=2; return w; }
  static string Key(long v){ long a=P(v); return a==q? "1" : "2:"+P(a); }
  static IEnumerable<long> Fan(long t){ if(t%3==0) yield break; int emax=(t!=q && t==qo)? qv : 50; long m=1; for(int e=1;e<=emax;e++){ m*=2; if(m>(long.MaxValue/4)/t) yield break; long y=m*t; if(y%3!=1 || y%9==1) continue; long v=(y-1)/3; if((v&1)==1 && v%3!=0) yield return v; } }
  static long Least(long w,long lo){ foreach(var n in Fan(w)) if(n>=lo) return n; return -1; }
  static double F1(long n){ return n<0?0:Math.Log(1+1.0/(3*n)); }
  static bool OkT(long t){ if(t==q) return true; return (t&1)==1 && t>=x && P(t)>=x; }
  // max log f(h)f(w): w in fan of t with w>=lo, h least high predecessor of w
  static double V(long t,long F,long lo,out bool found){ double best=0; found=false; if(!OkT(t)) return 0; foreach(var w in Fan(t)){ if(w<lo) continue; if(found && F1(w)+Math.Log(2.0*w/(2.0*w-1))<=best) break; long h=Least(w,F); if(h<0) continue; double v=F1(h)+F1(w); if(!found||v>best){best=v;found=true;} } return best; }
  public static string Run(){
    long paths=0,wins=0,pairs=0,gates=0,bad=0;
    for(x=5;x<=2001;x+=2){ for(long z=1;z<x;z+=2){ if(3*z<2*x-1) continue; q=3*x+1; qo=q; qv=0; while((qo&1)==0){qo/=2;qv++;}
      var st=new List<long>{z}; long v=z; bool ok=false; for(int i=0;i<400;i++){ v=(v&1)==1?(3*v+1)/2:v/2; st.Add(v); if(v==q){ok=true;break;} if(v<x) break; }
      if(!ok) continue; paths++;
      var odd=new List<long>(); for(int i=0;i<st.Count-1;i++) if((st[i]&1)==1) odd.Add(st[i]);
      var byKey=new Dictionary<string,long>(); foreach(var o in odd) byKey[Key(o)]=o;
      var Fs=new SortedSet<long>(); foreach(var o in odd) if(o>q) Fs.Add(o);
      int c=0; foreach(var F in Fs){ if(F>6000) break; if(++c>4) break; wins++;
        // every key a=(2,t) of an actual high input
        foreach(var h in odd){ if(h<F) continue; long w=P(h); if(w==q) continue; long t=P(w); bool found; double vv=V(t,F,F,out found); pairs++;
          if(w>=F){ if(!found || F1(h)+F1(w)>vv+1e-14) bad++; }
          // uniqueness: successor carries key b(a)
          string b = t==q? "1" : "2:"+P(t); if(Key(w)!=b) bad++; }
        // mandatory even gates read from the path (control)
        for(int i=1;i<st.Count-1;i++){ long g=st[i]; if((g&1)==1 || 2*g<3*F+1) continue; int j=i-1; while((st[j]&1)==0) j--; long w=st[j]; long t=g; while((t&1)==0 && t!=q) t/=2; gates++;
          long lo=Math.Max(F,(2*g-1+2)/3); if(w<lo || P(w)!=t) { bad++; continue; }
          long amin=Least(t,lo); if(amin<0 || amin>w) bad++;
          if(j>0){ int k=j-1; while(k>=0 && (st[k]&1)==0) k--; if(k>=0 && st[k]>=F && P(st[k])==w){ bool found; double vg=V(t,F,lo,out found); if(!found || F1(st[k])+F1(w)>vg+1e-14) bad++; } } }
      }
    } }
    return "successes "+paths+", windows "+wins+", adjacent-pair tests "+pairs+", gate tests "+gates+", failures "+bad;
  }
}
