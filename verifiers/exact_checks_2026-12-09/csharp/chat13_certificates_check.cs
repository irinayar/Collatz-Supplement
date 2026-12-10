// S24/S25 potential barrier 2(2/3)^r(2^k n+1) < 3(m+1) (n>=3, k<=25); S25 cylinders to depth 18; S29 band excursion; W24 two-even classification
using System; using System.Numerics; using System.Collections.Generic;
class P{
 static bool Holds(long m,long n,int k,int r){ double lhs=Math.Pow(2.0/3.0,r)*(Math.Pow(2,k)*(double)n+1); double rhs=1.5*(m+1); if(lhs<rhs*(1-1e-9)) return true; if(lhs>rhs*(1+1e-9)) return false;
   return 2*BigInteger.Pow(2,r)*(BigInteger.Pow(2,k)*n+1) < 3*BigInteger.Pow(3,r)*(m+1); }
 static void Main(){ const int K=25; var cnt=new long[K+1]; long fail=0; var pw=new double[400]; pw[0]=1; for(int i=1;i<400;i++) pw[i]=pw[i-1]*(2.0/3.0);
  long top=(1L<<(K+1))-3;
  for(long m=1;m<top;m++){ long n=m; int k=0,r=0; while(true){ if(n>=3 && k>=1 && m<(1L<<(k+1))-3){ cnt[k]++; double lhs=pw[r]*((double)(1L<<k)*n+1), rhs=1.5*(m+1); if(!(lhs<rhs*(1-1e-9)) && !Holds(m,n,k,r)) fail++; }
      if((n&1)==1){ n=(3*n+1)>>1; r++; if(r>399) throw new Exception("r"); } else { if(k==K) break; n>>=1; k++; } } }
  Console.Write("states for k=19..25:"); for(int k=19;k<=K;k++) Console.Write($" {cnt[k]}"); Console.WriteLine($"; failures {fail}");
  // cylinders: prefixes of length L<=17 followed by an odd input
  long reps=0, at1=0, at3=0; for(int L=0;L<=17;L++) for(long a=1;a<=(1L<<(L+1));a++){ long n=a; int k=0,r=0; for(int i=0;i<L;i++){ if((n&1)==1){ n=(3*n+1)>>1; r++; } else { n>>=1; k++; } } if((n&1)==0||k<1) continue; reps++;
      BigInteger D=BigInteger.Pow(3,r+1)*(a+1)-BigInteger.Pow(2,r+1)*(BigInteger.Pow(2,k)*n+1); if(D>0 && D<=BigInteger.Pow(2,r+1)*(BigInteger.Pow(2,k)-1)/3){ if(n==1) at1++; else if(n>=3) at3++; } }
  Console.WriteLine($"cylinders: representatives {reps}, crossing with n=1: {at1}, with n>=3: {at3}");
  // band excursion
  var E=new Dictionary<long,(BigInteger,BigInteger)>(); long best=0; BigInteger bn=0,bd=1;
  (BigInteger,BigInteger) Ex(long u,int depth){ if(E.ContainsKey(u)) return E[u]; if(depth>2000) throw new Exception("loop"); int s=0; long v=u+1; while(v%2==0){v/=2;s++;} BigInteger w=BigInteger.Pow(3,s)*v-1; BigInteger num=BigInteger.Pow(2,s)*w, den=BigInteger.Pow(3,s)*u; while(w.IsEven) w/=2;
     if(w>=257&&w<=1023){ var t=Ex((long)w,depth+1); num*=t.Item1; den*=t.Item2; } var g=BigInteger.GreatestCommonDivisor(num,den); return E[u]=(num/g,den/g); }
  for(long u=257;u<=1023;u+=2){ var t=Ex(u,0); if(t.Item1*bd>bn*t.Item2){ bn=t.Item1; bd=t.Item2; best=u; } }
  Console.Write($"band: states {E.Count}, maximum at u={best}, equals stated {bn==BigInteger.Parse("137438953472")&&bd==BigInteger.Parse("135984591639")}; largest A with Q M^J (1026/1025)^A<3/2:");
  double M=(double)bn/(double)bd, Q=8192.0/6561; foreach(int J in new[]{1,2,3,5,10}){ int A=0; while(Q*Math.Pow(M,J)*Math.Pow(1026.0/1025,A+1)<1.5) A++; Console.Write($" J={J}:{A}"); } Console.WriteLine();
  // W24
  long cases=0, mism=0, over=0; for(long x=1;x<=300;x++){ long t=x+1; int a=0; while(t%3==0){t/=3;a++;} BigInteger D=BigInteger.Pow(2,a+1)*t-1; int V3(BigInteger z){ int c=0; while(!z.IsZero && z%3==0){z/=3;c++;} return c; } int d=V3(D);
    for(int r=0;r<=14;r++) for(int i=0;i<=r;i++) for(int j=0;i+j<=r;j++){ int k=r-i-j; cases++; BigInteger N=BigInteger.Pow(2,r+2)*(x+1)-BigInteger.Pow(2,i)*BigInteger.Pow(3,k)*(BigInteger.Pow(3,j)+BigInteger.Pow(2,j+1)); bool direct=N%BigInteger.Pow(3,r)==0;
       bool cls = j>=1 ? (k==a && i+j<=V3(BigInteger.Pow(2,j+1)*D-BigInteger.Pow(3,j))) : ((a>=r&&i<=1)||(a<r&&a==k+1&&i-1<=d)); if(direct!=cls) mism++; if(direct && r>a+d+V3(BigInteger.Pow(2,d+1)*(D/BigInteger.Pow(3,d))-1)) over++; } }
  Console.WriteLine($"two-even classification: cases {cases}, mismatches {mism}, bound violations {over}"); } }
