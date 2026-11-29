#include <algorithm>
#include <cassert>
#include <cmath>
#include <cstdint>
#include <cstdio>
#include <vector>
using namespace std;
struct Child { int lo,hi; int e,f; };
int main(){
 const int64_t S=1000000000;
 for(int M=1,Q=3;M<=13;M++,Q*=3){
 int n=2*Q/3; vector<Child> ch(3*n); vector<double> h(n),g(n); vector<int64_t> H(n);
 auto idx=[](int x){return 2*(x/3)+(x%3-1);};
 auto res=[](int i){return 3*(i/2)+1+i%2;};
 for(int i=0;i<n;i++)for(int t=0;t<3;t++){
  int x=res(i)+t*Q; int count=0; Child c{};
  for(int e=1;e<=6;e++){int v=(1<<e)*x-1; if(v%3||v%9==0)continue; int y=(v/3)%Q; if(count++==0){c.e=e;c.lo=idx(y);}else{c.f=e;c.hi=idx(y);}}
  assert(count==2); ch[3*i+t]=c;
 }
 double lo=0,hi=9;int it=0;
 for(;it<2000&&hi-lo>2e-7;it++){
  lo=1e9;hi=-1e9;
  for(int i=0;i<n;i++){double s=0;for(int t=0;t<3;t++){auto c=ch[3*i+t];double a=c.e+h[c.lo],b=c.f+h[c.hi];s+=0.999*min(a,b)+0.001*max(a,b);}s/=3;lo=min(lo,s-h[i]);hi=max(hi,s-h[i]);g[i]=0.5*(h[i]+s);}
  double b=g[0];for(int i=0;i<n;i++)h[i]=g[i]-b;
 }
 for(int i=0;i<n;i++){assert(abs(h[i])<100000);H[i]=llround(h[i]*S);}
 int64_t worst=INT64_MIN,best=INT64_MAX;int arg=-1;
 for(int i=0;i<n;i++){int64_t s=0;for(int t=0;t<3;t++){auto c=ch[3*i+t];int64_t a=c.e*S+H[c.lo],b=c.f*S+H[c.hi];s+=999*min(a,b)+max(a,b);}int64_t d=s-3000*H[i];if(d>worst){worst=d;arg=res(i);}best=min(best,d);}
 printf("M=%d states=%d iterations=%d min=%lld max=%lld / %lld argmax=%d lambda=%.12f below_1.80086=%d\n",M,n,it,(long long)best,(long long)worst,(long long)(3000*S),arg,worst/(3000.0*S),worst<=5402580000000LL);fflush(stdout);
 }
}
