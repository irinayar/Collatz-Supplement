using System; using System.Numerics; using System.Collections.Generic; using System.Linq;
class P { static void Main(){
 int[] minA=new int[900]; BigInteger p2=1,p3=1; int a0=0; for(int j=0;j<900;j++){ while(p3<p2){p3*=3;a0++;} minA[j]=a0; p2*=2; }
 Console.WriteLine($"MinA[21]={minA[21]} MinA[33]={minA[33]} MinA[45]={minA[45]} MinA[47]={minA[47]}");
 for(ulong w=0;w<64;w++){ int a=0,s=0; bool coef=true,fam=false; for(int j=0;j<6;j++){ int b=(int)((w>>j)&1); a+=b; if(a<minA[j+1]) coef=false; if(s==1&&b==0) fam=true; s=s==0?(b==1?0:1):2; }
   bool esc=(s==2&&!fam); if(!esc&&coef){ var sb=new System.Text.StringBuilder(); for(int j=0;j<6;j++) sb.Append(((w>>j)&1)==1?'1':'0'); Console.WriteLine($"not escaped, coefficient ok: {sb} fam={fam} s={s}"); } }
 // check G(m)/2^m * m(m+1)/rho^m minimum over m>=1
 double alpha=Math.Log(2)/Math.Log(3); double H=-(alpha*Math.Log(alpha,2)+(1-alpha)*Math.Log(1-alpha,2)); double rho=Math.Pow(2,H-1);
 var cnt=new Dictionary<int,BigInteger>{{0,1}}; double mn=1e9; int arg=0;
 for(int j=1;j<=700;j++){ var nx=new Dictionary<int,BigInteger>(); foreach(var kv in cnt) foreach(int b in new[]{0,1}){ int na=kv.Key+b; if(na<minA[j]) continue; nx[na]=nx.GetValueOrDefault(na)+kv.Value; } cnt=nx; var g=cnt.Values.Aggregate(BigInteger.Zero,(x,v)=>x+v); double r=Math.Exp(BigInteger.Log(g)-j*Math.Log(2)-j*Math.Log(rho))*j*(j+1); if(r<mn){mn=r;arg=j;} }
 Console.WriteLine($"min over m=1..700 of G(m)/(2^m rho^m)*m(m+1) = {mn:F4} at m={arg}");
}}
