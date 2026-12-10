using System; using System.Collections.Generic; using System.Text;
public static class Rise {
  const long Z0=6000000; static int K; static int best; static long nodes, found; static string witness="";
  static long[] C=new long[64]; static int[] O=new int[64]; static long[] P3=new long[40];
  static decimal CeilDiv(decimal a, decimal b){ return Math.Ceiling(a/b); }
  // state i value (3^O[i] z + C[i]) / 2^i
  static bool Meet(long r,int j,decimal lo,decimal hi,out decimal z){ decimal mod=(decimal)(1L<<(j+1)); decimal low=Math.Max(lo,(decimal)Z0+1); decimal k=Math.Ceiling((low-r)/mod); if(k<0)k=0; z=r+k*mod; return z<=hi; }
  static bool Simulate(decimal zd,int steps){ long z=(long)zd; long n=z, mn=long.MaxValue; var seen=new HashSet<long>(); long top=(3*z+1)/2;
    var hx=new List<long>(); for(int s=1;s<=steps;s++){ n=(n&1)==0? n/2:(3*n+1)/2; if(n<mn) mn=n; bool f=seen.Add(n); if((n&1)==0 && n%3==1 && f){ long x=(n-1)/3; if((x&1)==1 && x>z && x<=top && mn>=x) hx.Add(x); } }
    var len=new int[hx.Count]; int bst=0; for(int i=0;i<hx.Count;i++){ len[i]=1; for(int t=0;t<i;t++) if(hx[t]<hx[i] && len[t]+1>len[i]) len[i]=len[t]+1; bst=Math.Max(bst,len[i]); } return bst>=K; }
  static void Dfs(int j,long r,decimal lo,decimal hi,int hits,int lastHit){
    nodes++;
    if(j>=best) return;
    // choose next letter
    for(int letter=(j==0?1:0);letter<2;letter++){
      // parity of state j for representative r
      long o=O[j]; decimal val=((decimal)P3[o]*r + C[j]); long two=1L<<j; long st=(long)(val/two); long r2=r; if((st&1)!=letter) r2=r+two;
      int hits2=hits, last2=lastHit; 
      // option: select state j as a hit (it must be even, i.e. letter 0, and 1 mod 3)
      int opts=1; if(letter==0 && j>0 && o>0){ long c3=C[j]%3; long inv=(j%2==0)?1:2; if((c3*inv)%3==1) opts=2; }
      for(int sel=0;sel<opts;sel++){
        decimal L=lo,H=hi; int h=hits, lh=lastHit;
        if(sel==1){
          decimal two2=(decimal)two; decimal p=(decimal)P3[o], c=C[j];
          // y >= 3z+7  <=> z(p - 3*2^j) >= 7*2^j - c
          decimal a=p-3*two2, b=7*two2-c; if(a>0) L=Math.Max(L,CeilDiv(b,a)); else if(a<0) H=Math.Min(H,Math.Floor(b/a)); else continue;
          // 2y <= 9z+5  <=> z(9*2^j - 2p) >= 2c - 5*2^j
          a=9*two2-2*p; b=2*c-5*two2; if(a>0) L=Math.Max(L,CeilDiv(b,a)); else if(a<0) H=Math.Min(H,Math.Floor(b/a)); else continue;
          // all states i<=j at least (y-1)/3
          bool dead=false; for(int i=1;i<=j && !dead;i++){ decimal f=(decimal)(1L<<(j-i)); a=3*f*(decimal)P3[O[i]]-p; b=c-two2-3*f*(decimal)C[i]; if(a>0) L=Math.Max(L,CeilDiv(b,a)); else if(a<0) H=Math.Min(H,Math.Floor(b/a)); else if(b>0) dead=true; } if(dead) continue;
          if(lh>0){ // increasing: y_j > y_last
            decimal g=(decimal)(1L<<(j-lh)); a=p-g*(decimal)P3[O[lh]]; b=g*(decimal)C[lh]-c+1; if(a>0) L=Math.Max(L,CeilDiv(b,a)); else if(a<0) H=Math.Min(H,Math.Floor(b/a)); else if(b>0) continue; }
          h++; lh=j;
        }
        decimal zz; if(L>H || H<=Z0) continue; if(!Meet(r2,j,L,H,out zz)) continue;
        if(h>=K){ if(j<best){ if(Simulate(zz,j)){ best=j; witness="z="+zz; found++; } } continue; }
        // advance one step
        int j1=j+1; if(j1>=best) continue; O[j1]=O[j]+letter; C[j1]= letter==0? C[j] : 3*C[j]+(1L<<j);
        // next state must be >= z+2
        decimal L2=L,H2=H; decimal aa=(decimal)P3[O[j1]]-(decimal)(1L<<j1), bb=(decimal)(1L<<(j1+1))-(decimal)C[j1]; if(aa>0) L2=Math.Max(L2,CeilDiv(bb,aa)); else if(aa<0) H2=Math.Min(H2,Math.Floor(bb/aa)); else if(bb>0) continue;
        if(L2>H2 || H2<=Z0) continue;
        Dfs(j1,r2,L2,H2,h,lh);
      }
    }
  }
  public static string Run(int k,int limit){ K=k; best=limit+1; nodes=0; found=0; witness=""; P3[0]=1; for(int i=1;i<40;i++) P3[i]=3*P3[i-1]; C[0]=0; O[0]=0;
    Dfs(0,1,3,decimal.MaxValue/1000000m,0,0);
    return "k="+k+": earliest step for z>"+Z0+" within "+limit+": "+(best<=limit? best.ToString()+" "+witness : "none")+", nodes "+nodes; }
}

