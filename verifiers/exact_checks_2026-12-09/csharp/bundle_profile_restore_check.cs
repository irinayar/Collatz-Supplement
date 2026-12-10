// bundle of shortcut orbits: N_k = #{T^{k-1}(n): n<=N}; tau(n) = least k at which a smaller start has the same value
using System; using System.Collections.Generic;
class P{ static long T(long x)=>(x&1)==1?(3*x+1)/2:x/2;
 static void Main(){ var show=new HashSet<int>{1,2,3,4,5,6,10,20,40,60,100,200};
  foreach(int N in new[]{100000,1000000,4000000}){ var vals=new long[N]; for(int i=0;i<N;i++) vals[i]=i+1; int cnt=N, k=1; long sumTau=0; int maxTau=0; long argmax=0; int idCheck=0;
   // vals[0..cnt) = distinct values at depth k, in order of their smallest start
   var owner=new long[N]; for(int i=0;i<N;i++) owner[i]=i+1; var line="";
   while(true){ if(show.Contains(k)) line+=$" k={k}:{(double)cnt/N:G4}";
    if(cnt<=2) break;
    var set=new HashSet<long>(vals.AsSpan(0,cnt).ToArray()); long pairs=0; for(int i=0;i<cnt;i++){ long x=vals[i]; if((x&1)==1 && set.Contains(3*x+1)) pairs++; }
    var seen=new HashSet<long>(cnt); int m=0; k++;
    for(int i=0;i<cnt;i++){ long y=T(vals[i]); if(seen.Add(y)){ vals[m]=y; owner[m]=owner[i]; m++; } else if(owner[i]>=3){ sumTau+=k; if(k>maxTau){maxTau=k;argmax=owner[i];} } }
    if(cnt-m!=pairs) idCheck++; cnt=m; }
   long left=0; for(int i=0;i<cnt;i++) if(owner[i]>=3) left++;
   Console.WriteLine($"N={N}: two curves at k={k}; law violations {idCheck}; starts n>=3 never merged {left}; mean tau {(double)sumTau/(N-2):F3}; max tau {maxTau} at n={argmax}");
   Console.WriteLine(" "+line); }
  // adjacent pairs: mu(x) = least j with T^j(x) = T^j(x-1), odd x
  var c=new long[201]; long odd=0, fin=0; for(long x=3;x<=2000000;x+=2){ odd++; long a=x,b=x-1; for(int j=1;j<=200;j++){ a=T(a); b=T(b); if(a==b){ c[j]++; fin++; break; } } }
  Console.Write($"mu(x), odd x in [3,2e6]: finite within 200 steps {100.0*fin/odd:F1}%;"); for(int j=1;j<=12;j++) if(c[j]>0) Console.Write($" mu={j}:{100.0*c[j]/odd:F3}%({c[j]})"); Console.WriteLine(); } }
