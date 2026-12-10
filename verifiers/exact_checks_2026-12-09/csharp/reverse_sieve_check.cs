// 2026-12-03 (Claude): second reading of the source-affordable reverse connector sieve.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Sieve {
  public static string Run(){
    var sb=new StringBuilder();
    // example z=63, x=81, y=q=244, all prescribed exponents 1
    var pairs=new List<string>(); int c0=0;
    for(int k=1;k<=8;k++){ BigInteger B=1; for(int i=1;i<=k;i++) B=2*B+BigInteger.Pow(3,i); BigInteger m3=BigInteger.Pow(3,k+1);
      for(int d=1;d<200000;d++){ var r=(BigInteger.ModPow(2,d+k,m3*3)*244-B)%(m3*3); if(r<0) r+=m3*3; if(r%m3!=0 || r==0) continue;
        var a=(BigInteger.Pow(2,d)*244-1)/3; bool ok=a>=81; for(int i=1;i<=k&&ok;i++){ var n=2*a-1; if(n%3!=0){ ok=false; break; } a=n/3; if(a<81) ok=false; } if(!ok) continue;
        if(a%3==0) continue; long c=Math.Max(1,d+k+1-2*(k+1)); // least j with 2^j (v+1) <= 3^j*64
        var v1=a+1; int j=(int)Math.Max(0,Math.Floor((BigInteger.Log(v1)-Math.Log(64))/Math.Log(1.5))-2); while(BigInteger.Pow(2,j)*v1>BigInteger.Pow(3,j)*64) j++;
        c=Math.Max(c,j); pairs.Add("("+d+","+(c+k+1)+")"); break; }
      // c = 0: 2^(d+k)*244 = 3^(k+1)*63 + B must be solvable
      var rhs=m3*63+B; if(rhs%244==0){ var t=rhs/244; if(t.IsPowerOfTwo) c0++; } }
    sb.AppendLine("pairs (least d, necessary odd count) k=1..8: "+string.Join(" ",pairs)+"; source-equality solutions: "+c0);
    // identities and necessary inequalities on actual segments of normalized successes
    long segs=0,bad=0,paths=0;
    for(int x=5;x<=401;x+=2){ long q=3*x+1; for(long z=(2*x-1+2)/3; z<x; z++){ if((z&1)==0) continue; var v=new List<long>{z}; long c=z; bool ok=false; for(int i=0;i<2000;i++){ c=(c&1)==1?(3*c+1)/2:c/2; if(c<x) break; v.Add(c); if(c==q){ ok=true; break; } } if(!ok) continue; paths++;
        var odd=new List<int>(); for(int i=0;i<v.Count-1;i++) if((v[i]&1)==1) odd.Add(i); int b=odd.Count;
        for(int iy=1;iy<b;iy++){ int py=odd[iy]; long y=v[py]; if(y%3==0) continue; int by=b-iy, ell=v.Count-1-py; int d=py-odd[iy-1];
          BigInteger Bk=1; int Ek=0; for(int k=0;iy-1-k>=0;k++){ int pa=odd[iy-1-k]; if(k>0){ int e=odd[iy-k]-pa; Bk=BigInteger.Pow(2,e)*Bk+BigInteger.Pow(3,k); Ek+=e; }
              int cc=iy-1-k; BigInteger a=v[pa]; segs++;
              if(BigInteger.Pow(3,k+1)*a != BigInteger.Pow(2,d+Ek)*y - Bk) bad++;
              if(cc>0 && a%3==0) bad++;
              if(!(d <= cc+2*(k+1+by)-Ek-ell-1)) bad++;
              if(!(BigInteger.Pow(2,cc)*(a+1) <= BigInteger.Pow(3,cc)*(z+1))) bad++; } } } }
    sb.AppendLine("normalized successes "+paths+", actual reverse segments "+segs+", failures "+bad);
    return sb.ToString(); }
}
