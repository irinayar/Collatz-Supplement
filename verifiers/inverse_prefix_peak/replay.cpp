#include <array>
#include <cstdint>
#include <cassert>
#include <iostream>

#include <limits>
using U=unsigned __int128;
using N=std::uint64_t;
std::array<U, 59> p3;
// Compare 2^j/3^a with 2^k/3^b, with |j-k|<=116, |a-b|<=58.
int cmp(int j,int a,int k,int b) {
 int x=j-k,y=a-b;
 if(x<0 && y<0) return -cmp(k,b,j,a);
 if(x<0) return -1;
 if(y<0) return 1;
 assert(x<=116&&y<=58);
 U u=U(1)<<x,v=p3[y];
 return u>v?1:u<v?-1:0;
}
struct Peak {int j=0,a=0;N s=0;};
int main(){
 p3[0]=1;for(int i=1;i<=58;i++)p3[i]=3*p3[i-1];
 constexpr int Nmax=58;
 N limit=(U(1)<<(2*Nmax-1))/p3[Nmax-1]; // floor C_58
 assert(limit==26456840);
 std::array<Peak,59> best;
 for(int a=1;a<=Nmax;a++) best[a]={2*a-1,a-1,1};
 N eligible=0,improve=0;
 for(N s=3;s<=limit;s+=2){
  N x=s;int j=0,a=0,jbest=0,abest=0;
  while(x!=1 && j<2*Nmax && a<=Nmax){
   if(x&1){assert(x<=(std::numeric_limits<N>::max()-1)/3);x=(3*x+1)/2;++a;}else x/=2;
   ++j;
   if(a>Nmax)break;
   // largest forward coefficient = 3^a/2^j; compare its reciprocal with current best.
   if(cmp(j,a,jbest,abest)<0){jbest=j;abest=a;}
  }
  if(x!=1||a>Nmax||j>2*a)continue;
  ++eligible;
  Peak p{j-jbest,a-abest,s};
  if(cmp(p.j,p.a,2*a-1,a-1)<0)++improve;
  if(cmp(p.j,p.a,best[a].j,best[a].a)<0)best[a]=p;
 }
 std::cout<<"limit="<<limit<<" scanned="<<(limit-1)/2<<" eligible="<<eligible<<" strict_improvers="<<improve<<"\n";
 std::cout<<"N,j,a,witness,precycles\n";
 for(int n=1;n<=Nmax;n++){
  Peak p{2*n-1,n-1,1};int cycles=n;
  for(int a=1;a<=n;a++){
   Peak q=best[a];q.j+=2*(n-a);q.a+=n-a;
   if(cmp(q.j,q.a,p.j,p.a)<0){p=q;cycles=n-a;}
  }
  std::cout<<n<<","<<p.j<<","<<p.a<<","<<p.s<<","<<cycles<<"\n";
 }
}
