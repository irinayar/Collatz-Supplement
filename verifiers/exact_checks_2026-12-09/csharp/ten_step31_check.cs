using System; using System.Collections.Generic; using System.Numerics; using System.Text; using System.Text.RegularExpressions;
public static class Step31 {
  public static string Run(string tex){
    var sb=new StringBuilder(); int bad=0;
    BigInteger R=BigInteger.Parse("1926051365925800154114168304392367768423"), D=BigInteger.Parse("392005286692921109909807547761396979597312");
    int a0=tex.IndexOf("\\label{ten:step31}"), a1=tex.IndexOf("\\label{ten:explorer-c13-ancestors}"); string s=tex.Substring(a0,a1-a0);
    var parts=Regex.Split(s,@"\\paragraph\{\$b=");
    var covered=new HashSet<int>();
    for(int i=1;i<parts.Length;i++){ var h=Regex.Match(parts[i],@"^(\d+),\\,d=(\d+),\\,k=(\d+)"); int b=int.Parse(h.Groups[1].Value), d=int.Parse(h.Groups[2].Value), k=int.Parse(h.Groups[3].Value);
      for(int u=b;u<32;u+=d) covered.Add(u);
      var word=new StringBuilder(); foreach(Match m in Regex.Matches(parts[i],@"\\mathtt\{([01]+)\}")){ word.Append(m.Groups[1].Value); if(word.Length>=k) break; }
      var nums=Regex.Matches(parts[i],@"\d{30,}"); 
      BigInteger p0=R+D*b, q0=D*d, p=p0, q=q0; bool early=false;
      for(int j=0;j<k;j++){ if(!q.IsEven){ bad++; break; } int bit=p.IsEven?0:1; if(word.Length<k || word[j]-'0'!=bit) { bad++; break; } if(bit==0){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;}
        if(j+1<k && !(p>p0 && q>q0)) early=true; }
      bool final=p<p0 && q<q0;
      bool printed=nums.Count>=4 && BigInteger.Parse(nums[0].Value)==p && BigInteger.Parse(nums[1].Value)==q && BigInteger.Parse(nums[2].Value)==p0-p && BigInteger.Parse(nums[3].Value)==q0-q;
      if(!final||early||!printed) bad++;
      sb.AppendLine("b="+b+" d="+d+" k="+k+" word "+word.Length+" strict descent at k "+final+", none earlier "+(!early)+", printed numbers "+printed);
    }
    // residual: no descent through 140
    var res=new int[]{1,2,4,10,12,14,17,18,22,25,26,28,30};
    foreach(var u in res){ BigInteger p0=R+D*u,q0=D*32,p=p0,q=q0; for(int j=1;j<=140;j++){ if(!q.IsEven){bad++;break;} if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;} if(p<p0 && q<q0){bad++;break;} } covered.Add(u); }
    sb.AppendLine("residues accounted "+covered.Count+"/32, descended "+(32-res.Length));
    // C13 identities
    Func<BigInteger,BigInteger,int,BigInteger[]> go=(p,q,k)=>{ for(int j=0;j<k;j++){ if(!q.IsEven){ bad++; break; } if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;} } return new[]{p,q}; };
    var x=go(BigInteger.Parse("37335021664600935"),BigInteger.Parse("288230376151711744"),58); var y=go(BigInteger.Parse("34563626408831019"),BigInteger.Parse("266834907194665104"),4);
    bool c13= x[0]==y[0] && x[1]==y[1] && x[0]==BigInteger.Parse("58326119564902346") && x[1]==BigInteger.Parse("450283905890997363");
    var u1=go(BigInteger.Parse("11963051995521297132686137588671578983"),BigInteger.Parse("42535295865117307932921825928971026432"),125); var u2=go(BigInteger.Parse("9238051864232669632347195614003953813"),BigInteger.Parse("32846406536521316292462935601418510578"),1);
    bool c125=u1[0]==u2[0] && u1[1]==u2[1] && u1[0]==BigInteger.Parse("13857077796349004448520793421005930720") && u1[1]==BigInteger.Parse("49269609804781974438694403402127765867");
    sb.AppendLine("58/4 meeting "+c13+", 125/1 meeting "+c125);
    sb.AppendLine("failures "+bad);
    return sb.ToString(); }
}
