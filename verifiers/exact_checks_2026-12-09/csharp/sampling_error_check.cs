using System; using System.Numerics;
class P { static void Main(){
 foreach(var (t,claim) in new[]{(1,317),(60,1499),(70,1700)}){ Func<int,bool> ok=J=>1000*BigInteger.Pow(2,t)*500*BigInteger.Pow(483,J+1)<=17*BigInteger.Pow(500,J+1);
   int J0=t; while(!ok(J0)) J0++; Console.WriteLine($"t={t}: least J={J0} claimed {claim}"); }
 BigInteger N=BigInteger.One<<127;
 foreach(int r in new[]{1,38,45}){ BigInteger M=BigInteger.Pow(3,80-r), b=N%M; double tv=(double)(b*(M-b))/((double)M*(double)N); Console.WriteLine($"r={r}: TV={tv:E11}  M/4N={(double)M/(4*(double)N):E5}"); }
 foreach(int t in new[]{1,60,70}){ int r=0; while(BigInteger.Pow(3,r)<=(BigInteger.One<<t)) r++; Console.WriteLine($"t={t}: least odd count with 3^r>2^t: {r}"); }
 Console.WriteLine($"108289^2-3*62500^2={BigInteger.Pow(108289,2)-3*BigInteger.Pow(62500,2)}; 4*483^2*... {4*483L*483-2*250000}/250000");
} }
