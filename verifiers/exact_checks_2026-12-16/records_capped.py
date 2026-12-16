from fractions import Fraction as F
from math import log2
def edge(state,b):
    w,i,j=state
    t=w+b
    start1=t.endswith('110111')
    start5=t.endswith('11101')
    a=start1 or (i and b=='1')
    k=0 if start5 else (j+1)%3 if j>=0 and b=='101'[j] else -1
    return (t[-5:],a,k),int(a)+(2 if start5 else int(k>=0)),int(t.endswith('010'))
from collections import Counter
from itertools import combinations
def T(x):return (3*x+1)//2 if x%2 else x//2
def lift(w):
    x=v=0; a=1
    for j,t in enumerate(w):
        if v%2!=int(t):x+=1<<j;v+=a
        v=T(v)
        if t=='1':a*=3
    return x+(1<<(2*len(w)))
def replay(x,n=None):
    xs=[];bits=[]
    while (n is None and x!=1) or (n is not None and len(xs)<n):
        xs.append(x);bits.append(str(x%2));x=T(x)
    xs.append(x)
    w=''.join(bits);N=w.count('1');m=N.bit_length()-1
    assert len(set(xs))==len(xs)
    st=('',False,-1);R=B=0;P=1;H=0;keys=Counter();cells=Counter();times=[]
    b=m*62//100;a=m*2//100
    D=[0];outputs=[0]
    for t,bit in enumerate(w,1):
        st,r,_=edge(st,bit);R+=r
        if bit=='1':P*=3
        D.append(P.bit_length()-1-t)
        outputs.append(R)
    J=D.copy()
    for j in range(len(w)-1,-1,-1):J[j]=min(J[j],J[j+1])
    B=-800*m*J[0]
    target=200*outputs[-1]-53*len(w)
    initial=B
    for t in range(1,len(w)+1):
        score=200*outputs[t]-53*t+800*m*(D[t]-J[t])
        score=min(score,target)
        if score<=B:continue
        assert score-B<=800*m+600
        B=score
        if t<m:continue
        times.append(t)
        for j in range(1,m+1):
            assert 3**w[t-j:t].count('1')>=2**(j-1)
        h=1
        while w[t-h:t].count('1')<b:h+=1
        assert h<=m and 2**(h-2)<=3**(b-1)
        H=max(H,h)
        keys[w[t-m:t]]+=1
        cells[xs[t]%(3**b*2**a)]+=1
    assert B==max(initial,target)
    print(target,initial,len(w),N,m,b,H,len(times),len(keys),len(cells),max(keys.values(),default=0))
replay(2**129-1,128)
for x in (27,603,837799,2**127-1):replay(x)
W='11101110111000'
U=[''.join('1' if i in k else '0' for i in range(10))+'00' for k in combinations(range(10),8)]
w=''.join('00'+u+W for u in U*3)
replay(lift(w),len(w))
w=''
for j in range(1,401):
    w+='1110'*3+'00'
    if 2**(len(w)+1)<3**(9*j):w+='0'
replay(lift(w),len(w))
# exact certificates for log and entropy inequalities
assert 3**1000<2**1585
assert 3**6309<2**10000
assert 10000**10000<2**9500*6309**6309*3691**3691
