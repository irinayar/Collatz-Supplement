using System; using System.Numerics; using System.Collections.Generic; using System.Text;
public static class Norm {
  static BigInteger P(int b,int e){ return BigInteger.Pow(b,e); }
  public static string Gaps(){
    var sb=new StringBuilder(); BigInteger bn=0,bd=1; int bm=0,bb=0; BigInteger A=1, low=1; int e=0;
    for(int m=1;m<=10000;m++){ A*=2; while(low*3<A){ low*=3; e++; }
      for(int k=0;k<2;k++){ BigInteger B= k==0? low: low*3; int b=e+1+k; if(b>m) continue; BigInteger num=BigInteger.Abs(A-B), den=BigInteger.Max(A,B); if(bm==0 || num*bd < bn*den){ bn=num; bd=den; bm=m; bb=b; } }
      if(m==10||m==100||m==1000||m==10000){ BigInteger c=(bd+bn-1)/bn; sb.AppendLine("N="+m+" m="+bm+" b="+bb+" c="+c); }
    }
    BigInteger X=P(2,52), Y=P(3,33); sb.AppendLine("63 bound: "+ ((double)BigInteger.Max(X,Y)/(double)BigInteger.Abs(X-Y)*(55.0/3)));
    sb.AppendLine("1/ln(log2 3) = "+(1.0/Math.Log(Math.Log(3,2))).ToString("F10"));
    return sb.ToString();
  }
  static BigInteger Inv(BigInteger a, BigInteger mod){ BigInteger g=mod,x=0,x1=1,a1=((a%mod)+mod)%mod; while(a1!=0){ var qq=g/a1; var t=g-qq*a1; g=a1; a1=t; var t2=x-qq*x1; x=x1; x1=t2; } return ((x%mod)+mod)%mod; }
  static bool Check(BigInteger z, BigInteger x, BigInteger y, string word){
    if(!(x>=5 && !x.IsEven && !z.IsEven && z<x && 3*z>=2*x-1 && y==3*x+1)) return false;
    BigInteger n=z; var seen=new HashSet<BigInteger>(); seen.Add(n);
    for(int i=0;i<word.Length;i++){ bool odd=!n.IsEven; if(odd!=(word[i]=='1')) return false; n= odd? (3*n+1)/2 : n/2; if(n<x) return false; if(i<word.Length-1 && n==y) return false; if(!seen.Add(n)) return false; }
    return n==y; }
  static bool Build(string W,int f,out BigInteger z,out BigInteger x,out BigInteger y,out int a,out BigInteger hOverD,out string word){
    int L=W.Length; BigInteger C=0; int s=0; for(int j=0;j<L;j++){ if(W[j]=='1'){ C=3*C+P(2,j); s++; } }
    BigInteger E=C-P(3,s), D=P(2,L+f); a=1; while(!(P(3,a+s)>3*P(2,a)*D)) a++;
    BigInteger mod=2*D; BigInteger r=((-E*Inv(BigInteger.ModPow(3,a+s,mod),mod))%mod+mod)%mod; BigInteger h=4*D+r;
    z=P(2,a)*h-1; BigInteger num=P(3,a+s)*h+E; y=num/D; x=(y-1)/3; hOverD=h/D; word=new string('1',a)+W+new string('0',f);
    return num%D==0 && (y-1)%3==0 && P(3,a+s)*2 < 9*P(2,a)*D; }
  static bool Fam(int s,int f,out BigInteger z,out BigInteger x,out BigInteger y,out int a,out string word){
    BigInteger D=P(2,f+2*s), C=2*P(4,s)-P(3,s+1); a=1; while(!(P(3,a+s)>3*P(2,a)*D)) a++;
    BigInteger mod=2*D; BigInteger r=((-C*Inv(BigInteger.ModPow(3,a+s,mod),mod))%mod+mod)%mod; BigInteger h=((C==-1)?2*D:4*D)+r;
    z=P(2,a)*h-1; BigInteger num=P(3,a+s)*h+C; y=num/D; x=(y-1)/3; var w=new StringBuilder(new string('1',a)); for(int i=0;i<s;i++) w.Append("01"); w.Append(new string('0',f)); word=w.ToString();
    return num%D==0 && (y-1)%3==0; }
  public static string Paths(){
    var sb=new StringBuilder(); BigInteger z,x,y,hd; int a; string word; int cases=0,bad=0; long steps=0;
    var Rs=new HashSet<int>{1,2,3,4,5,8,12};
    for(int R=1;R<=65;R++) for(int f=1;f<=255;f+=2){ if(!(f==1 || Rs.Contains(R))) continue; cases++; if(!Fam(R-1,f,out z,out x,out y,out a,out word) || !Check(z,x,y,word)) bad++; else steps+=word.Length; }
    sb.AppendLine("family cases "+cases+" steps "+steps+" bad "+bad);
    foreach(var rf in new int[][]{new[]{1,1},new[]{1,3},new[]{1,5},new[]{2,1},new[]{3,1}}){ bool ok=Fam(rf[0]-1,rf[1],out z,out x,out y,out a,out word); sb.AppendLine("R="+rf[0]+" a="+a+" f="+rf[1]+" z="+z+" x="+x+" y="+y+" m="+word.Length+" "+(ok&&Check(z,x,y,word))); }
    int words=0,wb=0; long interior=0,total=0;
    for(int L=2;L<=10;L++) for(int mask=0;mask<(1<<(L-2));mask++){ var c=new char[L]; c[0]='0'; c[L-1]='1'; for(int i=1;i<L-1;i++) c[i]=((mask>>(i-1))&1)==1?'1':'0'; string W=new string(c); int f=(L%2==0)?L+1:L+2; words++; if(!Build(W,f,out z,out x,out y,out a,out hd,out word) || !Check(z,x,y,word) || hd<4 || hd>=6) wb++; interior+=L; total+=word.Length; }
    sb.AppendLine("connector words "+words+" bad "+wb+" interior "+interior+" total steps "+total);
    bool o2=Build("0100101101",11,out z,out x,out y,out a,out hd,out word); sb.AppendLine("W example a="+a+" z="+z+" x="+x+" y="+y+" m="+word.Length+" "+(o2&&Check(z,x,y,word)));
    return sb.ToString(); }
}
