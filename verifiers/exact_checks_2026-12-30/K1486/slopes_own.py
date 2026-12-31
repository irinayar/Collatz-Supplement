import collections
from fractions import Fraction
def T(n): return n//2 if n%2==0 else (3*n+1)//2
cls=[tuple(map(int,x.split('/'))) for x in open('classes551.txt').read().strip().split(',')]
mins=[];W=collections.Counter();bad=0;intx=0
for r,K in cls:
    n=r;o=0;c=0;best=None
    for j in range(1,K+1):
        if n%2: c=3*c+2**(j-1); o+=1
        n=T(n)
        s=Fraction(3**o,2**j)
        best=s if best is None or s<best else best
    if best<=1: bad+=1
    mins.append((best,r,K))
    num=2**K+c; w=0
    while num%3==0: num//=3; w+=1
    W[w]+=1
    if w>=o: intx+=1
    # pullback point check: x_r = -(2^K+c)/3^o in Z_2; check x_r = r mod 2^K
    inv=pow(3**o,-1,2**K); assert (-(2**K+c)*inv-r)%2**K==0
mins.sort()
print('classes',len(cls),'with some slope<=1:',bad,'integral x_r:',intx)
print('smallest min slope',mins[0][0],'=',float(mins[0][0]),'at',[(r,K) for s,r,K in mins if s==mins[0][0]][:5],'count',sum(1 for s,_,_ in mins if s==mins[0][0]))
print('w distribution',sorted(W.items()))
