using System; using System.Collections.Generic; using System.Text;
public static class AllEnd {
  static bool Unit(long n){ return (n&1)==1 && n%3!=0; }
  static long Core(long n){ long v=3*n+1; while((v&1)==0) v/=2; return v; }
  static long End(long n,long q,long qo){ long c=Core(n); return c==qo?q:c; }
  public static string Run(){
    var sb=new StringBuilder(); long windows=0,cands=0,bad=0;
    // Proposition 1: least representatives per endpoint equal the residue description
    var rnd=new Random(7);
    for(int w=0;w<400;w++){ long x=2*(2+rnd.Next(200))+1; long q=3*x+1, qo=q; while((qo&1)==0) qo/=2; long F=q+1+rnd.Next(3000); long B=F+1+rnd.Next(60000);
      var seen=new HashSet<long>(); for(long n=F;n<B;n++){ if(!Unit(n)) continue; cands++; long p=End(n,q,qo);
        // true successor by iteration
        long v=(3*n+1)/2; while(v!=q && (v&1)==0) v/=2; if(v!=p) bad++;
        bool first=seen.Add(p); bool excluded=(n%24==5 && n>=4*F+1) || (n%96==85 && n>=16*F+5); if(first==excluded) bad++; }
      windows++; }
    sb.AppendLine("windows "+windows+", unit candidates "+cands+", failures "+bad);
    int good=0; for(long r=0;r<96;r++) if((r&1)==1 && r%3!=0 && r%24!=5 && r!=85) good++;
    sb.AppendLine("retained residues mod 96 beyond 16F+5: "+good);
    // example z=63, F=1000
    foreach(long B in new long[]{4000,16000}){ long q=244,qo=61; long F=1000; var seen=new HashSet<long>(); double full=1,rep=1,filt=1,res=1; int nf=0,nr=0,ne=0,nj=0; var E=new HashSet<long>{577,911}; var J=new HashSet<long>{1079,1367};
      for(long n=F;n<B;n++){ if(!Unit(n)) continue; double f=1+1.0/(3*n); long p=End(n,q,qo); full*=f; nf++; if(!seen.Add(p)) continue; rep*=f; nr++; bool low=p<F||p==q; if(low && !E.Contains(p)) continue; filt*=f; ne++; if(J.Contains(p)) continue; res*=f; nj++; }
      sb.AppendLine("B="+B+": counts "+nf+" / "+nr+" / "+ne+" / "+nj+"; products "+full.ToString("F10")+" / "+rep.ToString("F10")+" / "+filt.ToString("F10")+" / "+res.ToString("F10")); }
    long q2=244; sb.AppendLine("low inputs 719 -> "+End(719,q2,61)+", 911 -> "+End(911,q2,61));
    // Proposition 3 evaluation
    { double F=1e14, A0=16*F+5; double e=288*(1.0/(3*(F-1))+9/A0+84.0/45); double lg=32*Math.Log(A0/(F-1))+27*Math.Log((1+Math.Pow(45,20))/A0)+e; sb.AppendLine("F=1e14, R0=45 cap = "+Math.Exp(lg/288).ToString("F3")); }
    return sb.ToString(); }
}
