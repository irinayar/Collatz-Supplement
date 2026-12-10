// 2026-12-02 (Claude): independent check of the binary-digits-to-parity formulas.
using System; using System.Numerics; using System.Text;
public static class Digits {
  static long T(long x){ return (x&1)==1 ? (3*x+1)/2 : x/2; }
  static int Bit(long n,int j){ long x=n; for(int i=0;i<j;i++) x=T(x); return (int)(x&1); }
  public static string Run(){
    int bad=0;
    for(int n=0;n<32;n++){ int a0=n&1,a1=(n>>1)&1,a2=(n>>2)&1,a3=(n>>3)&1,a4=(n>>4)&1;
      int b2=a2^(a0&(1^a1)); int b3=a3^(a1&(1^a0)&(1^a2));
      int b4=a4^a0^(a0&a1)^a2^(a0&a2)^(a1&a2)^(a2&a3)^(a1&a2&a3)^(a0&a1&a2&a3);
      if(Bit(n,0)!=a0||Bit(n,1)!=a1||Bit(n,2)!=b2||Bit(n,3)!=b3||Bit(n,4)!=b4) bad++; }
    var sb=new StringBuilder(); sb.AppendLine("five formulas on 32 inputs: failures "+bad);
    int badRec=0; for(long n=0;n<4096;n++){ BigInteger c=0,p=1; long x=n; for(int j=0;j<24;j++){ int a=(int)((n>>j)&1); BigInteger u=c+p*a; int b=(int)(u&1); if(b!=(int)(x&1)) badRec++; c=((b==1?3*u:u)+b)/2; if(b==1) p*=3; x=T(x); } }
    sb.AppendLine("two-state reader, n<4096, 24 steps: failures "+badRec);
    int badInv=0,badBij=0; for(int m=1;m<=14;m++){ long M=1L<<m; var seen=new bool[M]; long inv3=1; while((3*inv3)%M!=1%M) inv3++;
      for(long n=0;n<M;n++){ long x=n; long q=0; long sum=0, pw=inv3; for(int j=0;j<m;j++){ if((x&1)==1){ q|=1L<<j; sum=(sum+((1L<<j)%M)*pw)%M; pw=(pw*inv3)%M; } x=T(x); } if(((M-sum)%M)!=n) badInv++; if(seen[q]) badBij++; seen[q]=true; } }
    sb.AppendLine("inverse formula and bijection, m<=14: failures "+badInv+", "+badBij);
    var deg=new StringBuilder(); for(int j=2;j<=16;j++){ int N=1<<(j+1); var f=new byte[N]; for(int n=0;n<N;n++) f[n]=(byte)Bit(n,j); for(int i=0;i<=j;i++) for(int n=0;n<N;n++) if((n&(1<<i))!=0) f[n]^=f[n^(1<<i)];
      int d=0; for(int n=0;n<N;n++) if(f[n]!=0){ int c=0; for(int t=n;t>0;t&=t-1) c++; d=Math.Max(d,c); } if(d!=j || f[(1<<j)-1]!=1) deg.Append(" j="+j+" deg="+d); }
    sb.AppendLine("Boolean degree j for 2<=j<=16: "+(deg.Length==0?"no exception":deg.ToString()));
    return sb.ToString(); }
}
