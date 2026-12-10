using System; using System.Collections.Generic; using System.Numerics;
public static class Rise5 {
  const double Z0=6000000.0; static int K, best, found; static long nodes, cap; static string witness=""; static bool stopped;
  static double[] S=new double[64], B=new double[64];
  static bool Verify(long z,int steps){ BigInteger n=z, mn=-1, zz=z, top=(3*zz+1)/2; var seen=new HashSet<BigInteger>(); var hx=new List<BigInteger>(); for(int s=1;s<=steps;s++){ n=n.IsEven? n/2:(3*n+1)/2; if(mn<0||n<mn) mn=n; bool f=seen.Add(n); if(n.IsEven && n%3==1 && f){ BigInteger x=(n-1)/3; if(!x.IsEven && x>zz && x<=top && mn>=x) hx.Add(x); } }
    var len=new int[hx.Count]; int bst=0; for(int i=0;i<hx.Count;i++){ len[i]=1; for(int t=0;t<i;t++) if(hx[t]<hx[i] && len[t]+1>len[i]) len[i]=len[t]+1; bst=Math.Max(bst,len[i]); } return bst>=K; }
  // narrow [lo,hi] by a*z >= b, with slack so that no true solution is lost
  static bool Cut(ref double lo,ref double hi,double a,double b,double scale){ double eps=1e-9*scale; if(a>eps){ double v=(b-eps*1.0)/a; v=v-Math.Abs(v)*1e-9-1; if(v>lo) lo=v; } else if(a<-eps){ double v=(b-eps)/a; v=v+Math.Abs(v)*1e-9+1; if(v<hi) hi=v; } else { if(b>Math.Abs(b)*1e-9+scale*1e-9*hi && b>1) return false; } return lo<=hi && hi>Z0; }
  // numerator N = 3^o r + C (mod 2^64); parity of state j is bit j
  static int MinRest(int r){ return ((r+1)/2)*6 + (r/2)*9; }
  static void Dfs(int j,long r,ulong N,ulong P,int c3,int o,double lo,double hi,int hits,int lh,bool prev6){
    if(stopped || j>=best) return; if(++nodes>cap){ stopped=true; return; }
    { int next = hits==0 ? Math.Max(j,6) : Math.Max(j, lh+(prev6?9:6)); if(next + MinRest(K-hits-1) > best-1) return; }
    for(int letter=(j==0?1:0); letter<2; letter++){
      long r2=r; ulong N2=N; if((int)((N>>j)&1UL)!=letter){ r2=r+(1L<<j); N2=N+(P<<j); }
      bool canHit = letter==0 && j>0 && o>0 && ((c3*((j&1)==0?1:2))%3)==1;
      for(int sel=0; sel<(canHit?2:1); sel++){
        double L=lo,H=hi; int h=hits, l=lh; bool p6=prev6;
        if(sel==1){ double s=S[j], b=B[j];
          if(l>0){ int len=j-l; if(!(len>=9 || (len==6 && !p6))) continue; p6 = (len==6); }
          if(!Cut(ref L,ref H,s-3.0,7.0-b,s+3)) continue;
          if(!Cut(ref L,ref H,4.5-s,b-2.5,s+4.5)) continue;
          bool dead=false; for(int i=1;i<j;i++){ if(!Cut(ref L,ref H,S[i]-s/3.0,(b-1.0)/3.0-B[i],S[i]+s)) { dead=true; break; } } if(dead) continue;
          if(l>0 && !Cut(ref L,ref H,s-S[l],B[l]-b+0.5,s+S[l])) continue;
          h++; l=j; }
        double mod=Math.Pow(2,j+1); double low=Math.Max(L,Z0+1); double k=Math.Ceiling((low-r2)/mod); if(k<0)k=0; if(r2+k*mod>H) continue;
        if(h>=K){ if(j<best){ for(int t=0;t<3;t++){ long z=r2+(long)(k+t)*(1L<<(j+1)); if(z<=H && Verify(z,j)){ best=j; witness="z="+z; found++; break; } } } continue; }
        int j1=j+1; if(j1>=best) continue;
        ulong N3= letter==0? N2 : 3UL*N2+(1UL<<j); ulong P3= letter==0? P : 3UL*P; int c3n= letter==0? c3 : (int)((3*c3+(1L<<j)%3)%3); int o2=o+letter;
        S[j1]= letter==0? S[j]/2 : S[j]*1.5; B[j1]= letter==0? B[j]/2 : (3*B[j]+1)/2;
        double L2=L,H2=H;
        if(!Cut(ref L2,ref H2,S[j1]-1.0,2.0-B[j1],S[j1]+1)) continue;
        if(l>0 && !Cut(ref L2,ref H2,S[j1]-S[l]/3.0,(B[l]-1.0)/3.0-B[j1],S[j1]+S[l])) continue;
        Dfs(j1,r2,N3,P3,c3n,o2,L2,H2,h,l,p6);
      }
    }
  }
  public static string Run(int k,int limit,long nodeCap){ K=k; best=limit+1; nodes=0; found=0; witness=""; cap=nodeCap; stopped=false; S[0]=1; B[0]=0;
    Dfs(0,1,1UL,1UL,0,0,3.0,1e30,0,0,false);
    return "k="+k+" within "+limit+": "+(best<=limit? best+" "+witness : "none")+(stopped?" (STOPPED at node cap)":"")+", nodes "+nodes; }
}

