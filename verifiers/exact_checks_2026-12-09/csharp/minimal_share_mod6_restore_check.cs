// share of each class n mod 6 still minimal in its fibre of T^{K-1} (not yet synchronously certified), n <= 2e6
using System; using System.Collections.Generic;
class P{ static void Main(){ int N=2000000; var v=new long[N]; var o=new int[N]; for(int i=0;i<N;i++){ v[i]=i+1; o[i]=i+1; } int cnt=N;
 for(int k=2;k<=60;k++){ var seen=new HashSet<long>(cnt); int m=0; for(int i=0;i<cnt;i++){ long x=v[i]; long y=(x&1)==1?(3*x+1)/2:x/2; if(seen.Add(y)){ v[m]=y; o[m]=o[i]; m++; } } cnt=m;
  if(k==2||k==10||k==60){ var c=new long[6]; for(int i=0;i<cnt;i++) c[o[i]%6]++; Console.Write($"K={k}:"); for(int r=0;r<6;r++) Console.Write($" {c[r]/(N/6.0):F3}"); Console.WriteLine(); } } } }
