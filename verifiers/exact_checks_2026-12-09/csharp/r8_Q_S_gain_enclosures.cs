// R8 part 4: Q by a ternary trie (independent of the array sieve), S = sum_{s>=5} 3^-e_s with a rigorous rational enclosure,
// exact rational enclosures of the marginal gains B*(Q-2S), and the check that the enclosure lies in the rounding interval of the registered double.
// Usage: r8p4 <finite_ledger_119.csv> <outdir>
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Numerics; using System.Text;
class P {
  static List<(int e,long z)> rules=new(); static int maxE=0; static long[] pw3=new long[20];
  // density of uncovered ternary classes, in units 3^-maxE
  static long Trie(long z,int k){
    bool cover=false,partial=false;
    foreach(var (e,rz) in rules){ if(e<=k){ if(z%pw3[e]==rz) { cover=true; break; } } else { if(rz%pw3[k]==z) partial=true; } }
    if(cover) return 0; if(!partial) return pw3[maxE-k];
    long s=0; for(int t=0;t<3;t++) s+=Trie(z+t*pw3[k],k+1); return s; }
  static string Dec(BigInteger n,BigInteger d,int digits){ bool neg=n.Sign<0; n=BigInteger.Abs(n); BigInteger q=n*BigInteger.Pow(10,digits)/d; string s=q.ToString().PadLeft(digits+1,'0'); return (neg?"-":"")+s.Substring(0,s.Length-digits)+"."+s.Substring(s.Length-digits); }
  static (BigInteger m,int e) Decompose(double v){ long bits=BitConverter.DoubleToInt64Bits(v); int ex=(int)((bits>>52)&0x7FF); long man=bits&0xFFFFFFFFFFFFFL; if(ex==0) ex++; else man|=1L<<52; return (man,ex-1075); }
  // numerator over 2^1200 of a positive double
  static BigInteger Scaled(double v){ var (m,e)=Decompose(v); return m<<(e+1200); }
  static void Main(string[] args){
    pw3[0]=1; for(int i=1;i<20;i++) pw3[i]=pw3[i-1]*3; string outDir=args[1]; var sb=new StringBuilder();
    void Out(string s){ Console.WriteLine(s); sb.AppendLine(s); }
    int comp=0,incomp=0,pureB=0,partialBin=0;
    foreach(var line in File.ReadAllLines(args[0]).Skip(1)){ var q=line.Split(','); if(q.Length<3) continue; var r=BigInteger.Parse(q[1]); var m=BigInteger.Parse(q[2]); int b=0,e=0; while(m.IsEven){ m/=2; b++; } while(m%3==0){ m/=3; e++; } if(!m.IsOne) throw new Exception("bad modulus");
      if(e==0){ pureB++; continue; } if(b>13){ partialBin++; continue; }
      bool compat=((r-103)%(BigInteger.One<<b)+(BigInteger.One<<b))%(BigInteger.One<<b)==0; if(!compat){ incomp++; continue; } comp++; maxE=Math.Max(maxE,e); rules.Add((e,(long)(r%pw3[e]))); }
    Out($"ledger rows with a ternary part: compatible with the parent {comp}, incompatible {incomp}; pure binary {pureB}; rows with binary precision above 13 bits {partialBin}; largest ternary exponent {maxE}");
    long unc=Trie(0,0); BigInteger Qn=unc, Qd=pw3[maxE]; var gq=BigInteger.GreatestCommonDivisor(Qn,Qd); Out($"Q (ternary trie) = {unc}/{pw3[maxE]} = {Qn/gq}/{Qd/gq}; equals 2519180/4782969: {Qn*4782969==2519180*Qd}");
    BigInteger Q_n=2519180, Q_d=4782969;
    // e_s
    int N=100; var es=new List<int>(); for(int s=5;s<=N+1;s++){ int r=2; while(!(BigInteger.Pow(3,r+s)>BigInteger.Pow(2,r+2*s+1))) r++; es.Add(r+s); }
    bool incr=true; for(int i=1;i<es.Count;i++) if(es[i]<=es[i-1]) incr=false; Out($"e_s for s=5..: {string.Join(",",es.Take(14))}...; e_101={es[es.Count-1]}; strictly increasing: {incr}");
    int EN=es[N-5], E1=es[N-4]; // e_N, e_{N+1}
    BigInteger SN=0; for(int s=5;s<=N;s++) SN+=BigInteger.Pow(3,E1-es[s-5]); // S_N = SN / 3^E1
    BigInteger Sd=BigInteger.Pow(3,E1); BigInteger Slo_n=SN, Slo_d=Sd; BigInteger Shi_n=2*SN+3, Shi_d=2*Sd; // S_hi = S_N + (3/2) 3^-E1
    Out($"S enclosure with N={N}: S_N <= S < S_N + (3/2)*3^-e_101, e_101={E1}; width {Dec(3,2*Sd,5)}...; S_N = {Dec(Slo_n,Slo_d,70)}");
    // Q-2S enclosure
    BigInteger Cl_n=Q_n*Slo_d-2*Slo_n*Q_d, Cl_d=Q_d*Slo_d; // Q-2S_lo  (upper end of Q-2S)
    BigInteger Ch_n=Q_n*Shi_d-2*Shi_n*Q_d, Ch_d=Q_d*Shi_d; // Q-2S_hi  (lower end)
    Out($"Q-2S in [{Dec(Ch_n,Ch_d,70)}, {Dec(Cl_n,Cl_d,70)}]");
    // exact structure of the printed value: use 2^-? check digits
    Out($"width of Q-2S enclosure: {Dec(Cl_n*Ch_d-Ch_n*Cl_d,Cl_d*Ch_d,5)} (decimal, ~1e-83)");
    // gains
    var items=new List<(string name,BigInteger B,int T,double reg)>{
      ("depth 28-32 prefixes, T=32",2369,32,2.9050528089624715e-7),
      ("depth 28-32 prefixes, T=100",BigInteger.Parse("4113840796750024140875"),100,1.7092152002972063e-9),
      ("depth 33-36 prefixes, T=36",47073,36,3.6077868002398274e-7),
      ("depth 33-36 prefixes, T=100",BigInteger.Parse("2956455797824362078264"),100,1.2283458301644289e-9),
      ("cumulative depth 28-36, T=36 (20938+47073=68011)",68011,36,double.NaN),
      ("cumulative depth 28-36, T=100",BigInteger.Parse("4113840796750024140875")+BigInteger.Parse("2956455797824362078264"),100,double.NaN),
      ("C85 correction delta (680 prefixes), T=32",2883,32,double.NaN),
      ("C85 correction delta (680 prefixes), T=36",31960,36,double.NaN)};
    foreach(var (name,B,T,reg) in items){
      BigInteger lon=B*Ch_n, lod=(BigInteger.One<<T)*Ch_d, hin=B*Cl_n, hid=(BigInteger.One<<T)*Cl_d; var g1=BigInteger.GreatestCommonDivisor(lon,lod); var g2=BigInteger.GreatestCommonDivisor(hin,hid);
      Out($"gain {name}: B={B}/2^{T}; Delta in [{Dec(lon,lod,40)}, {Dec(hin,hid,40)}]");
      if(!double.IsNaN(reg)){ double v=reg; double up=BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(v)+1), dn=BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(v)-1);
        BigInteger V=Scaled(v),U=Scaled(up),D=Scaled(dn); // rounding interval (mid(D,V), mid(V,U)); lo,hi=lon/lod,hin/hid
        bool loOK=2*lon*(BigInteger.One<<1200) > (V+D)*lod; bool hiOK=2*hin*(BigInteger.One<<1200) < (V+U)*hid;
        Out($"   registered {reg:R}: the whole enclosure lies in the rounding interval of this double: {loOK&&hiOK}; shortest round-trip of the enclosure ends: {(double.Parse(Dec(lon,lod,60),System.Globalization.CultureInfo.InvariantCulture)):R} and {(double.Parse(Dec(hin,hid,60),System.Globalization.CultureInfo.InvariantCulture)):R}"); }
      else Out($"   (not registered) lower end as double {(double.Parse(Dec(lon,lod,60),System.Globalization.CultureInfo.InvariantCulture)):R}");
    }
    // simple rational enclosures with 20-digit decimal bounds
    Out("Rational enclosures with denominator 10^40 (floor/ceil of the rigorous ends):");
    foreach(var (name,B,T,reg) in items){ BigInteger lon=B*Ch_n, lod=(BigInteger.One<<T)*Ch_d, hin=B*Cl_n, hid=(BigInteger.One<<T)*Cl_d; BigInteger ten=BigInteger.Pow(10,40); BigInteger lo=lon*ten/lod; BigInteger hi=(hin*ten+hid-1)/hid; Out($"  {name}: {lo}/10^40 <= Delta <= {hi}/10^40"); }
    // S as exact fraction S_N reduced (for the report)
    var gS=BigInteger.GreatestCommonDivisor(Slo_n,Slo_d); File.WriteAllText(Path.Combine(outDir,"S_N100_exact.txt"),$"S_100 = {Slo_n/gS}/{Slo_d/gS}\ne_s for s=5..101: {string.Join(",",es)}\n");
    File.WriteAllText(Path.Combine(outDir,"out_p4.txt"),sb.ToString());
  }
}
