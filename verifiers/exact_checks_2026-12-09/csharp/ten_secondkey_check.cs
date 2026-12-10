using System; using System.Collections.Generic; using System.Text;
public static class SecKey {
  static long x,q,qo; static int qv;
  static long P(long v){ long w=(3*v+1)/2; while(w!=q && (w&1)==0) w/=2; return w; }
  static string Key(long v){ long a=P(v); return a==q? "1" : "2:"+P(a); }
  static IEnumerable<long> Fan(long t){ if(t%3==0) yield break; int emax=(t!=q && t==qo)? qv : 50; long m=1; for(int e=1;e<=emax;e++){ m*=2; if(m>(long.MaxValue/4)/t) yield break; long y=m*t; if(y%3!=1 || y%9==1) continue; long v=(y-1)/3; if((v&1)==1 && v%3!=0) yield return v; } }
  static long LeastHigh(long w,long F){ foreach(var n in Fan(w)) if(n>=F) return n; return -1; }
  static long A(string k,long F){ if(k=="1") return LeastHigh(q,F); long t=long.Parse(k.Substring(2)); if(t!=q && ((t&1)==0 || t<x)) return -1; long best=-1; foreach(var w in Fan(t)){ if(best>0 && 2*w>3*best+1) break; if(w<x || w==q) continue; long n=LeastHigh(w,F); if(n>0 && (best<0||n<best)) best=n; } return best; }
  public static string Run(){
    long paths=0,wins=0,keys=0,bad=0,bounds=0;
    for(x=5;x<=2001;x+=2){ for(long z=1;z<x;z+=2){ if(3*z<2*x-1) continue; q=3*x+1; qo=q; qv=0; while((qo&1)==0){qo/=2;qv++;} var odd=new List<long>(); long v=z; bool ok=false;
      for(int i=0;i<400&&!ok;i++){ if((v&1)==1){ odd.Add(v); v=(3*v+1)/2; } else v/=2; if(v==q) ok=true; else if(v<x) break; }
      if(!ok) continue; paths++;
      var all=new HashSet<string>(); foreach(var o in odd) if(!all.Add(Key(o))) bad++;
      var Fs=new SortedSet<long>(); foreach(var o in odd) if(o>q) Fs.Add(o);
      int c=0; foreach(var F in Fs){ if(F>6000) break; if(++c>4) break; wins++; long L=4*F, B=8*F;
        var J=new Dictionary<string,long>(); for(int i=0;i<odd.Count/2;i++) J[Key(odd[i])]=odd[i];
        // retained population
        var cK=new Dictionary<string,double>(); double repB=0; var high=new List<long>(); foreach(var o in odd) if(o>=F && o<B) high.Add(o);
        for(long n=F;n<B;n++){ if((n&1)==0||n%3==0) continue; if(n%24==5 && n>=4*F+1) continue; if(n%96==85 && n>=16*F+5) continue; if(n>=16*F+5 && (n%48==35||n%192==13)) continue; double f=Math.Log(1+1.0/(3*n)); string k=Key(n);
          if(n>=L){ repB+=f; continue; }
          if(!cK.ContainsKey(k)){ long j; double val; if(J.TryGetValue(k,out j)) val = j<F? 0 : Math.Log(1+1.0/(3*j)); else { long a=A(k,F); val = a<0?0:Math.Log(1+1.0/(3*a)); } cK[k]=val; keys++; if(val>f+1e-15) bad++; } }
        // actual eligible highs are at least the key minimum
        foreach(var o in high){ if(J.ContainsKey(Key(o))) continue; long a=A(Key(o),F); if(a<0||a>o) bad++; }
        double bound=repB; foreach(var val in cK.Values) bound+=val; double actual=0; foreach(var o in high) actual+=Math.Log(1+1.0/(3*o)); bounds++; if(actual>bound+1e-12) bad++; }
    } }
    // local example
    x=81; q=244; qo=61; qv=2;
    return "successes "+paths+", windows "+wins+", keys examined "+keys+", product bounds "+bounds+", failures "+bad+"; p(1001)="+P(1001)+" p(2003)="+P(2003)+" keys "+Key(1001)+" "+Key(2003);
  }
}
