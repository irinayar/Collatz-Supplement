// R2 part 4: maximal dyadic prefixes of the depth-27 certified set (680), by merging siblings; sizes by depth and type.
using System; using System.Collections.Generic; using System.Linq;
class P { static void Main(){
  var ok=new HashSet<long>(); for(int i=0;i<16384;i++){ long r0=103+8192L*i,x=r0; int a=0; bool desc=false,meet=false; long p3=1; for(int j=1;j<=27;j++){ if((x&1)==1){x=(3*x+1)/2;a++;p3*=3;} else x/=2; long Lj=p3*(1L<<(27-j)); if(x<r0&&Lj<(1L<<27)) desc=true; if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r0&&2*Lj<3*(1L<<27)) meet=true; } } if(desc||meet) ok.Add(r0); }
  var set=new HashSet<long>(ok); var cyl=new List<(long r,int d)>();
  for(int d=27;d>13;d--){ var par=new HashSet<long>(); long half=1L<<(d-1); foreach(var r in set){ long q=r%half; if(set.Contains(q+0)&&set.Contains(q+half)) par.Add(q); else cyl.Add((r,d)); } set=par; }
  foreach(var r in set) cyl.Add((r,13));
  // careful: a residue r<2^d equals q or q+half; the loop above adds every unmerged node once per level (each pair handled via q), so deduplicate
  var dist=cyl.Distinct().ToList();
  Console.WriteLine($"certified {ok.Count}; maximal prefixes {dist.Count}; by depth: {string.Join(" ",dist.GroupBy(c=>c.d).OrderBy(g=>g.Key).Select(g=>$"{g.Key}:{g.Count()}"))}; total children covered {dist.Sum(c=>1L<<(27-c.d))}");
  // each prefix classified by own-depth test
  int cd=0,cm=0; var md=new SortedDictionary<int,int>();
  foreach(var (r,d) in dist){ long x=r; long p3=1; bool desc=false,meet=false; for(int j=1;j<=d;j++){ if((x&1)==1){x=(3*x+1)/2;p3*=3;} else x/=2; long Lj=p3*(1L<<(d-j)); if(x<r&&Lj<(1L<<d)) desc=true; if(x%3==2){ long m=(2*x-1)/3; if(m>0&&m<r&&2*Lj<3*(1L<<d)) meet=true; } } if(desc) cd++; else if(meet){ cm++; md[d]=md.GetValueOrDefault(d)+1; } else throw new Exception("prefix not certified at its own depth"); }
  Console.WriteLine($"descent {cd}, meeting-only {cm} at depths {string.Join(", ",md.Select(p=>p.Key+":"+p.Value))}");
}}
