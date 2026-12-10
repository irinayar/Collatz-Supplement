// independent check of the reconstructed 21 Nov CRT-sensitivity results from the 119-rule inventory
using System; using System.IO; using System.Linq; using System.Numerics; using System.Collections.Generic; using System.Text.Json;
class P{ static void Main(string[] args){
 var doc=JsonDocument.Parse(File.ReadAllText(args[0])); var rules=doc.RootElement.GetProperty("finite_ledger").EnumerateArray().Select(e=>(id:e.GetProperty("id").GetString(), r:e.GetProperty("residue").GetInt64(), m:e.GetProperty("modulus").GetInt64())).ToList();
 int pure=0,comp=0,incomp=0; var C=new List<(string id,long r,long m3)>();
 foreach(var x in rules){ long m=x.m; int b=0; while(m%2==0){m/=2;b++;} long m3=m; while(m%3==0)m/=3; if(m!=1) throw new Exception("modulus"); if(m3==1){pure++;continue;} if(b>13) throw new Exception("b"); long p2=1L<<b; if(((x.r-103)%p2+p2)%p2!=0){incomp++;continue;} comp++; C.Add((x.id,x.r%m3,m3)); }
 long maxm=C.Max(c=>c.m3); const long N=4782969; Console.WriteLine($"rules {rules.Count}: pure binary {pure}, compatible mixed {comp}, incompatible {incomp}; largest ternary modulus {maxm}");
 var early=new (long r,long m)[]{(4,9),(10,81),(433,729),(325,2187),(6805,19683),(91,729),(205,2187),(1384,19683)};
 for(int pass=0;pass<2;pass++){ var pat=new Dictionary<(ulong,ulong),long>(); long inE=0;
  var lo=new ulong[N]; var hi=new ulong[N]; for(int i=0;i<C.Count;i++) for(long z=C[i].r;z<N;z+=C[i].m3){ if(i<64) lo[z]|=1UL<<i; else hi[z]|=1UL<<(i-64); }
  for(long z=0;z<N;z++){ if(pass==1 && early.Any(e=>z%e.m==e.r)){ inE++; continue; } var k=(lo[z],hi[z]); pat[k]=pat.GetValueOrDefault(k)+1; }
  long unc=pat.GetValueOrDefault((0UL,0UL)); var singles=pat.Where(p=>BitOperations.PopCount(p.Key.Item1)+BitOperations.PopCount(p.Key.Item2)==1).ToList(); var multi=pat.Where(p=>BitOperations.PopCount(p.Key.Item1)+BitOperations.PopCount(p.Key.Item2)>1).ToList();
  string Names((ulong,ulong) k)=>string.Join("+",Enumerable.Range(0,C.Count).Where(i=>i<64?(k.Item1>>i&1)==1:(k.Item2>>(i-64)&1)==1).Select(i=>C[i].id));
  Console.WriteLine($"{(pass==0?"finite rules only":"with the early family cylinders removed")}: patterns {pat.Count}, singletons {singles.Count}, larger {multi.Count}; uncovered {unc}/{N}; covered (outside E) {N-inE-unc}/{N}");
  foreach(var p in multi) Console.WriteLine($"   {Names(p.Key)} : {p.Value}/{N}"); }
 // family class table
 foreach(var (k,s) in new[]{(0,0),(0,1),(0,2),(0,3),(0,4),(2,0),(2,1),(2,2)}){ int r=2; while(!(BigInteger.Pow(3,r+s)>BigInteger.Pow(2,r+2*s+1+k))) r++; BigInteger M=BigInteger.Pow(3,r+s); BigInteger inv(BigInteger a){ BigInteger g=M,x=0,y=1,aa=a%M; while(aa!=0){ var q=g/aa; (g,aa)=(aa,g-q*aa); (x,y)=(y,x-q*y);} return (x%M+M)%M; }
   BigInteger z=(1-BigInteger.Pow(3,s+1)*inv(BigInteger.Pow(2,2*s+1)))%M; z=(z+M)%M; z=z*inv(BigInteger.Pow(2,k))%M; Console.Write($"(k={k},s={s}): {z} mod {M}; "); } Console.WriteLine();
 // depth-27 mask and B100
 int both=0,donly=0,monly=0,none=0; var ok=new bool[16384]; var live=new BigInteger[102];
 for(int i=0;i<16384;i++){ long r0=103+8192L*i, x=r0; long L=1L<<27; int a=0; bool desc=false, meet=false, coef=true; long p3=1, p2=1;
   for(int j=1;j<=27;j++){ if((x&1)==1){x=(3*x+1)/2;a++;p3*=3;} else x/=2; p2*=2; long Lj=p3*(1L<<(27-j));
     if(x<r0 && Lj<L) desc=true; if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r0&&2*Lj<3*L) meet=true; } if(p3<p2) coef=false; }
   if(desc&&meet) both++; else if(desc) donly++; else if(meet) monly++; else none++; ok[i]=desc||meet; if(!ok[i]&&coef) live[a]+=1; }
 for(int d=28;d<=100;d++){ var nx=new BigInteger[102]; var th=BigInteger.Pow(2,d); for(int a=0;a<101;a++){ if(live[a]==0) continue; if(BigInteger.Pow(3,a)>=th) nx[a]+=live[a]; if(BigInteger.Pow(3,a+1)>=th) nx[a+1]+=live[a]; } live=nx; }
 BigInteger s100=0; foreach(var v in live) s100+=v;
 Console.WriteLine($"depth 27: both {both}, meeting only {monly}, descent only {donly}, neither {none}; certified {both+donly+monly}; B100 numerator {s100}; equals stated: {s100==BigInteger.Parse("253497165242089346403228")}");
 // maximal cylinders of the success set between depths 13 and 27
 var set=new HashSet<long>(); for(int i=0;i<16384;i++) if(ok[i]) set.Add(103+8192L*i); var cyl=new List<(long r,int d)>();
 for(int d=27;d>13;d--){ var par=new HashSet<long>(); long half=1L<<(d-1); foreach(var r in set){ long q=r%half; if(set.Contains(q)&&set.Contains(q+half)) par.Add(q); else cyl.Add((r,d)); } set=par; } foreach(var r in set) cyl.Add((r,13));
 int cd=0,cm=0; var md=new SortedDictionary<int,int>();
 foreach(var (r,d) in cyl){ long x=r; long p3=1,p2=1; long L=1L<<d; int first=0; bool isD=false; for(int j=1;j<=d && first==0;j++){ if((x&1)==1){x=(3*x+1)/2;p3*=3;} else x/=2; p2*=2; long Lj=p3*(1L<<(d-j)); if(x<r&&Lj<L){first=j;isD=true;} else if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r&&2*Lj<3*L) first=j; } }
   if(first==0) throw new Exception("uncertified cylinder"); if(isD) cd++; else { cm++; md[first]=md.GetValueOrDefault(first)+1; } }
 Console.WriteLine($"maximal cylinders {cyl.Count}: descent {cd}, meeting {cm}; meeting depths {string.Join(", ",md.Select(p=>p.Key+":"+p.Value))}");
}}
