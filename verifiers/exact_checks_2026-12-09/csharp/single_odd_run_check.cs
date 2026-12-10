// r = 1 excursions: is the peak chord always left of centre?  values >= 1, primitive closed words, L <= Lmax
using System; using System.Linq; using System.Numerics;
class P{ static void Main(string[] a){ int Lmax=int.Parse(a[0]); long words=0,r1PR=0,r1PRVL=0,eqNotFlat=0,rhoGtW=0; string ex="";
 for(int L=4;L<=Lmax;L++){ Int128 p2=(Int128)1<<L;
  for(long w=1;w<(1L<<L)-1;w++){ bool can=true; for(int r=1;r<L&&can;r++){ long rot=((w<<r)|(w>>(L-r)))&((1L<<L)-1); if(rot<=w) can=false; } if(!can) continue;
   int A=BitOperations.PopCount((ulong)w); Int128 p3=1; for(int i=0;i<A;i++) p3*=3; if(p3>=p2) continue;
   var e=new bool[L]; for(int i=0;i<L;i++) e[i]=((w>>i)&1)==1;
   Int128 U=0; for(int i=0;i<L;i++) if(e[i]) U=3*U+((Int128)1<<i);
   Int128 D=p2-p3, sc=D*p2; var X=new Int128[L]; X[0]=U*p2; for(int i=0;i+1<L;i++) X[i+1]=e[i]?(3*X[i]+sc)/2:X[i]/2;
   if(X.Any(v=>v<sc)) continue; Int128 S=X.Min()+X.Max(); words++;
   if(X.Distinct().Count()<L) continue;
   int nRL=0,nr2=0; bool allr2flat=true;
   for(int i=0;i<L;i++){ if(!(e[i]&&!e[(i+L-1)%L])) continue; int j=i,r=0; while(e[j%L]){r++;j++;} Int128 av=X[(j-1)%L], pv=X[j%L]; int d=0; while(!e[j%L]){d++;j++;} Int128 b=X[(j-1)%L];
     bool PR=av+pv>S, VL=3*(b/2)<S; /* b/2 left of centre in the sense 3b/2 <= S */ VL=3*b<=2*S;
     if(r>=2){ nr2++; if(!(PR&&VL)) allr2flat=false; }
     if(PR&&VL) nRL++;
     if(r==1&&PR){ r1PR++; if(VL){ r1PRVL++; if(ex=="") ex=string.Concat(e.Select(t=>t?'1':'0'))+" values "+string.Join(" ",X.Select(v=>((double)v/(double)sc).ToString("F3"))); } } }
   if(nr2<nRL) rhoGtW++;
   if(nr2==nRL&&!allr2flat) eqNotFlat++;
  } }
 Console.WriteLine($"words {words}; r=1 with P_R: {r1PR}; of them (P_R,V_L): {r1PRVL}; rho>w: {rhoGtW}; rho=w but some r>=2 excursion not (P_R,V_L): {eqNotFlat}");
 Console.WriteLine("example "+ex); } }
