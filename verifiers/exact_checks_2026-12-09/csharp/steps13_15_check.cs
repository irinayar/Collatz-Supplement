// 2026-12-03 (Claude): independent check of explorer steps 13-15 as printed in the night working copy.
using System; using System.Collections.Generic; using System.Numerics; using System.Text; using System.Text.RegularExpressions;
public static class Steps {
  static List<string[]> Rows(string table){ var r=new List<string[]>(); foreach(Match m in Regex.Matches(table,@"(?m)^(\d+)&(\d+)(?:&(\d+))?\\\\")) r.Add(new[]{m.Groups[1].Value,m.Groups[2].Value,m.Groups[3].Value}); return r; }
  public static string Run(string sec,long N0,long M0,int depth){
    var sb=new StringBuilder();
    var tabs=Regex.Matches(sec,@"\\begin\{tabular\}.*?\\end\{tabular\}",RegexOptions.Singleline);
    var t1=Rows(tabs[0].Value); var t2=Rows(tabs[1].Value); var t3=Rows(tabs[2].Value);
    var words=new List<string>(); foreach(Match m in Regex.Matches(sec,@"(?<![\d\w])([01]{30,})(?![\d\w])")) words.Add(m.Groups[1].Value);
    int bad=0;
    for(int c=0;c<t1.Count;c++){ BigInteger R=BigInteger.Parse(t1[c][0]), M=BigInteger.Parse(t1[c][1]); int k=int.Parse(t1[c][2]);
      BigInteger a=R,b=M,U=0; int odd=0; var w=new StringBuilder();
      for(int i=1;i<=k;i++){ if(!b.IsEven){ bad+=100; break; } bool o=!a.IsEven; w.Append(o?'1':'0'); if(o){ a=(3*a+1)/2; b=3*b/2; U=3*U+(BigInteger.One<<(i-1)); odd++; } else { a/=2; b/=2; }
        if(i<k){ if(!(a>R && b>=M)) bad++; } else if(!(a<R && b<M)) bad++; }
      if(a!=BigInteger.Parse(t2[c][0])||b!=BigInteger.Parse(t2[c][1])) bad++;
      if(U!=BigInteger.Parse(t3[c][0])||(BigInteger.One<<k)-BigInteger.Pow(3,odd)!=BigInteger.Parse(t3[c][1])) bad++;
      if((BigInteger.One<<k)*a!=BigInteger.Pow(3,odd)*R+U) bad++;
      if(c<words.Count && words[c]!=w.ToString()) bad++; }
    // all 32 refinements of the base progression
    var succ=new List<int>(); var res=new List<int>(); int mismatch=0;
    for(int u=0;u<32;u++){ BigInteger a0=(BigInteger)N0+(BigInteger)M0*u, b0=(BigInteger)M0*32; BigInteger a=a0,b=b0; int first=0; bool mixed=false;
      for(int i=1;i<=depth;i++){ if(!b.IsEven){ return "odd slope at u="+u+" step "+i; } bool o=!a.IsEven; if(o){ a=(3*a+1)/2; b=3*b/2; } else { a/=2; b/=2; } if(a<a0&&b<b0){ first=i; break; } if(!(a>=a0&&b>=b0)) mixed=true; }
      int row=-1; for(int c=0;c<t1.Count;c++){ BigInteger R=BigInteger.Parse(t1[c][0]), M=BigInteger.Parse(t1[c][1]); if((a0-R)%M==0 && b0%M==0) row=c; }
      if(first>0){ succ.Add(u); if(row<0 || int.Parse(t1[row][2])!=first) mismatch++; } else { res.Add(u); if(row>=0) mismatch++; if(mixed) mismatch++; } }
    sb.Append("rows "+t1.Count+", words "+words.Count+", certificate failures "+bad+"; of 32 atoms "+succ.Count+" descend by step "+depth+", residual "+string.Join(",",res)+"; mismatches "+mismatch);
    return sb.ToString(); }
}
