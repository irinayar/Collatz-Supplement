using System; using System.Numerics; using System.Collections.Generic; using System.Linq;
class P { static void Main(){
 int[] minA=new int[400]; BigInteger p2=1,p3=1; int a0=0; for(int j=0;j<400;j++){ while(p3<p2){p3*=3;a0++;} minA[j]=a0; p2*=2; }
 // variants: shift s in the threshold; and variant "strict from the seed": thresholds relative
 foreach(int s in new[]{0,1,2,3}){ var cnt=new Dictionary<int,BigInteger>{{0,1}}; var G=new BigInteger[120]; G[0]=1;
  for(int j=1;j<120;j++){ var nx=new Dictionary<int,BigInteger>(); foreach(var kv in cnt) foreach(int b in new[]{0,1}){ int na=kv.Key+b; if(na<minA[j]+s) continue; nx[na]=nx.GetValueOrDefault(na)+kv.Value; } cnt=nx; G[j]=cnt.Values.Aggregate(BigInteger.Zero,(x,v)=>x+v); }
  Console.WriteLine($"shift {s}: G(45)/2^100={Math.Exp(BigInteger.Log(G[45])-100*Math.Log(2)):E4} G(47)/2^100={Math.Exp(BigInteger.Log(G[47])-100*Math.Log(2)):E4}  G(44),G(46)/2^100 = {Math.Exp(BigInteger.Log(G[44])-100*Math.Log(2)):E4} {Math.Exp(BigInteger.Log(G[46])-100*Math.Log(2)):E4}"); }
 // variant: number of words of length h=T-55 with final count>= MinA only (no prefix test), and variant with cyclic bound C(h,k)/h
 foreach(int h in new[]{45,47}){ BigInteger c=0; for(int k=minA[h];k<=h;k++) c+=Binom(h,k); BigInteger g=Binom(h,minA[h]); Console.WriteLine($"h={h}: tail count/2^100={Math.Exp(BigInteger.Log(c)-100*Math.Log(2)):E4}; C(h,k)/h/2^100={Math.Exp(BigInteger.Log(g/ h)-100*Math.Log(2)):E4}; C(h,k)/(h(h+1))/2^100 ={Math.Exp(BigInteger.Log(g)-Math.Log(h*(h+1.0))-100*Math.Log(2)):E4}"); }
 // targets
 Console.WriteLine($"target counts: 1.13e-20*2^100={1.13e-20*Math.Pow(2,100):E4}, 4.60e-20*2^100={4.60e-20*Math.Pow(2,100):E4}");
}
 static BigInteger Binom(int n,int k){ BigInteger r=1; for(int i=1;i<=k;i++){ r=r*(n-k+i)/i; } return r; } }
