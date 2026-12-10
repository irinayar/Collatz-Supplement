// 2026-12-02 (Claude): which complete runs of the common tail pass the stated core conditions?
// u = H-1 at n = 379283455055006348091611351977328444642239 (Article III, coalescence proposition).
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class CoreType {
  static int Log2(BigInteger a){ int l=-1; while(a>0){ a>>=1; l++; } return l; }
  public static string Run(){
    BigInteger n=BigInteger.Parse("379283455055006348091611351977328444642239"), H=(4*n-2)/3, u=H-1;
    BigInteger v=BigInteger.Parse("473569587534005792343618380642931659580735");
    BigInteger P=BigInteger.Parse("8780738570161207464047659560356896525");
    var sb=new StringBuilder();
    foreach(var src in new[]{u,v}){
      var x=new List<BigInteger>{src}; var e=new List<int>(); var cur=src;
      while(true){ var t=3*cur+1; int k=0; while(t.IsEven){ t>>=1; k++; } e.Add(k); cur=t; x.Add(cur); if(cur<=H) break; if(e.Count>1000) break; }
      int g=e.Count; var D=new BigInteger[g+1]; var E=new int[g+1];
      for(int j=0;j<g;j++){ D[j+1]=3*D[j]+BigInteger.Pow(2,E[j]); E[j+1]=E[j]+e[j]; }
      // complete runs
      var starts=new List<int>(); var s=new List<int>(); var res=new List<int>(); int st=0;
      for(int j=0;j<g;j++) if(e[j]>=2){ starts.Add(st); s.Add(j-st+1); res.Add(e[j]); st=j+1; }
      int T=starts.Count; BigInteger c=100000*P;
      sb.AppendLine("source "+(src==u?"u":"v")+": odd length "+g+", E="+E[g]+", complete runs "+T+", ends in band "+(x[g]>=n && x[g]<=H)+", H="+H);
      var core=new List<int>(); int L=Log2(n);
      for(int i=0;i<T;i++){ int a=starts[i]; BigInteger h=x[a];
        // q_a > B  and  Q - q_a > B
        bool inc = D[a]*c > BigInteger.Pow(3,a)*(5*c+n);
        BigInteger num=D[g]*BigInteger.Pow(3,0)-D[a]*BigInteger.Pow(3,g-a); // (Q - q_a)*3^g
        bool rem = num*c > BigInteger.Pow(3,g)*(5*c+n);
        int tau=E[a]; int l=Log2(h); bool interior = tau+l < E[g]; bool proper = h>H; int vj=l-L;
        BigInteger J = vj>=0 ? BigInteger.Pow(2,l)/(2000*P*(vj+1)*(vj+2)) : 0;
        bool early = i > J, late = (T-i) > J;
        if(inc && rem && interior && proper && early && late) core.Add(i);
        if((s[i]==4 && (res[i]==2 || res[i]==4)) )
          sb.AppendLine("  run "+i+" type ("+s[i]+","+res[i]+") odd start "+a+": phase>B "+inc+", remaining>B "+rem+", interior "+interior+" (tau+log="+(tau+l)+"), proper "+proper+", v="+vj+", J="+J+", resets before "+i+" > J "+early+", remaining "+(T-i)+" > J "+late);
      }
      var types=new Dictionary<string,int>(); var os=new List<int>();
      foreach(int i in core){ string k="("+s[i]+","+res[i]+")"; types[k]=types.ContainsKey(k)?types[k]+1:1; os.Add(starts[i]); }
      var tl=new List<string>(); foreach(var kv in types) tl.Add(kv.Key+"x"+kv.Value);
      sb.AppendLine("  runs passing the six conditions: "+core.Count+"; types "+string.Join(" ",tl));
      sb.AppendLine("  their odd starts: "+string.Join(",",os));
    }
    return sb.ToString();
  }
}
