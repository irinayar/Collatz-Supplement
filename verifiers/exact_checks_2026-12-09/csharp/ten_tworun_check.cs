using System; using System.Collections.Generic; using System.Numerics; using System.Text;
public static class TwoRun {
  static BigInteger Inv(BigInteger a, BigInteger mod){ BigInteger g=mod,x=0,x1=1,a1=((a%mod)+mod)%mod; while(a1!=0){ var q=g/a1; var t=g-q*a1; g=a1; a1=t; var t2=x-q*x1; x=x1; x1=t2; } return ((x%mod)+mod)%mod; }
  // word 1^A 0 1^t 0^f : least source class mod 2^(m+1) with last state even; find a member giving a normalized first hit
  public static string Row(int A,int f,int a,int t){
    var w=new List<int>(); for(int i=0;i<A;i++) w.Add(1); w.Add(0); for(int i=0;i<t;i++) w.Add(1); for(int i=0;i<f;i++) w.Add(0);
    int m=w.Count; BigInteger mod=BigInteger.Pow(2,m+1), s=0, p=1, inv3=Inv(3,mod); int jj=0; for(int d=0;d<m;d++) if(w[d]==1){ jj++; p=(p*inv3)%mod; s=(s+BigInteger.Pow(2,d)*p)%mod; }
    BigInteger r=(mod-s)%mod;
    for(int k=0;k<200;k++){ BigInteger z=r+mod*k; if(z<3) continue; var st=new List<BigInteger>{z}; BigInteger n=z; for(int i=0;i<m;i++){ n=n.IsEven? n/2:(3*n+1)/2; st.Add(n); }
      BigInteger q=n; if(q.IsOdd() || (q-1)%3!=0) continue; BigInteger x=(q-1)/3; if(!(x>z && x<=(3*z+1)/2 && !x.IsEven)) continue;
      bool ok=true; for(int i=1;i<=m;i++){ if(st[i]<x) ok=false; if(i<m && st[i]==q) ok=false; } if(!ok) continue;
      BigInteger u=st[A-a]; BigInteger pr=st[A-a-1]; BigInteger v=st[A+1]; BigInteger F=BigInteger.Min(u,v); int cnt=0; for(int i=A-a;i<m;i++) if(!st[i].IsEven && st[i]>=F) cnt++;
      return "A="+A+" f="+f+" a="+a+" t="+t+": z has "+z.ToString().Length+" digits, v2(u+1) ok "+((u+1)%BigInteger.Pow(2,a)==0 && (u+1)%BigInteger.Pow(2,a+1)!=0)+", preceding below F "+(pr<F)+", odd count "+cnt+", least k="+k+(k==0?"":"")+" z="+(z<1000000?z.ToString():"big"); }
    return "A="+A+" f="+f+": none found"; }
  static bool IsOdd(this BigInteger b){ return !b.IsEven; }
}
