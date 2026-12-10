// independent replay: all parity words of lengths 1..16 for positive periodic points; inverse residue coverage
using System; using System.Collections.Generic;
class P { static long Pow3(int a){ long p=1; while(a-->0) p*=3; return p; }
 static void Main(){ bool evenOk=true, oddOk=true;
  for(int L=1;L<=16;L++){ var sols=new List<long>(); long nonint=0;
   for(int mask=0;mask<(1<<L);mask++){ long A=0; int a=0; for(int i=0;i<L;i++) if((mask>>i&1)==1){ A=3*A+(1L<<i); a++; }
     long D=(1L<<L)-Pow3(a); if(D<=0||A==0) continue; if(A%D!=0) continue; long n=A/D, t=n; bool ok=true;
     for(int i=0;i<L;i++){ if((t&1)!=(mask>>i&1)){ok=false;break;} t=(t&1)==1?(3*t+1)/2:t/2; }
     if(ok&&t==n) sols.Add(n); else nonint++; }
   sols.Sort(); var s=string.Join(",",sols); if(L%2==0) evenOk&=s=="1,2"; else oddOk&=sols.Count==0;
   if(L>=15) Console.WriteLine($"L={L}: periodic points {{{s}}} integral-but-wrong-itinerary={nonint}"); }
  Console.WriteLine($"even L<=16 give exactly 1,2: {evenOk}; odd L give none: {oddOk}");
  int cases=0,good=0; foreach(long z in new long[]{1,2,7,11,31,47}) for(int r=1;r<=6;r++){ long mod=Pow3(r); var res=new HashSet<long>(); long ord=2*mod;
     for(long k=0;k<ord;k++){ long u=z%(3*mod); for(long e=0;e<=k;e++) u=u*2%(3*mod); if(u%3==1) res.Add((u-1)/3%mod); } cases++; if(res.Count==mod) good++; }
  Console.WriteLine($"residue coverage: {good}/{cases} cases attain all 3^r residues"); } }
