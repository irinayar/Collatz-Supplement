// 2026-12-02 (Claude): independent check of the search at the 21 later endpoints (pairs (d_i,j_i), height parameter H).
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Later {
  struct S { public BigInteger z; public int e,b; public S(BigInteger z,int e,int b){this.z=z;this.e=e;this.b=b;} }
  public static string Run(){
    var sb=new StringBuilder(); var M0=2075*(BigInteger.One<<60); var b0=M0-1;
    var p3=new BigInteger[400]; var p2=new BigInteger[400]; p3[0]=1; p2[0]=1; for(int i=1;i<400;i++){ p3[i]=3*p3[i-1]; p2[i]=2*p2[i-1]; }
    long queries=0, states=0; int earlier=0; var pairs=new List<string>(); var high=new List<string>();
    for(int i=0;i<21;i++){ var n=BigInteger.Parse("2462450552522594384031")+i*BigInteger.Parse("110680464442257309696");
      var c=n; int evens=0, H=0; for(int s=1;s<=400;s++){ bool even=c.IsEven; if(even){ evens++; if(evens==2){ H=s-1; break; } } c=even?c>>1:(3*c+1)>>1; }
      var t=n; int d=0; var path=new List<BigInteger>{n}; while(true){ t=t.IsEven?t>>1:(3*t+1)>>1; d++; path.Add(t); if(t<M0) break; }
      int found=-1;
      for(int j=8;j<=d && found<0;j++){ var y=path[j]; if(j==d){ found=j; break; } queries++;
        int B=0; while(p2[B+8]*y>p3[B]*b0) B++;
        var st=new Stack<S>(); st.Push(new S(y,8,B));
        while(st.Count>0 && found<0){ var q=st.Pop(); if(q.z<=b0){ found=j; break; } if(p2[q.b]*(q.z+1)>p3[q.b]*M0) continue; states++;
          // odd inverse pushed first so that the even inverse is tried first
          if(q.b>0){ var w=2*q.z-1; if(w%3==0){ var v=w/3; if(v>0 && !v.IsEven) st.Push(new S(v,q.e,q.b-1)); } }
          if(q.e>0) st.Push(new S(2*q.z,q.e-1,q.b)); } }
      pairs.Add("("+d+","+found+")"); if(found<d){ earlier++; } if(found<d && H>=66) high.Add("i="+i+" H="+H+" j="+found+" d="+d);
      if(H==70) sb.AppendLine("H=70 start: i="+i+" n="+n+" d="+d+" j="+found+" T^d="+path[d]); }
    sb.AppendLine("pairs (d,j): "+string.Join(",",pairs));
    sb.AppendLine("earlier than direct: "+earlier+"; with H>=66: "+string.Join("; ",high));
    sb.AppendLine("queries "+queries+", states expanded "+states);
    return sb.ToString();
  }
}
