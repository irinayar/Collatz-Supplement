using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Post39 {
  public static string Run(){
    var sb=new StringBuilder(); BigInteger R=BigInteger.Parse("1306224645636967"), M=BigInteger.Parse("324259173170675712");
    var prev="PPM-PDPDSP--P---PP--PDP-SP--P-D-PPD-PMPDSP--P--DPP--P-P-SP--P-D-PPD-PDPDSPD-P---PP--P-PDSP-DP-D-PPD-PDP-SP--PDD-PPD-P-P-SP--P---";
    var full=new HashSet<int>{19,23,27,55,59,83,99,103,119,123}; var lifts=new List<int>(); int open128=0;
    for(int h=0;h<128;h++){ if(prev[h]=='-' && !full.Contains(h) && h!=3 && h!=67){ open128++; for(int k=0;k<8;k++) lifts.Add(h+128*k); } }
    for(int k=0;k<4;k++) lifts.Add(195+256*k);
    var d64=new List<int>(); var d65=new List<int>(); var meet=new List<int>(); int toobig=0,none=0,bad=0;
    foreach(var h in lifts){ BigInteger p0=R+M*h,q0=M*1024,p=p0,q=q0; int first=0; BigInteger z58p=0,z58q=0;
      for(int j=1;j<=65;j++){ if(!q.IsEven){bad++;break;} if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;}
        if(j==58){z58p=p;z58q=q;}
        if(first==0){ bool earlier = q>=q0 && p>p0; bool down = q<=q0 && p<p0; if(down) first=j; else if(!earlier) bad++; } }
      if(first==64){ d64.Add(h); continue; } if(first==65){ d65.Add(h); continue; } if(first!=0){ bad++; continue; }
      // meeting test after 58 steps
      BigInteger F=z58p+1,G=z58q; int e=0; var g=G; while(g.IsEven){g/=2;e++;} int k2=0; var f=F; while(f.IsEven){f/=2;k2++;}
      if(k2<e-1 && (BigInteger.Pow(3,k2)*(F>>k2))%4==1){ BigInteger mp=(z58p-1)/2, mq=z58q/2; if(mp>0 && mp<p0 && mq<=q0) meet.Add(h); else if(mp>p0 && mq>=q0) toobig++; else bad++; } else none++; }
    var s64=new SortedSet<int>(); foreach(var h in d64) s64.Add(h%512);
    sb.AppendLine("open classes mod128 "+open128+", lifts "+lifts.Count);
    sb.AppendLine("descent at 64: "+d64.Count+" lifts, residues mod512: "+string.Join(",",s64));
    d65.Sort(); sb.AppendLine("descent at 65: "+d65.Count+": "+string.Join(",",d65));
    sb.AppendLine("meetings only: "+string.Join(",",meet)+"; reduced total "+(d64.Count+d65.Count+meet.Count)+"; partner too large "+toobig+"; no reduction otherwise "+none+"; failures "+bad);
    foreach(var h in meet){ BigInteger p=R+M*h,q=M*1024; for(int j=0;j<58;j++){ if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;} } BigInteger F=p+1; int k=0; while(F.IsEven){F/=2;k++;} BigInteger a=p,b=q; for(int j=0;j<k+2;j++){ if(a.IsEven){a/=2;b/=2;} else {a=(3*a+1)/2;b=3*b/2;} } sb.AppendLine("h="+h+" k="+k+" z "+p+" m "+((p-1)/2)+" common "+a+" + "+b+" s"); }
    return sb.ToString();
  }
}
