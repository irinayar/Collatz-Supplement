// 2026-12-03 (Claude): check of the binary source clock and of the two-ended budget screen.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class SourceClock {
  static int V2(long v){ int k=0; while((v&1)==0){ v>>=1; k++; } return k; }
  // cost of the first k full odd-to-odd pieces from z
  static int Cost(long z,int k){ long n=z; int c=0; for(int i=0;i<k;i++){ long v=3*n+1; int e=V2(v); n=v>>e; c+=Math.Max(0,e-2); } return c; }
  // all shortcut states of the first k full pieces
  static List<long> States(long z,int k){ var s=new List<long>(); long n=z; for(int i=0;i<k;i++){ long v=3*n+1; int e=V2(v); long w=v; for(int j=1;j<=e;j++){ w=v>>j; s.Add(w); } n=w; } return s; }
  // is there an integral reverse word of length h and cost <= budget from q
  static bool Rev(BigInteger y,int h,int budget,bool first){ if(h==0) return true; if(y%3==0) return false; for(int f=1;f<=budget+2;f++){ if(first && (f&1)!=0) continue; BigInteger t=(BigInteger.One<<f)*y-1; if(t%3!=0) continue; if(Rev(t/3,h-1,budget-Math.Max(0,f-2),false)) return true; } return false; }
  public static string Run(){
    var sb=new StringBuilder(); int bad=0;
    // cylinders: for words of length k<=5 the odd residues mod 2^(2k+B+1) with prefix cost<=B have relative mass D(k,B)
    long classes=0;
    for(int k=1;k<=5;k++) for(int B=0;B<=3;B++){
      long mod=1L<<(2*k+B+1), good=0; for(long z=1;z<mod;z+=2){ if(Cost(z,k)<=B) good++; classes++; }
      // coefficient sum of F^k, F = 3/4 + sum t^c/2^(c+2), scaled by 2^(2k+B)
      var poly=new double[B+1]; poly[0]=1; for(int i=0;i<k;i++){ var next=new double[B+1]; for(int a=0;a<=B;a++) for(int c=0;a+c<=B;c++) next[a+c]+=poly[a]*(c==0?0.75:Math.Pow(2,-c-2)); poly=next; }
      double D=0; foreach(var v in poly) D+=v;
      if(Math.Abs((double)good/(mod/2)-D)>1e-12) bad++; if(D>Math.Pow(2,B)*Math.Pow(5.0/6,k)+1e-12) bad++; }
    sb.AppendLine("cylinder mass checks k<=5, B<=3 on "+classes+" odd residues, failures "+bad);
    // mean: sum_k D(k,B) = 4+2B
    for(int B=0;B<=4;B++){ var poly=new double[B+1]; poly[0]=1; double total=0; for(int k=0;k<=400;k++){ foreach(var v in poly) total+=v; var next=new double[B+1]; for(int a=0;a<=B;a++) for(int c=0;a+c<=B;c++) next[a+c]+=poly[a]*(c==0?0.75:Math.Pow(2,-c-2)); poly=next; }
      sb.AppendLine("B="+B+" partial sum to k=400: "+total.ToString("F6")); }
    // example z=283, B=1, k=8, h=7
    { long z=283; int k=8,h=7,B=1; int P=Cost(z,k); var st=States(z,k);
      var U=new List<long>(); for(long x=z+2; 2*x-1<=3*z; x+=2){ long q=3*x+1; bool ok=true; foreach(var s in st) if(s<x || s==q){ ok=false; break; } if(ok) U.Add(x); }
      var full=new List<long>(); var rest=new List<long>(); foreach(var x in U){ if(Rev(3*x+1,h,B,true)) full.Add(x); if(Rev(3*x+1,h,B-P,true)) rest.Add(x); }
      sb.AppendLine("z=283: P="+P+" candidates "+U.Count+" ("+U[0]+".."+U[U.Count-1]+"), with budget B: "+string.Join(",",full)+"; with B-P: "+(rest.Count==0?"none":string.Join(",",rest))); }
    sb.AppendLine("z=63: cost of six full pieces "+Cost(63,6));
    // varying sources: z=2^(h+1)-1 has h exponents 1
    int vb=0; for(int h=2;h<=40;h++){ long z=(1L<<(h+1))-1; long n=z; for(int i=0;i<h;i++){ long v=3*n+1; if(V2(v)!=1) vb++; n=v>>1; } }
    sb.AppendLine("varying-source prefixes h<=40 failures "+vb);
    // conclusions on actual normalized successes
    long succ=0, tests=0, cb=0;
    for(long x=5;x<=2001;x+=2){ long q=3*x+1; for(long z=(2*x-1+2)/3; z<x; z+=1){ if((z&1)==0) continue; long n=z; var e=new List<int>(); bool ok=false,fail=false; while(!ok&&!fail&&e.Count<400){ long w=3*n+1; int j=0; while(true){ w>>=1; j++; if(w<x){fail=true;break;} if(w==q){ok=true;break;} if((w&1)==1) break; } if(!fail){ e.Add(j); n=w; } }
        if(!ok) continue; succ++; int b=e.Count, X=0, m=0; foreach(var v in e){ X+=Math.Max(0,v-2); m+=v; }
        for(int k=0;k<=b+2;k++){ tests++; if(Cost(z,k)>X && !(b<=k)) cb++; if(k<b && Cost(z,k)>X) cb++; } } }
    sb.AppendLine("normalized successes "+succ+", prefix-budget tests "+tests+", failures "+cb);
    return sb.ToString(); }
}
