using System;
using System.Collections.Generic;
using System.Numerics;
class P{
 static BigInteger X = BigInteger.Pow(2,19)*BigInteger.Pow(3,12);
 static long nodes=0, omitted=0;
 static List<(BigInteger v,int L)> cores=new();
 static Dictionary<(int,int),long> c=new();
 static void Rec(BigInteger v,int b,int e){
  nodes++;
  if(b==29){cores.Add((v,b+e));return;}
  if(v%3==0)return;
  int a = (v%3==2)?1:2;
  for(;e+a-1<=18;a+=2) Rec((BigInteger.Pow(2,a)*v-1)/3,b+1,e+a-1);
  omitted++;
  int d=29-b, Lam=b+e+a+d-1;
  c[(Lam,d)]=c.GetValueOrDefault((Lam,d))+1;
 }
 static (BigInteger,BigInteger) Red(BigInteger n,BigInteger d){var g=BigInteger.GreatestCommonDivisor(n,d);return(n/g,d/g);}
 static (BigInteger,BigInteger) Add((BigInteger n,BigInteger d) x,(BigInteger n,BigInteger d) y)=>Red(x.n*y.d+y.n*x.d,x.d*y.d);
 static BigInteger Inv(BigInteger a,BigInteger m){BigInteger g=m,x=0,y=1,r=((a%m)+m)%m;while(r!=0){var q=g/r;(g,r)=(r,g-q*r);(x,y)=(y,x-q*y);}return((x%m)+m)%m;}
 // core A tree
 static long tnodes=0, hits=0; static BigInteger wordW=0; static List<(int k,BigInteger r)> cyl=new(); static long legalFail=0;
 static void Tree(BigInteger z,BigInteger M,BigInteger r,int k,int j,int p,int K,BigInteger B){ }
 static BigInteger v0=BigInteger.Parse("1122597077243"); static BigInteger S=BigInteger.Pow(2,43);
 static void Walk(BigInteger z,BigInteger M,BigInteger r,int k,int j){
  tnodes++;
  if(j>0 && BigInteger.Pow(2,j)*S < BigInteger.Pow(3,k)*X){hits++; wordW+=BigInteger.Pow(3,14-k); cyl.Add((k,r)); return;}
  if(j==14)return;
  Walk(2*z,2*M,r,k,j+1);
  BigInteger e=(((2-z)%3+3)%3)*Inv(M%3,3)%3;
  BigInteger z1=z+M*e, M1=3*M, r1=r+e*BigInteger.Pow(3,k);
  if(z1%3!=2||M1%3!=0) legalFail++;
  Walk((2*z1-1)/3, 2*M1/3, r1, k+1, j+1);
 }
 static void Main(){
  BigInteger Y0=BigInteger.Parse("8758918402310");
  Rec(Y0,0,0);
  var lc=new SortedDictionary<int,int>(); foreach(var q in cores) lc[q.L]=lc.GetValueOrDefault(q.L)+1;
  Console.WriteLine($"nodes {nodes} cores {cores.Count} omitted {omitted} groups {c.Count}");
  foreach(var kv in lc) Console.Write($"L{kv.Key}:{kv.Value} "); Console.WriteLine();
  (BigInteger,BigInteger) H=(0,1),R=(0,1);
  foreach(var q in cores) H=Add(H,(X*X,BigInteger.Pow(4,q.L)));
  foreach(var kv in c){int Lam=kv.Key.Item1,d=kv.Key.Item2; R=Add(R,Red(kv.Value*X*X*BigInteger.Pow(16,d),BigInteger.Pow(4,Lam)*BigInteger.Pow(15,d)));}
  var U=Add(Add((74,177147),H),R);
  Console.WriteLine($"H2 {H.Item1}/{H.Item2}"); Console.WriteLine($"R2 {R.Item1}/{R.Item2}"); Console.WriteLine($"U {U.Item1}/{U.Item2}");
  Console.WriteLine($"H2 match {H.Item1==BigInteger.Parse("464596587511245") && H.Item2==BigInteger.Parse("72057594037927936")}");
  Console.WriteLine($"R2 match {R.Item1==BigInteger.Parse("52167398109757747430759091186086725681") && R.Item2==BigInteger.Parse("3261490790400000000000000000000000000000")}");
  Console.WriteLine($"U match {U.Item1==BigInteger.Parse("13588291585426195488477314128605406829581") && U.Item2==BigInteger.Parse("594406696550400000000000000000000000000000")}");
  Console.WriteLine($"U ~ {(double)(U.Item1*BigInteger.Pow(10,18)/U.Item2)/1e18:F18}  R ~ {(double)(R.Item1*BigInteger.Pow(10,18)/R.Item2)/1e18:F18}");
  Console.WriteLine($"coreA present {cores.Exists(q=>q.v==v0 && q.L==43)}");
  Walk(v0,S,0,0,0);
  Console.WriteLine($"tree nodes {tnodes} hits {hits} wordweight {wordW}/{BigInteger.Pow(3,14)} legalFail {legalFail}");
  cyl.Sort((a,b)=>a.k.CompareTo(b.k)); var kept=new List<(int k,BigInteger r)>();
  foreach(var q in cyl){bool inside=false; foreach(var w in kept) if(q.r%BigInteger.Pow(3,w.k)==w.r){inside=true;break;} if(!inside)kept.Add(q);}
  int kmax=0; foreach(var q in kept) kmax=Math.Max(kmax,q.k);
  BigInteger un=0; foreach(var q in kept) un+=BigInteger.Pow(3,kmax-q.k);
  var f=Red(un,BigInteger.Pow(3,kmax)); var wf=Red(wordW,BigInteger.Pow(3,14));
  Console.WriteLine($"maximal cylinders {kept.Count} union {f.Item1}/{f.Item2} wordsum {wf.Item1}/{wf.Item2} kmax {kmax}");
  // phase formula check on random prefixes against backward construction
  var rnd=new Random(1); int bad=0, tested=0;
  for(int it=0;it<3000;it++){ int p=1+rnd.Next(16); var w=new int[p]; for(int i=0;i<p;i++) w[i]=rnd.Next(2);
   int K=0; BigInteger B=0; for(int i=0;i<p;i++) if(w[i]==1){B=3*B+BigInteger.Pow(2,i);K++;}
   BigInteger mod=BigInteger.Pow(3,K);
   BigInteger rr = K==0?0:(((B-BigInteger.Pow(2,p)*v0)%mod+mod)%mod)*Inv(BigInteger.Pow(2,p)*S,mod)%mod;
   for(int h=0;h<3;h++){ BigInteger t=rr+mod*h; BigInteger num=BigInteger.Pow(2,p)*(v0+S*t)-B; if(num%mod!=0){bad++;continue;} BigInteger m=num/mod, z=m; bool ok=m>0;
     for(int i=0;i<p;i++){ if((int)(z%2)!=w[i]){ok=false;break;} z= w[i]==1?(3*z+1)/2:z/2; }
     if(!ok||z!=v0+S*t) bad++; tested++; } }
  Console.WriteLine($"phase formula tests {tested} failures {bad}");
 }
}