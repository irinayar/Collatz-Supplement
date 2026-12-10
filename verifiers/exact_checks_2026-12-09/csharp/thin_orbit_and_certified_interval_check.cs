using System; using System.Collections.Generic;
class P {
  static double H(double b) => -b*Math.Log2(b)-(1-b)*Math.Log2(1-b);
  static void Main() {
    // exponent: H(beta) = beta*log2(3)
    double lo=0.5, hi=0.9; for (int i=0;i<200;i++){ double m=(lo+hi)/2; if (H(m) > m*Math.Log2(3)) lo=m; else hi=m; }
    double th=H(lo), c=1-th; Console.WriteLine($"beta {lo:F6} theta {th:F6} c {c:F6} 4/c {4/c:F2}");
    foreach (double L in new[]{ Math.Log(35.2)/c, 0.0 }) {}
    Console.WriteLine($"log2 x for S<3ln3: {Math.Log2((4/c)/(3*Math.Log(3)))/c:F1}; for S<3ln2: {Math.Log2((4/c)/(3*Math.Log(2)))/c:F1}");
    // T^k(r) < 3^b for r < 2^k, and size of the image of [0,2^(D+1)) under T^D
    for (int D=10; D<=22; D+=4) {
      var img = new HashSet<long>(); long bad=0;
      for (long n=0;n<(2L<<D);n++){ long v=n; int b=0; for (int j=0;j<D;j++){ if((v&1)==1){v=(3*v+1)/2;b++;} else v/=2; } img.Add(v); if (n<(1L<<D) && v >= (long)Math.Round(Math.Pow(3,b))) bad++; }
      int w=(int)Math.Floor(lo*D); double tail=0, c0=1; for (int i=0;i<=D;i++){ if(i>w) tail+=c0; c0=c0*(D-i)/(i+1); }
      Console.WriteLine($"D={D}: T^D(r)>=3^b count {bad}; image {img.Count} <= {2*Math.Pow(3,w)+2*tail:F0}");
    }
    // certified interval [B, B+2^31), B = 2075*2^60
    var sw = System.Diagnostics.Stopwatch.StartNew();
    UInt128 B = (UInt128)2075 << 60; const int K=24; long per = 1L<<K, lifts = 1L<<(31-K);
    long starts=0, followed=0, fail=0; int maxTau=0; UInt128 maxH=0;
    var p3 = new UInt128[64]; p3[0]=1; for (int i=1;i<64;i++) p3[i]=p3[i-1]*3;
    var as_ = new int[K+1]; var cs = new UInt128[K+1];
    for (long r=0;r<per;r++) {
      long v=r; int a=0; UInt128 C=0; int cross=0; as_[0]=0; cs[0]=0;
      for (int j=1;j<=K;j++){ if((v&1)==1){v=(3*v+1)>>1; C=3*C+((UInt128)1<<(j-1)); a++;} else v>>=1; as_[j]=a; cs[j]=C; if (p3[a] < ((UInt128)1<<j)) { cross=j; break; } }
      UInt128 nmin = B + (ulong)r, nmax = nmin + (ulong)((lifts-1)*per);
      int upto = cross>0 ? cross : K; UInt128 hi2 = 0;
      for (int j=0;j<=upto;j++){ UInt128 val = (p3[as_[j]]*nmax + cs[j]) >> j; if (val>hi2) hi2=val; }
      if (hi2>maxH) maxH=hi2;
      if (cross>0) {
        if (!(((p3[a]*nmin + C)>>cross) < nmin) || !(((p3[a]*nmax + C)>>cross) < B)) fail++;
        if (cross>maxTau) maxTau=cross; starts+=lifts; continue;
      }
      for (long t=0;t<lifts;t++) {
        UInt128 n = nmin + (ulong)(t*per); UInt128 z = (p3[a]*n + C) >> K; int s=K;
        while (z >= n && s < 2000) { if (((ulong)z & 1)==1) { z = (3*z+1)>>1; if (z>maxH) maxH=z; } else z>>=1; s++; }
        if (!(z < B)) fail++; if (s>maxTau) maxTau=s; starts++; followed++;
      }
    }
    Console.WriteLine($"interval: starts {starts}, followed {followed}, failures {fail}, max first descent {maxTau}, max state {maxH} [{sw.Elapsed.TotalSeconds:F0}s]");
    // extremal pair
    UInt128 zz = UInt128.Parse("2392312122061173204251"), x = zz+2, q = 3*x+1, y = zz; int st=0;
    while (y!=q && (st==0 || y>=x) && st<2000) { y = ((ulong)y&1)==1 ? (3*y+1)>>1 : y>>1; st++; }
    Console.WriteLine($"pair: target {q}, resolution at step {st}, value {y}, target hit {y==q}");
  }
}