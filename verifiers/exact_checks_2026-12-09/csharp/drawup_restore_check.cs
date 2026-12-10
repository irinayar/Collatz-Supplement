// drawup D_eps(n) = max_{i<j} (X_j - X_i + eps (j-i)), X_j = A_j ln3 - j ln2, shortcut orbit of n until it reaches 1; n <= N
using System;
class P{ static void Main(string[] a){ long N=long.Parse(a[0]); double[] eps={0,0.02,0.05,0.1}; var best=new double[4]; var bn=new long[4]; var br=new double[4]; var brn=new long[4];
 double up=Math.Log(1.5), dn=-Math.Log(2);
 for(long n=2;n<=N;n++){ long z=n; double s0=0,s1=0,s2=0,s3=0,m0=0,m1=0,m2=0,m3=0,d0=0,d1=0,d2=0,d3=0;
  while(z!=1){ double st; if((z&1)==1){ z=(3*z+1)>>1; st=up; } else { z>>=1; st=dn; }
   s0+=st; s1+=st+0.02; s2+=st+0.05; s3+=st+0.1;
   if(s0-m0>d0) d0=s0-m0; if(s0<m0) m0=s0; if(s1-m1>d1) d1=s1-m1; if(s1<m1) m1=s1; if(s2-m2>d2) d2=s2-m2; if(s2<m2) m2=s2; if(s3-m3>d3) d3=s3-m3; if(s3<m3) m3=s3; }
  double ln=Math.Log(n);
  if(d0>best[0]){best[0]=d0;bn[0]=n;} if(d1>best[1]){best[1]=d1;bn[1]=n;} if(d2>best[2]){best[2]=d2;bn[2]=n;} if(d3>best[3]){best[3]=d3;bn[3]=n;}
  if(n>=3){ if(d0/ln>br[0]){br[0]=d0/ln;brn[0]=n;} if(d1/ln>br[1]){br[1]=d1/ln;brn[1]=n;} if(d2/ln>br[2]){br[2]=d2/ln;brn[2]=n;} if(d3/ln>br[3]){br[3]=d3/ln;brn[3]=n;} } }
 for(int k=0;k<4;k++) Console.WriteLine($"eps {eps[k]}: max D {best[k]:F2} at n={bn[k]}; max D/ln n {br[k]:F3} at n={brn[k]}"); } }
