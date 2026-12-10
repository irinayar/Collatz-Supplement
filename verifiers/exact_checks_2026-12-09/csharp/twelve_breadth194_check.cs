// Own check of the explicit items of breadth conditions K196, K198, K200, K201, K203-K206 (data only, no code from the reports).
// Compile: csc /out:b194.exe twelve_breadth194_check.cs.txt   (C# 5)
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

class P {
  static BigInteger T(BigInteger n){ return n.IsEven ? n/2 : (3*n+1)/2; }
  static BigInteger Inv(BigInteger a, BigInteger m){
    BigInteger g=m, x=0, y=1, aa=((a%m)+m)%m, mm=m;
    BigInteger r0=aa, r1=mm, s0=1, s1=0;
    while(r1!=0){ BigInteger q=r0/r1; BigInteger t=r0-q*r1; r0=r1; r1=t; t=s0-q*s1; s0=s1; s1=t; }
    return ((s0%m)+m)%m;
  }
  static string Par(BigInteger n,int k){ StringBuilder sb=new StringBuilder(); for(int i=0;i<k;i++){ sb.Append(n.IsEven?'0':'1'); n=T(n);} return sb.ToString(); }
  static int First(BigInteger n,BigInteger m,int lim){ for(int i=0;i<=lim;i++){ if(n==m) return i; n=T(n); m=T(m);} return -1; }
  static BigInteger[] Row(BigInteger n,int k){ BigInteger[] r=new BigInteger[k+1]; r[0]=n; for(int i=1;i<=k;i++) r[i]=T(r[i-1]); return r; }

  static void Meeting(string name, BigInteger n, BigInteger m, int steps, int L){
    Console.WriteLine(name+": gap="+(n-m)+" first meeting step="+First(n,m,200));
    bool same=true; BigInteger a=n,b=m; int odd=0; bool cross=false;
    for(int i=0;i<steps;i++){ if(a.IsEven!=b.IsEven) same=false; if(!a.IsEven) odd++; a=T(a); b=T(b);
      if(BigInteger.Pow(3,odd) < BigInteger.Pow(2,i+1)) cross=true; }
    Console.WriteLine("  equal parities at every step before meeting: "+same+"; equal endpoints: "+(a==b)+"; odd count "+odd+"; coefficient crossing before step "+steps+": "+cross+"; first parities "+Par(n,14));
    for(int t=0;t<4;t++){ BigInteger tt=BigInteger.Pow(2,L)*t; Console.WriteLine("  lift t="+t+" meet at "+First(n+tt,m+tt,200)+" gap "+(n-m)); }
  }

  static void Diff(string nm, BigInteger n, BigInteger m){ int k=First(n,m,300); StringBuilder sb=new StringBuilder(); for(int i=0;i<k;i++){ if(n.IsEven!=m.IsEven) sb.Append(i+" "); n=T(n); m=T(m);} Console.WriteLine("  "+nm+": meeting step "+k+"; steps with differing parity: "+sb); }
  // number of parity words of length D with prefix of length d0 and a0 ones, surviving 3^a>=2^d at every d from d0 on
  static BigInteger Count(int d0,int a0,int D){
    // dp over a
    BigInteger[] P3=new BigInteger[D+2], P2=new BigInteger[D+2]; P3[0]=1; P2[0]=1; for(int i=1;i<D+2;i++){P3[i]=P3[i-1]*3;P2[i]=P2[i-1]*2;}
    Dictionary<int,BigInteger> cur=new Dictionary<int,BigInteger>(); cur[a0]=1;
    for(int d=d0; d<D; d++){
      Dictionary<int,BigInteger> nx=new Dictionary<int,BigInteger>();
      foreach(KeyValuePair<int,BigInteger> kv in cur){
        for(int b=0;b<2;b++){ int a=kv.Key+b; int dd=d+1;
          if(P3[a] >= P2[dd]){ BigInteger v; nx.TryGetValue(a,out v); nx[a]=v+kv.Value; } }
      }
      cur=nx;
    }
    BigInteger s=0; foreach(BigInteger v in cur.Values) s+=v; return s;
  }

  static void Main(){
    // K198
    bool ok198=true; for(int v=0;v<200;v++){ BigInteger n=95+512*BigInteger.Pow(1,1)*v; BigInteger x=n; for(int i=0;i<8;i++) x=T(x); if(x!=91+486*v) ok198=false; if(n-x!=4+26*v) ok198=false; }
    Console.WriteLine("K198 T^8(95+512v)=91+486v and gap 4+26v for v<200: "+ok198+"; 95 mod 4="+(95%4));
    // K200
    BigInteger[] a6007=Row(6007,6), a6003=Row(6003,6);
    Console.WriteLine("K200 6007: "+string.Join(",",Array.ConvertAll(a6007,qq=>qq.ToString()))+"  parities "+Par(6007,5));
    Console.WriteLine("K200 6003: "+string.Join(",",Array.ConvertAll(a6003,qq=>qq.ToString()))+"  parities "+Par(6003,5)+"; residues mod 4096: "+(6007%4096)+","+(6003%4096));
    // K201
    BigInteger num=BigInteger.Parse("7626976231361521447161"), den=BigInteger.Parse("272394937772592332800000");
    Console.WriteLine("K201 allowance<7/250: "+(num*250<7*den)+"  value "+((double)num/(double)den));
    // K196
    BigInteger n196=3*BigInteger.Pow(2,254)+3, u=BigInteger.Pow(2,256)-1;
    Console.WriteLine("K196 n printed matches 3*2^254+3: "+(n196.ToString()=="86844066927987146567678238756515930889952488499230423029593188005934847229955")+"; u matches 2^256-1: "+(u.ToString()=="115792089237316195423570985008687907853269984665640564039457584007913129639935"));
    { BigInteger x=n196; int odds=0, run=0; bool inrun=true; for(int i=0;i<256;i++){ if(!x.IsEven){odds++; if(inrun) run++;} else inrun=false; x=T(x);} Console.WriteLine("  first 256 transitions: odd inputs "+odds+", initial run of odd inputs "+run); }
    // K205
    BigInteger n5=55978059, m5=55977267;
    Console.WriteLine("K205 n-m="+(n5-m5)+" meeting step "+First(n5,m5,100)+" value "+Row(n5,26)[26]+"; T^5(n)="+Row(n5,5)[5]+" < n: "+(Row(n5,5)[5]<n5)+"; slope check 3^a/2^j with a,j at step5: parities "+Par(n5,5)+"; n=3 mod 4: "+(n5%4==3));
    for(int t=0;t<3;t++){ BigInteger tt=BigInteger.Pow(2,26)*t; Console.WriteLine("  lift t="+t+" meet "+First(n5+tt,m5+tt,100)+" gap "+(n5-m5)); }
    // K204
    Meeting("K204 first (55 steps)",BigInteger.Parse("8845758744550399"),BigInteger.Parse("8845758744550271"),55,55);
    Meeting("K204 second (61 steps)",BigInteger.Parse("452429378401167359"),BigInteger.Parse("452429378401167103"),61,61);
    BigInteger raw=BigInteger.Pow(2,-0+0)*0;
    BigInteger d59=BigInteger.Pow(2,59); Console.WriteLine("K204 root share 4/2^55+4/2^61 = 65/2^59: "+(65==(BigInteger.Pow(2,59)*4/BigInteger.Pow(2,55)+BigInteger.Pow(2,59)*4/BigInteger.Pow(2,61)))+"; 2^59="+d59);
    Diff("K205",n5,m5); { BigInteger a=n5,b=m5; for(int i=0;i<27;i++){ if(i>=23) Console.WriteLine("   step "+i+": "+a+" "+b); a=T(a); b=T(b);} }
    Diff("K204a",BigInteger.Parse("8845758744550399"),BigInteger.Parse("8845758744550271")); Diff("K204b",BigInteger.Parse("452429378401167359"),BigInteger.Parse("452429378401167103")); Diff("K206 e=6 t=0",298935,221183);
    // K206
    List<int> cs=new List<int>(); List<BigInteger> rs=new List<BigInteger>(); bool allok=true;
    for(int e=0;e<=60;e+=6){
      int c=1; while(BigInteger.Pow(2,c+e)>=BigInteger.Pow(3,c)) c++;
      BigInteger M=BigInteger.Pow(3,c);
      BigInteger r=(-((8*BigInteger.Pow(2,e)+1)/9)*Inv(BigInteger.Pow(2,e),M))%M; if(r<0) r+=M;
      cs.Add(c); rs.Add(r);
      for(int t=0;t<3;t++){
        BigInteger n=3+4*r+4*M*t; BigInteger y=T(T(n));
        BigInteger m1=4*BigInteger.Pow(2,c)*(((BigInteger.Pow(2,e)*(9*r+8)+1)/(M*9))+BigInteger.Pow(2,e)*t)-1;
        if(n%4!=3 || m1%4!=3 || m1>=n || m1<=0) allok=false;
        BigInteger z=T(T(m1)); BigInteger x=z; for(int i=0;i<c+e;i++) x=T(x);
        if(x!=y) allok=false;
        if((BigInteger.Pow(2,e)*(9*r+8)+1)%(M*9)!=0) allok=false;
      }
      if(e==6) Console.WriteLine("K206 e=6: c="+c+", n="+(3+4*r)+"+"+(4*M)+"t, m="+(4*BigInteger.Pow(2,c)*(((BigInteger.Pow(2,e)*(9*r+8)+1)/(M*9)))-1)+"+"+(4*BigInteger.Pow(2,c)*BigInteger.Pow(2,e))+"t");
      if(e==0) Console.WriteLine("K206 e=0: c="+c+", r mod 3="+(r%3)+" (n=11 mod 12 iff v=2 mod 3)");
    }
    Console.WriteLine("K206 class verification (n=3 mod 4, m=3 mod 4, m<n, T^(2+c+e)(m)=T^2(n), integrality) for e=0,6,..,60, t=0..2: "+allok);
    // dedupe
    List<int> keep=new List<int>();
    for(int i=0;i<cs.Count;i++){ bool nested=false; for(int j=0;j<cs.Count && !nested;j++){ if(j==i) continue; if(cs[j]<=cs[i] && rs[i]%BigInteger.Pow(3,cs[j])==rs[j]%BigInteger.Pow(3,cs[j]) && (cs[j]<cs[i] || j<i)) nested=true; } if(!nested) keep.Add(i); }
    Console.WriteLine("K206 cells: "+cs.Count+"; after removing nested: "+keep.Count);
    // disjointness of kept
    bool disj=true; for(int i=0;i<keep.Count;i++) for(int j=i+1;j<keep.Count;j++){ int c=Math.Min(cs[keep[i]],cs[keep[j]]); BigInteger Mc=BigInteger.Pow(3,c); if(rs[keep[i]]%Mc==rs[keep[j]]%Mc) disj=false; }
    Console.WriteLine("  kept cells pairwise disjoint: "+disj);
    int cmax=103; BigInteger D3=BigInteger.Pow(3,cmax); BigInteger sumAll=0, sumOut=0;
    foreach(int i in keep){ sumAll+=BigInteger.Pow(3,cmax-cs[i]); if(rs[i]%3!=2) sumOut+=BigInteger.Pow(3,cmax-cs[i]); }
    Console.WriteLine("  denominator 3^103 = "+D3);
    Console.WriteLine("  sum of kept cells (numerator over 3^103): "+sumAll+"  outside C61 (v not 2 mod 3): "+sumOut);
    Console.WriteLine("  printed outside-C61 numerator matches: "+(sumOut.ToString()=="78553002392254268121960941676486181042730149"));
    Console.WriteLine("  outside fraction approx "+((double)sumOut/(double)D3));
    // K203 counts
    foreach(int D in new int[]{24,64,256,1000}){
      BigInteger c3=Count(3,2,D), c7=Count(3,3,D);
      Console.WriteLine("K203 D="+D+" child110="+(D<=24?c3.ToString():"big")+" child111="+(D<=24?c7.ToString():"big")+" ratio="+((double)(c3*1000000000000/c7)/1e12));
    }
  }
}
