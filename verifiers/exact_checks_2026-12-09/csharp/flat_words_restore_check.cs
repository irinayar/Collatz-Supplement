// flat primitive necklaces (values >= 1, every excursion peak-right and valley-left), L <= 27
using System; using System.Numerics; using System.Collections.Generic;
class P { static void Main(){ var byL=new List<int>(); var byK=new int[10]; int total=0, fixedpt=0;
 for(int L=2;L<=27;L++){ int cnt=0; long full=(1L<<L)-1; var p3=new long[L+1]; p3[0]=1; for(int i=1;i<=L;i++) p3[i]=p3[i-1]*3;
  for(long mask=1;mask<full;mask+=2){ // canonical rotation: minimal; first letter odd
   if((mask>>(L-1)&1)!=0) continue; // anchor at start of an odd run
   int A=BitOperations.PopCount((ulong)mask); long D=(1L<<L)-p3[A]; if(D<=0) continue;
   // runs of length >= 2 only
   long rot1=((mask>>1)|(mask<<(L-1)))&full, rotm=((mask<<1)|(mask>>(L-1)))&full; if((mask & ~(rot1|rotm))!=0) continue;
   bool canon=true; for(int d=1;d<L;d++){ long r=((mask>>d)|(mask<<(L-d)))&full; if(r==mask){canon=false;break;} if((r&1)==1 && (r>>(L-1)&1)==0 && r<mask){canon=false;break;} } if(!canon) continue;
   var U=new long[L]; long u=0; int a0=0; for(int i=0;i<L;i++) if((mask>>i&1)==1){ u=3*u+(1L<<i); }
   U[0]=u; // U_{s+1} from U_s: x_{s+1}=T(x_s)
   bool ok=true; long c=long.MaxValue,H=0; for(int s=0;s<L;s++){ long x=U[s]; if(x<D){ok=false;break;} c=Math.Min(c,x); H=Math.Max(H,x); if(s+1<L){ long num=((mask>>s&1)==1)?(3*x+D):x; if((num&1)!=0){ok=false;break;} U[s+1]=num/2; } }
   if(!ok) continue;
   int k=0; bool flat=true; for(int j=0;j<L && flat;j++){ if((mask>>j&1)==1 && (mask>>((j+L-1)%L)&1)==0){ k++; int i=j; while((mask>>(i%L)&1)==1) i++; int a=(i-1)%L,p=i%L; while((mask>>(i%L)&1)==0) i++; int b=(i-1)%L; if(!(U[a]+U[p]>c+H && 3*U[b]<2*(c+H))) flat=false; } }
   if(!flat) continue; cnt++; total++; byK[Math.Min(k,9)]++; if(U[0]%D==0) fixedpt++; }
  byL.Add(cnt); }
 Console.WriteLine("flat counts L=2..27: "+string.Join(",",byL));
 Console.WriteLine($"total={total}; by k: "+string.Join(",",byK)+$"; integer fixed points={fixedpt}");
}}
