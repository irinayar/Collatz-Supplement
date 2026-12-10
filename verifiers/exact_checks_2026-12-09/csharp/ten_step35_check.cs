using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Step35 {
  public static string Run(){
    var sb=new StringBuilder(); BigInteger A=BigInteger.Parse("1306224645636967"), B=BigInteger.Parse("324259173170675712");
    int desc=0,meet=0,open=0,bad=0;
    foreach(int child in new int[]{138,266,522,778}) for(int k=0;k<8;k++){ int h=child+1024*k;
      BigInteger p0=A+B*h,q0=B*8192,p=p0,q=q0; string res=null; int mj=0; BigInteger mp=0,mq=0;
      for(int j=1;j<=68 && res==null;j++){ if(!q.IsEven){bad++;break;} if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;}
        if(p<p0 && q<=q0){ res="descent "+j; break; }
        if(!(p>p0 && q>=q0)){ bad++; }
        if(mj==0 && p%3==2 && q%3==0){ BigInteger a=(2*p-1)/3,b=2*q/3; if(a>0 && !a.IsEven && b.IsEven && a<p0 && b<=q0){ mj=j; mp=a; mq=b; } } }
      if(res!=null){desc++; sb.AppendLine(h+": "+res+(mj>0?" (meeting also at "+mj+")":""));} else if(mj>0){meet++; sb.AppendLine(h+": meeting at "+mj+", partner "+mp+" + "+mq+" s");} else open++; }
    sb.AppendLine("descents "+desc+", meetings "+meet+", open "+open+", failures "+bad);
    BigInteger u=BigInteger.Parse("677904143694894417607")*16+99; sb.AppendLine("union "+u+" / "+(81*BigInteger.Pow(2,67)));
    return sb.ToString();
  }
}
