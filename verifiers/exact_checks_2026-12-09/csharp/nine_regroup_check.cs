using System; using System.Numerics; using System.Text;
public static class Regroup {
  public static string Run(){
    int bad=0, ids=0; long tested=0;
    for(int N=5;N<=301;N+=2){
      BigInteger X=BigInteger.One<<N, Y=BigInteger.Pow(3,N);
      BigInteger[] w={-Y*Y, X*Y*Y, -X*X*Y, X*X*X*Y, -X*X*X*X};
      for(int S=1;S<32;S++){ int size=0; BigInteger sum=0; for(int i=0;i<5;i++) if((S>>i&1)==1){ size++; sum+=w[i]; }
        if(size<2) continue; tested++; BigInteger r=BigInteger.Abs(sum); if(r.IsZero){ bad++; continue; } while(r.IsEven) r/=2; while(r%3==0) r/=3; if(r<X-1) bad++; }
      // identities used for pairs and quadruples
      BigInteger all=w[0]+w[1]+w[2]+w[3]+w[4];
      if(all-w[4]!=(X-1)*Y*(Y+X*X)) ids++;
      if(all-w[0]!=X*(Y-X)*(Y+X*X)) ids++;
      if(all-w[2]!=(X-1)*Y*Y+X*X*X*(Y-X)) ids++;
      if(2*BigInteger.Abs(all-w[1])<X*X*X*Y) ids++;
      if(4*BigInteger.Abs(all-w[3])<X*Y*Y) ids++;
      if(!(all>0)) ids++;
    }
    return "odd N 5..301: subsets of size>=2 tested "+tested+", cofactor below 2^N-1: "+bad+", identity/bound failures "+ids;
  }
}
