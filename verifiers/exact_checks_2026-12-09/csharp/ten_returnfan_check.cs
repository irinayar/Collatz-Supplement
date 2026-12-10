using System; using System.Collections.Generic; using System.Text;
public static class Fan {
  static bool Unit(long n){ return (n&1)==1 && n%3!=0; }
  static long End(long n,long q){ long v=(3*n+1)/2; while(true){ if(v==q) return q; if((v&1)==1) return v; v/=2; } }
  static double LogC(long F,long L,long q,HashSet<long> E,out double logP){
    double lp=0, lc=0; var best=new Dictionary<long,double>();
    for(long n=F;n<L;n++){ if(!Unit(n)) continue; double w=Math.Log(1+1.0/(3*n)); lp+=w; long t=End(n,q); if(t!=q && t>=F){ lc+=w; } else if(E.Contains(t)){ if(!best.ContainsKey(t)) best[t]=w; } }
    foreach(var v in best.Values) lc+=v; logP=lp; return lc; }
  public static string Run(){
    var sb=new StringBuilder(); long paths=0,wins=0,gates=0,bad=0;
    for(long x=5;x<=2001;x+=2) for(long z=1;z<x;z+=2){ if(3*z<2*x-1) continue; long q=3*x+1; var st=new List<long>{z}; long v=z; bool ok=false;
      for(int i=0;i<400;i++){ v=(v&1)==1?(3*v+1)/2:v/2; st.Add(v); if(v==q){ok=true;break;} if(v<x) break; }
      if(!ok) continue; paths++;
      var all=new HashSet<long>(st); var odd=new List<long>(); for(int i=0;i<st.Count-1;i++) if((st[i]&1)==1) odd.Add(st[i]);
      var Fs=new SortedSet<long>(); foreach(var a in odd) if(a>q) { Fs.Add(a); }
      foreach(var F in Fs){ if(F>40000) continue; wins++; long L=4*F;
        var E=new HashSet<long>(); var high=new List<long>(); foreach(var a in odd) if(a>=F){ high.Add(a); long t=End(a,q); if(t==q||t<F) E.Add(t); }
        double lp; double lc=LogC(F,L,q,E,out lp); double actual=0; foreach(var a in high) if(a<L) actual+=Math.Log(1+1.0/(3*a));
        if(actual>lc+1e-12) bad++;
        int N2=0; for(long n=F;n<=(4*F-5)/3;n++) if(n%24==1||n%24==17) N2++;
        if(lp-lc+1e-12 < Math.Max(0,N2-E.Count)*Math.Log(1+1.0/(4*F))) bad++;
        foreach(var t in E){ int e=1; while(true){ long m=(1L<<e); if(m*t>=3*F+1 && (m*t)%3==1) break; e++; if(e>40){e=-1;break;} } if(e<0) continue; long g=(1L<<(e-1))*t; gates++; if(!all.Contains(g) || (g&1)!=0 || g>=6*F+2) bad++; }
      }
    }
    sb.AppendLine("successes "+paths+", height windows "+wins+", gate checks "+gates+", failures "+bad);
    var E0=new HashSet<long>{577,911};
    foreach(long L in new long[]{4000,8000}){ double lp; double lc=LogC(1000,L,244,E0,out lp); sb.AppendLine("z=63 F=1000 L="+L+": D="+Math.Exp(lp-lc).ToString("F11")+" upper "+Math.Exp(lp).ToString("F11")+" -> "+Math.Exp(lc).ToString("F11")); }
    return sb.ToString(); }
}
