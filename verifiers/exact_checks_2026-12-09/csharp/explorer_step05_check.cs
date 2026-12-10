// 2026-12-02 (Claude): independent check of the explorer step-05 accounting (C83, C84, C81).
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Step05 {
  static long T(long x){ return (x&1)==1 ? (3*x+1)/2 : x/2; }
  static bool InitialC08(long n){ // k=v2(n+1), cofactor = (-1)^k mod 4, evaluated for k<=9 inside period 2^11*81
    long m=n+1; int k=0; while((m&1)==0){ m>>=1; k++; } if(k>9) return false; return (m%4)==((k%2==0)?1:3); }
  static bool Pilot(long n){ return n%192==47 || n%576==175 || n%5184==303 || n%5184==1711; }
  static bool R4(long n){ return n%4==1 || n%16==3 || n%32==11 || n%32==23 || InitialC08(n) || n%3==2 || Pilot(n)
      || n%128==7 || n%128==59 || n%256==39; }
  static bool C83(long n){ return n%2304==103; }
  static bool C84(long n){ return n%20736==6247; }
  static bool C81(long n){ return n%1024==615; }
  public static string Run(){
    var sb=new StringBuilder(); long P=165888; int r4=0,r5=0,only=0,comb=0,par=0,parR4=0,parR5=0,parC=0,tgt=0,tgtR4=0,tgtR5=0,tgtC=0,p27=0,p27c=0,pil=0,pilc=0;
    for(long n=1;n<P;n+=2){
      bool a=R4(n), b=a||C83(n)||C84(n), c=a||C81(n), d=b||C81(n);
      if(a) r4++; if(b) r5++; if(c) only++; if(d) comb++;
      if(n%32==7){ par++; if(a) parR4++; if(b) parR5++; if(d) parC++; }
      if(n%768==103){ tgt++; if(a) tgtR4++; if(b) tgtR5++; if(d) tgtC++; }
      if(n%32==27){ p27++; if(d) p27c++; }
      if(n%64==47){ pil++; if(d) pilc++; }
    }
    sb.AppendLine("odd residues "+(P/2)+": r4="+r4+" r5="+r5+" C81only="+only+" combined="+comb);
    sb.AppendLine("with tail 54: r4="+(r4+54)+" r5="+(r5+54)+" C81only="+(only+54)+" combined="+(comb+54)+" of 82944");
    sb.AppendLine("parent 7 mod 32: r4 "+parR4+"/"+par+" r5 "+parR5+"/"+par+" combined "+parC+"/"+par);
    sb.AppendLine("target 103 mod 768: r4 "+tgtR4+"/"+tgt+" r5 "+tgtR5+"/"+tgt+" combined "+tgtC+"/"+tgt);
    sb.AppendLine("parent 27 mod 32: "+p27c+"/"+p27+"  pilot 47 mod 64: "+pilc+"/"+pil);
    var u5=new List<int>(); for(int h=0;h<27;h++){ long n=103+768L*h; if(!(h%3==0 || h%27==8)) u5.Add(h); }
    sb.AppendLine("r5 residual h mod 27 ("+u5.Count+"): "+string.Join(",",u5));
    var u=new List<int>(); for(int h=0;h<108;h++){ if(!(h%3==0 || h%27==8 || h%4==2)) u.Add(h); }
    sb.AppendLine("combined residual h mod 108 ("+u.Count+"): "+string.Join(",",u));
    var rem=new List<long>(); for(long n=103;n<20736;n+=768){ if(!(C83(n)||C84(n))) rem.Add(n); } sb.AppendLine("residual mod 20736: "+string.Join(",",rem));
    int bad=0;
    for(long q=0;q<3000;q++){
      long n=103+2304*q, m=91+2048*q; long x=m; for(int i=0;i<3;i++) x=T(x); if(x!=n || n-m!=12+256*q || m<=0) bad++;
      n=6247+20736*q; m=4935+16384*q; x=m; var w=""; for(int i=0;i<6;i++){ w+=(x&1); x=T(x);} if(x!=n || w!="111010" || n-m!=1312+4352*q) bad++;
      n=615+1024*q; m=519+864*q; x=n; w=""; for(int i=0;i<10;i++){ w+=(x&1); x=T(x);} long y=m; var v=""; for(int i=0;i<5;i++){ v+=(y&1); y=T(y);}
      if(x!=y || x!=1316+2187*q || w!="1110111100" || v!="11101" || n-m!=96+160*q) bad++;
      n=103+768*q; x=n; w=""; for(int i=0;i<8;i++){ w+=(x&1); x=T(x); if(x<=n) bad++; } if(w!="11101111" || x!=890+6561*q) bad++;
    }
    sb.AppendLine("trajectory failures (q<3000): "+bad);
    // bounded affine reverse searches
    var level=new List<long[]>{ new long[]{890,6561} }; long states=1, qual=0;
    for(int d=1;d<=22;d++){ var next=new List<long[]>(); foreach(var s in level){ long a=s[0],b=s[1];
          next.Add(new long[]{2*a,2*b}); if(a%3==2 && b%3==0) next.Add(new long[]{(2*a-1)/3,2*b/3}); }
        states+=next.Count; foreach(var s in next) if(s[0]>0 && s[0]<103 && s[1]<=768) qual++; level=next; if(level.Count>3000000) break; }
    sb.AppendLine("from 890+6561h, inverse length <=22: states "+states+", qualifying "+qual);
    long[][] ends={ new long[]{103,768},new long[]{155,1152},new long[]{233,1728},new long[]{350,2592},new long[]{175,1296},new long[]{263,1944},new long[]{395,2916},new long[]{593,4374},new long[]{890,6561} };
    long tot=0, q2=0;
    foreach(var e in ends){ var lv=new List<long[]>{e}; tot++;
      for(int d=1;d<=18;d++){ var nx=new List<long[]>(); int rest=18-d; foreach(var s in lv){ long a=s[0],b=s[1];
            if(2*b <= 768*BigInteger.Pow(3,rest)) nx.Add(new long[]{2*a,2*b}); if(a%3==2 && b%3==0) nx.Add(new long[]{(2*a-1)/3,2*b/3}); }
          tot+=nx.Count; foreach(var s in nx) if(s[0]>0 && s[0]<103 && s[1]<=768) q2++; lv=nx; } }
    sb.AppendLine("nine endpoints, inverse <=18 with slope pruning: states "+tot+", qualifying "+q2);
    return sb.ToString();
  }
}
