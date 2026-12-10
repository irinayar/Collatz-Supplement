// Published copy: absolute paths of the author's machine were replaced by relative ones (place the named input in the working directory).
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Far {
  static BigInteger S, L2, L3, L45;
  static BigInteger LogS(int a,int b){ BigInteger num=a-b, den=a+b, sum=0, pn=num, pd=den; for(int j=0;j<400;j++){ BigInteger term=2*S*pn/(pd*(2*j+1)); sum+=term; pn*=num*num; pd*=den*den; if(2*S*pn/pd==0) break; } return sum; }
  public static string Margins(int H){ S=BigInteger.Pow(10,60); L2=LogS(2,1); L3=LogS(3,1); int bad=0; BigInteger err=BigInteger.Pow(10,20);
    // pieces: a ratio below 1 (resp. below 3) must stay below even after the largest correction a/(3z), z>6e6
    for(int l=1;l<=H;l++){ for(int shift=0;shift<=1;shift++){ BigInteger target = shift==0? 0 : L3; int a=(int)((l*L2+target)/L3); while(a*L3-l*L2-target<0) a++; a--; // largest a with ratio below target
          if(a<0||a>l) continue; BigInteger gap = target + l*L2 - a*L3; if(gap*18000000 <= a*S + err) bad++; } }
    // total product must not lie in (9/2, 9/2 e^{5/(9 z)}]
    int bad2=0; BigInteger T=2*L3-L2; for(int l=1;l<=H;l++){ int a=(int)((l*L2+T)/L3)+1; BigInteger over=a*L3-l*L2-T; while(over<=0){ a++; over=a*L3-l*L2-T; } if(a<=l && over*9*6000000 <= 5*S+err) bad2++; }
    return "H="+H+": piece margin failures "+bad+", product margin failures "+bad2; }
  public static string Run(int H){ S=BigInteger.Pow(10,60); L2=LogS(2,1); L3=LogS(3,1); L45=2*L3-L2; double s=Math.Pow(10,60);
    // later pieces: Pareto set (length increasing, excess strictly decreasing)
    var P=new List<int[]>(); var Pv=new List<double>(); double best=1e9; for(int l=2;l<=H;l++){ int a=(int)((l*L2)/L3)+1; if(l-a<2) continue; double lam=(double)(a*L3-l*L2)/s; if(lam<Math.Log(1.5) && lam<best){ best=lam; P.Add(new[]{l,a}); Pv.Add(lam); } }
    // first pieces: Pareto set of (length, log ratio)
    var F=new List<int[]>(); var Fv=new List<double>(); double bf=1e9; double l3d=(double)L3/s; for(int l=2;l<=H;l++){ int a=(int)((l*L2+L3)/L3)+1; if(a>l-1) continue; double v=(double)(a*L3-l*L2)/s; if(v<Math.Log(4.5) && v<bf){ bf=v; F.Add(new[]{l,a}); Fv.Add(v); } }
    var mu=new List<int>(); var cur=new double[H+1]; for(int i=0;i<=H;i++) cur[i]=1e9; cur[0]=0;
    double room=Math.Log(4.5);
    for(int k=1;;k++){
      // cur = minimal total excess of k-1 later pieces by total length
      int m=int.MaxValue; double slack=0; for(int i=0;i<F.Count;i++){ int l1=F[i][0]; double lim=room-Fv[i]; for(int len=0;len+l1<m && len<=H;len++){ if(cur[len]<lim){ m=len+l1; slack=lim-cur[len]; break; } } }
      if(m>H) break; mu.Add(m);
      var nxt=new double[H+1]; for(int i=0;i<=H;i++) nxt[i]=1e9; for(int len=0;len<=H;len++){ if(cur[len]>1.0) continue; for(int p=0;p<P.Count;p++){ int nl=len+P[p][0]; if(nl>H) break; double v=cur[len]+Pv[p]; if(v<nxt[nl]) nxt[nl]=v; } } cur=nxt; }
    var sb=new StringBuilder("later pieces: "); foreach(var p in P) sb.Append("("+p[0]+","+p[1]+") "); sb.AppendLine(); sb.AppendLine("first pieces: "+F.Count+", last "+F[F.Count-1][0]+","+F[F.Count-1][1]);
    sb.AppendLine("K_up("+H+") = "+mu.Count+", mu_k for k=34,35,50,100,200: "+mu[33]+","+mu[34]+","+(mu.Count>=50?mu[49]:0)+","+(mu.Count>=100?mu[99]:0)+","+(mu.Count>=200?mu[199]:0)+"; last mu "+mu[mu.Count-1]);
    var chk=new StringBuilder(); int[] known={6,17,28,44,55,66,93,112,131,150,177,196,215,234,261,280,299,318,345,364,383,402,429,448,467,486,513,532,551,635,719,803,887,971}; int dif=0; for(int i=0;i<34;i++) if(mu[i]!=known[i]) dif++; sb.AppendLine("differences from the first 34: "+dif);
    System.IO.File.WriteAllText(@"mu.csv",string.Join(",",mu));
    return sb.ToString(); }
}

