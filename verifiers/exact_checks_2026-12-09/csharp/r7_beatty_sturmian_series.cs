// R7 p2: Beatty digit formula, Sturmian structure of the ternary digits of S, factor complexity, frequency, series enclosures and published C110/C113 numbers
using System; using System.IO; using System.Linq; using System.Numerics; using System.Collections.Generic; using System.Text.Json;
class P{
 // exponents e_s = s + r_s (k=0) computed from the definition, incrementally and exactly
 static int[] Exps(int smax,int k){ var e=new int[smax+1]; int r=2; BigInteger p3=BigInteger.Pow(3,r+0), p2=BigInteger.Pow(2,r+1+k); // s=0
   for(int s=0;s<=smax;s++){ if(s>0){ p3*=3; p2*=4; } while(!(p3>p2)){ r++; p3*=3; p2*=2; } e[s]=r+s; } return e; }
 // beta = log2(3/2) in fixed point with BITS fractional bits (valid to about BITS-PREC)
 const int PREC=4096, BITS=3000;
 static BigInteger BetaFixed(){ BigInteger one=BigInteger.One<<PREC; BigInteger y=one*3/2; BigInteger res=0; for(int i=1;i<=BITS;i++){ y=(y*y)>>PREC; res<<=1; if(y>=(one<<1)){ y>>=1; res|=1; } } return res; } // beta = res / 2^BITS
 static string Dec(BigInteger num,BigInteger den,int digs){ BigInteger sc=BigInteger.Pow(10,digs); var q=num*sc/den; var s=q.ToString().PadLeft(digs+1,'0'); return s.Substring(0,s.Length-digs)+"."+s.Substring(s.Length-digs); }
 static void Main(string[] args){
  var beta=BetaFixed(); var one=BigInteger.One<<BITS;
  Console.WriteLine("beta=log2(3/2)="+Dec(beta,one,50));
  Func<long,long> fl=j=> (long)((beta*j)>>BITS);
  // [A] Beatty: e_s = floor((s+1)alpha)+1, alpha=1/beta; floor(m alpha)=n iff n beta <= ... use: n=floor(m*alpha) <=> floor((n+1)beta) - floor(n beta) = 1 and m = floor((n+1)beta)  (n>=1)
  int SM=12000; var e0=Exps(SM,0); var e2=Exps(SM,2);
  int badA=0; for(int s=0;s<=SM;s++){ long n=e0[s]-1; long m=s+1; // n = floor(m alpha) <=> n/alpha <= m < (n+1)/alpha <=> n*beta <= m < (n+1)*beta  (non-strict at left, irrational so strict)
     bool ok = (beta*n) < (one*m) && (one*m) < beta*(n+1); if(!ok) badA++; }
  Console.WriteLine($"[A] e_s=floor((s+1)alpha)+1 equivalently n*beta<s+1<(n+1)*beta with n=e_s-1, s=0..{SM}: violations {badA}");
  int badB=0; for(int s=0;s<=SM-2;s++){ if(e2[s]!=e0[s+2]) badB++; }
  Console.WriteLine($"[B] e_(s,2)=e_(s+2,0) for s=0..{SM-2}: violations {badB}   (this is the exponent shift r(s-2,2)=r(s,0)+2)");
  // [C] digits of S (positions 1..N): 1 at e_s, s>=5
  int N=e0[SM]; var digS=new byte[N+2]; for(int s=5;s<=SM;s++) if(e0[s]<=N) digS[e0[s]]=1; // positions up to e_SM complete? all e_s<=N for s<=SM; positions beyond s=SM not included, N=e0[SM]
  // Sturmian word d_j=floor(j beta)-floor((j-1) beta)
  int mism=0; var excl=new List<int>(); for(int j=1;j<=N;j++){ int d=(int)(fl(j)-fl(j-1)); if(d!=digS[j]){ if(j<=10 && d==1 && digS[j]==0) excl.Add(j); else mism++; } }
  Console.WriteLine($"[C] ternary digits of S, positions 1..{N}: mismatches with d_j=floor(j beta)-floor((j-1)beta) outside the exceptional set: {mism}; exceptional positions (d_j=1, S digit 0): {string.Join(",",excl)}");
  Console.WriteLine($"    first ones of S at positions {string.Join(",",Enumerable.Range(1,N).Where(j=>digS[j]==1).Take(8))}; S digits at positions 1..10 all zero: {Enumerable.Range(1,10).All(j=>digS[j]==0)}");
  // [D] frequency of ones of S in prefix of length N2, and complexity of the long word
  int N2=1_000_000; var w=new byte[N2+1]; long ones=0; for(int j=1;j<=N2;j++){ int d=(int)(fl(j)-fl(j-1)); w[j]=(byte)d; }
  var wS=(byte[])w.Clone(); foreach(var j in new[]{2,4,6,7,9}) wS[j]=0; // S word = Sturmian word with the five early ones removed
  for(int j=1;j<=N2;j++) ones+=wS[j]; Console.WriteLine($"[D] ones of S among first {N2} digits: {ones}; floor(N beta)={fl(N2)}; difference {ones-fl(N2)}; frequency {(double)ones/N2:F8} vs beta {(double)(beta>>(BITS-60))/Math.Pow(2,60):F8}");
  // check the 4-pass: Sturmian check against definition-based digit for j<=N (already) ; complexity
  int[] Ls=Enumerable.Range(1,100).ToArray(); var pd=new int[101]; var ps=new int[101]; bool allBound=true; int maxOver=int.MinValue;
  foreach(int L in Ls){ var hs=new HashSet<UInt128>(); var hd=new HashSet<UInt128>(); UInt128 mask=L==128?UInt128.MaxValue:((UInt128.One<<L)-1); UInt128 a=0,b=0;
    for(int j=1;j<=N2;j++){ a=((a<<1)|wS[j])&mask; b=((b<<1)|w[j])&mask; if(j>=L){ hs.Add(a); hd.Add(b); } }
    ps[L]=hs.Count; pd[L]=hd.Count; if(ps[L]>L+10) allBound=false; maxOver=Math.Max(maxOver,ps[L]-L); }
  Console.WriteLine($"[E] factor complexity over first {N2} digits: Sturmian word p(L)=L+1 for all L<=100: {Enumerable.Range(1,100).All(L=>pd[L]==L+1)}; S-word p(L)<=L+10 for all L<=100: {allBound}; max of p_S(L)-L = {maxOver}");
  Console.WriteLine("    p_S(L) for L=1,2,3,5,10,20,50,100: "+string.Join(", ",new[]{1,2,3,5,10,20,50,100}.Select(L=>$"{L}:{ps[L]}")));
  // [F] rational enclosures of S_* and published numbers
  BigInteger S42n=0; { int E=e0[46]; for(int s=5;s<=46;s++) S42n+=BigInteger.Pow(3,E-e0[s]); S42n=S42n; }
  int Emax=e0[3000]; BigInteger sumn=0; for(int s=5;s<=3000;s++) sumn+=BigInteger.Pow(3,Emax-e0[s]); BigInteger sumd=BigInteger.Pow(3,Emax);
  Console.WriteLine("[F] S_* = "+Dec(sumn,sumd,60)+" (sum to s=3000; remainder < 3^-"+e0[3001]+")");
  var Sstar_n=sumn; var Sstar_d=sumd;
  Console.WriteLine("    2 S_* = "+Dec(2*sumn,sumd,40)+";   Q-2S_* with Q=2519180/4782969: "+Dec(2519180*sumd-2*sumn*4782969,4782969*sumd,40));
  var doc=JsonDocument.Parse(File.ReadAllText(args[0])); // infinite_family_accounting.json
  foreach(var T in new[]{"32","100"}){ var d=doc.RootElement.GetProperty("depths").GetProperty(T);
    var th=ParseFrac(d.GetProperty("theta").GetString()); var headGain=ParseFrac(d.GetProperty("head_gain").GetString()); var tl=ParseFrac(d.GetProperty("tail_series_lower").GetString()); var tu=ParseFrac(d.GetProperty("tail_series_upper").GetString());
    var il=ParseFrac(d.GetProperty("increment_lower").GetString()); var iu=ParseFrac(d.GetProperty("increment_upper").GetString());
    // theta * sum_{s=5}^{19} 3^-e_s
    BigInteger hn=0; int E19=e0[19]; for(int s=5;s<=19;s++) hn+=BigInteger.Pow(3,E19-e0[s]); var head=(th.n*hn, th.d*BigInteger.Pow(3,E19));
    Console.WriteLine($"  T={T}: head gain equals theta*sum_(s=5..19) 3^-e_s: {Eq(head,headGain)}");
    // tail20 = S_* - sum_{s<=19}
    BigInteger t20n=0; for(int s=20;s<=3000;s++) t20n+=BigInteger.Pow(3,Emax-e0[s]); var t20=(t20n,sumd); // truncated sum (lower) ; true value < +3^-e3001*333/242
    bool lowerOk = Less(tl,t20);
    Console.WriteLine($"          published tail lower < tail(s>=20) : {lowerOk}; published tail upper > tail(s>=20)+tiny : {Less(t20,tu)}");
          Console.WriteLine($"          published tail interval width = {Dec(tu.n*tl.d-tl.n*tu.d,tu.d*tl.d,70)}");
    // increment = head + theta*tail : our value of S_* theta
    var inc=(th.n*sumn, th.d*sumd); Console.WriteLine($"          theta*S_* (percentage points) = {Dec(100*th.n*sumn,th.d*sumd,24)}   inside published [increment_lower,increment_upper]: {Less(il,inc)&&Less(inc,iu)}");
    Console.WriteLine($"          published lower/upper in pp: {Dec(100*il.n,il.d,24)} / {Dec(100*iu.n,iu.d,24)}");
  }
  // published 2S bounds
  var S42=(S42n,BigInteger.Pow(3,e0[46])); var tailMaj=(BigInteger.One*3,2*BigInteger.Pow(3,83));
  double S42d=(double)(S42n*BigInteger.Pow(10,40)/S42.Item2)/1e40; double tm=3.0/2/Math.Pow(3,83);
  Console.WriteLine($"[G] 2 S42/u_* with u_*=524684700124/1e12: {2*S42d/0.524684700124:E12} (printed 0.0000295894398832); 2(S42+3/(2*3^83))/q512 with q512=0.5244541813503081: {2*(S42d+tm)/0.5244541813503081:E12} (printed 0.000029602445636)");
  double Sd=(double)(sumn*BigInteger.Pow(10,40)/sumd)/1e40;
  Console.WriteLine($"    Seven lines 1827-1828: 2S_*/0.524683965842970 = {2*Sd/0.524683965842970:E12} (printed lower 0.0000295894812928); 2S_*/0.524451722744969 = {2*Sd/0.524451722744969:E12} (printed upper 0.0000296025844109)");
  Console.WriteLine($"    Article I relative 2S42/u with u=? implied by 0.000029589231228148466: u={2*S42d/0.000029589231228148466:F15}; upper 2(S42+3/(2*3^83))/qbar27 = 0.000029615618318952642 implies qbar27={2*(S42d+tm)/0.000029615618318952642:F15}");
 }
 static (BigInteger n,BigInteger d) ParseFrac(string s){ var p=s.Split('/'); return (BigInteger.Parse(p[0]), p.Length>1?BigInteger.Parse(p[1]):BigInteger.One); }
 static bool Eq((BigInteger n,BigInteger d) a,(BigInteger n,BigInteger d) b)=>a.n*b.d==b.n*a.d;
 static bool Less((BigInteger n,BigInteger d) a,(BigInteger n,BigInteger d) b)=>a.n*b.d<b.n*a.d;
}
