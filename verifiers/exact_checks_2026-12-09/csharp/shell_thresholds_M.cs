// 2026-12-02 (Claude): for M = 2075*2^60, which depths k have T_k < M, and the
// proportion of parity words of length K all of whose prefixes satisfy 3^a > 2^j.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class ShellM {
  public static string Run(){
    var sb=new StringBuilder(); BigInteger M=new BigInteger(2075)*BigInteger.Pow(2,60);
    var good=new List<int>(); int firstBad=0; BigInteger Tbad=0, maxBelow=0; int argMax=0; int abad=0;
    for(int k=1;k<=1200;k++){
      BigInteger two=BigInteger.Pow(2,k), p3=1; int a=0; while(p3*3<two){ p3*=3; a++; }
      BigInteger T=a==0?BigInteger.Zero:BigInteger.Pow(2,k-a)*(p3-BigInteger.Pow(2,a))/(two-p3);
      if(T<M){ good.Add(k); if(firstBad==0 && T>maxBelow){ maxBelow=T; argMax=k; } }
      else if(firstBad==0){ firstBad=k; Tbad=T; abad=a; }
    }
    sb.AppendLine("first k with T_k>=M: "+firstBad+" (a*="+abad+", T_k="+Tbad+")");
    sb.AppendLine("so T_k<M for all k<= "+(firstBad-1)+"; largest T_k there "+maxBelow+" at k="+argMax);
    int beyond=0,last=0; var ex=new List<int>(); foreach(int k in good) if(k>firstBad){ beyond++; last=k; if(ex.Count<12) ex.Add(k); }
    sb.AppendLine("further k<=1200 with T_k<M: "+beyond+", last "+last+", first few "+string.Join(",",ex));
    // words with all prefixes non-contracting
    int K=firstBad-1; var f=new BigInteger[K+2]; f[0]=1;
    for(int j=1;j<=K;j++){ var g=new BigInteger[K+2]; BigInteger two=BigInteger.Pow(2,j);
      for(int a=0;a<j;a++){ if(f[a].IsZero) continue; if(BigInteger.Pow(3,a)>two) g[a]+=f[a]; if(BigInteger.Pow(3,a+1)>two) g[a+1]+=f[a]; }
      f=g; }
    BigInteger tot=0; for(int a=0;a<=K;a++) tot+=f[a];
    double prop=Math.Exp(BigInteger.Log(tot)-K*Math.Log(2));
    sb.AppendLine("K="+K+": words with every prefix non-contracting = "+tot+"; proportion of classes mod 2^K = "+prop.ToString("E6"));
    sb.AppendLine("count of residue classes that a least counterexample >= M may still lie in, mod 2^K, as above");
    return sb.ToString();
  }
}
