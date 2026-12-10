// 2026-12-03 (Claude): check of the occupation bound for low-cost pieces.
using System; using System.Collections.Generic; using System.Text;
public static class LowCost {
  static int V2(long v){ int k=0; while((v&1)==0){ v>>=1; k++; } return k; }
  public static string Run(){
    var sb=new StringBuilder(); long succ=0,intervals=0,bad=0;
    for(long x=5;x<=2001;x+=2){ long q=3*x+1; for(long z=(2*x-1+2)/3; z<x; z++){ if((z&1)==0) continue; long n=z; var e=new List<int>(); var st=new List<long>(); bool ok=false,fail=false; while(!ok&&!fail&&e.Count<400){ st.Add(n); long w=3*n+1; int j=0; while(true){ w>>=1; j++; if(w<x){fail=true;break;} if(w==q){ok=true;break;} if((w&1)==1) break; } if(!fail){ e.Add(j); n=w; } }
        if(!ok) continue; succ++; int b=e.Count; int J=0; for(int i=0;i<b-1;i++) if(e[i]>=3) J++;
        var s=new List<long>(st); s.Sort();
        for(int i=0;i<s.Count;i++) for(int j2=i;j2<s.Count;j2++){ double H=s[j2]-s[i]+1; int cnt=j2-i+1; intervals++; for(int k=0;k<=12;k++){ double bound=(J+1)*(double)k+H/2*Math.Pow(0.75,k)+Math.Pow(2,k); if(cnt>bound+1e-9){ bad++; break; } } } } }
    sb.AppendLine("normalized successes "+succ+", intervals "+intervals+", failures "+bad);
    long blocks=0,pieces=0,bbad=0;
    for(long w0=1;w0<4096;w0+=2){ long n=w0; var states=new List<long>{n}; var seen=new HashSet<long>{n}; var S=new List<int>{0};
      while(states.Count<200){ long v=3*n+1; int e=V2(v); if(e>2) break; n=v>>e; if(!seen.Add(n)) break; states.Add(n); S.Add(S[S.Count-1]+e); pieces++; }
      blocks++; int L=states.Count; var s=new List<long>(states); s.Sort();
      for(int i=0;i<s.Count;i++) for(int j=i;j<s.Count;j++){ double H=s[j]-s[i]+1; if(j-i+1>3*Math.Pow(H,5.0/7)+1e-9) bbad++; }
      long F=s[0]; double rec=0; foreach(var v in states) rec+=1.0/v; if(!(rec<18*Math.Pow(F,-2.0/7))) bbad++;
      int theta=(int)Math.Floor(Math.Pow(F,2.0/7)+1e-12); double U=Math.Pow(2,Math.Ceiling(12.0/theta)); int g=0; for(int j=0;j<L;j++){ double lnA=j*Math.Log(3)-S[j]*Math.Log(2); if(lnA<=4.0/3*Math.Log(j+1)+1e-12) g++; }
      if(21*Math.Log(Math.Max(g,1))>21*Math.Log(3)+15*Math.Log(w0*U)+20*Math.Log(L)+1e-9) bbad++; }
    sb.AppendLine("zero-cost blocks "+blocks+", full pieces "+pieces+", failures "+bbad);
    { long z=63,q=244; long n=z; var parts=new StringBuilder(); long start=n; int len=1; while(true){ long v=3*n+1; int e=V2(v); long next=v>>e; bool last=false; long w=v; for(int j=1;j<=e;j++){ w>>=1; if(w==q){ last=true; e=j; break; } }
          if(last){ parts.Append("("+start+","+len+",final "+e+")"); break; } if(e>=3){ parts.Append("("+start+","+len+","+e+")"); n=next; start=n; len=1; } else { n=next; len++; } }
      sb.AppendLine("63->244 blocks (start,odd states,next exponent): "+parts+"; U_63="+Math.Pow(2,Math.Ceiling(12.0/Math.Floor(Math.Pow(63,2.0/7))))); }
    return sb.ToString(); }
}
