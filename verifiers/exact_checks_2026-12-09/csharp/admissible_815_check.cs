// count A<=1e12 with an integer L in (A*alpha, A*beta], alpha=log2(3), beta=alpha+1/(3*2^68*ln2)
using System; using System.Collections.Generic; using System.Linq; using System.Numerics;
class P {
 static BigInteger S = BigInteger.Pow(10,90);
 static BigInteger Atanh(int x){ BigInteger term=S/x, sum=term; int x2=x*x; for(int k=3;;k+=2){ term/=x2; if(term==0) break; sum+=term/k; } return sum; }
 // sum_{i=0}^{n-1} floor((a*i+b)/m), a,b>=0
 static BigInteger FS(BigInteger n,BigInteger m,BigInteger a,BigInteger b){ BigInteger ans=0;
  while(n>0){ if(a>=m){ ans+=(n-1)*n/2*(a/m); a%=m; } if(b>=m){ ans+=n*(b/m); b%=m; }
   BigInteger y=a*n+b; if(y<m) break; n=y/m; b=y%m; (m,a)=(a,m); } return ans; }
 static void Main(){
  BigInteger ln2=2*Atanh(3), ln3=ln2+2*Atanh(5);   // truncated, error < 1000 units in 1e90
  BigInteger M=BigInteger.Pow(2,68);
  BigInteger m=3*M*ln2, a=3*M*ln3, bb=a+S;          // alpha=a/m, beta=bb/m
  Func<long,BigInteger> Count = N => FS(new BigInteger(N)+1,m,bb,0)-FS(new BigInteger(N)+1,m,a,0);
  long lim=1000000000000L; int total=(int)Count(lim); Console.WriteLine($"count A<=1e12: {total}");
  var set=new List<long>(); long lo=0;
  for(int k=1;k<=total;k++){ long l=lo, h=lim; while(h-l>1){ long md=l+(h-l)/2; if(Count(md)>=k) h=md; else l=md; } set.Add(h); lo=h; }
  // direct check of every member with margins
  BigInteger slack=BigInteger.Pow(10,60); BigInteger worst=BigInteger.Pow(10,200);
  foreach(var A in set){ BigInteger L=(a*A)/m+1; BigInteger d1=L*m-a*A, d2=bb*A-L*m; worst=BigInteger.Min(worst,BigInteger.Min(d1,d2)); if(!(d1>0&&d2>=0)) Console.WriteLine("FAIL "+A); }
  Console.WriteLine($"smallest margin exceeds 1e60 units: {worst>slack}; first {set[0]} last {set[^1]}");
  long D=6586818670L; var h2=new HashSet<long>(set); var lens=new List<int>();
  foreach(var A in set) if(!h2.Contains(A-D)){ int n=0; long x=A; while(h2.Contains(x)){n++; x+=D;} lens.Add(n); }
  lens.Sort(); Console.WriteLine($"progressions with difference {D}: {lens.Count}; lengths {string.Join(",",lens)}; sum {lens.Sum()}");
 }
}
