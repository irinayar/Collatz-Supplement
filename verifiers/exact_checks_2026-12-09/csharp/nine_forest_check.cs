using System; using System.Collections.Generic; using System.Numerics; using System.Text; using System.Linq;
public static class Forest {
  const long X=81,Q=244;
  static long Piece(long a){ long w=(3*a+1)/2; while(true){ if(w==Q) return -1; if(w<X) return -2; if((w&1)==1) return w; w/=2; } }
  public static string Run(){
    var sb=new StringBuilder();
    long[] P={63,95,143,215,323,485,91,137,103,155,233,175,263,395,593,445,167,251,377,283};
    var proc=new HashSet<long>(P);
    var E=new List<long>(); for(long a=425; 3*a<1700; a++) if((a%6==1||a%6==5) && !proc.Contains(a)) E.Add(a);
    sb.AppendLine("marks "+E.Count);
    for(int L=1;L<=7;L++){
      var next=new Dictionary<long,long>(); var bad=new HashSet<long>();
      foreach(var m in E){ long a=m; for(int i=0;i<L;i++){ long b=Piece(a); if(b>0 && proc.Contains(b)) b=-2; next[a]=b; if(b<0) break; a=b; } }
      // chain
      Func<long,List<long>> chain=null; chain=(a)=>{ var l=new List<long>(); var seen=new HashSet<long>(); long c=a; while(true){ if(c==-1){ l.Add(-1); return l;} if(c==-2) return null; if(!seen.Add(c)) return null; l.Add(c); long n; if(!next.TryGetValue(c,out n)) return l; c=n; } };
      var viable=E.Where(a=>chain(a)!=null).ToList();
      var comps=viable.GroupBy(a=>{ var h=chain(a); return h[h.Count-1]; }).ToList();
      var c425=chain(425); long sink425=c425[c425.Count-1];
      var set=new HashSet<long>(E); int total=0; var chosen=new List<long>();
      foreach(var g in comps){ List<long> best=null; foreach(var a in g){ if(g.Key==sink425 && a!=425) continue; var h=chain(a).Where(v=>set.Contains(v)).ToList(); if(best==null||h.Count>best.Count) best=h; } if(sink425==-1 && g.Key!=-1) continue; total+=best.Count; chosen.AddRange(best); }
      sb.AppendLine("L="+L+" max count "+total+" sink425 "+sink425+" 427 viable "+(chain(427)!=null)+" 431 viable "+(chain(431)!=null)+(L==6?" set has 425,433,443,455: "+new long[]{425,433,443,455}.All(v=>chosen.Contains(v)):""));
      if(L==7){ var h=chain(425); var rest=h.Where(v=>v>0).ToList(); BigInteger num=1,den=1; var inI=rest.Where(v=>v>=425 && 3*v<1700).ToList(); foreach(var v in inI){ num*=3*v+1; den*=3*v; } var g2=BigInteger.GreatestCommonDivisor(num,den); sb.AppendLine("remaining odd "+rest.Count+" in interval "+string.Join(",",inI)+" product "+(num/g2)+"/"+(den/g2)+" below 426/425 "+(num*425<den*426)+" END "+(h[h.Count-1]==-1)); }
    }
    // endpoint range
    int fail=0; for(int t=2;t<=16;t++){ long mn=long.MaxValue,mx=long.MinValue; for(long w=0;w<(1L<<t);w++){ if((w&1)!=0) continue; if(((w>>(t-1))&1)!=1) continue; long C=0; int s=0; for(int j=0;j<t;j++) if(((w>>j)&1)==1){ C=3*C+(1L<<j); s++; } long p=1; for(int i=0;i<s;i++) p*=3; long D=C-p; mn=Math.Min(mn,D); mx=Math.Max(mx,D); } long p3=1; for(int i=0;i<t-1;i++) p3*=3; if(mn!=(1L<<(t-1))-3||mx!=p3-(1L<<t)) fail++; }
    sb.AppendLine("endpoint range t=2..16 failures "+fail);
    // digit rule
    long cmp=0,df=0; for(long n=0;n<4096;n++) for(int j=0;j<12;j++){ long r=n&((1L<<j)-1); long a=r, b=n; for(int i=0;i<j;i++){ a=(a&1)==1?(3*a+1)/2:a/2; b=(b&1)==1?(3*b+1)/2:b/2; } cmp++; if((b&1)!=(((n>>j)&1)^(a&1))) df++; }
    sb.AppendLine("digit rule "+cmp+" failures "+df);
    return sb.ToString(); }
}
