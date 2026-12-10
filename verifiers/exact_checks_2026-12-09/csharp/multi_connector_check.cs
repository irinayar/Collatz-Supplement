// 2026-12-03 (Claude): second reading of the multi-connector rank budget examples.
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Multi {
  static void Block(int[] W,out BigInteger B,out int E){ B=1; E=0; BigInteger p3=3; foreach(int e in W){ B=BigInteger.Pow(2,e)*B+p3; p3*=3; E+=e; } }
  static void Go(BigInteger y,int j,int[][] W,int left,ref long count){ if(j==W.Length){ count++; return; } BigInteger B; int E; Block(W[j],out B,out E); var m=BigInteger.Pow(3,W[j].Length+1);
    for(int d=1;d<=left;d++){ var n=BigInteger.Pow(2,d+E)*y-B; if(n<=0 || n%m!=0) continue; var v=n/m; if(v%3==0) continue; Go(v,j+1,W,left-d,ref count); } }
  static long Bound(int[][] W,int budget){ var ways=new long[budget+1]; ways[0]=1; foreach(var w in W){ int p=2; for(int i=0;i<w.Length;i++) p*=3; var nx=new long[budget+1]; for(int s=0;s<=budget;s++){ if(ways[s]==0) continue; for(int h=0;;h++){ int cost=p*(3*h/2); if(s+cost>budget) break; nx[s+cost]+=ways[s]; } } ways=nx; } long t=0; foreach(var x in ways) t+=x; return t; }
  public static string Run(){ var sb=new StringBuilder();
    var cases=new object[][]{ new object[]{244,new int[][]{new[]{1},new[]{2}},30}, new object[]{256,new int[][]{new[]{1,2},new[]{2,1}},60}, new object[]{244,new int[][]{new[]{1,2,1},new[]{2,1,2}},70} };
    foreach(var c in cases){ var W=(int[][])c[1]; int D=(int)c[2]; long n=0; Go((int)c[0],0,W,D,ref n); sb.AppendLine("y="+c[0]+" D="+D+": tuples "+n+", bound "+Bound(W,D-W.Length)); }
    return sb.ToString(); }
}