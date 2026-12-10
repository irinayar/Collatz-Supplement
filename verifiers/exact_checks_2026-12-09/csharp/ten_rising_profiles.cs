using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Prof {
  const int LMAX=1200;
  static double L2=Math.Log(2), L3=Math.Log(3);
  public static string Margins(int H){ double G=H/(3.0*6000000); double best=1e9; int bl=0,ba=0; double near=1e9;
    for(int l=1;l<=H;l++){ int a=(int)Math.Floor(l*L2/L3); double lam=a*L3-l*L2; if(a>=1 && -lam<best){ best=-lam; bl=l; ba=a; }
      for(int aa=0;aa<=l;aa++){ double v=aa*L3-l*L2; double d=Math.Min(Math.Abs(v-Math.Log(4.5)),Math.Abs(v-Math.Log(3))); if(!(l==1&&aa==1) && !(l==2 && aa==2) && !(l==1 && aa==2) && !(l==0) && d<near && !(aa==1&&l==0)) near=d; } }
    return "H="+H+": correction allowance "+G.ToString("E2")+", closest ratio below one "+best.ToString("E2")+" at ("+bl+","+ba+"), closest to 3 or 9/2: "+near.ToString("E2"); }
  public static string Run(int Kmax,out List<int[]> profiles){
    // later pieces: minimal a with ratio>1 and ratio<3/2, even inputs >=2
    var P=new List<int[]>(); for(int l=2;l<=LMAX;l++){ int a=(int)Math.Floor(l*L2/L3)+1; if(l-a>=2 && a*L3-l*L2<Math.Log(1.5)) P.Add(new[]{l,a}); }
    var F=new List<int[]>(); for(int l=2;l<=LMAX;l++){ for(int a=(int)Math.Floor((l*L2+L3)/L3); a<=l-1; a++){ double v=a*L3-l*L2; if(v>=Math.Log(4.5)) break; if(v>L3) F.Add(new[]{l,a}); } }
    // f[k][len] = minimal number of odd steps of k later pieces of total length len
    var f=new int[Kmax][]; var back=new int[Kmax][]; int INF=int.MaxValue/2;
    f[0]=new int[LMAX+1]; for(int i=0;i<=LMAX;i++) f[0][i]=INF; f[0][0]=0;
    for(int k=1;k<Kmax;k++){ f[k]=new int[LMAX+1]; back[k]=new int[LMAX+1]; for(int i=0;i<=LMAX;i++) f[k][i]=INF;
      for(int len=0;len<=LMAX;len++){ if(f[k-1][len]>=INF) continue; for(int p=0;p<P.Count;p++){ int nl=len+P[p][0]; if(nl>LMAX) break; int na=f[k-1][len]+P[p][1]; if(na<f[k][nl]){ f[k][nl]=na; back[k][nl]=p; } } } }
    var sb=new StringBuilder(); profiles=new List<int[]>();
    for(int K=1;K<=Kmax;K++){ int best=INF, bi=-1, blen=-1; int k=K-1;
      for(int i=0;i<F.Count;i++){ int l1=F[i][0], a1=F[i][1]; if(l1>=best) continue; for(int len=0;len+l1<best && len<=LMAX;len++){ if(f[k][len]>=INF) continue; double v=(a1+f[k][len])*L3-(l1+len)*L2; if(v<Math.Log(4.5)){ best=l1+len; bi=i; blen=len; break; } } }
      if(bi<0){ sb.AppendLine("K="+K+": none below "+LMAX); break; }
      var word=new List<int>(); word.Add(F[bi][0]); word.Add(F[bi][1]); int rest=blen; for(int j=k;j>0;j--){ var p=P[back[j][rest]]; word.Add(p[0]); word.Add(p[1]); rest-=p[0]; }
      profiles.Add(word.ToArray()); sb.Append("K="+K+":"+best+"; "); }
    return sb.ToString(); }
  static BigInteger Inv(BigInteger a, BigInteger mod){ BigInteger g=mod,x=0,x1=1,a1=((a%mod)+mod)%mod; while(a1!=0){ var q=g/a1; var t=g-q*a1; g=a1; a1=t; var t2=x-q*x1; x=x1; x1=t2; } return ((x%mod)+mod)%mod; }
  // realize a profile and count increasing floors
  public static string Realize(int[] w){ var word=new List<int>(); for(int i=0;i<w.Length;i+=2){ int l=w[i], a=w[i+1]; int tail = i==0 ? l-a : l-a-1; if(i>0) word.Add(0); if(tail%2==1){ for(int j=0;j<a;j++) word.Add(1); for(int j=0;j<tail;j++) word.Add(0); } else { for(int j=0;j<a-1;j++) word.Add(1); word.Add(0); word.Add(1); for(int j=0;j<tail-1;j++) word.Add(0); } }
    int m=word.Count; BigInteger mod=BigInteger.Pow(2,m+1), s=0, p=1, inv3=Inv(3,mod); for(int d=0;d<m;d++) if(word[d]==1){ p=(p*inv3)%mod; s=(s+BigInteger.Pow(2,d)*p)%mod; } BigInteger r=(mod-s)%mod;
    for(int t=0;t<400;t++){ BigInteger z=r+mod*t; if(z<3) continue; BigInteger n=z, mn=-1, top=(3*z+1)/2; var seen=new HashSet<BigInteger>(); var hx=new List<BigInteger>();
      for(int i=1;i<=m;i++){ n=n.IsEven? n/2:(3*n+1)/2; if(mn<0||n<mn) mn=n; bool fr=seen.Add(n); if(n.IsEven && n%3==1 && fr){ BigInteger x=(n-1)/3; if(!x.IsEven && x>z && x<=top && mn>=x) hx.Add(x); } }
      var len=new int[hx.Count]; int bst=0; for(int i=0;i<hx.Count;i++){ len[i]=1; for(int j=0;j<i;j++) if(hx[j]<hx[i] && len[j]+1>len[i]) len[i]=len[j]+1; bst=Math.Max(bst,len[i]); }
      if(bst>=w.Length/2) return "K="+(w.Length/2)+" realized, length "+m+", z digits "+z.ToString().Length+(t>0?" (t="+t+")":""); }
    return "K="+(w.Length/2)+" NOT realized at length "+m; }
  public static string Near3(int H){ double G=H/(3.0*6000000); int cnt=0; for(int l=1;l<=H;l++) for(int a=(int)Math.Floor((l*L2+L3)/L3)-2; a<=l; a++){ if(a<0) continue; double d=a*L3-l*L2-L3; if(d<0 && d>-G) cnt++; if(d>1) break; } return "first-piece ratios just below 3 within the allowance for H="+H+": "+cnt; }
}
