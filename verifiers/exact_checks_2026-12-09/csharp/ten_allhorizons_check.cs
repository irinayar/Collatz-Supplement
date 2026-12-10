using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class Horiz {
  static double c = Math.Log(1.5)/Math.Log(9);
  // fixed-point logarithm: x = a/b, returns floor-ish value scaled by 10^60 using atanh series with 120 terms
  static void LogBounds(int a,int b,out BigInteger lo,out BigInteger hi){ BigInteger S=BigInteger.Pow(10,80); BigInteger num=a-b, den=a+b; BigInteger sum=0; BigInteger pn=num, pd=den; for(int j=0;j<120;j++){ sum+= 2*S*pn/(pd*(2*j+1)); pn*=num*num; pd*=den*den; }
    // truncation of 120 floors plus tail
    BigInteger tail = 2*S*pn*den*den/(pd*(241)*(den*den-num*num)) + 2; lo=sum; hi=sum+120+tail; }
  public static string Certificate(){
    BigInteger P=BigInteger.Parse("36328330748339423"), Q=BigInteger.Parse("196864044717151823");
    BigInteger l15,h15,l3,h3; LogBounds(3,2,out l15,out h15); LogBounds(3,1,out l3,out h3);
    // c in [l15/(2 h3), h15/(2 l3)] ; test 10^17*|Q c - P| < 1
    BigInteger E=BigInteger.Pow(10,17);
    bool lowOk = BigInteger.Abs(Q*l15 - P*2*h3)*E < 2*h3, highOk = BigInteger.Abs(Q*h15 - P*2*l3)*E < 2*l3;
    return "gcd "+BigInteger.GreatestCommonDivisor(P,Q)+" certificate "+lowOk+" "+highOk+" m<Q "+(BigInteger.Pow(10,16)<Q); }
  static int FloorKoverC(int k){ // largest t with 3^t < 2^t 9^k
    int t=0; BigInteger A=BigInteger.Pow(9,k); BigInteger p3=1,p2=1; while(true){ p3*=3; p2*=2; if(p3 < p2*A) t++; else break; } return t; }
  public static string Small(){
    var sb=new StringBuilder(); var bounds=new List<BigInteger>(); BigInteger mx=0; int arg=0;
    for(int k=1;k<=47;k++){ int t=FloorKoverC(k); BigInteger D=BigInteger.Pow(2,t)*BigInteger.Pow(9,k), B=BigInteger.Pow(3,t); BigInteger bd=(t*D-1)/(3*(D-B)); if(k<=7) bounds.Add(bd); else if(bd>mx){mx=bd;arg=k;} }
    sb.AppendLine("ranks1-7 bounds "+string.Join(",",bounds)+"; max ranks 8-47 "+mx+" at "+arg);
    sb.AppendLine("2^115*2/3 > 1e33: "+(2*BigInteger.Pow(2,115)>3*BigInteger.Pow(10,33)));
    return sb.ToString(); }
  static BigInteger Inv(BigInteger a, BigInteger mod){ BigInteger g=mod,x=0,x1=1,a1=((a%mod)+mod)%mod; while(a1!=0){ var q=g/a1; var t=g-q*a1; g=a1; a1=t; var t2=x-q*x1; x=x1; x1=t2; } return ((x%mod)+mod)%mod; }
  static int Mk(int k){ return FloorKoverC(k)+1; }
  public static BigInteger Extremal(int k, out int m){
    m=Mk(k); var word=new List<int>(); for(int i=0;i<5;i++) word.Add(1); word.Add(0);
    for(int i=1;i<k;i++){ int a=Mk(i+1)-Mk(i)-2; word.Add(0); for(int j=0;j<a;j++) word.Add(1); word.Add(0); }
    if(word.Count!=m) throw new Exception("len "+word.Count+" "+m);
    BigInteger mod=BigInteger.Pow(2,m+1); BigInteger s=0; int jj=0; BigInteger inv3=Inv(3,mod), p=1; for(int d=0;d<word.Count;d++) if(word[d]==1){ jj++; p=(p*inv3)%mod; s=(s+BigInteger.Pow(2,d)*p)%mod; }
    BigInteger r=(mod-s)%mod;
    // thresholds with exact rationals: marks y_i = R_i z + B_i
    BigInteger bn=211, bdn=64; BigInteger low=3; int time=6;
    for(int i=1;i<=k;i++){ if(i>1){ int a=Mk(i)-Mk(i-1)-2; // B -> (3/2)^a (B+2)/4 - 1/2
          BigInteger nn=BigInteger.Pow(3,a)*(bn+2*bdn), dd=BigInteger.Pow(2,a)*4*bdn; bn=2*nn-dd; bdn=2*dd; var g=BigInteger.GreatestCommonDivisor(bn,bdn); bn/=g; bdn/=g; time=Mk(i); }
      BigInteger Rn=BigInteger.Pow(3,time-(2*i-1)), Rd=BigInteger.Pow(2,time); // R = 3^odd / 2^time
      // H = (B-5/2)/(9/2-R)
      BigInteger hn=(2*bn-5*bdn)*Rd, hd=bdn*(9*Rd-2*Rn);
      BigInteger need = (i<k) ? hn/hd+1 : (hn+hd-1)/hd; if(need>low) low=need; }
    BigInteger z=r; if(z<low) z+= ((low-z+mod-1)/mod)*mod; return z; }
  // all successful floors by actual simulation up to maxSteps or until below z+2
  public static List<Tuple<BigInteger,int>> Hits(BigInteger z,int maxSteps,out int stop){
    var list=new List<Tuple<BigInteger,int>>(); BigInteger n=z, minPos=-1; stop=-1; BigInteger top=(3*z+1)/2; var seen=new HashSet<BigInteger>();
    for(int s=1;s<=maxSteps;s++){ n=n.IsEven? n/2 : (3*n+1)/2; if(minPos<0||n<minPos) minPos=n; if(minPos<z+2){ stop=s; break; }
      bool first=seen.Add(n);
      if(n.IsEven && n%3==1 && first){ BigInteger x=(n-1)/3; if(!x.IsEven && x>=5 && x>z && x<=top && minPos>=x) list.Add(Tuple.Create(x,s)); } }
    return list; }
  public static string Table(){
    var sb=new StringBuilder();
    foreach(int k in new int[]{1,2,3,5,10,20,50,100}){ int m; BigInteger z=Extremal(k,out m); int stop; var h=Hits(z,m,out stop); bool ok=h.Count==k; for(int i=0;i<h.Count&&ok;i++) ok= h[i].Item2==Mk(i+1); sb.AppendLine("k="+k+" m="+m+" z="+(z.ToString().Length<40?z.ToString():("["+z.ToString().Length+" digits]"))+" hits "+h.Count+" times ok "+ok); }
    return sb.ToString(); }
  public static string ExactN(){ var sb=new StringBuilder(); int bad=0; for(int k=1;k<=40;k++){ int m; BigInteger z0=Extremal(k,out m); BigInteger mod=BigInteger.Pow(2,m+1); bool found=false;
        for(int t=0;t<32;t++){ BigInteger z=z0+mod*t; BigInteger n=z; for(int i=0;i<m;i++) n=n.IsEven? n/2:(3*n+1)/2; if(n%64!=6) continue; found=true;
          BigInteger q=z; int s=0, cnt=0, below=-1; BigInteger mn=-1, top=(3*z+1)/2; var seen=new HashSet<BigInteger>(); while(below<0){ s++; q=q.IsEven? q/2:(3*q+1)/2; if(mn<0||q<mn) mn=q; if(q<z){ below=s; break; } bool f=seen.Add(q); if(q.IsEven && q%3==1 && f){ BigInteger x=(q-1)/3; if(!x.IsEven && x>z && x<=top && mn>=x) cnt++; } }
          if(cnt!=k || !(below==m+5||below==m+6)) bad++; break; }
        if(!found) bad++; }
    return "exactly-N checks k=1..40, failures "+bad; }
}
