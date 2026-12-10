// sharper certified representative: n=(2^e-U)/3^a with e < J+1+ceil(J log2 3)+2*3^(J+B), all classes J<=6, B<=3
using System; using System.Numerics;
class P{ static int CeilLog3(int j){ var p=BigInteger.Pow(3,j); int k=0; BigInteger q=1; while(q<p){ q*=2; k++; } return k; }
 static void Main(){ int cases=0, bad=0, maxe=0;
  for(int J=0;J<=6;J++) for(int B=0;B<=3;B++) for(int r=0;r<(1<<J);r++) for(int s=0;s<(int)Math.Pow(3,B);s++){
   // parity word of length J for r, then one odd letter
   int L=J+1; var w=new bool[L]; long x=r; for(int i=0;i<J;i++){ w[i]=(x&1)==1; x=w[i]?(3*x+1)/2:x/2; } w[J]=true;
   BigInteger U=0, p2=1; int a=0; for(int i=0;i<L;i++){ if(w[i]){ U=3*U+p2; a++; } p2*=2; }
   long mod=(long)Math.Pow(3,a+B), per=2*(long)Math.Pow(3,a+B-1); long target=(long)((U+BigInteger.Pow(3,a)*s)%mod);
   int E=L+(a>1?CeilLog3(a-1):0); long pw=(long)BigInteger.ModPow(2,E,mod); int e=-1; for(long t=0;t<per;t++){ if(pw==target%mod){ e=(int)(E+t); break; } pw=pw*2%mod; }
   cases++; if(e<0){ bad++; continue; }
   BigInteger num=BigInteger.Pow(2,e)-U, den=BigInteger.Pow(3,a); bool ok=num>0 && num%den==0; BigInteger n=num/den;
   ok&= n%BigInteger.Pow(3,B)==s % (long)Math.Pow(3,B) && n%(1<<J)==r;
   BigInteger y=n; for(int i=0;i<L;i++){ bool odd=!y.IsEven; if(odd!=w[i]) ok=false; y=odd?(3*y+1)/2:y/2; } ok&= y==BigInteger.Pow(2,e-L);
   int H=J+1+CeilLog3(J)+2*(int)Math.Pow(3,J+B); ok&= e<H && n<BigInteger.Pow(2,H); if(!ok) bad++; maxe=Math.Max(maxe,e); }
  Console.WriteLine($"classes tested {cases}, failures {bad}, largest exponent {maxe}"); } }
