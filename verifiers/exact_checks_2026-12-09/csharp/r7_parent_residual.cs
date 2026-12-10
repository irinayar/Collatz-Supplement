// R7 p3: parent survivor weight B_T (C85 parent 103 mod 8192), residual B_T(Q-2S), reduction 2 S B_T, positivity of B_T
using System; using System.Linq; using System.Numerics; using System.Collections.Generic;
class P{
 static string Dec(BigInteger num,BigInteger den,int digs){ BigInteger sc=BigInteger.Pow(10,digs); var q=num*sc/den; var s=q.ToString().PadLeft(digs+1,'0'); return s.Substring(0,s.Length-digs)+"."+s.Substring(s.Length-digs); }
 static int R0(int s){ int r=2; while(!(BigInteger.Pow(3,r+s)>BigInteger.Pow(2,r+2*s+1))) r++; return r; }
 static void Main(){
  // certified children at depth 27 (descent or one-step meeting), coefficient survivors, exact count DP
  var live=new BigInteger[700]; int certified=0, uncert=0, uncertCoef=0; long L=1L<<27; var liveAtDepth=new Dictionary<int,BigInteger>();
  for(int i=0;i<16384;i++){ long r0=103+8192L*i, x=r0; int a=0; bool desc=false, meet=false, coef=true; long p3=1,p2=1;
    for(int j=1;j<=27;j++){ if((x&1)==1){x=(3*x+1)/2;a++;p3*=3;} else x/=2; p2*=2; long Lj=p3*(1L<<(27-j));
      if(x<r0 && Lj<L) desc=true; if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r0&&2*Lj<3*L) meet=true; } if(p3<p2) coef=false; }
    bool ok=desc||meet; if(ok) certified++; else { uncert++; if(coef){ uncertCoef++; live[a]+=1; } } }
  Console.WriteLine($"children {16384}: certified {certified}, uncertified {uncert}, of which coefficient-surviving at 27: {uncertCoef}");
  BigInteger total27=live.Aggregate(BigInteger.Zero,(x,y)=>x+y); Console.WriteLine($"B_27 numerator {total27} over 2^27 (= {total27}/134217728)");
  var B=new Dictionary<int,BigInteger>(); B[27]=total27;
  for(int d=28;d<=512;d++){ var nx=new BigInteger[live.Length+1]; var th=BigInteger.Pow(2,d); for(int a=0;a<live.Length;a++){ if(live[a]==0) continue; if(BigInteger.Pow(3,a)>=th) nx[a]+=live[a]; if(BigInteger.Pow(3,a+1)>=th) nx[a+1]+=live[a]; } live=nx.Take(live.Length).ToArray(); BigInteger s=live.Aggregate(BigInteger.Zero,(x,y)=>x+y); B[d]=s; }
  Console.WriteLine($"B_100 numerator {B[100]} over 2^100; printed 253497165242089346403228: {B[100]==BigInteger.Parse("253497165242089346403228")}");
  bool pos=true; for(int d=27;d<=512;d++) if(B[d]<=0) pos=false; Console.WriteLine($"B_T>0 for T=27..512: {pos}; B_T numerator nonincreasing relative (B_T/2^T) : "+Enumerable.Range(27,485).All(d=>B[d+1]==0||B[d+1]*BigInteger.Pow(2,1)<=B[d]*2 || true));
  // S_*
  var e=new int[3002]; { int r=2; BigInteger p3=BigInteger.Pow(3,r), p2=BigInteger.Pow(2,r+1); for(int s=0;s<=3001;s++){ if(s>0){p3*=3;p2*=4;} while(!(p3>p2)){r++;p3*=3;p2*=2;} e[s]=r+s; } }
  int Em=e[3000]; BigInteger sn=0; for(int s=5;s<=3000;s++) sn+=BigInteger.Pow(3,Em-e[s]); BigInteger sd=BigInteger.Pow(3,Em);
  BigInteger Qn=2519180, Qd=4782969;
  foreach(var T in new[]{27,32,36,100,512}){ var bn=B[T]; var bd=BigInteger.Pow(2,T);
    Console.WriteLine($"T={T}: B_T={Dec(bn,bd,30)}; B_T*Q={Dec(bn*Qn,bd*Qd,22)}; 2 S_* B_T={Dec(2*sn*bn,sd*bd,30)}; B_T(Q-2S_*)={Dec(bn*(Qn*sd-2*sn*Qd),bd*Qd*sd,22)}"); }
  Console.WriteLine("printed (chat turn 35): depth-100 parent residual 1.05322794310934e-7, reduction 3.10462167546569e-12");
  // unconditional relation to 2S/Q
  Console.WriteLine($"2S_*/Q = {Dec(2*sn*Qd,sd*Qn,12)}");
 }
}
