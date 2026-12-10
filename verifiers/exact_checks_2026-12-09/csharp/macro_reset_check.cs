// 2026-12-02 (Claude): independent check of the "macro reset" family: normalized first-hit paths with gain near 1
// which need many repeated blocks.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Reset {
  static int FloorLog23(int j){ var p=BigInteger.Pow(3,j); int b=0; while(p>1){ p>>=1; b++; } return b; }
  static int DL(int L){ int best=4; for(int l=1;l<=L;l++) for(int a=0;a<=l;a++){ BigInteger num=BigInteger.Pow(3,a), den=BigInteger.Pow(2,l); BigInteger n=1,d=1;
        for(int r=1;r<=2000;r++){ n*=num; d*=den; if(n<9*d && 9*n>d) best=Math.Max(best,l*r); else break; } } return best; }
  static int MinBlocks(string w,int L){ int m=w.Length; var best=new int[m+1]; for(int j=1;j<=m;j++) best[j]=int.MaxValue;
    // run[p][k] : length of the maximal stretch starting at k with period p
    var run=new int[L+1][]; for(int p=1;p<=L;p++){ run[p]=new int[m+1]; for(int k=m-1;k>=0;k--) run[p][k]=(k+p<m && w[k]==w[k+p])?run[p][k+1]+1:0; }
    for(int i=0;i<m;i++){ if(best[i]==int.MaxValue) continue;
      for(int p=1;p<=L && i+p<=m;p++){ int maxlen=p+run[p][i]; for(int len=p;len<=maxlen;len+=p) best[i+len]=Math.Min(best[i+len],best[i]+1); }
      if(w[i]=='1'){ best[i+1]=Math.Min(best[i+1],best[i]+1); for(int k=i+1;k<m && w[k]=='0';k++) best[k+1]=Math.Min(best[k+1],best[i]+1); } }
    return best[m]; }
  public static string Run(){
    var sb=new StringBuilder(); var D=new int[13]; var ds=new List<string>(); for(int L=1;L<=12;L++){ D[L]=DL(L); ds.Add(D[L].ToString()); }
    sb.AppendLine("D_1..D_12: "+string.Join(",",ds));
    int cases=0, bad=0, blockBad=0; int[] Ls={1,2,3,4,5,6,8,12};
    for(int n=1;n<=300;n++){ var p3=BigInteger.Pow(3,n); int En=FloorLog23(n); var p2=BigInteger.Pow(2,En); if(!(3*p3>4*p2 && 2*p3<3*p2)) continue; cases++;
      var wb=new StringBuilder("1"); int prev=0; for(int j=1;j<=n;j++){ int E=FloorLog23(j); wb.Append('1'); if(E-prev==2) wb.Append('0'); prev=E; } wb.Append("1110"); string w=wb.ToString(); int m=w.Length; if(m!=En+5) bad++;
      string w0=w+"0"; BigInteger r=0,s=0; int a=0; for(int i=0;i<=m;i++){ int bit=w0[i]-'0'; if((int)(s&1)!=bit){ r+=BigInteger.One<<i; s+=BigInteger.Pow(3,a); } if((int)(s&1)==1){ s=(3*s+1)>>1; a++; } else s>>=1; }
      BigInteger P=BigInteger.One<<(m+1), Z=16*(m+1)*(BigInteger.One<<m); BigInteger z=r+((Z-r+P-1)/P)*P; if(z<Z||z>=Z+P) bad++;
      var states=new List<BigInteger>{z}; var c=z; for(int i=0;i<m;i++){ if((int)(c&1)!=w[i]-'0') bad++; c=(c&1)==1?(3*c+1)>>1:c>>1; states.Add(c); }
      BigInteger q=c; if(!(q.IsEven && (q-1)%3==0)) bad++; BigInteger x=(q-1)/3;
      if(x.IsEven || z.IsEven || !(8*x>9*z && 3*x<4*z) || !(3*z>=2*x-1) || !(x>=5)) bad++;
      for(int i=1;i<=m;i++){ if(states[i]<x) bad++; if(i<m && states[i]==q) bad++; if(states[i]>=10*z) bad++; }
      // multipliers 3^(odd)/2^j in [1,9), and G-1 < 1/(48*2^m)
      BigInteger an=1,ad=1; for(int i=0;i<m;i++){ if(w[i]=='1') an*=3; ad*=2; if(an<ad || an>=9*ad) bad++; }
      BigInteger gnum=q*ad - an*z; if(!(gnum>0 && gnum*48*(BigInteger.One<<m) < an*z)) bad++;
      if(m>=8 && z>=(BigInteger.One<<(2*m))) bad++;
      foreach(int L in Ls){ int k=MinBlocks(w,L); if(k<(m+D[L]-1)/D[L]) blockBad++; }
      if(n>=295 || n==200){ var parts=new List<string>(); foreach(int L in Ls) parts.Add(MinBlocks(w,L).ToString()); sb.AppendLine("n="+n+" m="+m+" bits(z)="+(int)Math.Ceiling(BigInteger.Log(z+1,2))+" min blocks L=1,2,3,4,5,6,8,12: "+string.Join(",",parts)); } }
    sb.AppendLine("admissible n<=300: "+cases+"; property failures "+bad+"; block bound failures "+blockBad);
    var w300=300; sb.AppendLine("is n=300 admissible: "+((3*BigInteger.Pow(3,w300)>4*BigInteger.Pow(2,FloorLog23(w300))) && (2*BigInteger.Pow(3,w300)<3*BigInteger.Pow(2,FloorLog23(w300)))));
    return sb.ToString();
  }
}
