using System; using System.Numerics; using System.Text;
public static class Tg {
  static void Norm(long v,int p,out BigInteger num,out BigInteger den){ BigInteger a=BigInteger.Abs(v); num=0; den=1; for(int j=1;;j++){ BigInteger N=BigInteger.Pow(p,j*j); BigInteger r=a%N; BigInteger d=BigInteger.Min(r,N-r); if(d*den>num*N){ num=d; den=N; } if(2*a<N && a*den<=num*N) break; if(a==0) break; } var g=BigInteger.GreatestCommonDivisor(num,den); if(g>0){ num/=g; den/=g; } }
  static string Three(long t,string mode,int rd,out bool ok){ long z=223+128*t,x=283+162*t,y=850+486*t; long[] v = mode=="mix"? new long[]{z-223,x-445,y-1822} : new long[]{y-6,z-6,x-7}; int[] p={2,3,5}; var sb=new StringBuilder(); ok=true; for(int i=0;i<3;i++){ BigInteger n,d; Norm(v[i],p[i],out n,out d); sb.Append(" "+n+"/"+d); if(!(n*rd<d)) ok=false; } return "(z,x,y)=("+z+","+x+","+y+")"+sb; }
  public static string Run(){ var s=new StringBuilder(); bool ok;
    for(long t=1001;t<100000;t++){ var r=Three(t,"mix",5,out ok); if(ok){ s.AppendLine("mix first t>1000: "+t+" "+r); break; } }
    for(long t=0;t<100000;t++){ var r=Three(t,"fix",3,out ok); if(ok){ s.AppendLine("(6,6,7) r=1/3: "+t+" "+r); break; } }
    for(long t=0;t<100000;t++){ var r=Three(t,"fix",5,out ok); if(ok){ s.AppendLine("(6,6,7) r=1/5: "+t+" "+r); break; } }
    long n=452319; s.Append("traj "+n); for(int i=0;i<6;i++){ n=n%2==1?(3*n+1)/2:n/2; s.Append(","+n); } s.AppendLine();
    return s.ToString(); }
}
