// active first-return words at threshold n against the two finite counting bounds
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
class P{ static BigInteger C(int a,int b){ if(b<0||b>a) return 0; BigInteger r=1; for(int i=1;i<=b;i++) r=r*(a-b+i)/i; return r; }
 static void Main(){ long checkedN=0, bad1=0, bad2=0; double worst1=0, worst2=0;
  for(long n=3;n<=40001;n+=2){ long H=(4*n-2)/3; var words=new Dictionary<string,int>();
   for(long u=n;u<=H;u+=2){ long x=u; var sb=new StringBuilder(); int res=0; do{ long y=3*x+1; int e=0; while((y&1)==0){ y>>=1; e++; } x=y; sb.Append(e).Append(','); if(e>=2) res++; } while(x>H); if(x<n) continue; words[sb.ToString()]=res; }
   int m=0; while((1L<<m)<H+1) m++;
   int R=0; while(!(4*BigInteger.Pow(3*n+1,R) > 3*BigInteger.Pow(2,m)*BigInteger.Pow(n,R))) R++;
   BigInteger A=0; for(int r=R;r<=m;r++) A+=C(m-2,r-2);
   checkedN++; if(words.Count>2*A) bad1++; if(A>0) worst1=Math.Max(worst1,(double)words.Count/(double)(2*A));
   var cnt=new int[200]; int kmax=0; foreach(var kv in words){ cnt[kv.Value]++; kmax=Math.Max(kmax,kv.Value); }
   int cum=0; for(int k=1;k<=Math.Max(kmax,1);k++){ cum+=cnt[k]; BigInteger b=0; for(int r=0;r<=2*k;r++) b+=C(m-2,r); for(int j=1;j<=k;j++) b+=C(m-2,2*j); if(cum>b) bad2++; if(b>0) worst2=Math.Max(worst2,(double)cum/(double)b); } }
  Console.WriteLine($"odd n 3..40001: {checkedN}; violations P_all<=2A(n): {bad1} (largest ratio {worst1:F3}); violations reset-aware bound: {bad2} (largest ratio {worst2:F3})"); } }
