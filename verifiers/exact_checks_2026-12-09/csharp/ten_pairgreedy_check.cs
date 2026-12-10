using System; using System.Collections.Generic; using System.Text; using System.Linq; using System.Numerics;
public static class Pairs4 {
  const long x=81,q=244,qo=61; const int qv=2; const long F=1000, L=16000;
  static long P(long v){ long w=(3*v+1)/2; while(w!=q && (w&1)==0) w/=2; return w; }
  static long KeyL(long v){ long a=P(v); return a==q? -1 : P(a); }
  static long Succ(long k){ if(k==-1) return long.MinValue; return k==q? -1 : P(k); }
  static IEnumerable<long> Fan(long t){ if(t%3==0) yield break; int emax=(t!=q && t==qo)? qv : 50; long m=1; for(int e=1;e<=emax;e++){ m*=2; if(m>(long.MaxValue/8)/t) yield break; long y=m*t; if(y%3!=1 || y%9==1) continue; long v=(y-1)/3; if((v&1)==1 && v%3!=0) yield return v; } }
  static bool Ret(long n){ if((n&1)==0||n%3==0) return false; if(n%24==5 && n>=4*F+1) return false; if(n%96==85 && n>=16*F+5) return false; if(n>=16*F+5 && (n%48==35||n%192==13)) return false; return true; }
  static long LeastHigh(long w){ foreach(var n in Fan(w)) if(n>=F) return n; return -1; }
  static long A(long k){ if(k==-1) return LeastHigh(q); long t=k; if(t!=q && ((t&1)==0||t<x)) return -1; long best=-1; foreach(var w in Fan(t)){ if(best>0 && 2*w>3*best+1) break; if(w<x||w==q) continue; long n=LeastHigh(w); if(n>0&&(best<0||n<best)) best=n; } return best; }
  struct Frac { public BigInteger a,b; public Frac(BigInteger n,BigInteger d){a=n;b=d;} public static Frac Of(long n){ return n<0? new Frac(1,1): new Frac(3*(BigInteger)n+1,3*(BigInteger)n);} public Frac Mul(Frac o){return new Frac(a*o.a,b*o.b);} public Frac Div(Frac o){return new Frac(a*o.b,b*o.a);} public static int Cmp(Frac p,Frac r){ return (p.a*r.b).CompareTo(r.a*p.b);} }
  // best adjacent pair h -> w for keys k and successor
  static Frac Joint(long a){ long t = a==-1? q : a; Frac best=new Frac(1,1); bool found=false;
    if(t!=q && ((t&1)==0||t<x||P(t)<x)) return best;
    foreach(var w in Fan(t)){ if(w<F || w==q) continue; Frac env=Frac.Of(w).Mul(new Frac(2*(BigInteger)w,2*(BigInteger)w-1)); if(found && Frac.Cmp(env,best)<=0) break; long h=LeastHigh(w); if(h<0) continue; Frac v=Frac.Of(h).Mul(Frac.Of(w)); if(!found||Frac.Cmp(v,best)>0){best=v;found=true;} } return best; }
  class Edge { public long a,b; public Frac div; }
  public static string Run(){
    var states=new List<long>(); long s=63; while(true){ states.Add(s); if(s==719) break; s=(s&1)==1?(3*s+1)/2:s/2; }
    var J=states.Where(v=>(v&1)==1).ToList(); var jk=new HashSet<long>(J.Select(j=>KeyL(j)));
    var K=new HashSet<long>(); for(long n=F;n<L;n++) if(Ret(n)) K.Add(KeyL(n));
    var c=new Dictionary<long,Frac>(); double sum=0; int elig=0;
    foreach(var k in K){ long a= jk.Contains(k)? -1 : A(k); if(!jk.Contains(k) && a>0) elig++; c[k]=Frac.Of(a); if(a>0) sum+=Math.Log(1+1.0/(3*a)); }
    var edges=new List<Edge>(); foreach(var a in K){ long b=Succ(a); if(b==long.MinValue||!K.Contains(b)||b==a) continue; if(jk.Contains(a)||jk.Contains(b)) continue;
      Frac cap=c[a]; if(Frac.Cmp(c[b],cap)>0) cap=c[b]; Frac v=Joint(a); if(Frac.Cmp(v,cap)>0) cap=v; Frac pr=c[a].Mul(c[b]); if(Frac.Cmp(cap,pr)>0) return "cap above product at "+a; if(Frac.Cmp(cap,pr)<0) edges.Add(new Edge{a=a,b=b,div=pr.Div(cap)}); }
    edges.Sort((p,r)=>{ int z=Frac.Cmp(r.div,p.div); if(z!=0) return z; z=r.a.CompareTo(p.a); if(z!=0) return z; return r.b.CompareTo(p.b); });
    var used=new HashSet<long>(); double gain=0; int cnt=0; foreach(var e in edges){ if(used.Contains(e.a)||used.Contains(e.b)) continue; used.Add(e.a); used.Add(e.b); cnt++; gain+=Math.Log((double)((e.div.a*BigInteger.Pow(10,18))/e.div.b)/1e18); }
    return "keys "+K.Count+", eligible "+elig+", old "+Math.Exp(sum).ToString("F9")+", strict "+edges.Count+", selected "+cnt+", new "+Math.Exp(sum-gain).ToString("F9")+", divisor "+Math.Exp(gain).ToString("F9")+", top edge "+edges[0].a+"->"+edges[0].b+" "+edges[0].div.a/BigInteger.GreatestCommonDivisor(edges[0].div.a,edges[0].div.b)+"/"+edges[0].div.b/BigInteger.GreatestCommonDivisor(edges[0].div.a,edges[0].div.b);
  }
  public static string Gates(){
    var sb=new StringBuilder();
    foreach(long g in new long[]{4616,3644}){ long t=g; while((t&1)==0 && t!=q) t/=2; long a=t, b=Succ(a); long lo=Math.Max(F,(2*g+1)/3);
      long w=-1; foreach(var v in Fan(t)) if(v>=lo){ w=v; break; }
      Frac jg=new Frac(1,1), j0=Joint(a); bool found=false; long jh=-1,jw=-1;
      foreach(var v in Fan(t)){ if(v<lo||v==q) continue; Frac env=Frac.Of(v).Mul(new Frac(2*(BigInteger)v,2*(BigInteger)v-1)); if(found && Frac.Cmp(env,jg)<=0) break; long h=LeastHigh(v); if(h<0) continue; Frac z=Frac.Of(h).Mul(Frac.Of(v)); if(!found||Frac.Cmp(z,jg)>0){jg=z;found=true;jh=h;jw=v;} }
      long ma=A(a), mb=A(b); Frac ca=Frac.Of(ma), cb=Frac.Of(mb);
      Frac cap=Frac.Of(w); if(Frac.Cmp(jg,cap)>0) cap=jg; Frac ind=ca; if(Frac.Cmp(cb,ind)>0) ind=cb; if(Frac.Cmp(j0,ind)>0) ind=j0;
      Func<Frac,string> S=f=>{ var d=BigInteger.GreatestCommonDivisor(f.a,f.b); return (f.a/d)+"/"+(f.b/d); };
      sb.AppendLine("gate "+g+": a=(2,"+a+") b=(2,"+b+") minima "+ma+","+mb+" single "+w+" joint "+jh+","+jw+" gate cap "+S(cap)+" pair cap "+S(ind)+" gain "+(Frac.Cmp(cap,ind)<0)); }
    return sb.ToString(); }
}
