using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
class P {
  static long Pw(long b,int e){long r=1;while(e-->0)r*=b;return r;}
  static List<(int len,int odd,long A)> Words(int D){var L=new List<(int,int,long)>();for(int k=0;k<=D;k++)for(long w=0;w<(1L<<k);w++){long A=0;int a=0;for(int i=0;i<k;i++)if(((w>>i)&1)==1){A=3*A+(1L<<i);a++;}L.Add((k,a,A));}return L;}
  static long Gcd(long a,long b){while(b!=0){(a,b)=(b,a%b);}return a<0?-a:a;}
  // does a positive m<x with S^l(m)=y exist, l<=depth
  static bool Back(long y,int depth,long x){ if(y>0&&y<x)return true; if(depth==0)return false;
    if(Back(2*y,depth-1,x))return true; if(y%3==2&&Back((2*y-1)/3,depth-1,x))return true; return false;}
  static bool Direct(long x,int D){long y=x;for(int j=1;j<=D;j++){y=(y&1)==1?(3*y+1)/2:y/2;if(y<x)return true;}return false;}
  static bool Two(long x,int D){long y=x;for(int j=0;j<=D;j++){if(Back(y,D,x))return true;y=(y&1)==1?(3*y+1)/2:y/2;}return false;}
  // reverse only: word v, 1<=len<=D, 2^len<3^b
  static bool Rev(long x,int D){return RevR(x,x,0,0,D);}
  static bool RevR(long y,long x,int l,int b,int D){ if(l>=1&&(1L<<l)<Pw(3,b)&&y>0&&y<x)return true; if(l==D)return false;
    if(RevR(2*y,x,l+1,b,D))return true; if(y%3==2&&RevR((2*y-1)/3,x,l+1,b+1,D))return true; return false;}
  static void Main(){
    foreach(int D in new[]{1,2,3,4,5,6,7,8}){
      long M=Pw(6,D), HD=M-Pw(4,D)+1;
      var W=Words(D);
      // max |C|
      long maxC=0;foreach(var u in W)foreach(var v in W){long C=(1L<<v.len)*u.A-(1L<<u.len)*v.A;if(Math.Abs(C)>maxC)maxC=Math.Abs(C);}
      // affine union
      var two=new bool[M];var dir=new bool[M];var rev=new bool[M];long pairs=0;
      var seen=new HashSet<(long,long)>();
      // residue of x mod 2^j for each forward word
      var Wj=new List<(int len,int odd,long A,long r)>();
      foreach(var u in W){long mod=1L<<u.len;long p=Pw(3,u.odd);long r=0;for(r=0;r<mod;r++)if((p*r+u.A)%mod==0)break;Wj.Add((u.len,u.odd,u.A,r));}
      foreach(var u in Wj)foreach(var v in W){
        long P2=(1L<<v.len)*Pw(3,u.odd), Q=(1L<<u.len)*Pw(3,v.odd); long C=(1L<<v.len)*u.A-(1L<<u.len)*v.A; // m=(P2 x + C)/Q
        long alpha=P2-Q; if(!(alpha<0||(alpha==0&&C<0)))continue;
        // conditions: x = r mod 2^len ; 3^b | 2^l 3^a x + C
        long t2=1L<<u.len; long t3=Pw(3,Math.Max(0,v.odd-u.odd)); long g=Pw(3,Math.Min(u.odd,v.odd));
        long b3=Pw(3,v.odd);
        long s=-1;for(long z=0;z<t3;z++){ if(((P2%b3)*z+C%b3)%b3==0){s=z;break;} }
        if(s<0)continue;
        long period=t2*t3; long x0=-1;for(long z=u.r;z<period;z+=t2)if(z%t3==s){x0=z;break;}
        pairs++;
        if(!seen.Add((x0,period)))continue;
        for(long x=x0;x<M;x+=period){two[x]=true;}
      }
      // direct (empty v) and reverse-only (empty u)
      foreach(var u in Wj){ long P2=Pw(3,u.odd),Q=1L<<u.len; if(u.len>=1&&P2<Q){for(long x=u.r;x<M;x+=Q)dir[x]=true;} }
      foreach(var v in W){ if(v.len<1)continue; long P2=1L<<v.len,Q=Pw(3,v.odd); if(!(P2<Q))continue; long s=-1;for(long z=0;z<Q;z++)if(((P2%Q)*z-v.A%Q+Q)%Q==0){s=z;break;} for(long x=s;x<M;x+=Q)rev[x]=true; }
      Console.WriteLine($"D={D} M={M} H_D={HD} max|C|={maxC} 6^D-4^D={M-Pw(4,D)} acceptedPairs={pairs} distinctCylinders={seen.Count}");
      if(D<2)continue;
      long[] c=new long[10];
      for(long r=0;r<M;r++){int cls=(int)(r%12);if(cls!=3&&cls!=7)continue;int o=cls==3?0:1;
        if(dir[r])c[0+o]++; if(rev[r])c[2+o]++; if(rev[r]&&!dir[r])c[4+o]++; if(two[r])c[6+o]++; if(two[r]&&!dir[r])c[8+o]++;}
      string[] nm={"direct","reverse","reverse-direct","two","two-direct"};
      for(int i=0;i<5;i++)Console.WriteLine($"  {nm[i]}: class3={c[2*i]} class7={c[2*i+1]} total={c[2*i]+c[2*i+1]}");
      var mask=new byte[M];for(long r=0;r<M;r++){int cls=(int)(r%12);if((cls==3||cls==7)&&two[r]&&!dir[r])mask[r]=1;}
      Console.WriteLine($"  affine mask sha256={Convert.ToHexString(SHA256.HashData(mask)).ToLower()}");
      if(D==4||D==6||D==8){
        // independent brute force at q=1,2,1000,100000
        foreach(long q in new long[]{1,2,1000,100000}){
          long diff=0,diffRev=0;
          for(long r=0;r<M;r++){int cls=(int)(r%12);if(cls!=3&&cls!=7)continue;long x=q*M+r;
            bool d=Direct(x,D);bool e=!d&&Two(x,D); if(d!=dir[r])diff++; if((e?1:0)!=mask[r])diff++; if(Rev(x,D)!=rev[r])diffRev++;}
          Console.WriteLine($"  brute q={q}: direct/gain mismatches={diff} reverse mismatches={diffRev}");
        }
        // behaviour below the threshold
        long last=-1,count=0,cd=0,cr=0;
        for(long x=1;x<M;x++){int cls=(int)(x%12);if(cls!=3&&cls!=7)continue;bool d=Direct(x,D);bool e=!d&&Two(x,D);if((e?1:0)!=mask[x]){last=x;count++;} if(d!=dir[x])cd++; if(Rev(x,D)!=rev[x])cr++;}
        Console.WriteLine($"  x<M direct mismatches={cd}, reverse mismatches={cr}");
        Console.WriteLine($"  starts x<M (classes 3,7) disagreeing with mask: {count}, largest={last}");
      }
      if(D==8){
        // greedy disjoint compression, moduli 2^a 3^b, 2<=a<=D, 1<=b<=D, increasing
        var qs=new List<(long q,int a,int b)>();for(int a=2;a<=D;a++)for(int b=1;b<=D;b++)qs.Add(((1L<<a)*Pw(3,b),a,b));qs.Sort();
        var asg=new bool[M];var cyl=new List<(long r,long q)>();
        foreach(var (q,a,b) in qs){for(long r=0;r<q;r++){bool all=true,over=false;for(long x=r;x<M;x+=q){if(mask[x]==0){all=false;break;}if(asg[x]){over=true;break;}}
              if(all&&!over){cyl.Add((r,q));for(long x=r;x<M;x+=q)asg[x]=true;}}}
        long left=0;for(long x=0;x<M;x++)if(mask[x]==1&&!asg[x])left++;
        Console.WriteLine($"  gain cylinders={cyl.Count} class3={cyl.Count(z=>z.r%12==3)} class7={cyl.Count(z=>z.r%12==7)} unassigned={left} measure={cyl.Sum(z=>M/z.q)}");
        foreach(var z in cyl)Console.Write($"{z.r} mod {z.q}; ");Console.WriteLine();
      }
    }
  }
}
