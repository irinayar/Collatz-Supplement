using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
class P {
 static long[] Set21 = {33,41,49,53,65,71,73,85,89,98,101,103,119,125,130,143,146,170,179,206,260};
 static BigInteger Pw(int b,int e)=>BigInteger.Pow(b,e);
 // fixed-source backward recursion
 static SortedSet<BigInteger> Recur(string u, out int peak){
  int r=u.Count(c=>c=='1'), k=u.Length-r; var e=new int[r+1]; int b=0; foreach(var c in u){ if(c=='1') b++; else e[b]++; }
  var i=new int[r+2]; for(int a=0;a<=r;a++) i[a+1]=i[a]+e[a];
  var F=new Dictionary<int,List<BigInteger>>();
  for(int K=0;K<=k+2;K++){ var set=new HashSet<BigInteger>(); void Go(int h,int low,BigInteger acc){ if(h==K){set.Add(acc);return;} for(int q=low;q<=4;q++) Go(h+1,q,acc+Pw(2,h)*Pw(2,q)*Pw(3,4-q)); } Go(0,0,0); F[K]=set.ToList(); }
  var st=new HashSet<(int j,BigInteger d)>();
  for(int j=0;j<=k+2;j++) foreach(var f in F[k+2-j]) st.Add((j,-64*(Pw(2,k)-Pw(2,i[r]))+Pw(2,j)*f));
  peak=st.Count;
  for(b=r-1;b>=0;b--){ var nx=new HashSet<(int,BigInteger)>(); int Ib=i[b]+e[b];
   foreach(var (J,dp) in st){ if(dp%3!=0) continue; for(int j=0;j<=J;j++){ var d=2*dp/3+81*(Pw(2,J)-Pw(2,j))-64*(Pw(2,Ib)-Pw(2,i[b])); if(d>=-64*(Pw(2,k)-Pw(2,i[b])) && d<=81*(Pw(2,k+2)-Pw(2,j))) nx.Add((j,d)); } }
   st=nx; peak=Math.Max(peak,st.Count); }
  return new SortedSet<BigInteger>(st.Where(s=>s.j==0).Select(s=>s.d+17));
 }
 // brute force over all target words
 static SortedSet<BigInteger> Brute(string u){
  int r=u.Count(c=>c=='1'), k=u.Length-r; int odd=r+4, even=k+2;
  BigInteger Ru=0; { int b=0,h=0; foreach(var c in u){ if(c=='1') b++; else { Ru+=Pw(2,h)*Pw(2,b)*Pw(3,r-b); h++; } } }
  var res=new SortedSet<BigInteger>(); var M=Pw(3,r);
  void Go(int b,int h,BigInteger acc){ if(h==even){ var num=17*M+acc-64*Ru; if(num%M==0) res.Add(num/M); return; } for(int q=b;q<=odd;q++) Go(q,h+1,acc+Pw(2,h)*Pw(2,q)*Pw(3,r+4-q)); }
  Go(0,0,0); return res; }
 static BigInteger T(BigInteger z)=> z.IsEven ? z/2 : (3*z+1)/2;
 static BigInteger Inv(BigInteger a,BigInteger m){BigInteger g=m,x=0,y=1,r=((a%m)+m)%m;while(r!=0){var q=g/r;(g,r)=(r,g-q*r);(x,y)=(y,x-q*y);}return((x%m)+m)%m;}
 static void Main(){
  var words=new List<(int j,string w)>(); var cur=new List<string>{"111"};
  for(int j=1;j<=6;j++){ var nx=new List<string>(); foreach(var w in cur) for(int s=1;s<=3;s++) nx.Add(w+"10"+new string('1',s)); cur=nx; foreach(var w in cur) words.Add((j,w)); }
  int bad=0, maxPeak=0; foreach(var (j,w) in words){ var set=Recur(w,out int pk); maxPeak=Math.Max(maxPeak,pk); if(!set.SequenceEqual(Set21.Select(x=>(BigInteger)x))) bad++; }
  Console.WriteLine($"language words {words.Count}; sets different from the 21 offsets: {bad}; peak states {maxPeak}");
  int bt=0,bb=0; foreach(var (j,w) in words.Where(x=>x.j<=3)){ bt++; if(!Brute(w).SequenceEqual(Recur(w,out _))) bb++; }
  bt++; if(!Brute("111101").SequenceEqual(Set21.Select(x=>(BigInteger)x))) bb++;
  Console.WriteLine($"brute-force comparisons {bt}; disagreements {bb}");
  // A: rational identity
  BigInteger gn=61414801, gd=282429536481, tn=BigInteger.Parse("121951816840665307"), td=BigInteger.Parse("89275779327605324601104076321306");
  BigInteger ln=BigInteger.Parse("19413175724484476362758508319");
  Console.WriteLine($"A: 3^24 {gd==Pw(3,24)}; gain - tail = stated lower endpoint {(gn*td-tn*gd)*td == ln*gd*td}; tail<1.4e-15 {tn*Pw(10,16) < 14*td}");
  Console.WriteLine($"A: lower {(double)(ln*Pw(10,24)/td)/1e24:F18} upper {(double)(gn*Pw(10,24)/gd)/1e24:F18}");
  // B: subtraction identities
  long g40=150578117423923200, g0840=9125946510540800, g4440=4614309183610985, o40=136837861729771415;
  long g=310819606773026476, c08=36040359070924800, c44=23000813529611366, o=251778434172490310;
  Console.WriteLine($"B: {g40-g0840-g4440==o40} {g-c08-c44==o} {o-o40==114940572442718895} {g+28483111457606==310848089884484082} {o+14081330499255==251792515502989565}");
  // C: source-13 progressions
  int cbad=0;
  for(int q=2;q<=96;q++){ var md=Pw(2,q+1); var c=(((q%2==0?1:-1)*Pw(2,q-1)-46)%md+md)%md*Inv(243,md)%md;
   if(c<=0 || !c.IsEven) cbad++;
   foreach(var h in new BigInteger[]{0,1,5,123456789}){ var u=c+md*h; var n=45+256*u; var x=n+2; var m=45+243*u; var z=x; for(int i=0;i<7;i++) z=T(z); if(z!=91+486*u) cbad++;
     var a=x; for(int i=0;i<q+9;i++) a=T(a); var bm=m; for(int i=0;i<q+1;i++) bm=T(bm); if(a!=bm || !(m>0 && m<n)) cbad++;
     var w=x; int oddc=0; for(int step=1;step<=Math.Max(14,q+9);step++){ if(!w.IsEven) oddc++; w=T(w); if(q>=4 && step<=14 && Pw(3,oddc) <= Pw(2,step)) cbad++; } } }
  Console.WriteLine($"C: q=2..96 failures {cbad}; 999+22={999+22}; 583/4478976 check {(BigInteger)1166*4478976 == (BigInteger)583*4096*2187}");
 }
}
