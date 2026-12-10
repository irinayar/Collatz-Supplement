using System; using System.Collections.Generic; using System.Text;
public static class W100 {
  static bool Depth(long v,int b,int depth){ long a=Math.Abs(v); for(int j=1;j<=depth;j++){ long N=1; for(int i=0;i<j*j;i++) N*=b; long r=a%N; long d=Math.Min(r,N-r); if(!(3*d<N)) return false; } return true; }
  static bool Full(long v,int b){ long a=Math.Abs(v); for(int j=1;;j++){ long N=1; for(int i=0;i<j*j;i++) N*=b; long r=a%N; long d=Math.Min(r,N-r); if(!(3*d<N)) return false; if(3*a<N) return true; } }
  static void Norm(long v,int p,out long num,out long den){ long a=Math.Abs(v); num=0; den=1; for(int j=1;;j++){ long N=1; for(int i=0;i<j*j;i++) N*=p; long r=a%N; long d=Math.Min(r,N-r); if(d*den>num*N){num=d;den=N;} if(2*a<N && a*den<=num*N) break; if(a==0) break; } long x=num,y=den; while(y!=0){ long t=x%y; x=y; y=t; } if(x>0){num/=x;den/=x;} }
  delegate void Obs(long t,out long u,out long v,out long w);
  static string Count(Obs o,int d2,int d3,int d5){ int c=0; long first=-1; for(long t=1030;t<5013;t++){ long u,v,w; o(t,out u,out v,out w); bool ok = d2==0 ? (Full(u,2)&&Full(v,3)&&Full(w,5)) : (Depth(u,2,d2)&&Depth(v,3,d3)&&Depth(w,5,d5)); if(ok){ c++; if(first<0) first=t; } } return c+" first "+first; }
  public static string Run(){
    var s=new StringBuilder();
    Obs par=(long t,out long u,out long v,out long w)=>{u=t-6;v=t-6;w=t-7;};
    Obs mix=(long t,out long u,out long v,out long w)=>{u=t-6;v=5+8*t-53;w=2+3*t-23;};
    Obs tri=(long t,out long u,out long v,out long w)=>{u=t-6;v=5+8*t-6;w=2+3*t-7;};
    s.AppendLine("param 4,1,1: "+Count(par,4,1,1)); s.AppendLine("param 4,2,2: "+Count(par,4,2,2)); s.AppendLine("param full: "+Count(par,0,0,0));
    s.AppendLine("mixed 4,1,1: "+Count(mix,4,1,1)); s.AppendLine("three 4,1,1: "+Count(tri,4,1,1)); s.AppendLine("three 4,2,2: "+Count(tri,4,2,2)); s.AppendLine("three 4,3,2: "+Count(tri,4,3,2)); s.AppendLine("three full: "+Count(tri,0,0,0));
    long[] a={1646,13215,4951}; int[] p={2,3,5}; for(int i=0;i<3;i++){ long n,d; Norm(a[i],p[i],out n,out d); s.Append(" "+n+"/"+d); } s.AppendLine();
    long tt=1652; s.AppendLine("args "+(tt-6)+" "+(5+8*tt-6)+" "+(2+3*tt-7)+" traj "+(5+8*tt)+" "+(2+3*tt));
    var cnt=new long[15]; long K=0; long bestNum=0; for(long x=0;x<65536;x++){ if(Depth(x,2,4)){ cnt[x%15]++; K++; long h=0; foreach(var v in cnt) h+=v; long sum=0; foreach(var v in cnt) sum+=Math.Abs(15*v-h); if(sum>bestNum) bestNum=sum; } }
    int M=0; for(long x=1030-6;x<5013-6;x++) if(Depth(x,2,4)) M++;
    s.AppendLine("K="+K+" M="+M+" K*D = "+bestNum+"/15");
    return s.ToString(); }
}
