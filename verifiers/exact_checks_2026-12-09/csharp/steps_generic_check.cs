// 2026-12-03 (Claude): generic check of explorer step tables.
using System; using System.Collections.Generic; using System.Numerics; using System.Text; using System.Text.RegularExpressions;
public static class Steps2 {
  public static string Run(string sec,int split){
    var tabs=Regex.Matches(sec,@"\\begin\{tabular\}.*?\\end\{tabular\}",RegexOptions.Singleline);
    var t=new List<List<string[]>>(); foreach(Match tm in tabs){ var rows=new List<string[]>(); foreach(string line in tm.Value.Split('\n')){ var x=line.Trim(); if(!x.EndsWith("\\\\")&&!x.Contains("\\\\")) continue; x=x.Substring(0,x.IndexOf("\\\\")); var c=x.Split('&'); bool num=true; for(int i=0;i<c.Length;i++){ c[i]=c[i].Trim().Trim('$'); BigInteger z; if(!BigInteger.TryParse(c[i],out z)) num=false; } if(num) rows.Add(c); } if(rows.Count>0) t.Add(rows); }
    var bm=Regex.Match(sec,@"n=(\d+)\+(\d+)u"); var N0=BigInteger.Parse(bm.Groups[1].Value); var M0=BigInteger.Parse(bm.Groups[2].Value);
    var cert=t[0]; int off=cert[0].Length-3; int bad=0, depth=0;
    var words=new List<string>(); foreach(Match m in Regex.Matches(sec,@"(?<![\d\w])([01]{30,})(?![\d\w])")) words.Add(m.Groups[1].Value);
    for(int c=0;c<cert.Count;c++){ var R=BigInteger.Parse(cert[c][off]); var M=BigInteger.Parse(cert[c][off+1]); int k=int.Parse(cert[c][off+2]); depth=Math.Max(depth,k);
      BigInteger a=R,b=M,U=0; int odd=0; var w=new StringBuilder();
      for(int i=1;i<=k;i++){ if(!b.IsEven){ bad+=100; break; } bool o=!a.IsEven; w.Append(o?'1':'0'); if(o){ a=(3*a+1)/2; b=3*b/2; U=3*U+(BigInteger.One<<(i-1)); odd++; } else { a/=2; b/=2; } if(i<k){ if(!(a>R && b>=M)) bad++; } else if(!(a<R && b<M)) bad++; }
      if(t.Count>1 && t[1].Count==cert.Count){ var r=t[1][c]; int o2=r.Length==5?1:r.Length-2; if(r.Length==5){ if(BigInteger.Parse(r[3])!=R-a || BigInteger.Parse(r[4])!=M-b) bad++; } if(a!=BigInteger.Parse(r[o2])||b!=BigInteger.Parse(r[o2+1])) bad++; } else bad++;
      if(t.Count>2 && t[2].Count==cert.Count){ var r=t[2][c]; int o3=r.Length-2; if(U!=BigInteger.Parse(r[o3])) bad++; if((BigInteger.One<<k)-BigInteger.Pow(3,odd)!=BigInteger.Parse(r[o3+1])) bad++; }
      if(words.Count==cert.Count && words[c]!=w.ToString()) bad++; }
    int succ=0; var res=new List<int>(); int mism=0;
    for(int u=0;u<split;u++){ var a0=N0+M0*u; var b0=M0*split; BigInteger a=a0,b=b0; int first=0; bool mixed=false;
      for(int i=1;i<=depth;i++){ if(!b.IsEven) return "odd slope u="+u; if(!a.IsEven){ a=(3*a+1)/2; b=3*b/2; } else { a/=2; b/=2; } if(a<a0&&b<b0){ first=i; break; } if(!(a>=a0&&b>=b0)) mixed=true; }
      int row=-1; for(int c=0;c<cert.Count;c++){ var R=BigInteger.Parse(cert[c][off]); var M=BigInteger.Parse(cert[c][off+1]); if((a0-R)%M==0 && b0%M==0) row=c; }
      if(first>0){ succ++; if(row<0||int.Parse(cert[row][off+2])!=first) mism++; } else { res.Add(u); if(row>=0||mixed) mism++; } }
    return "rows "+cert.Count+", words "+words.Count+", tables "+t.Count+", certificate failures "+bad+"; of "+split+" atoms "+succ+" descend by step "+depth+", residual "+res.Count+", mismatches "+mism; }
}