using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class H16 {
  static readonly BigInteger A=BigInteger.Parse("1306224645636967"), B=BigInteger.Parse("324259173170675712");
  public static string Step37(){ var sb=new StringBuilder(); var d=new SortedDictionary<string,List<int>>(); int miss=0, bad=0;
    for(int k=0;k<64;k++){ BigInteger p0=A+B*(138+524288*(BigInteger)k), q0=B*33554432, p=p0, q=q0; string res=null;
      for(int j=1;j<=80 && res==null;j++){ if(!q.IsEven){bad++;break;} if(p.IsEven){p/=2;q/=2;} else {p=(3*p+1)/2;q=3*q/2;}
        if(p<p0 && q<=q0){ res="descent "+j; break; } if(p%3==2 && q%3==0){ BigInteger a=(2*p-1)/3,b=2*q/3; if(a>0 && !a.IsEven && b.IsEven && a<p0 && b<=q0 && (3*a+1)/2==p) res="meeting "+j; } }
      if(res==null) miss++; else { if(!d.ContainsKey(res)) d[res]=new List<int>(); d[res].Add(k); } }
    foreach(var kv in d) sb.AppendLine(kv.Key+": "+string.Join(",",kv.Value)); sb.AppendLine("misses "+miss+" bad "+bad);
    BigInteger n=BigInteger.Parse("347086921571785941818897"), m=BigInteger.Parse("382511685112441262309376"); // after failing half
    BigInteger gn=10*2, gd=33554432*B; BigInteger nn=n*gd+gn*m, dd=m*gd; var g=BigInteger.GreatestCommonDivisor(nn,dd); sb.AppendLine("union "+nn/g+" / "+dd/g);
    sb.AppendLine("share "+(204745*128+10)+"/"+(262144*128));
    return sb.ToString(); }
  public static string Block42(){ BigInteger w=BigInteger.Pow(2,71)+1+2*BigInteger.Parse("907471157367"), x=w; int s=0,o=0; while(x>=w){ if(x.IsEven) x/=2; else { x=(3*x+1)/2; o++; } s++; } return "block42 "+w+" -> "+x+" "+s+"/"+(s+o)+"; 424*2^31="+(424L*2147483648L)+" surv "+(424L*41347483L); }
  // profiles
  static List<int[]> first=new List<int[]>(), later=new List<int[]>();
  static int count; static string example;
  static void Rec(int K,int H,int depth,int len,BigInteger pn,BigInteger pd,string path){
    if(depth==K){ count++; if(example==null) example=path; return; }
    var set= depth==0? first: later; foreach(var c in set){ int l=c[0], a=c[1]; if(len+l>H) continue; BigInteger nn=pn*BigInteger.Pow(3,a), dd=pd*BigInteger.Pow(2,l); if(nn*200>901*dd) continue; Rec(K,H,depth+1,len+l,nn,dd,path+"("+l+","+a+")"); } }
  public static string Profiles(){ first.Clear(); later.Clear(); BigInteger Gn=BigInteger.Pow(1501,54), Gd=BigInteger.Pow(1500,54);
    for(int l=1;l<=54;l++) for(int a=0;a<=l;a++){ BigInteger p=BigInteger.Pow(3,a), q=BigInteger.Pow(2,l);
      if(l-a>=1 && p*200<=901*q && p*Gn>3*q*Gd) first.Add(new[]{l,a});
      if(l-a>=2 && p*2<=3*q && p*Gn>q*Gd) later.Add(new[]{l,a}); }
    var s="first "+first.Count+" later "+later.Count;
    foreach(var kh in new[]{new[]{4,43},new[]{4,44},new[]{5,54}}){ count=0; example=null; Rec(kh[0],kh[1],0,0,1,1,""); s+="; (K,H)=("+kh[0]+","+kh[1]+"): "+count+" "+example; }
    return s; }
  public static string Witness(){ BigInteger z=BigInteger.Parse("135302388805030143"), n=z, mn=-1, top=(3*z+1)/2; var seen=new HashSet<BigInteger>(); var o=""; for(int t=1;t<=55;t++){ n=n.IsEven? n/2:(3*n+1)/2; if(mn<0||n<mn) mn=n; bool f=seen.Add(n); if(n.IsEven && n%3==1 && f){ BigInteger x=(n-1)/3; if(!x.IsEven && x>z && x<=top && mn>=x) o+=" "+x+"@"+t; } }
    // small z
    int[] cnt=new int[8]; for(long y=3;y<500;y+=2){ long m=y, mm=long.MaxValue, tp=(3*y+1)/2; var sn=new HashSet<long>(); var hx=new List<long>(); for(int t=1;t<=54;t++){ m=(m&1)==0? m/2:(3*m+1)/2; if(m<mm) mm=m; bool f=sn.Add(m); if((m&1)==0 && m%3==1 && f){ long x=(m-1)/3; if((x&1)==1 && x>y && x<=tp && mm>=x) hx.Add(x); } } var len=new int[hx.Count]; int bst=0; for(int i=0;i<hx.Count;i++){ len[i]=1; for(int j=0;j<i;j++) if(hx[j]<hx[i] && len[j]+1>len[i]) len[i]=len[j]+1; bst=Math.Max(bst,len[i]); } cnt[bst]++; }
    return "witness:"+o+"; z<500 longest chain counts "+cnt[0]+","+cnt[1]+","+cnt[2]; }
}
