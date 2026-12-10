using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class P13 {
  static BigInteger R=BigInteger.Parse("1306224645636967"), M=BigInteger.Parse("324259173170675712");
  static bool Step(ref BigInteger p, ref BigInteger q){ if(!q.IsEven) return false; if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;} return true; }
  public static string Run(){
    var sb=new StringBuilder(); int bad=0;
    // Step 32
    { BigInteger p0=R, q0=4*M, p=p0, q=q0; var w=new StringBuilder(); BigInteger minI=-1, minS=-1; for(int j=1;j<=57;j++){ w.Append(p.IsEven?'0':'1'); if(!Step(ref p,ref q)){bad++;break;} if(!(p>p0&&q>q0)) bad++; if(minI<0||p-p0<minI) minI=p-p0; if(minS<0||q-q0<minS) minS=q-q0; }
      BigInteger m0=BigInteger.Parse("906947257123411"), m1=BigInteger.Parse("900567811781994726");
      m1=BigInteger.Parse("900567811781994726"); 
      bool ep = p==BigInteger.Parse("1360420885685117") && q==BigInteger.Parse("1350851717672992089");
      BigInteger mp=(2*p-1)/3, mq=2*q/3; bool partner = (2*p-1)%3==0 && 2*q%3==0 && !mp.IsEven && mq.IsEven;
      BigInteger a=mp,b=mq; Step(ref a,ref b);
      sb.AppendLine("step32 word "+w.ToString()); sb.AppendLine("endpoint as reported "+ep+" partner "+mp+" + "+mq+" s; T(partner)=endpoint "+(a==p&&b==q)+"; gap "+(p0-mp)+" + "+(q0-mq)+" s; min gap coefficients "+minI+","+minS); }
    // depth 62 on the 72 residual atoms mod 128
    var res=new List<int>(); for(int h=0;h<128;h++){ bool r=(h%8==2)||(h%16==14)||(h%8==5)||(h%4==3); if(r) res.Add(h); }
    var d61=new List<int>(); var d62=new List<int>(); var meet=new List<int>(); var other=new List<int>();
    foreach(var h in res){ BigInteger p0=R+M*h, q0=M*128, p=p0, q=q0; int first=0; BigInteger p60=0,q60=0;
      for(int j=1;j<=62;j++){ if(!Step(ref p,ref q)){bad++;break;} if(j==60){p60=p;q60=q;} bool below=p<p0&&q<q0, above=p>p0&&q>q0; if(first==0){ if(below) first=j; else if(!above) bad++; } }
      if(first==61) d61.Add(h); else if(first==62) d62.Add(h); else if(first!=0) bad++; else {
        // one-step odd inverse meetings at any step up to 62
        BigInteger a=p0,b=q0; bool found=false; int at=0; for(int j=1;j<=62;j++){ Step(ref a,ref b); BigInteger u=2*a-1, v=2*b; if(u%3==0 && v%3==0){ BigInteger mp=u/3,mq=v/3; if(!mp.IsEven && mq.IsEven && mp>0 && mp<p0 && mq<q0){ found=true; at=j; break; } } }
        if(found){ meet.Add(h); sb.AppendLine("meeting atom h="+h+" at step "+at); } else other.Add(h); } }
    sb.AppendLine("residual atoms "+res.Count+"; first descent 61: "+string.Join(",",d61)+"; 62: "+string.Join(",",d62)+"; meetings "+string.Join(",",meet)+"; remaining "+other.Count);
    // figure categories
    var cat=new StringBuilder(); for(int h=0;h<128;h++){ int m16=h%16; char c; if(m16==0||m16==1||m16==4||m16==6||m16==9||m16==12) c='P'; else if(m16==8) c='S'; else if(d61.Contains(h)||d62.Contains(h)) c='D'; else if(meet.Contains(h)) c='M'; else c='-'; cat.Append(c); }
    sb.AppendLine("cells "+cat.ToString());
    // fractions
    BigInteger n1=BigInteger.Parse("5296126122616362623"), d1=BigInteger.Parse("5836665117072162816"), x=BigInteger.Parse("2594073385365405696");
    BigInteger a2=n1*x+d1, b2=d1*x; var g=BigInteger.GreatestCommonDivisor(a2,b2); a2/=g; b2/=g; BigInteger y=BigInteger.Parse("10376293541461622784"); BigInteger a3=a2*y+11*b2, b3=b2*y; g=BigInteger.GreatestCommonDivisor(a3,b3); a3/=g;b3/=g;
    sb.AppendLine("union after step32 "+a2+"/"+b2+"; after depth62 "+a3+"/"+b3);
    // six depth-18 meetings
    foreach(var r in new long[]{121471,183295,190207,199423,236031,242175}){ BigInteger p0=r,q0=262144,p=p0,q=q0, s=r-2,t=262144; for(int j=1;j<=18;j++){ Step(ref p,ref q); Step(ref s,ref t); if(!(p>p0&&q>q0)) bad++; } sb.AppendLine(r+": common endpoint "+p+"+"+q+"t equal "+(p==s&&q==t)); }
    sb.AppendLine("failures "+bad);
    return sb.ToString(); }
}
