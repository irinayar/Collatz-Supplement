// independent rebuild of the 57-step marginal tail accounting
using System; using System.Collections.Generic; using System.Linq; using System.Numerics;
class P {
 static BigInteger X0=35559780199, X=278628139008, Y0=8758918402310;
 static BigInteger P3(int k)=>BigInteger.Pow(3,k); static BigInteger Two(int e)=>BigInteger.One<<e;
 static int K(int L,int e){ int k=1; while(!(Two(L+e+k)<X*P3(k))) k++; return k; }
 static long nodes=0; static List<(BigInteger v,int L,string w)> cores=new();
 static void Rec(BigInteger v,int b,int e,string w){ nodes++; if(b==29){ cores.Add((v,b+e,w)); return; } int m=(int)(v%3); if(m==0) return;
   for(int a=(m==2?1:2); e+a-1<=18; a+=2) Rec((Two(a)*v-1)/3,b+1,e+a-1,"1"+new string('0',a-1)+w); }
 // rationals
 static (BigInteger n,BigInteger d) R(BigInteger n,BigInteger d){ var g=BigInteger.GreatestCommonDivisor(BigInteger.Abs(n),d); return (n/g,d/g); }
 static (BigInteger n,BigInteger d) Add((BigInteger n,BigInteger d) a,(BigInteger n,BigInteger d) b)=>R(a.n*b.d+b.n*a.d,a.d*b.d);
 static (BigInteger,BigInteger) Tail(int L,int A,int E){ var s=R(81,52*P3(K(L+2*(A+1),0))); for(int a=0;a<=A;a++) s=Add(s,R(3,2*P3(K(L+2*a,E+1)))); return s; }
 static BigInteger Inv(BigInteger a,BigInteger m){ BigInteger g0=m,g1=((a%m)+m)%m,x0=0,x1=1; while(g1!=0){ var q=g0/g1; (g0,g1)=(g1,g0-q*g1); (x0,x1)=(x1,x0-q*x1);} return ((x0%m)+m)%m; }
 static void Main(){
  Rec(Y0,0,0,"");
  var pos=cores.Where(c=>Two(c.L)*(X0+1)>X*(c.v+1)).ToList();
  var seeds=new Dictionary<(BigInteger,int),string>(); var all=new HashSet<(BigInteger,int)>(cores.Select(c=>(c.v,c.L))); bool red=true;
  foreach(var c in cores){ var v=c.v; int L=c.L; var w=c.w; while(w.StartsWith("100")){ v=(v-1)/4; L-=2; w="1"+w.Substring(3); if(!all.Contains((v,L))) red=false; } seeds[(v,L)]=w; }
  var posSeeds=seeds.Keys.Count(k=>Two(k.Item2)*(X0+1)>X*(k.Item1+1));
  Console.WriteLine($"nodes={nodes} cores={cores.Count} positive={pos.Count} seeds={seeds.Count} (positive {posSeeds}) all reductions enumerated={red}");
  Console.WriteLine("seed lengths: "+string.Join(" ",seeds.Keys.GroupBy(k=>k.Item2).OrderBy(g=>g.Key).Select(g=>$"{g.Key}:{g.Count()}")));
  var t68=R(0,1); foreach(var c in pos) t68=Add(t68,R(3,2*P3(K(c.L,25))));
  // the two original seeds C_A, C_B are the shortest ones used by the old A/B rectangle
  var tAB=Add(Tail(43,8,16),Tail(44,8,16)); var told=Add(t68,tAB);
  var tnew=R(0,1); foreach(var s in seeds.Keys) tnew=Add(tnew,Tail(s.Item2,6,16));
  var tot=Add(told,tnew); var marg=R(tot.d-tot.n*P3(12), tot.d*P3(12));
  Console.WriteLine($"tau68={t68.n}/{t68.d}\ntauAB={tAB.n}/{tAB.d}\ntau_old={(double)told.n/(double)told.d:E10}  tau_new={tnew.n}/{tnew.d}");
  Console.WriteLine($"total={tot.n}/{tot.d}\n3^-12 - total = {marg.n}/{marg.d}");
  Console.WriteLine($"matches article fraction: {marg.n==BigInteger.Parse("1511893160980309424606408915") && marg.d==BigInteger.Parse("803482013948447921409936686891754")}");
  // head exclusions for t = 26896 mod 3^12
  BigInteger t=26896; long cyl=0, hits=0;
  Action<BigInteger,int,int> test=(v,L,e)=>{ int k=K(L,e); BigInteger m=P3(k), c=((-Inv(Two(e),m)-v)%m+m)%m*Inv(Two(L),m)%m; var mm=P3(Math.Min(k,12)); cyl++; if((c-t)%mm==0) hits++; };
  foreach(var s in seeds.Keys) for(int a=0;a<=6;a++){ var va=BigInteger.Pow(4,a)*s.Item1+(BigInteger.Pow(4,a)-1)/3; for(int e=0;e<=16;e++) test(va,s.Item2+2*a,e); }
  Console.WriteLine($"new rectangle cylinders={cyl} meeting the phase={hits}");
  cyl=0; hits=0; foreach(var c in pos) for(int e=0;e<=24;e++) test(c.v,c.L,e);
  // A,B: positive seeds of lengths 43 and 44
  var AB=new List<(BigInteger v,int L)>(); foreach(var L in new[]{43,44}){ var cand=seeds.Keys.Where(k=>k.Item2==L).ToList(); Console.WriteLine($"seeds of length {L}: {cand.Count}"); foreach(var s in cand) AB.Add((s.Item1,s.Item2)); }
  Console.WriteLine($"positive cores x e<=24: {cyl} cylinders, {hits} meet");
  long h2=0,c2=0; cyl=0; hits=0; foreach(var s in AB){ for(int a=0;a<=8;a++){ var va=BigInteger.Pow(4,a)*s.v+(BigInteger.Pow(4,a)-1)/3; for(int e=0;e<=64;e++) test(va,s.L+2*a,e); } }
  Console.WriteLine($"all length-43/44 seeds, a<=8, e<=64: {cyl} cylinders, {hits} meet (covers the old A/B heads)");
 }
}
// regenerate the first accepted inverse words of Article V (length<=56, <=16 even letters) and test the phase t=26896 mod 3^12
