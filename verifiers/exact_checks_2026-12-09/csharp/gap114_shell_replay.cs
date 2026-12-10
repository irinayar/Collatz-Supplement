// Replay 2026-12-02 (Claude): (A) the 114 parameter/modulus combinations of the
// normalized-gap and anchored-rotation identities; (B) the finite-shell base through 110072.
using System; using System.Collections.Generic; using System.Text;
public static class Replay {
  static int Pop(int w){ int c=0; while(w!=0){ c+=w&1; w>>=1; } return c; }
  static long Num(int w,int k){ long A=0,p=1; for(int i=0;i<k;i++) if(((w>>i)&1)==1){ A=3*A+p; p<<=1; } else p<<=1; return A; }
  static bool Prim(int w,int k){ for(int p=1;p<k;p++){ if(k%p!=0) continue; if((((w>>p)|(w<<(k-p)))&((1<<k)-1))==w) return false; } return true; }
  public static string Run(){
    var sb=new StringBuilder(); int combos=0,f1=0,f2=0,f3=0;
    for(int k=1;k<=12;k++) for(int a=2;a<=k;a++){
      long p3=1; for(int i=0;i<a;i++) p3*=3; long D=(1L<<k)-p3; if(D<=0) continue;
      for(long Q=1;Q<=D;Q++){ if(D%Q!=0) continue; combos++;
        long R=0,R1=0,P=0,P1=0,Z=0,sum=0;
        for(int w=0;w<(1<<k);w++){ if(Pop(w)!=a) continue; long A=Num(w,k); bool anchored=(w&1)==1; bool hit=A%Q==0;
          if(anchored){ // one anchored word for each normalized gap configuration
            int e=0; for(int i=0;i<k;i++) if(((w>>i)&1)==1) e=i;
            if(hit){ Z++; sum+=k-e; } }
          if(!hit) continue; R++; if(anchored) R1++; if(Prim(w,k)){ P++; if(anchored) P1++; } }
        if(sum!=R) f1++;
        if(a*R!=k*R1 || a*P!=k*P1 || P1%a!=0 || P%k!=0) f2++;
        if(Z!=R1 || a*R!=k*Z || P>k*(Z/a)) f3++;
        if(k==12 && a==3) sb.AppendLine("(12,3) Q="+Q+": R1="+R1+" R="+R+" P1="+P1+" P="+P);
      }
    }
    sb.AppendLine("combinations="+combos+" failures (gap sum)="+f1+" (rotation)="+f2+" (sieve)="+f3);
    // (B) all n<=110072 reach 1 under the shortcut map
    int bad=0,maxSteps=0; long peak=0,argS=1;
    for(long n=1;n<=110072;n++){ long x=n; int s=0; while(x!=1 && s<100000){ x=(x&1)==1?(3*x+1)/2:x/2; s++; if(x>peak) peak=x; }
      if(x!=1) bad++; if(s>maxSteps){ maxSteps=s; argS=n; } }
    sb.AppendLine("n<=110072 not reaching 1: "+bad+"; longest "+maxSteps+" steps at "+argS+"; largest value "+peak);
    // exceptions: n<=T_k with a contracting k-word and T^k(n)>=n
    int[] ks={10,20,40}; long[] Ts={36,261,110072};
    for(int j=0;j<3;j++){ int k=ks[j]; var ex=new List<long>(); int cnt=0;
      for(long n=1;n<=Ts[j];n++){ long x=n; int a=0; for(int i=0;i<k;i++){ if((x&1)==1){ x=(3*x+1)/2; a++; } else x/=2; }
        if(Math.Pow(3,a)<Math.Pow(2,k) && x>=n){ cnt++; if(ex.Count<8) ex.Add(n); } }
      sb.AppendLine("k="+k+": exceptions="+cnt+" first: "+string.Join(",",ex)); }
    return sb.ToString();
  }
}
