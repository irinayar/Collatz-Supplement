// 2026-12-03 (Claude): second reading of the valuation-filtered correction bound.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class ResetMass {
  static int V2(long v){ int k=0; while(v>0 && (v&1)==0){ v>>=1; k++; } return k; }
  public static string Run(){
    var sb=new StringBuilder(); long paths=0,pieces=0,filters=0,nonempty=0,bad=0;
    for(int x=5;x<=2001;x+=2){ long q=3*x+1; for(long z=(2*x-1+2)/3; z<x; z++){ if((z&1)==0) continue;
        var n=new List<long>{z}; var e=new List<int>(); long c=z; bool ok=false, fail=false; var seen=new HashSet<long>{z};
        while(!ok && !fail && e.Count<400){ long y=3*c+1; int k=0; while(true){ y>>=1; k++; if(y<x){ fail=true; break; } if(!seen.Add(y)){ fail=true; break; } if(y==q){ ok=true; break; } if((y&1)==1) break; } if(!fail){ c=y; e.Add(k); n.Add(y); } }
        if(!ok) continue; paths++; int b=e.Count; pieces+=b;
        var P=new int[b+1]; for(int i=1;i<=b;i++) P[i]=P[i-1]+e[i-1];
        // 3^b A_i = 2^P_i (n_i+1) 3^(b-i)
        var A=new BigInteger[b+1]; for(int i=0;i<=b;i++) A[i]=(BigInteger.One<<P[i])*(n[i]+1)*BigInteger.Pow(3,b-i);
        for(int i=1;i<=b;i++){ var delta=(BigInteger.Pow(2,e[i-1])-2)*(BigInteger.One<<P[i-1])*BigInteger.Pow(3,b-i); if(A[i]-A[i-1]!=delta) bad++; }
        for(int R=2;R<=16;R++){ filters++; BigInteger D=0; int first=-1; double w=0, rec=0; for(int i=1;i<b;i++){ if(e[i-1]>=2 && V2(n[i]+1)>=R){ D+=A[i]-A[i-1]; if(first<0) first=i; rec+=1.0/n[i]; w+=(double)V2(n[i]+1)/n[i]; } }
          if(first>0){ nonempty++; int v=0; var t=D; while(t>0 && t.IsEven){ t>>=1; v++; } if(v!=P[first-1]+1) bad++; }
          double S=(20.0*R+139)/Math.Pow(2,R); if(rec>S || w>(20.0*R*R+159*R+179)/Math.Pow(2,R)) bad++; if(D*(BigInteger.One<<R) > A[b]*(20*R+139)) bad++; } } }
    sb.AppendLine("normalized successes "+paths+", pieces "+pieces+", filters "+filters+" (nonempty "+nonempty+"), failures "+bad);
    int Rz=2; double U=60+1008*Math.Pow(2,-6)+1.0/244; int Bexp=6+(int)Math.Ceiling(2*U); while(!(Math.Log(20.0*Rz+139,2)+Bexp<Rz)) Rz++;
    double Ab=Math.Pow(2,52)*245/Math.Pow(3,34); int R2=2; while(!(Ab*(20.0*R2+139)/Math.Pow(2,R2)<1)) R2++;
    sb.AppendLine("example z=63,x=81: U="+U.ToString("F4")+", B=2^"+Bexp+", least R="+Rz+"; with b=34,m=52: R="+R2);
    return sb.ToString(); }
}
