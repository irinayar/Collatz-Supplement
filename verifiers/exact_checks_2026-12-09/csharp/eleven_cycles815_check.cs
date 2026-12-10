using System; using System.Collections.Generic; using System.Numerics;
public static class Cyc {
 static BigInteger LnLow(int num,int den,BigInteger S){ BigInteger yn=num,yd=den,sum=0,pn=yn,pd=yd; for(int k=0;k<200;k++){ sum+=2*pn*S/(pd*(2*k+1)); pn*=yn*yn; pd*=yd*yd; } return sum; }
 static BigInteger FS(BigInteger n,BigInteger m,BigInteger a,BigInteger b){ BigInteger ans=0; while(true){ if(n<=0) return ans; if(a>=m){ans+=(n-1)*n/2*(a/m); a%=m;} if(b>=m){ans+=n*(b/m); b%=m;} BigInteger y=a*n+b; if(y<m) return ans; n=y/m; b=y%m; BigInteger t=m; m=a; a=t; } }
 public static string Run(){ BigInteger S=BigInteger.Pow(10,80), l2=LnLow(1,3,S), l3=LnLow(1,2,S), M=BigInteger.One<<68; BigInteger al=l3*S/l2, be=(l3+S/(3*M))*S/l2;
  Func<long,long> cnt=delegate(long A){ return (long)(FS(A+1,S,be,0)-FS(A+1,S,al,0)); };
  long total=cnt(1000000000000L); List<long> list=new List<long>(); long prev=1;
  for(long k=1;k<=total;k++){ long lo=prev, hi=1000000000000L; while(lo<hi){ long mid=lo+(hi-lo)/2; if(cnt(mid)>=k) hi=mid; else lo=mid+1; } list.Add(lo); prev=lo; }
  HashSet<long> set=new HashSet<long>(list); long d=6586818670L; List<int> len=new List<int>(); foreach(long A in list){ if(set.Contains(A-d)) continue; int n=1; while(set.Contains(A+n*d)) n++; len.Add(n); } len.Sort();
  int sum=0; foreach(int x in len) sum+=x;
  return "count "+total+" first "+list[0]+" last "+list[list.Count-1]+"; groups "+len.Count+": "+string.Join(",",len.ConvertAll(delegate(int q){return q.ToString();}).ToArray())+"; sum "+sum; }
}