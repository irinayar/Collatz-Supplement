using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
class P {
  static BigInteger S(BigInteger n)=>n.IsEven?n/2:(3*n+1)/2;
  static BigInteger It(BigInteger n,int k){for(int i=0;i<k;i++)n=S(n);return n;}
  static string Word(BigInteger n,int k){var s="";for(int i=0;i<k;i++){s+=n.IsEven?"0":"1";n=S(n);}return s;}
  static long checks=0; static void Need(bool b,string m){checks++;if(!b)throw new Exception(m);}
  static void Main(){
    var ts=new List<BigInteger>{0,1,2,3,7,50,1000,BigInteger.Pow(10,100),BigInteger.Pow(2,501)+17};
    // C08
    for(int k=1;k<=40;k++)foreach(var t in ts){BigInteger a=k%2==0?1:3; var n=(BigInteger.One<<k)*a-1+(BigInteger.One<<(k+2))*t; var m=(n-1)/2;
      Need(Word(n,k+2)==new string('1',k)+"00","c08word"); Need(It(n,k+2)==It(m,k+1),"c08meet"); Need(m>0&&n-m==(n+1)/2,"c08gap"); if(k==1)Need(m.IsEven,"k1 even"); else Need(!m.IsEven,"odd m");}
    for(int k=4;k<=9;k++){int a=k%2==0?1:3;Console.WriteLine($"C08 k={k}: {(1<<k)*a-1} mod {1<<(k+2)}");}
    // C61
    for(int p=1;p<=12;p++)for(long r=1;r<(1L<<p);r+=2){var sel=Enumerable.Range(0,3).Where(t=>(r+(1L<<p)*t)%3==2).ToList();Need(sel.Count==1,"third");long n=r+(1L<<p)*sel[0];long m=(2*n-1)/3;Need(m>0&&m%2==1&&m<n&&S(m)==n,"c61");}
    foreach(var h in ts){Need(S(47+64*h)==71+96*h,"7/32");Need(S(39+64*h)==59+96*h,"27/32");}
    // C14
    foreach(var h in ts){var n=7+128*h;Need(Word(n,7)=="1110100"&&It(n,7)==5+81*h&&n-It(n,7)==2+47*h&&128*It(n,7)==81*n+73,"d7");
      n=59+128*h;Need(Word(n,7)=="1101100"&&It(n,7)==38+81*h&&n-It(n,7)==21+47*h&&128*It(n,7)==81*n+85,"d59");}
    foreach(var w in new[]{"1110100","1101100"}){int a=0;var first=0;for(int j=1;j<=w.Length;j++){if(w[j-1]=='1')a++;if(first==0&&Math.Pow(3,a)<Math.Pow(2,j))first=j;}Console.WriteLine($"first coefficient crossing of {w}: {first}");}
    // pilot
    foreach(var h in ts){var n=47+192*h;Need(S(31+128*h)==n,"p1");n=175+576*h;Need(It(155+512*h,3)==n&&n-(155+512*h)==20+64*h,"p2");
      n=303+5184*h;Need(It(n,6)==1154+19683*h&&It(239+4096*h,12)==1154+19683*h&&n-(239+4096*h)==64+1088*h,"p3");
      n=1711+5184*h;Need(It(1351+4096*h,6)==n&&n-(1351+4096*h)==360+1088*h,"p4");}
    foreach(var (r,m) in new[]{(47,192),(175,576),(303,5184),(1711,5184)})Need(r%64==47,"pilot parent");
    // C61 splits and parents
    Console.WriteLine("7 mod128 & C61: "+string.Join(",",Enumerable.Range(0,3).Select(h=>7+128*h).Where(n=>n%3==2))+"; rest "+string.Join(",",Enumerable.Range(0,3).Select(h=>7+128*h).Where(n=>n%3!=2)));
    Console.WriteLine("59 mod128 & C61: "+string.Join(",",Enumerable.Range(0,3).Select(h=>59+128*h).Where(n=>n%3==2))+"; rest "+string.Join(",",Enumerable.Range(0,3).Select(h=>59+128*h).Where(n=>n%3!=2)));
    // selected union on residues modulo 2^12*81
    bool Pil(long n)=>n%192==47||n%576==175||n%5184==303||n%5184==1711;
    bool C08(long n,int kmax){for(int k=1;k<=kmax;k++){long a=k%2==0?1:3,md=1L<<(k+2);if(n%md==((1L<<k)*a-1)%md)return true;}return false;}
    bool Base(long n)=>n%4==1||n%16==3||n%32==11||n%32==23||n%128==7||n%128==59;
    foreach(int kmax in new[]{9,10,14,18}){ long per=(1L<<(kmax+2))*81, cov=0,tot=0;
      for(long n=1;n<per;n+=2){tot++;if(Base(n)||C08(n,kmax)||n%3==2||Pil(n))cov++;}
      // exact tail of C08 k>kmax: inside -1 mod 2^(kmax+1), odd-relative 2^-(kmax+1), cylinders k>kmax, two thirds outside C61
      var num=new BigInteger(cov)*(BigInteger.One<<(kmax+1))*3+new BigInteger(tot)*2; var den=new BigInteger(tot)*(BigInteger.One<<(kmax+1))*3; var g=BigInteger.GreatestCommonDivisor(num,den);
      var g2=BigInteger.GreatestCommonDivisor(cov,tot);
      Console.WriteLine($"C08 k<={kmax}: finite union {cov/g2}/{tot/g2}; with full tail {num/g}/{den/g}");}
    foreach(int par in new[]{7,27}){var rem=new List<int>();for(int r=par;r<384;r+=32){bool c=false,u=true; // whole class mod 384 covered?
          for(long n=r;n<384L*1024*3;n+=384){bool x=Base(n)||C08(n,18)||n%3==2||Pil(n); c|=x; u&=x;} if(c&&!u)throw new Exception("partial "+r); if(!c)rem.Add(r);}
      Console.WriteLine($"parent {par} mod 32: remainder mod 384 = {string.Join(",",rem)} ({rem.Count} of 12)");}
    long pc=0,pt=0;for(long n=47;n<64*81;n+=64){pt++;if(n%3==2||Pil(n))pc++;}Console.WriteLine($"pilot parent 47 mod 64: covered {pc}/{pt}");
    Console.WriteLine($"2333/2592={2333.0/2592}; identity checks={checks}");
  }
}
