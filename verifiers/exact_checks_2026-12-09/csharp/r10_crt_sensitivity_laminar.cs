// R10: independent C# redevelopment of chat-21 reports 30-33 (119-rule CRT sensitivity, all-subsets formula, rosters, C79, B100).
// Algorithm: ternary cylinders form a LAMINAR family (any two are nested or disjoint). Unions = sums over maximal cylinders,
// supports = chains. No residue grid, no trie. Binary part: affine composition (not stepwise orbit only), backward DP for B100.
using System; using System.IO; using System.Linq; using System.Numerics; using System.Collections.Generic; using System.Text.Json;

class Cyl { public int v; public long ra; public string id=""; }
class P {
 const int V=14; static long[] p3=new long[20]; static long U;
 static bool Contains(Cyl a, Cyl b)=> a.v<=b.v && b.ra % p3[a.v]==a.ra;   // a contains b
 static bool Same(Cyl a, Cyl b)=> a.v==b.v && a.ra==b.ra;
 static List<Cyl> Maximal(IEnumerable<Cyl> fam){ var kept=new List<Cyl>(); foreach(var c in fam.OrderBy(c=>c.v)){ if(kept.Any(k=>Contains(k,c))) continue; kept.Add(c);} return kept; }
 static long Units(IEnumerable<Cyl> fam)=>Maximal(fam).Sum(c=>p3[V-c.v]);
 static BigInteger Gcd(BigInteger a,BigInteger b)=>BigInteger.GreatestCommonDivisor(a,b);
 static string Frac(BigInteger n,BigInteger d){ var g=Gcd(n,d); if(g.IsZero) return "0"; return (n/g)+"/"+(d/g); }
 static BigInteger ModInv(BigInteger a, BigInteger m){ BigInteger g=m,x=0,y=1,aa=((a%m)+m)%m; while(aa!=0){ var q=g/aa; (g,aa)=(aa,g-q*aa); (x,y)=(y,x-q*y);} return ((x%m)+m)%m; }
 static string Names(UInt128 m, List<Cyl> C){ return string.Join("+",Enumerable.Range(0,C.Count).Where(i=>((m>>i)&1)!=0).Select(i=>C[i].id)); }
 static int V3(BigInteger x){ int c=0; while(!x.IsZero && x%3==0){x/=3;c++;} return c; }

 static void Main(string[] args){
  p3[0]=1; for(int i=1;i<20;i++) p3[i]=p3[i-1]*3; U=p3[V];
  var doc=JsonDocument.Parse(File.ReadAllText(args[0]));
  var rules=doc.RootElement.GetProperty("finite_ledger").EnumerateArray().Select(e=>(id:e.GetProperty("id").GetString()!, r:e.GetProperty("residue").GetInt64(), m:e.GetProperty("modulus").GetInt64())).ToList();
  Console.WriteLine($"=== PART 0: classification of the {rules.Count} rules");
  var mixed=new List<Cyl>(); var incompat=new List<string>(); var pureIds=new List<string>(); var pureCompat=new List<string>(); int pureIncompat=0;
  int maxB=0,maxV=0;
  foreach(var x in rules){ long m=x.m; int b=0; while(m%2==0){m/=2;b++;} int v=0; while(m%3==0){m/=3;v++;} if(m!=1) throw new Exception("modulus not 2^b3^v: "+x.id);
    long comp=1L<<Math.Min(b,13);
    bool agree = ((x.r-103)%comp+comp)%comp==0;
    if(v==0){ pureIds.Add(x.id); if(agree) pureCompat.Add($"{x.id}(b={b})"); else pureIncompat++; continue; }
    if(!agree){ incompat.Add(x.id); continue; }
    if(b>13) throw new Exception("mixed compatible rule with b>13: partial binary overlap not handled: "+x.id);
    mixed.Add(new Cyl{ id=x.id, v=v, ra=x.r % p3[v]}); maxB=Math.Max(maxB,b); maxV=Math.Max(maxV,v); }
  Console.WriteLine($"pure binary {pureIds.Count}: compatible with 103 mod 8192 -> [{string.Join(",",pureCompat)}], incompatible {pureIncompat}; mixed compatible {mixed.Count}; mixed incompatible {incompat.Count} [{string.Join(",",incompat)}]; max b among compatible mixed {maxB}; max ternary exponent {maxV}");
  int n=mixed.Count;
  var all=Maximal(mixed); long covered=all.Sum(c=>p3[V-c.v]); long Q=U-covered;
  var byv=all.GroupBy(c=>c.v).OrderBy(g=>g.Key).Select(g=>$"3^{g.Key}:{g.Count()}");
  Console.WriteLine($"=== PART 1: union. distinct maximal (disjoint) cylinders {all.Count} over {all.Select(c=>c.v).Distinct().Count()} powers of 3 [{string.Join(", ",byv)}]; covered {covered}/{U}; Q = {Frac(Q,U)}");
  int nested=0,disj=0; for(int i=0;i<n;i++) for(int j=i+1;j<n;j++){ var a=mixed[i]; var b=mixed[j]; var lo=a.v<=b.v?a:b; var hi=a.v<=b.v?b:a; bool isInter = (lo.ra==hi.ra % p3[lo.v]); if(isInter) nested++; else disj++; }
  Console.WriteLine($"pairs of compatible mixed rules: {nested} nested-or-equal, {disj} disjoint (laminar: no partial overlap is possible); pairs among all 119: {119*118/2}");
  var distinct=mixed.GroupBy(c=>(c.v,c.ra)).Select(g=>g.First()).ToList();
  Console.WriteLine($"distinct cylinders among the {n} compatible mixed rules: {distinct.Count} (rules sharing a cylinder: {string.Join("; ",mixed.GroupBy(c=>(c.v,c.ra)).Where(g=>g.Count()>1).Select(g=>string.Join("=",g.Select(c=>c.id))))})");
  UInt128 SupportOf(Cyl c){ UInt128 m=0; for(int i=0;i<n;i++) if(Contains(mixed[i],c)) m|=(UInt128)1<<i; return m; }
  long Own(Cyl c, IEnumerable<Cyl> extraBlockers){
   var blk=new List<Cyl>(); foreach(var d in distinct) if(Contains(c,d)&&!Same(c,d)) blk.Add(d); foreach(var e in extraBlockers) blk.Add(e);
   if(blk.Any(e=>Contains(e,c))) return 0; var inside=blk.Where(e=>Contains(c,e)); return p3[V-c.v]-Maximal(inside).Sum(e=>p3[V-e.v]); }
  var weights=new Dictionary<UInt128,long>(); foreach(var c in distinct){ long w=Own(c,new Cyl[0]); if(w>0) weights[SupportOf(c)]=w; }
  Console.WriteLine($"=== PART 2: support decomposition (no early family). nonempty supports with positive weight {weights.Count} (+1 uncovered = {weights.Count+1}); sizes: "+string.Join(", ",weights.GroupBy(k=>(int)UInt128.PopCount(k.Key)).OrderBy(g=>g.Key).Select(g=>$"|S|={g.Key}:{g.Count()}")));
  Console.WriteLine($"sum of weights {weights.Values.Sum()} + uncovered {Q} = {weights.Values.Sum()+Q} (must be {U})");
  foreach(var kv in weights.Where(k=>(int)UInt128.PopCount(k.Key)>1).OrderByDescending(k=>k.Value)) Console.WriteLine($"   support {{{Names(kv.Key,mixed)}}}: w = {Frac(kv.Value,U)}");
  var effSupport=new long[n]; foreach(var kv in weights) if((int)UInt128.PopCount(kv.Key)==1){ int i=(int)UInt128.TrailingZeroCount(kv.Key); effSupport[i]=kv.Value; }
  var effDirect=new long[n]; for(int i=0;i<n;i++) effDirect[i]= covered-Units(mixed.Where((c,k)=>k!=i));
  Console.WriteLine($"individual effects: support table vs direct union recomputation agree for all {n}: {Enumerable.Range(0,n).All(i=>effSupport[i]==effDirect[i])}");
  int pos=effDirect.Count(e=>e>0); int zeroC=n-pos; Console.WriteLine($"positive among compatible mixed: {pos}; zero among compatible mixed: {zeroC}; plus {pureIds.Count+incompat.Count} outside the ternary model with zero effect => positive {pos} of 119, zero {119-pos}");
  Console.WriteLine("zero-effect compatible mixed rules: "+string.Join(", ",Enumerable.Range(0,n).Where(i=>effDirect[i]==0).Select(i=>mixed[i].id)));
  var big=Enumerable.Range(0,n).OrderByDescending(i=>effDirect[i]).Take(3).Select(i=>$"{mixed[i].id}={Frac(effDirect[i],U)}"); Console.WriteLine("largest effects: "+string.Join(", ",big));
  Console.WriteLine("effect histogram: "+string.Join(", ",effDirect.Where(e=>e>0).GroupBy(e=>e).OrderByDescending(g=>g.Key).Select(g=>$"{Frac(g.Key,U)}x{g.Count()}")));
  Console.WriteLine($"delete all mixed: increment {Frac(covered,U)}");
  foreach(var id in new[]{"C83","C103-4","C84","C103-2","C12","C11","C108-04"}){ var c=mixed.First(x=>x.id==id); Console.WriteLine($"   {id}: {c.ra} mod 3^{c.v}; contained in {{{string.Join(",",mixed.Where(o=>o!=c&&Contains(o,c)).Select(o=>o.id))}}}, contains {{{string.Join(",",mixed.Where(o=>o!=c&&Contains(c,o)).Select(o=>o.id))}}}"); }

  List<int> RosterSearch(IList<Cyl> early, string label){
   long baseU = Units(mixed.Concat(early)); var req=Enumerable.Range(0,n).Where(i=>{ var rest=mixed.Where((c,k)=>k!=i).Concat(early); return Units(rest)<baseU; }).ToList(); var others=Enumerable.Range(0,n).Except(req).ToList();
   var valid=new List<(int sz,List<int> pick)>();
   for(int mask=0; mask<(1<<others.Count); mask++){ var pick=others.Where((o,k)=>((mask>>k)&1)!=0).ToList(); var R=req.Concat(pick).Select(i=>mixed[i]).Concat(early); if(Units(R)==baseU) valid.Add((req.Count+pick.Count,pick)); }
   int minSize=valid.Min(t=>t.sz); var mins=valid.Where(t=>t.sz==minSize).ToList();
   var bySize=valid.GroupBy(t=>t.sz).OrderBy(g=>g.Key).Select(g=>$"{g.Key}:{g.Count()}"); Console.WriteLine($"[{label}] required (positive individual effect) {req.Count}; free rules {others.Count} -> {1<<others.Count} subsets tested by direct union; valid roster sizes (size:count) {string.Join(", ",bySize)}; minimum {minSize}, minimum rosters {mins.Count}; extras beyond required: {string.Join(" | ",mins.Select(t=>"{"+string.Join(",",t.pick.Select(i=>mixed[i].id))+"}"))}");
   return req; }
  Console.WriteLine("=== PART 3: minimum rosters, finite rules only (necessity: required = positive single effect; then all subsets of the rest tested)");
  var req0=RosterSearch(new Cyl[0],"finite only");
  { var reqSet=new HashSet<int>(req0); int unhit=0; foreach(var kv in weights){ bool hit=false; for(int i=0;i<n;i++) if(((kv.Key>>i)&1)!=0 && reqSet.Contains(i)) hit=true; if(!hit) unhit++; } Console.WriteLine($"supports not met by the required set: {unhit}"); }

  Console.WriteLine("=== PART 4: C110 / C113 early classes derived from the definition");
  var fam=new List<(int k,int s,int e,BigInteger z)>();
  (int e,BigInteger z) Class(int k,int s){ int r=2; while(!(BigInteger.Pow(3,r+s)>BigInteger.Pow(2,r+2*s+1+k))) r++; int e=r+s; BigInteger M=BigInteger.Pow(3,e); BigInteger rhs=((1-BigInteger.Pow(3,s+1)*ModInv(BigInteger.Pow(2,2*s+1),M))%M+M)%M; BigInteger z=rhs*ModInv(BigInteger.Pow(2,k),M)%M; return (e,z); }
  foreach(var (k,smax) in new[]{(0,4),(2,2)}) for(int s=0;s<=smax;s++){ var c=Class(k,s); fam.Add((k,s,c.e,c.z)); }
  Console.WriteLine("derived: "+string.Join("; ",fam.Select(f=>$"k={f.k},s={f.s}: {f.z} mod 3^{f.e}={BigInteger.Pow(3,f.e)}")));
  var expectEarly=new (long,long)[]{(4,9),(10,81),(433,729),(325,2187),(6805,19683),(91,729),(205,2187),(1384,19683)};
  Console.WriteLine("matches the registered eight classes exactly: "+fam.Select(f=>((long)f.z,(long)BigInteger.Pow(3,f.e))).SequenceEqual(expectEarly));
  var early8=fam.Select(f=>new Cyl{v=f.e,ra=(long)f.z,id=$"F{f.k}.{f.s}"}).ToList();
  Console.WriteLine("exact valuation v3(2^k z - 1) = s+1 for all eight: "+fam.All(f=>V3(BigInteger.Pow(2,f.k)*f.z-1)==f.s+1));
  foreach(var c in early8){ Console.WriteLine($"   {c.id} ({c.ra} mod {p3[c.v]}): contained in early classes {{{string.Join(",",early8.Where(o=>o!=c&&Contains(o,c)).Select(o=>o.id))}}}; in finite rules {{{string.Join(",",mixed.Where(o=>Contains(o,c)).Select(o=>o.id))}}}"); }
  var Eant=Maximal(early8); long eUnits=Eant.Sum(c=>p3[V-c.v]);
  Console.WriteLine($"union antichain: {Eant.Count} cylinders, measure {Frac(eUnits,U)} ({eUnits}/{U}); E inside the finite union: {Units(mixed.Concat(Eant))==covered}; antichain pairwise disjoint: {Eant.All(a=>Eant.All(b=>a==b||(!Contains(a,b)&&!Contains(b,a))))}; mod-9 residues of the 8 classes: {string.Join(",",early8.Select(c=>c.id+"="+(c.ra%9)))}");
  Console.WriteLine("--- high tails: class (z mod 3^e) meets rule (a mod 3^v) iff z = a mod 3^min(e,v)");
  foreach(var (k,s0) in new[]{(0,5),(2,3)}){ var hits=new List<string>(); for(int s=s0;s<=s0+60;s++){ var c=Class(k,s); foreach(var rl in mixed){ BigInteger mm=BigInteger.Pow(3,Math.Min(c.e,rl.v)); if(((c.z-rl.ra)%mm+mm)%mm==0) hits.Add($"s={s}:{rl.id}"); } }
    Console.WriteLine($"k={k}: s={s0}..{s0+60} classes meeting a compatible mixed rule: [{string.Join(",",hits)}]");
    var stable=mixed.Where(rl=> ((BigInteger.Pow(2,k)*rl.ra-1)%BigInteger.Pow(3,rl.v)+BigInteger.Pow(3,rl.v))%BigInteger.Pow(3,rl.v)==0).Select(rl=>rl.id); Console.WriteLine($"   for s+1 >= v the test is 2^k a = 1 mod 3^v, independent of s; rules passing it: [{string.Join(",",stable)}]; max v = {maxV}, so every s >= {maxV-1} is settled by this single test"); }
  { var c38=mixed.First(x=>x.id=="C109-38"); var c=Class(2,3); Console.WriteLine($"C109-38: a={c38.ra} mod 3^{c38.v}; k=2,s=3 class = {c.z} mod 3^{c.e} -> mod 3^{c38.v}: {c.z%p3[c38.v]}; v3(4a-1)={V3(4*c38.ra-1)}"); }
  { // the registered NECESSARY tests (Article I rec:tails), over all 103 mixed rows (compatible and not)
    var all103=new List<(string id,long a,int v)>(); foreach(var x in rules){ long m=x.m; while(m%2==0) m/=2; int v=0; while(m%3==0){m/=3;v++;} if(v>0) all103.Add((x.id,x.r,v)); }
    var t0=all103.Where(t=>{ long mm=p3[Math.Min(t.v,6)]; return ((t.a-1)%mm+mm)%mm==0; }).Select(t=>t.id).ToList();
    var t2=all103.Where(t=>{ long mm=p3[Math.Min(t.v,4)]; return ((4*t.a-1)%mm+mm)%mm==0; }).Select(t=>t.id).ToList();
    Console.WriteLine($"registered necessary tests over {all103.Count} mixed rows: k=0,s>=5: a = 1 mod 3^min(v,6) passed by [{string.Join(",",t0)}]; k=2,s>=3: 4a = 1 mod 3^min(v,4) passed by [{string.Join(",",t2)}]"); }
  // k=2 s=0 classes in the table (91 mod 729) inside 10 mod 81
  Console.WriteLine("=== PART 5: weights with the early family retained");
  var wE=new Dictionary<UInt128,long>(); foreach(var c in distinct){ long w=Own(c,Eant); if(w>0) wE[SupportOf(c)]=w; }
  long unionE=Units(mixed.Concat(Eant)); long sumE=wE.Values.Sum();
  Console.WriteLine($"supports with positive weight outside E: {wE.Count} nonempty (+ uncovered = {wE.Count+1}); sizes "+string.Join(", ",wE.GroupBy(k=>(int)UInt128.PopCount(k.Key)).OrderBy(g=>g.Key).Select(g=>$"|S|={g.Key}:{g.Count()}")));
  foreach(var kv in wE.Where(k=>(int)UInt128.PopCount(k.Key)>1)) Console.WriteLine($"   support {{{Names(kv.Key,mixed)}}}: w_E = {Frac(kv.Value,U)}");
  Console.WriteLine($"Delta_E(all rows) = sum of w_E = {Frac(sumE,U)}  (finite-only {Frac(covered,U)}; difference = E = {Frac(covered-sumE,U)})");
  var effE=new long[n]; foreach(var kv in wE) if((int)UInt128.PopCount(kv.Key)==1) effE[(int)UInt128.TrailingZeroCount(kv.Key)]=kv.Value;
  var effEDirect=new long[n]; for(int i=0;i<n;i++) effEDirect[i]=unionE-Units(mixed.Where((c,k)=>k!=i).Concat(Eant));
  Console.WriteLine($"individual effects with E: support table = direct recomputation for all: {Enumerable.Range(0,n).All(i=>effE[i]==effEDirect[i])}; positive {effEDirect.Count(e=>e>0)}; zero {effEDirect.Count(e=>e==0)} among {n}");
  var lostRules=Enumerable.Range(0,n).Where(i=>effDirect[i]>0&&effEDirect[i]==0).Select(i=>mixed[i].id).ToList(); Console.WriteLine($"rules essential finite-only but not with E ({lostRules.Count}): {string.Join(",",lostRules)}");
  { int ix=mixed.FindIndex(c=>c.id=="C108-02"); Console.WriteLine($"C108-02: finite-only effect {Frac(effDirect[ix],U)}, with E {Frac(effEDirect[ix],U)}"); }
  var reqE=RosterSearch(Eant,"with early family");
  { var sb=new System.Text.StringBuilder("id,effect_finite,effect_with_E\n"); foreach(var x in rules){ int ix=mixed.FindIndex(c=>c.id==x.id); sb.Append(x.id+","+(ix<0?"0":Frac(effDirect[ix],U))+","+(ix<0?"0":Frac(effEDirect[ix],U))+"\n"); } File.WriteAllText(args.Length>1?args[1]:"effects.csv",sb.ToString());
    var sb2=new System.Text.StringBuilder(); sb2.Append("essential82: "+string.Join(",",reqE.Select(i=>mixed[i].id))+"\n"); sb2.Append("essential87: "+string.Join(",",req0.Select(i=>mixed[i].id))+"\n"); File.WriteAllText(args.Length>2?args[2]:"essential.txt",sb2.ToString()); }

  Console.WriteLine("=== PART 6: all-subsets formula versus direct union recomputation");
  var weightList=weights.ToList(); var wEList=wE.ToList();
  long FormulaFinite(UInt128 D)=>weightList.Where(kv=>(kv.Key&~D)==0).Sum(kv=>kv.Value);
  long FormulaE(UInt128 D)=>wEList.Where(kv=>(kv.Key&~D)==0).Sum(kv=>kv.Value);
  long DirectFinite(UInt128 D)=>covered-Units(mixed.Where((c,k)=>((D>>k)&1)==0));
  long DirectE(UInt128 D)=>unionE-Units(mixed.Where((c,k)=>((D>>k)&1)==0).Concat(Eant));
  var inter=new[]{"C83","C103-4","C12","C84","C103-2","C11","C108-04","C108-02","C108-13"}.Select(id=>mixed.FindIndex(c=>c.id==id)).ToList();
  long tested=0,bad=0; var rnd=new Random(20261201);
  for(int mask=0;mask<(1<<inter.Count);mask++){ for(int rep=0;rep<4;rep++){ UInt128 D=0; for(int j=0;j<inter.Count;j++) if(((mask>>j)&1)!=0) D|=(UInt128)1<<inter[j];
     if(rep>0) for(int i=0;i<n;i++) if(!inter.Contains(i) && rnd.NextDouble()<(rep==1?0.1:rep==2?0.5:0.9)) D|=(UInt128)1<<i;
     tested++; if(FormulaFinite(D)!=DirectFinite(D)||FormulaE(D)!=DirectE(D)) bad++; } }
  UInt128 full=0; for(int i=0;i<n;i++) full|=(UInt128)1<<i;
  for(int t=0;t<20000;t++){ UInt128 D=0; double pr=rnd.NextDouble(); for(int i=0;i<n;i++) if(rnd.NextDouble()<pr) D|=(UInt128)1<<i; tested++; if(FormulaFinite(D)!=DirectFinite(D)||FormulaE(D)!=DirectE(D)) bad++; }
  Console.WriteLine($"subsets tested (all 2^9 combinations of nine interacting/contained rules x 4 completions, plus 20000 random): {tested}; disagreements: {bad}; full deletion: finite {Frac(FormulaFinite(full),U)} / direct {Frac(DirectFinite(full),U)}; with E {Frac(FormulaE(full),U)} / direct {Frac(DirectE(full),U)}");

  Console.WriteLine("=== PART 7: explicit integer witnesses against the ORIGINAL 119 congruences");
  long WitnessZ(Cyl c){ var blk=distinct.Where(d=>Contains(c,d)&&!Same(c,d)).ToList(); for(long z=c.ra; z<U; z+=p3[c.v]){ if(!blk.Any(d=>z%p3[d.v]==d.ra)) return z; } return -1; }
  var witnessSet=new List<(UInt128,long)>(); foreach(var c in distinct){ if(Own(c,new Cyl[0])>0) witnessSet.Add((SupportOf(c),WitnessZ(c))); }
  { long z0=-1; for(long z=0;z<U;z++) if(!all.Any(c=>z%p3[c.v]==c.ra)){ z0=z; break; } witnessSet.Add((0,z0)); }
  BigInteger Mod2=BigInteger.Pow(2,17); BigInteger M3=BigInteger.Pow(3,14); int wOK=0;
  foreach(var (S,z) in witnessSet){ BigInteger nn=(103*M3*ModInv(M3,Mod2) + z*Mod2*ModInv(Mod2,M3))%(Mod2*M3);
    var sat=rules.Where(r=>nn%r.m==r.r).Select(r=>r.id).ToHashSet(); var expect=Enumerable.Range(0,n).Where(i=>((S>>i)&1)!=0).Select(i=>mixed[i].id).ToHashSet();
    if(sat.SetEquals(expect) && nn%8192==103) wOK++; else Console.WriteLine($"   witness FAIL z={z}: satisfied {{{string.Join(",",sat)}}} expected {{{string.Join(",",expect)}}}"); }
  Console.WriteLine($"witnesses built: {witnessSet.Count} (nonempty supports + uncovered); n = 103 mod 2^17 and n = z mod 3^14; satisfied set among all 119 original congruences equals the support exactly for {wOK}");

  Console.WriteLine("=== PART 7b: canonical leaf partition (refine a cylinder iff some class lies strictly inside it)");
  int Leaves(List<Cyl> refine,int v,long ra){ if(refine.Any(d=>d.v>v && d.ra%p3[v]==ra)){ int s=0; for(int t=0;t<3;t++) s+=Leaves(refine,v+1,ra+t*p3[v]); return s; } return 1; }
  Console.WriteLine($"leaves refining by the {distinct.Count} distinct finite cylinders only: {Leaves(distinct,0,0)}; adding the 7 early antichain cylinders: {Leaves(distinct.Concat(Eant).ToList(),0,0)}; adding all 8 early classes: {Leaves(distinct.Concat(early8).ToList(),0,0)}; early cylinders alone are already inside finite ones, so they add no leaves only if equal");
  Console.WriteLine("early classes that coincide exactly with a finite-rule cylinder: "+string.Join("; ",early8.Select(c=>c.id+"="+string.Join("/",mixed.Where(o=>Same(o,c)).Select(o=>o.id)))));
  { // all 7021 pairs of the original congruences, restricted to the parent n = 103 mod 8192: common solution exists iff pairwise consistent
    var cong=rules.Select(r=>(r.id,a:(BigInteger)r.r,m:(BigInteger)r.m)).ToList(); int commonCount=0; var list=new List<string>(); int pairs=0;
    for(int i=0;i<cong.Count;i++) for(int j=i+1;j<cong.Count;j++){ pairs++; var ci=cong[i]; var cj=cong[j]; bool ok=true;
      void chk((string id,BigInteger a,BigInteger m) x,(string id,BigInteger a,BigInteger m) y){ var g=BigInteger.GreatestCommonDivisor(x.m,y.m); if(((x.a-y.a)%g+g)%g!=0) ok=false; }
      var par=("P",(BigInteger)103,(BigInteger)8192); chk(ci,cj); chk(ci,par); chk(cj,par); if(ok){ commonCount++; if(!(mixed.Any(c=>c.id==ci.id)&&mixed.Any(c=>c.id==cj.id))) list.Add(ci.id+"&"+cj.id); } }
    Console.WriteLine($"all {pairs} pairs of the original 119 congruences: {commonCount} have a common solution inside the parent n=103 (mod 8192); of these {list.Count} involve a rule that is not a compatible mixed rule: [{string.Join(",",list.Take(3))},...] (all with C79: {list.All(s=>s.Contains("C79"))})"); }
  Console.WriteLine("parity word of the parent 103 (13 steps): "+string.Concat(Enumerable.Range(0,13).Select(j=>{ BigInteger x=103; for(int q=0;q<j;q++) x=x.IsEven?x/2:(3*x+1)/2; return x.IsEven?"0":"1"; }))+"; it does not begin 1^k 0 0 (k>=1) beyond its first zero, so the C08 family is left permanently by every child");
  Console.WriteLine("=== PART 8: C79 identity (affine composition)");
  { BigInteger A=1,B=0,den=1; int a=0; string word=""; BigInteger n0=65639; BigInteger cur=n0;
    for(int j=1;j<=17;j++){ bool odd=!cur.IsEven; word+= odd?"1":"0"; if(odd){ A=3*A; B=3*B+den; a++; } den*=2; cur=odd?(3*cur+1)/2:cur/2; }
    Console.WriteLine($"parity word of 65639 (17 steps) {word}, odd count {a}; T^17(n) = ({A} n + {B})/{den}; value at n0: {cur}; slope = {A*Mod2/den}");
    bool allOk=true; for(int t=0;t<5000;t++){ BigInteger nt=n0+Mod2*t; BigInteger x=nt; string w=""; for(int j=0;j<17;j++){ bool odd=!x.IsEven; w+=odd?"1":"0"; x=odd?(3*x+1)/2:x/2; } BigInteger m=59143+118098*(BigInteger)t; BigInteger Tm=(3*m+1)/2;
      if(w!=word|| x!=88715+177147*(BigInteger)t || Tm!=x || m.IsEven || !(m<nt) || nt-m!=6496+12974*(BigInteger)t) allOk=false; }
    Console.WriteLine($"explicit check t=0..4999 (word constant, T^17 = 88715+177147 t, T(m_t) = T^17(n_t), m_t odd, n_t-m_t = 6496+12974 t > 0): {allOk}");
    Console.WriteLine($"3 m_t + 1 = {3*59143+1} + {3*118098} t = 2 (88715+177147 t); 2 L_17 < 3 * 2^27 iff 3^10 < 2^16: {BigInteger.Pow(3,10)<BigInteger.Pow(2,16)}"); }

  Console.WriteLine("=== PART 9: depth-27 table from affine compositions");
  int D27=27; long P2=1L<<D27; int both=0,donly=0,monly=0,none=0; var certified=new bool[16384]; var alphaOf=new int[16384]; var coefOK=new bool[16384]; var certJ=new int[16384]; var certDesc=new bool[16384];
  int c79Children=0, c79Cert=0, sampleBad=0; long sampled=0;
  for(int i=0;i<16384;i++){ long r=103+8192L*i; int a=0; bool desc=false,meet=false; bool coef=true; BigInteger cur=r; int descJ=0,meetJ=0;
    for(int j=1;j<=D27;j++){ bool odd=!cur.IsEven; if(odd) a++; cur=odd?(3*cur+1)/2:cur/2;
      BigInteger L=BigInteger.Pow(3,a)*BigInteger.Pow(2,D27-j); if(BigInteger.Pow(3,a)<BigInteger.Pow(2,j)) coef=false;
      if(cur<r && L<P2){ if(!desc){desc=true; descJ=j;} }
      if(a>0 && cur%3==2){ BigInteger m=(2*cur-1)/3; if(m>0 && m<r && 2*L<3*(BigInteger)P2){ if(!meet){meet=true; meetJ=j;} } } }
    if(a==0) throw new Exception("a=0");
    if(desc&&meet) both++; else if(desc) donly++; else if(meet) monly++; else none++;
    certified[i]=desc||meet; alphaOf[i]=a; coefOK[i]=coef; certDesc[i]=desc; certJ[i]=desc?descJ:meetJ;
    if((i%16)==8){ c79Children++; if(certified[i]) c79Cert++; }
    if(certified[i]){ foreach(long t in new long[]{0,1,2,7,1000003,123456789}){ BigInteger nt=r+(BigInteger)P2*t; BigInteger x=nt; for(int q=0;q<certJ[i];q++) x=x.IsEven?x/2:(3*x+1)/2; sampled++; bool ok;
        if(certDesc[i]) ok = x<nt; else { ok=false; if(x%3==2){ BigInteger m=(2*x-1)/3; ok = m>0 && m<nt && !m.IsEven && (3*m+1)/2==x; } }
        if(!ok) sampleBad++; } } }
  Console.WriteLine($"depth 27: both {both}, descent only {donly}, meeting only {monly}, neither {none}; certified {both+donly+monly}");
  Console.WriteLine($"C79 children (i = 8 mod 16): {c79Children}, certified {c79Cert}; sampled whole-cylinder element checks {sampled}, failures {sampleBad}");
  int unres=Enumerable.Range(0,16384).Count(i=>!certified[i]); int unresCoefFail=Enumerable.Range(0,16384).Count(i=>!certified[i]&&!coefOK[i]);
  Console.WriteLine($"unresolved {unres}; of those failing the coefficient condition at some step <=27: {unresCoefFail}; odd-count distribution of live unresolved: "+string.Join(",",Enumerable.Range(0,16384).Where(i=>!certified[i]&&coefOK[i]).GroupBy(i=>alphaOf[i]).OrderBy(g=>g.Key).Select(g=>$"a={g.Key}:{g.Count()}")));
  const int T=100; var G=new BigInteger[T+3,T+3];
  for(int d=T; d>=27; d--) for(int a=0;a<=T;a++){ bool valid=BigInteger.Pow(3,a)>=BigInteger.Pow(2,d); if(!valid){G[d,a]=0;continue;} G[d,a]= d==T?1:G[d+1,a]+G[d+1,a+1]; }
  BigInteger B100=0; for(int i=0;i<16384;i++) if(!certified[i]&&coefOK[i]) B100+=G[27,alphaOf[i]];
  var live=new BigInteger[102]; for(int i=0;i<16384;i++) if(!certified[i]&&coefOK[i]) live[alphaOf[i]]+=1; for(int d=28;d<=T;d++){ var nx=new BigInteger[102]; var th=BigInteger.Pow(2,d); for(int a=0;a<101;a++){ if(live[a].IsZero) continue; if(BigInteger.Pow(3,a)>=th) nx[a]+=live[a]; if(BigInteger.Pow(3,a+1)>=th) nx[a+1]+=live[a]; } live=nx; }
  BigInteger Bf=live.Aggregate(BigInteger.Zero,(x,y)=>x+y);
  Console.WriteLine($"B100 numerator: backward DP {B100}; forward DP {Bf}; equal {B100==Bf}; equals registered 253497165242089346403228: {B100==BigInteger.Parse("253497165242089346403228")}");
  BigInteger num=B100*sumE, den2=BigInteger.Pow(2,100)*U; var g2=Gcd(num,den2); BigInteger rn=num/g2, rd=den2/g2;
  Console.WriteLine($"Delta_100 = B100 * Delta_E = {rn}/{rd}; equals registered 5851130027474902205859774197/84210187829486307670101181021028352: {rn==BigInteger.Parse("5851130027474902205859774197") && rd==BigInteger.Parse("84210187829486307670101181021028352")}; decimal {(double)rn/(double)rd:E10}");
  var gF=Gcd(B100*covered, den2); Console.WriteLine($"finite-only (no early family) would be {B100*covered/gF}/{den2/gF}");
 }
}
