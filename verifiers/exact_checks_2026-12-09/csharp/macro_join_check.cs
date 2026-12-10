// 2026-12-02 (Claude): independent check of the bounded repeated-block (macro) bound, the defect identity,
// and a full implementation of the two-ended finite join compared with a direct test of the actual orbit.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Macro {
  static long T(long n){ return (n&1)==1 ? (3*n+1)/2 : n/2; }
  class W { public int[] b; public int l,a; public long A,D,C; public string s; }
  static List<W> Words(int L){ var r=new List<W>(); for(int l=1;l<=L;l++) for(int m=0;m<(1<<l);m++){ var w=new W(); w.l=l; w.b=new int[l]; long num=1,C=0,D=1; var sb=new StringBuilder();
        for(int i=0;i<l;i++){ w.b[i]=(m>>i)&1; sb.Append(w.b[i]); if(w.b[i]==1){ num*=3; C=3*C+D; w.a++; } D*=2; } w.A=num; w.D=D; w.C=C; w.s=sb.ToString(); r.Add(w); } return r; }
  static long E(W w,long n){ return (w.D-w.A)*n-w.C; }
  static int V(long v,int p){ if(v<0) v=-v; int k=0; while(v!=0 && v%p==0){ v/=p; k++; } return k; }
  // apply one copy of w with parity check; floor and first hit are checked on every produced state
  static bool Copy(W w,ref long n,long x,long q,ref bool hit){ foreach(int bit in w.b){ if(hit) return false; if((int)(n&1)!=bit) return false; n=T(n); if(n<x) return false; if(n==q) hit=true; } return true; }
  static bool OddBlock(int d,ref long n,long x,long q,ref bool hit){ for(int i=0;i<d;i++){ if(hit) return false; if((int)(n&1)!=(i==0?1:0)) return false; n=T(n); if(n<x) return false; if(n==q) hit=true; } return true; }
  struct St { public long p; public bool hit; public St(long a,bool h){p=a;hit=h;} }
  // all states reachable from p by one macro (repeated word, or one odd block)
  static void ForwardMacro(List<W> ws,St s,long x,long q,List<St> outl){
    foreach(var w in ws){ long e=E(w,s.p); if(e==0) continue; int rmax=V(e,2)/w.l; long n=s.p; bool h=s.hit; for(int r=1;r<=rmax;r++){ if(!Copy(w,ref n,x,q,ref h)) break; outl.Add(new St(n,h)); } }
    if(!s.hit && (s.p&1)==1){ int dmax=V(3*s.p+1,2); long n=s.p; bool h=false; for(int d=1;d<=dmax;d++){ if(h) break; if((int)(n&1)!=(d==1?1:0)) break; n=T(n); if(n<x) break; if(n==q) h=true; outl.Add(new St(n,h)); } } }
  // reverse macros: preimages of y under W^r, words with an odd letter
  static void ReverseMacro(List<W> ws,long y,long x,long q,List<long> outl){
    foreach(var w in ws){ if(w.a==0) continue; long e=E(w,y); if(e==0) continue; int rmax=V(e,3)/w.a; long cur=y;
      for(int r=1;r<=rmax;r++){ bool ok=true; for(int i=w.l-1;i>=0 && ok;i--){ long prev; if(w.b[i]==0) prev=2*cur; else { long m=2*cur-1; if(m%3!=0){ ok=false; break; } prev=m/3; if(prev<1 || (prev&1)==0){ ok=false; break; } }
            if(prev<x || prev==q) ok=false; cur=prev; if(cur>(1L<<40)) ok=false; }
        if(!ok) break; outl.Add(cur); } } }
  static bool Join(List<W> ws,long u,long x,long q,int Kf,int Kb){
    var fw=new HashSet<long>(); var layer=new List<St>{new St(u,false)}; var allF=new List<St>(layer);
    for(int k=0;k<Kf;k++){ var next=new List<St>(); var seen=new HashSet<long>(); foreach(var s in layer){ var o=new List<St>(); ForwardMacro(ws,s,x,q,o); foreach(var t in o) if(seen.Add(t.p*2+(t.hit?1:0))) next.Add(t); } allF.AddRange(next); layer=next; }
    var back=new HashSet<long>{q}; var bl=new List<long>{q};
    for(int k=0;k<Kb;k++){ var next=new List<long>(); foreach(var y in bl){ var o=new List<long>(); ReverseMacro(ws,y,x,q,o); foreach(var p in o) if(back.Add(p)) next.Add(p); } bl=next; }
    foreach(var s in allF){ foreach(var y in back){
        if(s.hit){ if(s.p==q && y==q) return true; continue; }
        if(s.p==y){ if(Replay(y,x,q)) return true; continue; }
        // repeated-word bridge
        foreach(var w in ws){ long e1=E(w,s.p), e2=E(w,y); if(e1==0||e2==0||(e1>0)!=(e2>0)) continue; int t=V(e1,2)-V(e2,2); if(t<=0||t%w.l!=0) continue; int r=t/w.l; long n=s.p; bool h=false, ok=true; for(int i=0;i<r&&ok;i++) ok=Copy(w,ref n,x,q,ref h); if(ok && n==y && Replay(y,x,q)) return true; }
        // odd-block bridge
        if((s.p&1)==1 && (3*s.p+1)%y==0){ long m=(3*s.p+1)/y; if(m>=2 && (m&(m-1))==0){ int d=V(m,2); long n=s.p; bool h=false; if(OddBlock(d,ref n,x,q,ref h) && n==y && Replay(y,x,q)) return true; } }
    } }
    return false; }
  static bool Replay(long y,long x,long q){ long n=y; for(int i=0;i<2000;i++){ if(n==q) return true; n=T(n); if(n<x) return false; } return false; }
  // direct test on the actual orbit
  static List<long> Path(long u,long x,long q){ var p=new List<long>{u}; long n=u; for(int i=0;i<2000;i++){ n=T(n); if(n<x) return null; p.Add(n); if(n==q) return p; } return null; }
  static bool IsRep(List<long> p,int i,int j,List<W> ws,bool needOdd){ int len=j-i; foreach(var w in ws){ if(needOdd && w.a==0) continue; if(len%w.l!=0) continue; bool ok=true; for(int k=0;k<len&&ok;k++) if((int)(p[i+k]&1)!=w.b[k%w.l]) ok=false; if(ok) return true; } return false; }
  static bool IsOdd(List<long> p,int i,int j){ if((p[i]&1)!=1) return false; for(int k=i+1;k<j;k++) if((p[k]&1)!=0) return false; return true; }
  static bool Direct(List<W> ws,List<long> p,int Kf,int Kb){ int s=p.Count-1; var f=new bool[s+1]; f[0]=true; var layer=new bool[s+1]; layer[0]=true;
    for(int k=0;k<Kf;k++){ var nx=new bool[s+1]; for(int i=0;i<=s;i++) if(layer[i]) for(int j=i+1;j<=s;j++) if(IsRep(p,i,j,ws,false)||IsOdd(p,i,j)){ nx[j]=true; f[j]=true; } layer=nx; }
    var b=new bool[s+1]; b[s]=true; var bl=new bool[s+1]; bl[s]=true;
    for(int k=0;k<Kb;k++){ var nx=new bool[s+1]; for(int j=0;j<=s;j++) if(bl[j]) for(int i=0;i<j;i++) if(IsRep(p,i,j,ws,true)){ nx[i]=true; b[i]=true; } bl=nx; }
    for(int i=0;i<=s;i++) if(f[i]) for(int j=i;j<=s;j++) if(b[j] && (i==j || IsRep(p,i,j,ws,false) || IsOdd(p,i,j))) return true; return false; }
  static int MinMacros(List<W> ws,List<long> p){ int s=p.Count-1; var m=new int[s+1]; for(int j=1;j<=s;j++){ m[j]=int.MaxValue; for(int i=0;i<j;i++) if(m[i]+1<m[j] && (IsRep(p,i,j,ws,false)||IsOdd(p,i,j))) m[j]=m[i]+1; } return m[s]; }
  static int Bits(long v){ int k=0; while(v>0){ v>>=1; k++; } return k; }
  static void Bound(long u,int L,int K,out BigInteger S,out BigInteger B){ B=Bits(u); S=0; for(int i=0;i<K;i++){ BigInteger M=B+2*L; S+=M; B+=(3*M+4)/5; if(B>2000000) return; } }
  public static string Run(){
    var sb=new StringBuilder();
    long idn=0, badId=0, badC=0;
    foreach(var w in Words(12)){ BigInteger tl=BigInteger.Pow(3,w.l); if(w.C+w.D>tl) badC++; }
    foreach(var w in Words(8)){ for(long u=1;u<=1024;u++){ long n=u; for(int r=1;r<=4;r++){ bool ok=true; foreach(int bit in w.b){ if((int)(n&1)!=bit){ ok=false; break; } n=T(n); } if(!ok) break; idn++;
            if(BigInteger.Pow(w.D,r)*E(w,n)!=BigInteger.Pow(w.A,r)*E(w,u)) badId++; if(E(w,u)!=0 && V(E(w,u),2)<w.l*r) badId++; } } }
    sb.AppendLine("constant bound C+D<=3^l failures (l<=12): "+badC+"; defect identity instances "+idn+", failures "+badId);
    // length and height bound on actual orbit segments down to 1
    var ws4=new List<W>[5]; for(int L=1;L<=4;L++) ws4[L]=Words(L);
    long segs=0, badB=0; for(long u=2;u<=4000;u++){ var p=Path(u,1,1); if(p==null) continue; long peak=0; foreach(var v in p) peak=Math.Max(peak,v);
      for(int L=1;L<=4;L++){ int K=MinMacros(ws4[L],p); BigInteger S,B; Bound(u,L,K,out S,out B); segs++; if(p.Count-1>S || (B<=2000000 && Bits(peak)>B)) badB++; } }
    sb.AppendLine("first-hit paths to 1 tested against the bound (u<=4000, L<=4): "+segs+", violations "+badB);
    // the example
    { var p=Path(63,81,244); int odd=0; for(int i=0;i<p.Count-1;i++) if((p[i]&1)==1) odd++; sb.Append("example z=63,x=81: length "+(p.Count-1)+", odd "+odd+"; minimal blocks L=1..4:");
      for(int L=1;L<=4;L++){ int K=MinMacros(ws4[L],p); BigInteger S,B; Bound(63,L,K,out S,out B); sb.Append(" "+K+" (S="+S+", B="+B+")"); } sb.AppendLine(); }
    // the join against the direct test
    var cfg=new int[][]{ new int[]{1,1,3}, new int[]{2,1,2}, new int[]{1,2,2}, new int[]{0,2,3}, new int[]{2,2,2}, new int[]{1,1,4} };
    foreach(var c in cfg){ int Kf=c[0], Kb=c[1], L=c[2]; var ws=Words(L); long cases=0, yes=0, bad=0, succ=0;
      for(long x=5;x<=241;x+=2){ long q=3*x+1; for(long u=x;u<2*x;u++){ if(u==q) continue; var p=Path(u,x,q); bool want=p!=null && Direct(ws,p,Kf,Kb); if(p!=null) succ++; bool got=Join(ws,u,x,q,Kf,Kb); cases++; if(want) yes++; if(want!=got) bad++; } }
      sb.AppendLine("join Kf="+Kf+" Kb="+Kb+" L="+L+": starts "+cases+", successful orbits "+succ+", in the language "+yes+", disagreements "+bad); }
    return sb.ToString();
  }
}
