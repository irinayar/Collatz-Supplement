using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Union2 {
  const int T=150;
  struct Cyl { public BigInteger r; public int k; public int d; public BigInteger r3; }
  static List<Cyl> cyls=new List<Cyl>();
  static void Add(BigInteger r, BigInteger m){ int k=0; BigInteger d=m; while(d.IsEven){ d/=2; k++; } cyls.Add(new Cyl{ r=r%(BigInteger.One<<k), k=k, d=(int)d, r3=r%d }); }
  // measure (odd-relative, in units of 2^-T) of union inside the 2-adic cylinder (pr mod 2^pk), pk>=1
  static BigInteger Measure(BigInteger pr,int pk,List<Cyl> list){
    // list: cylinders compatible with (pr,pk)
    foreach(var c in list) if(c.k<=pk) return BigInteger.One<<(T-(pk-1));
    if(list.Count==0) return 0;
    if(pk>=T) return 0;
    var a=new List<Cyl>(); var b=new List<Cyl>(); foreach(var c in list){ if(((c.r>>pk)&1).IsZero) a.Add(c); else b.Add(c); }
    return Measure(pr,pk+1,a)+Measure(pr+(BigInteger.One<<pk),pk+1,b);
  }
  public static string Run(string flat, string[] extra, string[] parents){
    cyls.Clear(); foreach(var s in flat.Split(';')){ var p=s.Split(' '); Add(BigInteger.Parse(p[0]),BigInteger.Parse(p[1])); }
    Add(BigInteger.Parse("37335021664600935"), BigInteger.One<<58);
    for(int k=1;k<=140;k++){ BigInteger a=(k%2==0)?1:3; Add(((BigInteger.One<<k)*a-1)%(BigInteger.One<<(k+2)), BigInteger.One<<(k+2)); }
    var sb=new StringBuilder(); int baseCount=cyls.Count;
    var more=new List<string[]>(); more.Add(new string[0]); more.Add(extra.Length>0? extra[0].Split(';'):new string[0]); more.Add(extra.Length>1? (extra[0]+";"+extra[1]).Split(';'):new string[0]);
    for(int stage=0;stage<3;stage++){
      if(cyls.Count>baseCount) cyls.RemoveRange(baseCount,cyls.Count-baseCount);
      foreach(var s in more[stage]){ if(s.Length==0) continue; var p=s.Split(' '); Add(BigInteger.Parse(p[0]),BigInteger.Parse(p[1])); }
      BigInteger n,d; Share(1,2,out n,out d); sb.AppendLine("stage "+stage+": union "+n+"/"+d);
      if(stage==0){ int ok=0, bad=0; foreach(var row in parents){ var p=row.Split(' '); BigInteger rn,rd; Share(BigInteger.Parse(p[1]),BigInteger.Parse(p[2]),out rn,out rd); if(rn*BigInteger.Parse(p[4])==rd*BigInteger.Parse(p[3])) ok++; else { bad++; sb.AppendLine("  parent "+p[0]+" differs: "+rn+"/"+rd); } } sb.AppendLine("parent rows agreeing "+ok+", differing "+bad); }
    }
    return sb.ToString();
  }
  // share of the class R mod M (M=2^a*e, e|81, a>=1) covered by the union
  static void Share(BigInteger R,BigInteger M,out BigInteger num,out BigInteger den){
    int a=0; BigInteger e=M; while(e.IsEven){ e/=2; a++; }
    BigInteger total=0; int strata=0; BigInteger pr=R%(BigInteger.One<<a);
    for(int j=0;j<81;j++){ if(j%(int)e!=(int)(R%e)) continue; strata++;
      if(j%3==2){ total+=BigInteger.One<<(T-(a-1)); continue; }
      var list=new List<Cyl>(); foreach(var c in cyls){ if(j%c.d!=(int)c.r3) continue; int m=Math.Min(c.k,a); if(((c.r-pr)%(BigInteger.One<<m)).IsZero) list.Add(c); }
      BigInteger got=Measure(pr,a,list);
      // tail of C08: n = -1 mod 2^141
      BigInteger minus=(BigInteger.One<<141)-1; bool inParent=((minus-pr)%(BigInteger.One<<a)).IsZero;
      if(inParent){ bool covered=false; foreach(var c in list) if(c.k<=141 && ((minus-c.r)%(BigInteger.One<<c.k)).IsZero){ covered=true; break; } if(!covered) got+=BigInteger.One<<(T-141); }
      total+=got; }
    BigInteger whole=(BigInteger.One<<(T-(a-1)))*strata; var g=BigInteger.GreatestCommonDivisor(total,whole); num=total/g; den=whole/g;
  }
}

