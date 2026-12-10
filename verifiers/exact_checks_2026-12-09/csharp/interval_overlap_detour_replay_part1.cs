using System; using System.Collections.Generic; using System.Linq; using System.Numerics;
class P {
 static BigInteger[] P3=Enumerable.Range(0,1100).Select(i=>BigInteger.Pow(3,i)).ToArray();
 static BigInteger Two(int e)=>BigInteger.One<<e;
 static BigInteger CeilDiv(BigInteger a,BigInteger b)=>(a+b-1)/b;
 static void Main(){
  // N70, S70, H, P, V
  var row=new Dictionary<int,BigInteger>{{0,1}};
  for(int j=1;j<=70;j++){ var nx=new Dictionary<int,BigInteger>(); foreach(var kv in row) foreach(int d in new[]{0,1}){ int a=kv.Key+d; if(P3[a]>Two(j)) nx[a]=(nx.ContainsKey(a)?nx[a]:0)+kv.Value; } row=nx; }
  BigInteger N70=row.Values.Aggregate(BigInteger.Zero,(x,y)=>x+y);
  Func<int,BigInteger> Sfun=delta=>{ BigInteger S=0; for(int s=1;s<=34;s++){ var r=new Dictionary<int,BigInteger>{{0,1}}; for(int j=1;j<70-2*s+delta;j++){ var nx=new Dictionary<int,BigInteger>(); foreach(var kv in r){ int a=kv.Key; nx[a]=(nx.ContainsKey(a)?nx[a]:0)+kv.Value; if(P3[a+1]>Two(j+2*s)) S+=kv.Value; else nx[a+1]=(nx.ContainsKey(a+1)?nx[a+1]:0)+kv.Value; } r=nx; } } return S; };
  Console.WriteLine($"N70={N70}  S70(j<70-2s)={Sfun(0)}  S70(j<=70-2s)={Sfun(1)}");
  double H=0; for(int i=1;i<=70;i++){ int q=(int)P3[i].GetBitLength(); double h=i*(double)Two(q)/(2*(double)(Two(q)-P3[i])); H=Math.Max(H,h); }
  BigInteger M0=2075*Two(60), a0=CeilDiv(2*M0-1,3), Q=M0/2, Pn=CeilDiv(2*M0-a0,Two(70))*N70; int b=36,k=64;
  BigInteger first=(P3[b]*(3*M0-1)*Two(b)+(P3[b]-Two(b))*Two(k))/Two(k+b), binom=1, tail=0;
  for(int r=0;r<=k;r++){ if(r>b) tail+=binom; binom=binom*(k-r)/(r+1); }
  BigInteger V=first+CeilDiv(Q,Two(k))*tail;
  BigInteger bn=BigInteger.Parse("44934604741054")*P3[18]-2774179*BigInteger.Pow(10,15), bd=BigInteger.Pow(10,15)*P3[18];
  bn=BigInteger.Parse("44934604741054")*P3[18]-2774179*BigInteger.Pow(10,15);
  BigInteger cn=BigInteger.Parse("7317203770900429527703"), cd=BigInteger.Parse("193710244500000000000000");
  bool eq=bn*cd==cn*bd;
  BigInteger res=Q-CeilDiv(cn*Q,cd)-Sfun(0)-64*Pn-V;
  Console.WriteLine($"H={H:F3} (<1799: {H<1799})  P={Pn}  V={V}\nC*(from text)={(double)bn/(double)bd:F12} equals V fraction: {eq}  result={res}");
  Console.WriteLine($"3^6309<2^10000: {BigInteger.Pow(3,6309)<Two(10000)}; 31^20<2*30^20: {BigInteger.Pow(31,20)<2*BigInteger.Pow(30,20)}");
  // run budgets and meeting controls
  foreach(int x in new[]{81,100001}){ BigInteger U=x-1; long A=0; var o=new List<long>(); for(int i=0;i<6;i++){ int K=(int)U.GetBitLength()-1; A+=K; o.Add(2*A-1); U=(P3[K]+1)/2; } Console.WriteLine($"budgets x={x}: {string.Join(",",o)}"); }
  foreach(int m in new[]{63,71}){ long y=m; int st=0,odd=0,runs=0; bool prev=false; while(y!=244 && st<500){ bool od=(y&1)==1; if(od){odd++; if(!prev) runs++;} prev=od; y=od?(3*y+1)/2:y/2; st++; } Console.WriteLine($"{m}->244: steps {st}, odd {odd}, runs {runs}"); }
  // first-hit detour mass, S=16, N=1000
  int N=1000, SS=16; BigInteger L=0; double upExtra=0; BigInteger extraNum=0; // L over 3^N
  BigInteger four=Two(2*(N+2*SS));
  for(int s=1;s<=SS;s++){ var r=new BigInteger[N+2]; r[0]=1; for(int l=1;l<=N;l++){ BigInteger th=Two(l+2*s); var nx=new BigInteger[N+2]; for(int a=0;a<l;a++){ if(r[a].IsZero) continue; nx[a]+=r[a]; if(P3[a+1]>th) L+=r[a]*P3[N-a-1]; else nx[a+1]+=r[a]; } r=nx; }
    for(int a=0;a<=N;a++) if(!r[a].IsZero) extraNum+=r[a]*P3[a]*Two(2*(2*SS-2*s)); }
  BigInteger scale=BigInteger.Pow(10,24);
  BigInteger lo=L*scale/P3[N];
  BigInteger upNum=L*four*15*Two(4*SS) , t1=extraNum*P3[N]*15*Two(4*SS), t2=P3[N]*four, den=P3[N]*four*15*Two(4*SS);
  BigInteger hi=CeilDiv((upNum+t1+t2)*scale,den);
  Console.WriteLine($"D* in [0.0{lo}, 0.0{hi}]");
  // one-block phase density
  foreach(int S in new[]{80,300}){ var Ks=new int[S+1]; int Kc=1; for(int s=1;s<=S;s++){ while(!(Two(Kc+2*s)<P3[Kc])) Kc++; Ks[s]=Kc; }
    int contained=0; double d=0; for(int s=1;s<=S;s++){ bool c=false; for(int u=1;u<s&&!c;u++){ int v=0,df=s-u; while(df%3==0){df/=3;v++;} if(v>=Ks[u]) c=true; } if(c) contained++; else d+=Math.Pow(3,-Ks[s]); }
    int Kn=Ks[S]; while(!(Two(Kn+2*(S+1))<P3[Kn])) Kn++; Console.WriteLine($"S={S}: contained {contained}; density {d:F18} + tail<={27.0/26*Math.Pow(3,-Kn):E2}"); }
  // overlap controls
  long cases=0,longWords=0,pairs=0,overl=0; bool allOk=true;
  foreach(int B in new[]{1,2}) foreach(int Lp in new[]{1,2}) for(int kk=4;kk<=9;kk++) for(int t=1;t<=5&&kk+t<=13;t++){
    int l=(int)P3[kk].GetBitLength()-1-Lp, l2=(int)P3[kk+t].GetBitLength()-1-Lp; long m1=(long)P3[kk], m2=(long)P3[kk+t];
    var G=Words(kk,l,B); var G2=Words(kk+t,l2,B); if(G.Count==0||G2.Count==0) continue; cases++; longWords+=G2.Count;
    long inv(long e,long m){ long h=(m+1)/2,r=1; for(int i=0;i<e;i++) r=r*h%m; return r; }
    var shortCount=new Dictionary<long,long>(); long il=inv(l,m1); foreach(var w in G){ long U=0; for(int i=0;i<kk;i++) U+=(long)P3[kk-1-i]<<w[i]; long key=U%m1*il%m1; shortCount[key]=shortCount.GetValueOrDefault(key)+1; }
    var I=new HashSet<long>(); long il2=inv(l2,m2); foreach(var w in G2){ long U=0; for(int i=0;i<kk+t;i++) U+=(long)P3[kk+t-1-i]<<w[i]; long res2=(long)((BigInteger)(U%m2)*il2%m2); if(shortCount.TryGetValue(res2%m1,out long c)){ pairs+=c; I.Add(res2); } }
    overl+=I.Count;
    BigInteger K=17*Two(B), rhs=0; for(int p=t;p<l2;p++){ if(!(2*p<=3*(t+1)+2*B)) continue; BigInteger cb=1; for(int i=0;i<t;i++) cb=cb*(p-i)/(i+1); rhs+=cb*(4*K*P3[t]+(4*K+1)*Two(p))*Two(l2-p); }
    if(!((BigInteger)I.Count*Two(l2)<=G.Count*rhs)) allOk=false; }
  Console.WriteLine($"overlap: cases {cases}, long words {longWords}, compatible pairs {pairs}, distinct overlap residues {overl}, inequality holds in all: {allOk}");
 }
 static List<int[]> Words(int k,int l,int B){ var res=new List<int[]>(); var w=new int[k]; void Rec(int i,int from){ if(i==k){ res.Add((int[])w.Clone()); return; } for(int p=from;p<l && 2*p<=3*(i+1)+2*B;p++){ w[i]=p; Rec(i+1,p+1); } } Rec(0,0); return res; }
}
