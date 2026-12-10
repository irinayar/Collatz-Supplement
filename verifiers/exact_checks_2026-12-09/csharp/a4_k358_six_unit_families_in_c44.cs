// A4: the six unit families of the roster paragraph: validity, and containment in the retained C44 rows (same target word).
using System; using System.IO; using System.Linq; using System.Numerics; using System.Collections.Generic; using System.Text.Json;
class P {
 static BigInteger T(BigInteger x)=> x.IsEven? x/2 : (3*x+1)/2;
 static void Rep(string name, string got, string exp){ Console.WriteLine($"{(got==exp?"MATCH":"MISMATCH")}  {name}: got {got}  expected {exp}"); }
 static void Main(string[] args){
  var certs=JsonDocument.Parse(File.ReadAllText(args[0])).RootElement.GetProperty("certificates").EnumerateArray().Select(c=>(v:c.GetProperty("v").GetString(),d:c.GetProperty("d").GetInt32(),r:c.GetProperty("residue").GetInt64())).ToList();
  var rows=new (long n0,long N,long m0,long M,string w)[]{
   (63559,69984,59519,65536,"1111111010011100"),(125767,629856,104687,524288,"1111011111010011100"),(244999,629856,203935,524288,"1111101111010011100"),
   (517447,629856,430719,524288,"1111111011010011100"),(534439,629856,444863,524288,"1111110111010011100"),(576775,629856,480103,524288,"1110111111010011100")};
  int validAll=0, contained=0;
  foreach(var r in rows){
    bool ok=true; int b=r.w.Count(c=>c=='1');
    for(int t=0;t<300;t++){ BigInteger n=r.n0+r.N*(BigInteger)t, m=r.m0+r.M*(BigInteger)t, y=n; for(int i=0;i<5;i++){ if(!(y.IsEven==("11101"[i]=='0'))) ok=false; y=T(y);} BigInteger z=m; for(int i=0;i<r.w.Length;i++){ if((z.IsEven?0:1)!=(r.w[i]-'0')) ok=false; z=T(z);} if(y!=z||!(m>0&&m<n)) ok=false; }
    if(ok) validAll++;
    // t' of x=7+32t' : n = 7 + 32 t'
    long tp0=(r.n0-7)/32; bool intg=(r.n0-7)%32==0 && r.N%32==0; long q=r.N/32;
    // find a retained row with identical word and residue class (q = 3^d)
    var hit=certs.Where(c=>c.v==r.w && Math.Pow(3,c.d)==q && c.r==tp0%q).ToList();
    Console.WriteLine($"   n={r.n0}+{r.N}t: valid(t<300)={ok}, integral t'={intg}, odd/length {b}/{r.w.Length}; t' = {tp0%q} mod {q}; retained C44 rows with same word and class: {hit.Count}");
    if(hit.Count==1) contained++;
  }
  Rep("six unit families valid (T^5(n)=T^ell(m), legal words, 0<m<n, t<300)",validAll.ToString(),"6");
  Rep("six unit families each equal to exactly one retained C44 row with the same target word",contained.ToString(),"6");
 }
}
