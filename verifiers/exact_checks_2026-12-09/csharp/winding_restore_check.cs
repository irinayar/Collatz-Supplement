// winding of the full-circle sign polygon of closed words: independent check of the 19 Nov bounds
using System; using System.Numerics;
class P { static void Main(){
 int words=0, good=0; double supPhi=-1e9, maxW=-1e9; int badUp=0, badLow=0, badW=0, badRL=0, flat=0, badFlat=0, badRho=0; double minGap=1e9;
 for(int L=2;L<=18;L++) for(int mask=0;mask<(1<<L);mask++){
  int A=0; for(int i=0;i<L;i++) if((mask>>i&1)==1) A++; if(A==0||A==L) continue;
  double D=Math.Pow(2,L)-Math.Pow(3,A); if(D<=0) continue;
  bool prim=true; for(int d=1;d<L;d++) if(L%d==0){ int rot=((mask>>d)|(mask<<(L-d)))&((1<<L)-1); if(rot==mask){prim=false;break;} } if(!prim) continue;
  // exact numerators of the cycle values: x_j = U_j / D
  long Di=(1L<<L)-(long)Math.Pow(3,A); var U=new long[L];
  for(int s=0;s<L;s++){ long u=0; for(int i=0;i<L;i++){ int b=(mask>>((s+i)%L))&1; if(b==1) u=3*u+(1L<<i); } U[s]=u; }
  words++;
  bool ge1=true; for(int j=0;j<L;j++) if(U[j]<Di) ge1=false; if(!ge1) continue;
  if(L==2) continue; // trivial cycle excluded
  good++;
  int[] odd=new int[L]; for(int j=0;j<L;j++) odd[j]=(mask>>j)&1;
  long c=long.MaxValue,H=0; for(int j=0;j<L;j++){ if(U[j]<c)c=U[j]; if(U[j]>H)H=U[j]; }
  double m=(c+H)/2.0, r=(H-c)/2.0; var phi=new double[L];
  for(int j=0;j<L;j++){ double a=Math.Acos(Math.Max(-1,Math.Min(1,(U[j]-m)/r))); phi[j]= odd[j]==1 ? a : -a; }
  var del=new double[L]; for(int j=0;j<L;j++){ double d=phi[(j+1)%L]-phi[j]; while(d>Math.PI) d-=2*Math.PI; while(d<=-Math.PI) d+=2*Math.PI; del[j]=d; }
  double per=0; foreach(var d in del) per+=d; int w=(int)Math.Round(per/(2*Math.PI)); if(w>0) badW++; maxW=Math.Max(maxW,w);
  int k=0,nRL=0,r2=0; bool allFlat=true;
  for(int j=0;j<L;j++) if(odd[j]==1 && odd[(j+L-1)%L]==0){ // start of an ascent run
     k++; int i=j; int run=0; while(odd[i%L]==1){i++;run++;} int a=(i-1)%L, p=i%L; while(odd[i%L]==0) i++; int b=(i-1)%L;
     bool PR = U[a]+U[p] >= c+H; bool VL = 3*U[b] < 2*(c+H); if(PR&&VL) nRL++; else allFlat=false; if(run>=2) r2++; }
  if(w!=-nRL) badRL++;
  if(w<-k) badLow++;
  for(int s=0;s<L;s++){ double F=0; for(int t=1;t<=3*L;t++){ F+=del[(s+t-1)%L]; double v=F/(2*Math.PI); supPhi=Math.Max(supPhi,v); if(v>=1-1e-9) badUp++; if(t<=L && v< -k-1e-9) badLow++; } }
  if(w==-k){ flat++; if(!(allFlat) || !(k<L/(2*Math.Log(3,2)))) badFlat++; for(int j=0;j<L;j++) if(odd[j]==1&&odd[(j+L-1)%L]==0 && !(odd[(j+1)%L]==1)) badFlat++; }
 }
 Console.WriteLine($"primitive contracting words L<=18: {words}; with all values >= 1 (nontrivial): {good}");
 Console.WriteLine($"windows with Phi>=2pi: {badUp}; largest sup Phi/2pi={supPhi:F6}; w>0: {badW}; largest w={maxW}");
 Console.WriteLine($"w != -n_RL: {badRL}; violations of Phi>=-2pi k (t<=L) or w>=-k: {badLow}");
 Console.WriteLine($"words with w=-k: {flat}; violations of (all excursions right-left, k<L/(2log2 3), every run>=2): {badFlat}");
}}
