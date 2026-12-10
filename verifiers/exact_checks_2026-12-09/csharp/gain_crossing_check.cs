// 2026-12-02 (Claude): independent check of the gain-activated meeting set and the reverse exponent bound.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Gain {
  struct R { public BigInteger n,d; public R(BigInteger a,BigInteger b){ var g=BigInteger.GreatestCommonDivisor(a,b); if(g.IsZero) g=1; if(b<0){a=-a;b=-b;} n=a/g; d=b/g; } }
  static R Mul(R a,R b){ return new R(a.n*b.n,a.d*b.d); } static R Add(R a,R b){ return new R(a.n*b.d+b.n*a.d,a.d*b.d); }
  static R Sub(R a,R b){ return new R(a.n*b.d-b.n*a.d,a.d*b.d); } static R Div(R a,R b){ return new R(a.n*b.d,a.d*b.n); }
  static bool Ge(R a,R b){ return a.n*b.d>=b.n*a.d; }
  static BigInteger T(BigInteger y){ return y.IsEven ? y/2 : (3*y+1)/2; }
  // correction of the actual path of length s from y: end = (3^b/2^s)(y+Q)
  static R Corr(BigInteger y,int s){ var x=y; BigInteger p3=1,p2=1; for(int i=0;i<s;i++){ if(!x.IsEven) p3*=3; p2*=2; x=T(x); } return Sub(new R(x*p2,p3),new R(y,1)); }
  public static string Run(){
    var sb=new StringBuilder();
    // calibration z=63
    { BigInteger q=244, v=95; var path=new List<BigInteger>{v}; var c=v; while(c!=q && path.Count<500){ c=T(c); path.Add(c); }
      int i91=path.IndexOf(91); R G=new R(1,1); int odd=0; for(int i=i91;i<path.Count-1;i++) if(!path[i].IsEven){ G=Mul(G,new R(3*path[i]+1,3*path[i])); odd++; }
      var Qm=Corr(v,i91); sb.AppendLine("z=63: 91 reached after "+i91+" steps, Qmid="+Qm.n+"/"+Qm.d+"; tail steps "+(path.Count-1-i91)+", tail odd "+odd+"; tail G="+G.n+"/"+G.d); }
    // meeting-set claim on actual normalized successes of small sources
    long paths=0, tests=0, activated=0, bad=0;
    for(int x=5;x<=801;x+=2){ BigInteger q=3*x+1;
      for(int z=(2*x-1+2)/3; z<x; z++){ if((z&1)==0) continue; var seq=new List<BigInteger>{z}; var c=(BigInteger)z; bool ok=false;
        for(int s=0;s<400;s++){ c=T(c); if(c<x) break; seq.Add(c); if(c==q){ ok=true; break; } }
        if(!ok) continue; paths++;
        int vi=1; var v=seq[vi]; int len=seq.Count-1-vi; var Qtot=Corr(v,len);
        R R0=Add(Qtot,new R(1,1000));
        for(int h=0;h<len && h<6;h++){
          // F_h
          R F=new R(1,1); BigInteger p3=1,p2=1; var y=v; for(int j=0;j<h;j++){ if(y.IsEven) F=Add(F,new R(p2,p3)); else p3*=3; p2*=2; y=T(y); }
          R g=Div(Add(new R(v,1),R0),Add(new R(v,1),F));
          int jj=h; var t=y; while(!t.IsEven){ t=T(t); jj++; } int H=jj+1;
          for(int w=0; w<=len; w++){ // tail from step w
            R G=new R(1,1); for(int i=vi+w;i<seq.Count-1;i++) if(!seq[i].IsEven) G=Mul(G,new R(3*seq[i]+1,3*seq[i]));
            tests++; if(!Ge(G,g)) continue; activated++;
            if(w<=H) continue; int odds=0, firstOdd=-1; for(int i=vi+H;i<vi+w;i++) if(!seq[i].IsEven){ odds++; if(firstOdd<0) firstOdd=i-(vi+H); }
            if(odds>1 || (odds==1 && firstOdd!=0)) bad++; } } } }
    sb.AppendLine("normalized successes "+paths+", splits "+tests+", activated "+activated+", violations of the shape claim "+bad);
    // reverse exponent bound: brute force all reverse chains with d<=8, up to 3 odd inverses
    long cases=0, viol=0; var rnd=new Random(11);
    for(int trial=0;trial<3000;trial++){ BigInteger y=rnd.Next(5,400); if(y%3==0) continue; int k=1+rnd.Next(0,3); R eta=new R(1001+rnd.Next(0,400),1000);
      var stack=new Stack<Tuple<BigInteger,R,int,BigInteger>>(); stack.Push(Tuple.Create(y,new R(1,1),0,BigInteger.Zero));
      while(stack.Count>0){ var it=stack.Pop(); if(it.Item3>=k) continue;
        for(int d=1;d<=8;d++){ var num=BigInteger.Pow(2,d)*it.Item1-1; if(num%3!=0) continue; var w=num/3; if(w<1) continue;
          var G=Mul(it.Item2,new R(3*w+1,3*w)); var first= it.Item3==0 ? w : it.Item4; cases++;
          if(Ge(G,eta)){ // first = w1 must satisfy w1 <= B
              BigInteger a3=BigInteger.Pow(3,k-1), a2=BigInteger.Pow(2,k-1); R a=new R(a3,a2);
              R B=Div(Add(Mul(eta,Sub(a,new R(1,1))),new R(1,3)),Sub(eta,new R(1,1)));
              if(!Ge(B,new R(first,1))) viol++; }
          stack.Push(Tuple.Create(w,G,it.Item3+1,first)); } } }
    sb.AppendLine("reverse chains examined "+cases+", violations of w <= B "+viol);
    return sb.ToString();
  }
}
