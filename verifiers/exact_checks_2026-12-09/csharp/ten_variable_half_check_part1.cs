// Published copy: absolute paths of the author's machine were replaced by relative ones (place the named input in the working directory).
using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Var3 {
  static readonly BigInteger A=BigInteger.Parse("1306224645636967"), B=BigInteger.Parse("324259173170675712");
  static int V2(BigInteger x){ if(x.IsZero) return 100000; int c=0; while(x.IsEven){x/=2;c++;} return c; }
  // class t = r mod 2^e. returns reduction type/step or null
  static string Test(BigInteger r,int e,int H,out int step){ BigInteger p0=A+B*r, q0=B<<e, p=p0, q=q0; step=0;
    for(int j=1;j<=H;j++){ if(!q.IsEven) return null; if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;}
      if(p<p0 && q<=q0){ step=j; return "descent"; }
      if(p%3==2 && q%3==0){ BigInteger a=(2*p-1)/3,b=2*q/3; if(a>0 && !a.IsEven && b.IsEven && a<p0 && b<=q0){ step=j; return "meeting"; } }
      // intermediate meeting: z=T^j(n) odd, z+1=2^k v, 3^k v = 1 mod 4, m=(z-1)/2 < n
      if(!p.IsEven && q.IsEven){ BigInteger F=p+1; int k=V2(F); int g=V2(q); if(k>=2 && k+1<g){ BigInteger v=F>>k; if((BigInteger.ModPow(3,k,4)*(v%4))%4==1){ BigInteger a=(p-1)/2,b=q/2; if(a>0 && a<p0 && b<=q0){ step=j; return "intermediate"; } } } } }
    return null; }
  public static string Run(int H){
    var sb=new StringBuilder();
    // z=T^53(n) as affine in t
    BigInteger zc=BigInteger.Parse("2418526018995763"), zs=BigInteger.Parse("600378541187996484");
    BigInteger num=0; int D=40; var counts=new SortedDictionary<string,int>(); var leaves=new List<string>();
    for(int k=9;k<=H-53;k++){
      // find residue t mod 2^k with t=3 mod 128, v2(z+1)=k and 3^k v = 3 mod 4
      BigInteger found=-1; for(long s=0;s<(1L<<(k-7));s++){ BigInteger t=3+128*(BigInteger)s; BigInteger F=zc+zs*t+1; if(V2(F)!=k) continue; BigInteger v=F>>k; if((BigInteger.ModPow(3,k,4)*(v%4))%4!=3) continue; found=t; break; }
      if(found<0){ sb.AppendLine("k="+k+" none"); continue; }
      BigInteger covered=0; var stack=new Stack<Tuple<BigInteger,int>>(); stack.Push(Tuple.Create(found,k)); int nodes=0, red=0, openLeaves=0;
      while(stack.Count>0){ var n=stack.Pop(); nodes++; BigInteger r=n.Item1; int e=n.Item2; int fixedSteps=55+e; int step; string res=Test(r,e,Math.Min(H,fixedSteps),out step);
        if(res!=null){ covered+=BigInteger.One<<(D-e); red++; if(!counts.ContainsKey(res)) counts[res]=0; counts[res]++; leaves.Add(k+","+r+","+e+","+res+","+step); continue; }
        if(fixedSteps>=H){ openLeaves++; continue; }
        stack.Push(Tuple.Create(r,e+1)); stack.Push(Tuple.Create(r+(BigInteger.One<<e),e+1)); }
      num+=covered;
      sb.AppendLine("k="+k+" t="+found+" mod 2^"+k+": reduced classes "+red+", open "+openLeaves+", density in t "+covered+"/2^"+D+" of "+(BigInteger.One<<(D-k)));
    }
    // density within t=3 mod 128 : divide by 2^-7
    var g=BigInteger.GreatestCommonDivisor(num<<7,BigInteger.One<<D);
    sb.AppendLine("reduced share of class t=3 mod128 from failing half: "+((num<<7)/g)+"/"+((BigInteger.One<<D)/g));
    foreach(var c in counts) sb.AppendLine(c.Key+": "+c.Value);
    sb.AppendLine("leaves "+leaves.Count);
    System.IO.File.WriteAllLines(@"var3_leaves.csv",leaves);
    return sb.ToString(); }
}


// ---- sample verification on actual integers ----
