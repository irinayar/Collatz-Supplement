using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Step36 {
  public static string Run(){
    var sb=new StringBuilder(); BigInteger A=BigInteger.Parse("1306224645636967"), B=BigInteger.Parse("324259173170675712");
    var d=new SortedDictionary<string,List<int>>(); var miss=new List<int>(); int desc=0,meet=0,bad=0;
    for(int k=0;k<64;k++){ BigInteger p0=A+B*(138+8192*k), q0=B*524288, p=p0, q=q0; string res=null;
      for(int j=1;j<=74 && res==null;j++){ if(!q.IsEven){bad++;break;} if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;}
        if(p<p0 && q<=q0){ res="descent "+j; desc++; break; }
        if(!(p>p0 && q>=q0)) bad++;
        if(p%3==2 && q%3==0){ BigInteger a=(2*p-1)/3,b=2*q/3; if(a>0 && !a.IsEven && b.IsEven && a<p0 && b<=q0 && (3*a+1)/2==p && 3*b/2==q){ res="meeting "+j; meet++; } } }
      if(res==null) miss.Add(k); else { if(!d.ContainsKey(res)) d[res]=new List<int>(); d[res].Add(k); } }
    foreach(var kv in d) sb.AppendLine(kv.Key+": "+string.Join(",",kv.Value));
    sb.AppendLine("descents "+desc+" meetings "+meet+" misses "+miss.Count+": "+string.Join(",",miss)+" failures "+bad);
    BigInteger un=BigInteger.Parse("10846466299118310681811"), ud=BigInteger.Parse("11953490159763789447168");
    BigInteger ic=13, id=3*BigInteger.Pow(2,73); BigInteger n=un*id+ic*ud, m=ud*id; var g=BigInteger.GreatestCommonDivisor(n,m);
    sb.AppendLine("union "+(n/g)+" / "+(m/g)+"  inc check "+(BigInteger.Parse("39")*2*id == ic*524288*B*1));
    BigInteger w=BigInteger.Pow(2,71)+1+2*BigInteger.Parse("865984948471"), x=w; int s=0,o=0; while(x>=w){ if(x.IsEven) x/=2; else { x=(3*x+1)/2; o++; } s++; }
    sb.AppendLine("block40 "+w+" -> "+x+" "+s+"/"+(s+o));
    sb.AppendLine("408*2^31="+(408L*2147483648L)+" survivors "+(408L*41347483L));
    return sb.ToString(); }
}
