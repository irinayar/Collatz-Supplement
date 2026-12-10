// R2 part 3: second, independent solver for the C85 category signature (elimination by Cramer's rule instead of nested search).
using System; using System.Collections.Generic; using System.Numerics; using System.Linq;
class P {
  static int T; static Dictionary<(int,int),BigInteger> memo=new();
  static BigInteger F(int d,int a){ if(d>=T) return 1; if(memo.TryGetValue((d,a),out var v)) return v; v=0; for(int b=0;b<2;b++){ int na=a+b; if(BigInteger.Pow(3,na)<(BigInteger.One<<(d+1))) continue; v+=F(d+1,na); } memo[(d,a)]=v; return v; }
  static BigInteger W(int t,int a){ if(T!=t){T=t;memo.Clear();} return F(27,a); }
  static void Main(){
    // children of 103 mod 8192 by odd count a (alive = no coefficient crossing in 27 steps and not inside the pure class C79 = 65639 mod 2^17); successes need the rule tests (recomputed here)
    var tot=new int[28]; var succ=new int[28]; int zero=0,zeroS=0;
    for(int i=0;i<16384;i++){ long r0=103+8192L*i,x=r0; int a=0; bool coef=true,desc=false,meet=false; long p3=1,p2=1; for(int j=1;j<=27;j++){ if((x&1)==1){x=(3*x+1)/2;a++;p3*=3;} else x/=2; p2*=2; long Lj=p3*(1L<<(27-j)); if(x<r0&&Lj<(1L<<27)) desc=true; if(x%3==2){ long mq=(2*x-1)/3; if(mq>0&&mq<r0&&2*Lj<3*(1L<<27)) meet=true; } if(p3<p2) coef=false; }
      bool pure=(r0&131071)==65639; bool s=desc||meet; if(coef&&!pure){ tot[a]++; if(s) succ[a]++; } else { zero++; if(s) zeroS++; } }
    int[] A=Enumerable.Range(0,28).Where(a=>tot[a]>0).ToArray(); Console.WriteLine($"alive odd counts: {string.Join(",",A)}; children {string.Join(",",A.Select(a=>tot[a]))}; zero-weight {zero} (successes {zeroS})");
    var u=A.Select(a=>W(32,a)).ToArray(); var v=A.Select(a=>W(100,a)).ToArray(); int m=A.Length; if(m!=6) throw new Exception("expected six positive categories");
    BigInteger U=BigInteger.Parse("6046089216")>>21; // 2883, from the two published theta_32 coefficients
    BigInteger V=2*(BigInteger.Parse("123535609611416127364426493")-BigInteger.Parse("123530673091948493683226661"));
    Console.WriteLine($"targets: U={U} (units 2^-32), V={V} (units 2^-100); u={string.Join(",",u)}");
    BigInteger det=u[0]*v[1]-u[1]*v[0]; Console.WriteLine($"2x2 determinant for the two least categories: {det}");
    int K=14402; long all=0,withCount=0,sols=0; var found=new List<string>();
    // free variables s_2..s_5 (odd counts 20..23); then s_0,s_1 by Cramer's rule
    int[] N=A.Select(a=>tot[a]).ToArray();
    for(int s2=0;s2<=Math.Min(N[2],(int)(U/u[2]));s2++) for(int s3=0;s3<=Math.Min(N[3],(int)(U/u[3]));s3++) for(int s4=0;s4<=Math.Min(N[4],(int)(U/u[4]));s4++) for(int s5=0;s5<=N[5];s5++){
      BigInteger R1=U-s2*u[2]-s3*u[3]-s4*u[4]-s5*u[5]; BigInteger R2=V-s2*v[2]-s3*v[3]-s4*v[4]-s5*v[5];
      // first only the depth-32 equation: count its integer solutions (s0,s1) by direct loop over s1
      for(int s1=0;s1<=N[1];s1++){ BigInteger rem=R1-s1*u[1]; if(rem<0) break; if(rem%u[0]!=0) continue; BigInteger s0=rem/u[0]; if(s0>N[0]) continue; all++; int cnt=(int)s0+s1+s2+s3+s4+s5; if(K-cnt>=0&&K-cnt<=zero) withCount++; }
      // both equations by Cramer
      BigInteger n0=R1*v[1]-R2*u[1], n1=u[0]*R2-v[0]*R1; if(n0%det!=0||n1%det!=0) continue; BigInteger t0=n0/det,t1=n1/det; if(t0<0||t1<0||t0>N[0]||t1>N[1]) continue; int c=(int)(t0+t1)+s2+s3+s4+s5; if(K-c<0||K-c>zero) continue; sols++; found.Add($"s={t0},{t1},{s2},{s3},{s4},{s5}; zero={K-c}"); }
    Console.WriteLine($"integer solutions of the depth-32 equation within the boxes: {all}; of those with count constraint 0<=14402-sum<=14235: {withCount}");
    Console.WriteLine($"solutions of both equations (Cramer elimination): {sols}"); foreach(var f in found) Console.WriteLine("  "+f);
  }
}
