using System; using System.Collections.Generic; using System.Linq;
class P { static void Main(){
  const int D=27; long M=1L<<D; int N=16384; int[] c=new int[8]; int[] o=new int[8]; var setA=new HashSet<long>(); var setB=new HashSet<long>();
  for(int i=0;i<N;i++){ long r=103+8192L*i; long x=r,p3=1; int jd=0,jm=0,jmAny=0; // first descent step, first meeting step
    for(int j=1;j<=D;j++){ if((x&1)==1){x=(3*x+1)/2;p3*=3;} else x/=2; long L=p3*(1L<<(D-j));
      if(jd==0&&x<r&&L<M) jd=j; if(jm==0&&x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r&&2*L<3*M) jm=j; } }
    bool desc=jd>0, meet=jm>0;
    // a: meeting strictly first
    bool a=meet&&(!desc||jm<jd); bool b=meet&&(!desc||jm<=jd);
    // c: depth-first certificate: smallest d' <=27 such that class r mod 2^d' certified (use own-depth test)
    int first=0; for(int d=14;d<=27&&first==0;d++){ long rr=r&((1L<<d)-1); long y=rr,q3=1; bool ds=false,ms=false; long Md=1L<<d; for(int j=1;j<=d;j++){ if((y&1)==1){y=(3*y+1)/2;q3*=3;} else y/=2; long L=q3*(1L<<(d-j)); if(y<rr&&L<Md) ds=true; if(y%3==2){ long m=(2*y-1)/3; if(m>0&&m<rr&&2*L<3*Md) ms=true; } } if(ds||ms){ first=d; if(!ds&&ms) {setB.Add(r); c[2]++; if(desc) o[2]++;} } }
    if(a) setA.Add(r); if(a){c[0]++; if(desc)o[0]++;} if(b){c[1]++; if(desc)o[1]++;}
  }
  Console.WriteLine($"sets equal: {setA.SetEquals(setB)}"); Console.WriteLine($"meeting strictly before first descent: {c[0]} (with some descent {o[0]}); meeting at or before: {c[1]} ({o[1]}); first-certified prefix is meeting-only: {c[2]} (child has own descent {o[2]})");
}}
