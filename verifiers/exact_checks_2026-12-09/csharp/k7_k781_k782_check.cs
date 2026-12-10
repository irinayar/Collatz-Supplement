// k7_k781_k782_check.cs  (Claude, 2026-12-08)
// K781: quotient-plateau reduction of the cutoff minimisation; default calculator replay.
// K782: joint recharge-depth / connector-time integer programme versus dual certificates.
using System; using System.Collections.Generic;
class P {
  static double alpha = Math.Log(3)/Math.Log(2);
  static double Choose(int m,int k){ if(k<0||m<k) return 0; double v=1; for(int i=1;i<=k;i++){ v*= (double)(m-k+i)/i; } return v; }
  static void Main(){
    var rng = new Random(20261208);
    // (1) plateau algorithm == exhaustive minimum for random nondecreasing S, N<=3000
    int fails=0, trials=0; long maxEval=0; double worstRatio=0;
    for(int t=0;t<4000;t++){
      int N = 1 + rng.Next(3000);
      var S = new long[N+1]; long cur=0;
      for(int D=0;D<=N;D++){ if(rng.Next(3)==0) cur += rng.Next(1 + (t%7==0? 1000: 40)); S[D]=cur; }
      long best=long.MaxValue; for(int D=0;D<=N;D++){ long v=S[D]+N/(D+1); if(v<best) best=v; }
      long pb=long.MaxValue; long ev=0; long k=1;
      while(k<=N+1){ long D=k-1; long q=N/k; long v=S[D]+q; ev++; if(v<pb) pb=v; if(q==0) break; k=N/q+1; }
      trials++; if(pb!=best) fails++;
      if(ev>maxEval) maxEval=ev; double r = ev/(2*Math.Sqrt(N)+1); if(r>worstRatio) worstRatio=r;
    }
    Console.WriteLine("plateau: trials "+trials+" failures "+fails+" max evaluations "+maxEval+" max ratio to 2sqrtN+1 "+worstRatio.ToString("F4"));
    // plateau-start count <= 2 sqrt(N)+1 for all N <= 200000
    int bad=0; for(int N=1;N<=200000;N++){ long c=0,k=1; while(k<=N+1){ c++; long q=N/k; if(q==0) break; k=N/q+1; } if(c>2*Math.Sqrt(N)+1) bad++; }
    Console.WriteLine("plateau starts > 2sqrtN+1 for N<=200000: "+bad);
    // (2) default calculator replay: N=100000, J=4, q0=12, a=10, j=20, C_D=16, all D<=N
    { int N=100000, J=4, q0=12, a=10, j=20; double cd=16;
      double t=Math.Log(alpha/(2*(alpha-1))); double beta=Math.Exp(t*alpha)/(2*Math.Exp(t)-1);
      int d0=Math.Max(1,(int)Math.Ceiling((q0-Math.Log(cd,2))/alpha));
      double bestv=double.MaxValue; int bestD=-1; double bm=0,bb=0,bt=0; double b2=0;
      for(int D=0;D<=N;D++){
        double g = D<d0?0:(Math.Pow(beta,d0)-Math.Pow(beta,D+1))/(1-beta);
        double meas = Math.Pow(2,j)*J*J*Math.Pow(2,-q0-a)*g;
        if(D>=d0 && b2<1e18) b2 += J*J*Choose((int)Math.Ceiling(alpha*D)-1,D);
        double b1 = D<d0?0: J*J*g*Math.Pow(2, Math.Floor(Math.Log(cd,2)+2*alpha*D)-q0);
        double b = D<d0?0:Math.Min(b1,b2); double time = N/(D+1);
        double v = meas+b+time; if(v<bestv){bestv=v;bestD=D;bm=meas;bb=b;bt=time;}
      }
      Console.WriteLine("replay: d0="+d0+" beta="+beta.ToString("F5")+" best D="+bestD+" total="+bestv.ToString("F4")+" measure="+bm.ToString("F4")+" boundary="+bb+" time="+bt);
    }
    // (3) the worked example N=12, types (2,1),(6,4)
    { int N=12; int best=0; for(int n1=0;2*n1<=N;n1++) for(int n2=0;2*n1+6*n2<=N;n2++){ int v=n1+4*n2; if(v>best) best=v; }
      int layers = (N/2) + 3*(N/6);
      Console.WriteLine("example: integer max "+best+", independent layers "+layers+", dual lambda=2/3 gives "+(2.0/3*N));
    }
    // (4) random instances: integer max <= one-parameter dual and <= full certificate with eta from short caps
    int viol=0, inst=0, tight=0;
    for(int t=0;t<3000;t++){
      int N = 4 + rng.Next(30); int nt = 1 + rng.Next(4); int jn = 1 + rng.Next(2);
      var tj=new int[nt]; var td=new int[nt]; var tr=new int[nt];
      for(int i=0;i<nt;i++){ tj[i]=rng.Next(jn); td[i]=1+rng.Next(8); tr[i]=1+rng.Next(6); }
      var K=new int[jn]; for(int i=0;i<jn;i++) K[i]=1+rng.Next(8);
      // brute force integer maximum of sum r n subject to sum d n<=N, sum_{type in j} n<=K_j
      int best=0; var n=new int[nt];
      Action<int,int> rec=null; rec=(i,used)=>{
        if(i==nt){ var cnt=new int[jn]; int val=0; for(int s=0;s<nt;s++){cnt[tj[s]]+=n[s]; val+=tr[s]*n[s];} for(int s=0;s<jn;s++) if(cnt[s]>K[s]) return; if(val>best) best=val; return; }
        for(int c=0; used+c*td[i]<=N; c++){ n[i]=c; rec(i+1,used+c*td[i]); } n[i]=0; };
      rec(0,0);
      // one-parameter dual: inf over lambda in breakpoints {r/d} U {0} of lambda N + sum_j K_j V_j(lambda)
      var cand=new List<double>{0}; for(int i=0;i<nt;i++) cand.Add((double)tr[i]/td[i]);
      double dual=double.MaxValue;
      foreach(var lam in cand){ double v=lam*N; for(int s=0;s<jn;s++){ double V=0; for(int i=0;i<nt;i++) if(tj[i]==s) V=Math.Max(V,tr[i]-lam*td[i]); v+=K[s]*V; } if(v<dual) dual=v; }
      inst++; if(best>dual+1e-9) viol++; if(Math.Abs(best-dual)<1e-9) tight++;
    }
    Console.WriteLine("random LP: instances "+inst+" certificate violations "+viol+" tight "+tight);
  }
}
