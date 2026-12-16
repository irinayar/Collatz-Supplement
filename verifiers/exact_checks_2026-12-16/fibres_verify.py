from itertools import combinations
from fractions import Fraction as F
from collections import Counter,defaultdict
def residue(w):
    M=3**w.count('1')
    v=0; inv=pow(2,-1,M)
    for x in w:v=(3*v+1 if x=='1' else v)*inv%M
    return v
def past(b,l):
    return {residue(''.join('1' if j in ones else '0' for j in range(l)))
            for ones in combinations(range(l),b)}
assert 27**41 < 4**41 * 3**72
for b in (2,4,6,8,10,12):
    l=3*b//2
    C=past(b,l)
    print(b,l,len(C),3**b)
def T(x):return (3*x+1)//2 if x%2 else x//2
def lift(w):
    x=v=0; a=1
    for j,t in enumerate(w):
        if v%2!=int(t):x+=1<<j;v+=a
        v=T(v)
        if t=='1':a*=3
    return x+(1<<(2*len(w)))
W='11101110111000'
# prefixes end in two zeros so each packet gives exactly eight units
U=[''.join('1' if i in k else '0' for i in range(10))+'00' for k in combinations(range(10),8)]
w=''.join('00'+u+W for u in U*3)
x=lift(w); states=[x]
for bit in w:
    assert x%2==int(bit)
    x=T(x);states.append(x)
assert len(set(states))==len(states)
by=defaultdict(list)
for i in range(14,len(w),28):
    x,y=states[i],states[i+14]
    assert i%14==0 and w[i:i+14]==W
    units=0
    for j in range(i,i+14):
        c=1 if w[j-3:j]=='110' and states[j]%8==7 else 5 if w[j-1]=='1' and states[j]%16==11 else 0
        if c:
            v=states[j]+c
            units+=(v&-v).bit_length()-3
    assert units==8
    assert x%6561==residue(w[i-12:i])
    by[x%6561].append((x,y,i))
for group in by.values():
    for (x,y,i),(xx,yy,j) in zip(group,group[1:]):
        k,rem=divmod(xx-x,2**14*3**8)
        assert not rem and yy-y==3**17*k
        A=w[i:j].count('1')
        assert (2**(j-i)>3**A or xx>x)
print('length, marked copies, cells, same-cell returns',len(w),len(U)*3,len(by),sum(len(v)-1 for v in by.values()))
# exact minimum relative separation from a power of two
for D in [16,64,256,1024,4096]:
    f,d,a=min((abs(F(3**a,2**d)-1),d,a) for a in range(1,D+1)
        for d in [(3**a).bit_length()-1,(3**a).bit_length(),D] if a<=d<=D)
    print('spacing',D,d,a,float(f))
