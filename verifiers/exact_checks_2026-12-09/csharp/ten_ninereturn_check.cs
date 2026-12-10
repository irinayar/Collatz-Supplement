using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Nine9 {
  public static string Run(){ return Results(); }
  static long words=0,kept=0,lifts=0,maxLeast=0,bad=0; static SortedDictionary<int,int> cnt=new SortedDictionary<int,int>(); static SortedDictionary<int,long> sum=new SortedDictionary<int,long>(); static long totalNum=0; static int[] E_=new int[10];
  static void Rec(int i,int left,int[] e){ if(i==10){ if(left==0) WordF(e); return; } int lo=(i==9)?2:1; int hi=(i==1)?1:left; for(int v=lo;v<=hi&&v<=left;v++){ e[i]=v; Rec(i+1,left-v,e); } }
  static void WordF(int[] e){ words++; long[] E=new long[10], B=new long[10]; for(int j=1;j<=9;j++){ E[j]=E[j-1]+e[j]; B[j]=3*B[j-1]+(1L<<(int)E[j-1]); }
    long mod=32768, inv=1; for(int k=0;k<mod;k++) if((19683L*k)%mod==1){ inv=k; break; }
    long r=(((16384-B[9])%mod+mod)%mod)*inv%mod;
    long best=-1;
    for(int t0=0;t0<4;t0++){ // t = t0+4k
      long u0=r+32768L*t0, ust=32768L*4; long[] v=new long[10], s=new long[10]; for(int j=0;j<=9;j++){ long num=(long)Math.Pow(3,j)*u0+B[j]; long numS=(long)Math.Pow(3,j)*ust; long d=1L<<(int)E[j]; if(num%d!=0||numS%d!=0) bad++; v[j]=num/d; s[j]=numS/d; if(j>0 && (v[j]&1)==0) bad++; }
      long w=v[9], ws=s[9]; // n*(k)=2*ceil((3w-2)/8)+1
      long c0=(long)Math.Ceiling((3*w-2)/8.0); if((3*ws)%8!=0) bad++; long nv=2*c0+1, ns=2*(3*ws/8);
      long lo=0, hi=long.MaxValue; bool empty=false; var cons=new List<long[]>(); cons.Add(new[]{v[0]-nv, s[0]-ns}); for(int j=1;j<=8;j++) cons.Add(new[]{3*v[j]+1-4*nv, 3*s[j]-4*ns});
      foreach(var c in cons){ long a=c[0], d=c[1]; if(d>0){ long need=-a<=0?0:((-a)+d-1)/d; if(need>lo) lo=need; } else if(d<0){ if(a<0){empty=true;break;} long up=a/(-d); if(up<hi) hi=up; } else if(a<0){empty=true;break;} }
      if(!empty && lo<=hi){ lifts++; long src=v[0]+s[0]*lo; if(best<0||src<best) best=src; }
    }
    if(best>=0){ kept++; if(best>maxLeast) maxLeast=best; int res=0; for(int j=1;j<=9;j++) if(e[j]>=2) res++; if(!cnt.ContainsKey(res)){cnt[res]=0;sum[res]=0;} cnt[res]++; sum[res]+=B[9]-16495; totalNum+=B[9]-16495; }
  }
  static string Results(){ var sb=new StringBuilder(); words=0;kept=0;lifts=0;maxLeast=0;bad=0;cnt.Clear();sum.Clear();totalNum=0; Rec(1,14,new int[10]);
    sb.AppendLine("words "+words+", retained "+kept+", rejected "+(words-kept)+", nonempty lift intervals "+lifts+" of "+(4*words)+", largest least source "+maxLeast+", failures "+bad);
    foreach(var kv in cnt) sb.AppendLine("resets "+kv.Key+": "+kv.Value+" words, sum "+sum[kv.Key]+"/19683");
    sb.AppendLine("total "+totalNum+"/19683");
    return sb.ToString(); }
}

