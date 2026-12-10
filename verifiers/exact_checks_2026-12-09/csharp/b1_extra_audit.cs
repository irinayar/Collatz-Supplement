using System; using System.Collections.Generic; using System.Linq; using System.Numerics;
class P{
 static long Pw(long b,long e){long r=1;while(e-->0)r*=b;return r;}
 static bool Prime(long p){if(p<2)return false;for(long d=2;d*d<=p;d++)if(p%d==0)return false;return true;}
 static void Main(){
  // 1. finite-field transfer: all frequencies, profiles of length <=8
  var prof=new List<(int k,int a)>();for(int k=1;k<=8;k++)for(int a=0;a<=k;a++)if(Pw(3,a)<(1L<<k))prof.Add((k,a));
  long freqs=0,bad=0;
  foreach(var (k,a) in prof){long D=(1L<<k)-Pw(3,a);long p=D+1;while(!(p>(1L<<k)&&Prime(p)))p+=D;
   long om=0;for(long g=1;g<p;g++){long w=(long)BigInteger.ModPow(g,(p-1)/D,p);bool ok=true;long z=1;for(long i=1;i<D;i++){z=z*w%p;if(z==1){ok=false;break;}}if(ok){om=w;break;}}
   var pw=new long[D];pw[0]=1;for(int i=1;i<D;i++)pw[i]=pw[i-1]*om%p;
   var F=new long[a+1][];for(int b=0;b<=a;b++){F[b]=new long[D];if(b==0)for(int h=0;h<D;h++)F[b][h]=1;}
   for(int j=0;j<k;j++){var N=new long[a+1][];for(int b=0;b<=a;b++){N[b]=new long[D];for(long h=0;h<D;h++)N[b][h]=(F[b][h]+(b>0?pw[(h*(1L<<j))%D]*F[b-1][(3*h)%D]:0))%p;}F=N;}
   var As=new List<long>();for(long w=0;w<(1L<<k);w++){long A=0;int c=0;for(int i=0;i<k;i++)if(((w>>i)&1)==1){A=3*A+(1L<<i);c++;}if(c==a)As.Add(A);}
   long sum=0;for(long h=0;h<D;h++){long dir=0;foreach(var A in As)dir=(dir+pw[(h*(A%D))%D])%p;if(dir!=F[a][h])bad++;sum=(sum+dir)%p;freqs++;}
   long N0=As.Count(A=>A%D==0); if(sum!=D%p*N0%p)bad++; }
  Console.WriteLine($"field profiles={prof.Count} frequencies={freqs} mismatches={bad}");
  // 2. direct convergence of the 16384 starts
  BigInteger M=2075*BigInteger.Pow(2,60); int conv=0,maxSteps=0;
  for(int off=150175;off<150175+16384;off++){var n=M+off;int s=0;while(n!=1&&s<100000){n=n.IsEven?n>>1:(3*n+1)>>1;s++;}if(n==1)conv++;maxSteps=Math.Max(maxSteps,s);}
  Console.WriteLine($"starts reaching 1: {conv}/16384, longest {maxSteps} shortcut steps");
 }
}
