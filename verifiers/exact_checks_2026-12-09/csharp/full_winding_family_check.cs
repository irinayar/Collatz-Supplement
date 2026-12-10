// exact check: word W_m = (1^7 0^5)^m 1^7 0^4 : periodic rational orbit, values > 1, every peak right and every valley left of the centre
using System; using System.Numerics; using System.Collections.Generic; using System.Linq;
class P{ static void Main(){ bool all=true;
 for(int m=8;m<=40;m++){ var w=new List<bool>(); for(int j=0;j<=m;j++){ for(int i=0;i<7;i++) w.Add(true); for(int i=0;i<(j<m?5:4);i++) w.Add(false); }
  int L=w.Count, A=7*(m+1); BigInteger U=0, p2=1; for(int i=0;i<L;i++){ if(w[i]) U=3*U+p2; p2*=2; }
  BigInteger D=p2-BigInteger.Pow(3,A); var X=new BigInteger[L+1]; X[0]=U; // values X/D
  for(int i=0;i<L;i++){ BigInteger n= w[i]?3*X[i]+D:X[i]; if(!n.IsEven) throw new Exception("div"); if(w[i]==X[i].IsEven) throw new Exception("parity"); X[i+1]=n/2; }
  bool ok= D>0 && X[L]==X[0] && X.All(v=>v>D) && X.Take(L).Distinct().Count()==L;
  BigInteger S=X.Min()+X.Max(); int pr=0,vl=0;
  for(int i=0;i<L;i++){ bool next=w[(i+1)%L]; if(w[i]&&!next){ if(X[i]+X[i+1]>S) pr++; } if(!w[i]&&next){ if(3*X[i]<2*S) vl++; } }
  ok&= pr==m+1 && vl==m+1; all&=ok; if(m<10||m==40) Console.WriteLine($"m={m} L={L} A={A} peaks right {pr}, valleys left {vl}, min value {(double)X.Min()/(double)D:F4}, ok {ok}"); }
 Console.WriteLine($"all m=8..40: {all}"); } }
