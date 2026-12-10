// k7_k784_source_certificate_check.cs  (Claude, writer, 2026-12-08)
// Exact replay of the archived source z: odd-map valuations, shift-1 precision h=nu2(x+1), the (2,1) connector,
// its defect E, the resonance and recharge, and the connector-only time certificate.
using System; using System.Numerics;
class P {
  static int V2(BigInteger a){ int k=0; while(a.IsEven){ a/=2; k++; } return k; }
  static void Main(){
    BigInteger z=BigInteger.Parse("2392312122059207482527");
    BigInteger x=z; var xs=new BigInteger[11]; var a=new int[10]; xs[0]=x;
    for(int i=0;i<10;i++){ BigInteger y=3*x+1; a[i]=V2(y); x=y>>a[i]; xs[i+1]=x; }
    Console.Write("valuations:"); foreach(var v in a) Console.Write(" "+v); Console.WriteLine();
    for(int i=0;i<=10;i++) Console.WriteLine("x"+i+" = "+xs[i]+"  h=nu2(x+1)="+V2(xs[i]+1)+"  x mod 16="+(int)(xs[i]%16)+"  x mod 128="+(int)(xs[i]%128));
    Console.WriteLine("3z+1 = "+(3*z+1)+"  (claimed target q=7176936366177622447588)");
    // shift-1 episode law: x_{i+1}+1 = 3(x_i+1)/2 when a_i=1
    for(int i=0;i<10;i++) if(a[i]==1) Console.WriteLine(" step "+i+": x+1 law "+((xs[i+1]+1)*2==3*(xs[i]+1)));
    // connector (2,1) from x4: F(x)=(9x+7)/8
    BigInteger x4=xs[4]; Console.WriteLine("F(x4)=(9x4+7)/8 == x6 : "+((9*x4+7)%8==0 && (9*x4+7)/8==xs[6]));
    int E = 1*1*7 + 8*1*1 - 9*1*1; Console.WriteLine("E = "+E+", nu2(E)="+V2(E)+", H=nu2(x4+1)="+V2(x4+1)+", 9x4+15 mod 128="+(int)((9*x4+15)%128)+", nu2(9x4+15)="+V2(9*x4+15)+", new precision="+(V2(9*x4+15)-3)+", identity 8(x6+1)=9(x4+1)+E: "+(8*(xs[6]+1)==9*(x4+1)+E));
    // legality of (2,1): nu2(3x+1)=2 and nu2(3y+1)=1  <=>  x = 9 mod 16 ; check over residues
    string cls=""; for(int r=1;r<64;r+=2){ BigInteger y=3*r+1; int v1=V2(y); BigInteger w=y>>v1; int v2=V2(3*w+1); if(v1==2 && v2==1) cls+=r+" "; }
    Console.WriteLine("odd r<64 with valuations (2,1): "+cls);
    // certificate: P = episode odd steps, Q = connector odd steps, h0, q0, lambda=1/2, residual = r - lambda d
    int h0=V2(z+1), P_=6, Q=2, q0=1; double lam=0.5; int rech=V2(xs[6]+1)-V2(x4+1); double res=rech-lam*2;
    Console.WriteLine("h0="+h0+" recharge="+rech+" residual="+res+" bound P<= "+(h0-q0+lam*Q+res)+"  ; h at x8="+V2(xs[8]+1));
  }
}
