# My own Python program, written separately rather than ported: exact checks for Phase 135.
import math, random, json
from fractions import Fraction as Fr
res={}; ok=lambda name,c: res.__setitem__(name,'PASS' if c else 'FAIL')
def nu2(x): return (x&-x).bit_length()-1
# 1. identity 3^(L+1)V - 2^D = 2^S + sum 3^j 2^(b_j) when S=L+2i-3 (B=3), any positive gaps
good=True
for _ in range(3000):
    L=random.randint(4,12); i=random.randint(1,6)
    S=L+2*i-3
    # random composition of S into L positive parts
    if S<L: continue
    cuts=sorted(random.sample(range(1,S),L-1)); t=[b-a for a,b in zip([0]+cuts,cuts+[S])]
    v=Fr(4**i+2,3*4**i); Sj=[0]
    for x in t: v=(2**x*v+1)/3; Sj.append(Sj[-1]+x)
    D=L-2
    lhs=3**(L+1)*v-2**D; rhs=2**S+sum(3**j*2**(S-Sj[j]) for j in range(1,L+1))
    good&= lhs==rhs
ok('identity',good)
# 2. exact full-integer deletion for J<=2500 (no modular arithmetic)
def exact(J):
    X=14*3**(J+1)-1; ds=[]
    for r in range(J):
        d=nu2(X); X-=(1<<d)*3**(J-r); ds.append(d)
        if X<0: return None,ds
    return X,ds
fin=[]
for J in range(1,2501):
    X,ds=exact(J)
    if X is not None: fin.append((J,X))
res['exact_finals_J<=2500']=fin
ok('exact_ten',[J for J,_ in fin]==[1,2,3,4,5,7,8,9,16,17] and [X for _,X in fin]==[122,320,896,2048,9344,75776,192512,131072,234881024,4261412864])
live=[(J,nu2(X)) for J,X in fin if X&(X-1)==0 and nu2(X)%2==1]
ok('live_4_9',live==[(4,11),(9,17)])
# 3. decode prefixes, check v_J = 14 and losses
pref={}
for J,R in live:
    X,ds=exact(J); assert X==2**R and ds[0]==0 and all(a<b for a,b in zip(ds,ds[1:])) and ds[-1]<R
    i=(R+1)//2
    S=[0]+[R-ds[J-j] for j in range(1,J+1)]
    t=[S[j]-S[j-1] for j in range(1,J+1)]
    v=Fr(4**i+2,3*4**i)
    for x in t: v=(2**x*v+1)/3
    pref[J]={'R':R,'i':i,'t':t,'vJ':str(v),'loss':J-2}
ok('prefix4',pref[4]['t']==[3,3,2,3] and pref[4]['i']==6 and pref[4]['vJ']=='14')
ok('prefix9',pref[9]['t']==[1,1,4,3,1,1,3,2,1] and pref[9]['i']==9 and pref[9]['vJ']=='14')
res['prefixes']=pref
# 4. suffix trees from 14 with loss budget J-2
def tree(J):
    nodes=0; ends=[]
    st=[(14,J-2,())]
    while st:
        x,b,w=st.pop(); nodes+=1
        if b==0: ends.append((''.join(map(str,w)),x,x%9))
        for t in range(1,b+2):
            z=2**t*x+1
            if z%3==0: st.append((z//3,b-(t-1),w+(t,)))
    return nodes,sorted(ends)
n4,e4=tree(4); n9,e9=tree(9)
res['tree4']=(n4,e4); res['tree9']=(n9,e9)
ok('tree_nodes',(n4,n9)==(4,31))
ok('tree4_noends',e4==[])
exp9={('21324',251),('213412',167),('2153',371),('217',555),('27',811),('271',541),('2711',361),('27111',241),('271111',161),('8',1195),('81',797)}
ok('tree9_ends',set((w,x) for w,x,_ in e9)==exp9)
seeds=[(w,x) for w,x,m in e9 if m==6]
ok('only555',seeds==[('217',555)])
ok('no_seed',[s for s in seeds if s[0].endswith('1')]==[])
# 5. no return: from 14 every positive gap with integral odd y has auxiliary successor 7, y != 5
nr=True
for t in range(1,200):
    if (14*2**t+1)%3: continue
    y=(14*2**t+1)//3; a=nu2(3*y-1)
    nr&= y%2==1 and (3*y-1)>>a==7 and a==t+1 and y!=5 and t%2==0
ok('noreturn_t<200',nr)
# auxiliary cycle 5 ->(1) 7 ->(2) 5
ok('cycle',(3*5-1)//2==7 and nu2(3*5-1)==1 and (3*7-1)//4==5 and nu2(3*7-1)==2)
# 6. constants of the counting theorem
al=math.log(2,3); lam=al/(1-al); h=-al*math.log2(al)-(1-al)*math.log2(1-al)
res['alpha,lambda,h']=(al,lam,h)
ok('h',abs(h-0.949956)<1e-6 and lam>1)
# (1+lam)^n lam^(-alpha n) = 2^(nh)
ok('weight_identity',all(abs(n*math.log2(1+lam)-al*n*math.log2(lam)-n*h)<1e-9 for n in range(1,60)))
# order of 3 mod 2^n is 2^(n-2), n>=3
ok('order3',all(pow(3,2**(n-2),2**n)==1 and pow(3,2**(n-3),2**n)!=1 for n in range(3,40)))
bounds=[]
for e in [10,15,20,23,30,40]:
    N=2**e; n=2+math.ceil(math.log2(N)); b=n-1+lam**math.log(42,3)*2**(n*h)
    bounds.append((e,n,b,b/N))
res['bounds']=bounds
# brute-force test of the counting statement on small intervals: positions J<=2^12 satisfying the
# equation (without the parity/odd-R requirement) are those with a positive final power of 2 at all
allpow=[(J,nu2(X)) for J,X in fin if X&(X-1)==0]
res['all_power_finals']=allpow
json.dump(res,open('check135_output.json','w'),indent=1,default=str)
for k,v in res.items():
    if v in('PASS','FAIL'): print(k,v)
print('bounds',[(e,n,round(b,1),'%.3g'%q) for e,n,b,q in bounds]); print('alpha,lambda,h',res['alpha,lambda,h']); print('powers',allpow)
