// K335: starts x=47+64r, r<=3000; first coefficient crossing 3^b<2^j; descent there; C08 suffix inside the word
using System; using System.Collections.Generic; using System.Numerics;
class P { static void Main(){
 int late=0, lateDesc=0, all=0, noDesc=0; var res=new int[6];
 for(int r=0;r<=3000;r++){ BigInteger x=47+64*r, y=x; var st=new List<BigInteger>{x}; var w=new List<int>(); int b=0,j=0; BigInteger p3=1,p2=1;
  while(true){ int o=y.IsEven?0:1; w.Add(o); y=o==1?(3*y+1)/2:y/2; st.Add(y); j++; b+=o; p2*=2; if(o==1)p3*=3; if(p3<p2) break; if(j>5000) break; }
  all++; if(!(y<x)){ noDesc++; continue; } if(j<=28) continue; late++;
  // C08 suffix inside the word: at position i the letters are 1^k 0 0 (k>=1) lying within the word
  bool s1=false,s2=false,s3=false;
  for(int i=0;i<j;i++){ if(w[i]!=1) continue; int k=0; while(i+k<j&&w[i+k]==1) k++; if(i+k+1>=j) continue; if(!(w[i+k]==0&&w[i+k+1]==0)) continue;
     BigInteger m=(st[i]-1)/2; if(m<x) s1=true; if(m<x-2) s2=true; if(m<st[i]) s3=true; }
  if(!s1) res[0]++; if(!s2) res[1]++; if(!s3) res[2]++;
  if(x==8943) Console.WriteLine($"x=8943: j={j} odd={b} T^j={y} word={string.Join("",w)}");
 }
 Console.WriteLine($"starts={all} without descent at crossing={noDesc}; crossing after depth 28 with descent={late}");
 Console.WriteLine($"of these, no C08 suffix with partner<x: {res[0]}; partner<x-2: {res[1]}; any partner below the state: {res[2]}");
 BigInteger C=4841*BigInteger.Pow(2,31)-8943*BigInteger.Pow(3,19); Console.WriteLine($"C={C}; 2^31-3^19={BigInteger.Pow(2,31)-BigInteger.Pow(3,19)}");
 BigInteger M=2075*BigInteger.Pow(2,60), P=BigInteger.Parse("4696546738176"); var s=(M-8941)/P+1; Console.WriteLine($"first s above M: {s}");
}}
