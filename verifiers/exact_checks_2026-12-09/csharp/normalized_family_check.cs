// 2026-12-02 (Claude): independent check of the balanced normalized-excursion family
// W_n = 1 prod_j (1 0^(e_j-1)) 1110, e_j = E_j - E_{j-1}, E_j = floor(j log2 3).
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class NormFam {
  static int E(int j){ if(j==0) return 0; var p=BigInteger.Pow(3,j); int b=0; while(p>0){ p>>=1; b++; } return b-1; }
  static BigInteger Inv(BigInteger a,BigInteger m){ BigInteger g=m, x=0, x1=1, a1=a%m; while(a1!=0){ var q=g/a1; var t=g-q*a1; g=a1; a1=t; t=x-q*x1; x=x1; x1=t; } return ((x%m)+m)%m; }
  public static string Run(){
    var sb=new StringBuilder(); int tested=0,bad=0; var shown=new List<string>();
    for(int n=1;n<=120;n++){
      var lamNum=BigInteger.Pow(3,n); var two=BigInteger.Pow(2,E(n));
      if(!(lamNum*27>two*32 && lamNum*9<two*16)) continue; tested++;
      var w=new StringBuilder("1"); for(int j=1;j<=n;j++){ int e=E(j)-E(j-1); w.Append('1'); w.Append('0',e-1); } w.Append("1110");
      string W=w.ToString(); int L=W.Length, k=0; BigInteger C=0;
      for(int i=0;i<L;i++) if(W[i]=='1'){ C=3*C+BigInteger.Pow(2,i); k++; }
      BigInteger d=BigInteger.Pow(2,L+1); BigInteger a=((-C%d+d)%d)*Inv(BigInteger.Pow(3,k),d)%d;
      BigInteger z=a; BigInteger floor=BigInteger.Pow(2,71); BigInteger big=BigInteger.Pow(2,L+200); // lift well beyond every cutoff
      z = a + d*((big-a)/d+1);
      var x=new BigInteger[L+1]; x[0]=z; bool ok=true;
      for(int i=0;i<L;i++){ bool odd=!x[i].IsEven; if(odd!=(W[i]=='1')) ok=false; x[i+1]= odd ? (3*x[i]+1)/2 : x[i]/2; }
      var q=x[L]; if(!q.IsEven || (q-1)%3!=0) ok=false; var X=(q-1)/3;
      if(X.IsEven || z.IsEven || !(z<X) || z<floor || 3*z<2*X-1) ok=false;
      for(int i=1;i<=L;i++) if(x[i]<X) ok=false; for(int i=0;i<L;i++) if(x[i]==q) ok=false;
      // total correction C/3^k and the bound > n/9
      var den=BigInteger.Pow(3,k); if(!(C*9>den*n)) ok=false;
      if(!ok) bad++;
      if(n==1||n==3||n==6||n==8||n==20||n==50||n==100) shown.Add("n="+n+" Q="+((double)(C*BigInteger.Pow(10,12)/den)/1e12).ToString("F9"));
    }
    sb.AppendLine("admissible n<=120 tested: "+tested+", failures "+bad);
    sb.AppendLine(string.Join("; ",shown));
    return sb.ToString();
  }
}
