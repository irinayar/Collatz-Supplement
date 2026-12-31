# My own check of Codex Phase 136, written separately rather than ported (the source JS was read, not run).
import json, math, random, time, itertools
from math import comb, log, log2, floor
def v2(x): return (x & -x).bit_length()-1
out={}; t0=time.time()
al=log(2)/log(3)
def kof(J):  # floor((1-alpha)J) exactly: largest k with 3^k 2^J <= 3^J
    k=0
    while 3**(k+1)*2**J<=3**J: k+=1
    return k
# 1. exact reconstruction (Section 4) and the Theorem 1 test vs the direct power test
def reconstruct(J):
    A=14; d=[]
    for r in range(J):
        Y=3**(J+1-r)*A-1
        if Y<=0: return ('reject',r,None)
        d.append(v2(Y)); A=3*A-2**d[-1]
    Z=3*A-1
    if Z<=0: return ('reject',J,None)
    return ('ok',d,Z)
def thm1(J,d,Z):
    R=v2(Z); k=kof(J)
    gates = R>=J+5 and R%2==1 and (J==0 or R>d[-1])
    # gaps in original inverse order: t_a = g_{J-a+1}; d_r = sum_{a<=r} g_a, d_0=0 ... here d list = d_0..d_{J-1}
    dd=d+[R]; g=[dd[r]-dd[r-1] for r in range(1,J+1)]   # g_1..g_J  (g_r = d_r - d_{r-1})
    t=g[::-1]; S=list(itertools.accumulate(t)); m=3**(k+1)
    # 1 + 2^R (1 + sum_{a=1}^k 3^a 2^{-S_a}) == 0 mod 3^{k+1}
    val=(1+pow(2,R,m)*(1+sum(pow(3,a,m)*pow(2,-S[a-1],m) for a in range(1,k+1))))%m
    return dict(R=R,k=k,gates=gates,congr=(val==0),power=(Z==2**R),
                pass_=gates and val==0, positive_g=all(x>0 for x in g), d0zero=(d[0]==0 if d else None))
tab=[]
for J in [1,2,3,4,5,7,8,9,16,17]:
    st,d,Z=reconstruct(J)
    assert st=='ok',J
    r=thm1(J,d,Z); assert r['pass_']==(r['gates'] and r['power']), (J,r)
    tab.append([J,r['R'],r['k'],r['pass_'],r['power'],r['gates']])
out['phase135_positions']=tab
# all J<=3000 that survive reconstruction with positive Z: Theorem 1 equivalence where gates hold
surv=[]
for J in range(1,3001):
    st,d,Z=reconstruct(J)
    if st=='ok':
        r=thm1(J,d,Z); surv.append([J,r['R'],r['k'],r['gates'],r['congr'],r['power']])
        if r['gates']: assert r['congr']==r['power'],(J,r)
out['survivors_J_le_3000']=surv
# 2. the reduction identity E == -(1+2^R(1+sum_{a<=k}3^a 2^{-S_a})) mod 3^{k+1} on random trial words
bad=0
for trial in range(3000):
    J=random.randint(1,300); t=[random.choice([1,1,1,2,2,3,4,5]) for _ in range(J)]
    R=sum(t); g=t[::-1]; dd=[0]+list(itertools.accumulate(g))   # d_0..d_J, d_J=R
    E=42*3**J-1-2**R-sum(3**(J-r)*2**dd[r] for r in range(J))
    A=14
    for r in range(J): A=3*A-2**dd[r]
    assert E==3*A-1-2**R
    k=kof(J); m=3**(k+1); S=list(itertools.accumulate(t))
    rhs=-(1+pow(2,R,m)*(1+sum(pow(3,a,m)*pow(2,-S[a-1],m) for a in range(1,k+1))))%m
    if E%m!=rhs: bad+=1
    # cofactor bound used in the proof: when R>=J+5 and Z>0, Z/2^R < 2*3^(k+1)
    Z=3*A-1
    if R>=J+5 and Z>0: assert Z<2**R*2*3**(k+1)
out['identity_random_trials']=3000; out['identity_bad']=bad
# size condition v_a <= (2^{u+1}+1)/3: exhaustive over i<=4 and gap words of length <=8 with gaps <=4 (rational v)
from fractions import Fraction as Fr
cnt=0
for i in range(1,5):
    v0=Fr(4**i+2,3*4**i)
    for J in range(0,7):
        for t in itertools.product(range(1,5),repeat=J):
            v=v0;u=0
            for x in t: v=(2**x*v+1)/3; u+=x-1
            assert v<=Fr(2**(u+1)+1,3); cnt+=1
out['size_lemma_words']=cnt
# 3. the construction of Sections 6-7 (from the text)
def construct(n,M):
    a=0
    while 3**a<9*n*2**a: a+=1          # least a with (3/2)^a >= 9n
    B=n-a; q=0
    while 3**q<2**B: q+=1               # q = ceil(alpha B)
    pos=[0]+list(range(3,a))+[a+j for j in range(B) if -(-(j+1)*q//B)>-(-j*q//B)]
    assert len(pos)-len([0]+list(range(3,a)))==q
    U=2**n; inv3=pow(3,-1,U)
    f=(42-sum(pow(inv3,r,U)*2**dd for r,dd in enumerate(pos)))%U
    assert f%8==1
    N=2**(n-2); J=next(j for j in range(N,2*N) if f*pow(3,j,U)%U==1)
    b=floor(log(J,3))-3
    while 3**(b+3)>J: b-=1
    while 3**(b+4)<=J: b+=1
    T=J//2
    g=[]; A=14; R=0
    def gap(t):
        nonlocal A,R
        A=3*A-2**R; R+=t; g.append(t); assert A>0
    for dd in pos[1:]+[n]: gap(dd-R)
    assert A>=10*2**R                   # z_s > 10
    t=1
    while 3*A-2**R>=4*2**(R+t): t+=1
    gap(t)
    for _ in range(T):
        assert 2*2**R<=A<4*2**R
        gap(1 if 3*A-2**R<8*2**R else 2)
    for _ in range(8): gap(1)
    r=len(g); K=M*M
    while (R+J-r+K+1)%(2*3**(b-1)): K+=1
    spare=J-(r+2*K)
    assert spare>=b
    cut=R
    for _ in range(K): gap(1); gap(2)
    while len(g)<J: gap(1)
    E=3*A-1-2**R
    coeff=3**(J-r-1)*2**(cut+1)
    per=1
    while (8**per-9**per)%M: per+=1
    sw=0
    while (E-sw*coeff)%M: sw+=1
    for h in range(sw):
        i=r+2*h*per; assert i+1<r+2*K and g[i]==1 and g[i+1]==2
        g[i],g[i+1]=2,1
    # recompute E from the expanded sum, independently of A
    dd=[0]+list(itertools.accumulate(g)); R2=dd[-1]
    E2=42*3**J-1-2**R2-sum(3**(J-rr)*2**dd[rr] for rr in range(J))
    ok=dict(len=len(g)==J, R_odd=R2%2==1, R_big=R2>=J+5, Epos=E2>0,
            mod=E2%(2**n*3**b*M)==0, size=E2*12**T<14*3**(J+1)*11**T,
            last_b_unit=all(x==1 for x in g[-b:]))
    assert all(ok.values()),ok
    # exact reconstruction of this J
    st,rej,_z=reconstruct(J)
    if n==14: json.dump(dict(g=g,r=r,K=K,T=T,s=len(pos)),open('word_n14.json','w'))
    return dict(n=n,M=M,a=a,B=B,q=q,J=J,b=b,R=R2,K=K,switches=sw,bits=E2.bit_length(),spare=spare,
                period=per,first_reject=rej if st=='reject' else None, recon=st)
ex=[]
for n,M in [(14,5),(15,7),(16,11)]:
    st=construct(n,M); ex.append(st)
out['examples']=ex
# 4. low-support census for small n: distinct supports -> distinct J (injectivity) and counts vs 2^{nh}
h=-al*log2(al)-(1-al)*log2(1-al); lam=al/(1-al); out['h']=h
cen=[]
for n in range(12,23):
    a=0
    while 3**a<9*n*2**a: a+=1
    B=n-a; q=0
    while 3**q<2**B: q+=1
    if B<1: continue
    U=2**n; inv3=pow(3,-1,U); N=2**(n-2); Js=set(); good=0
    lg={}; x=1
    for j in range(2**(n-2)): lg.setdefault(pow(inv3,j,U),j)
    for S in itertools.combinations(range(B),q):
        c=0; okp=True
        for j in range(B):
            if j in S: c+=1
            if c*B<(j+1)*q: okp=False;break
        if not okp: continue
        good+=1
        pos=[0]+list(range(3,a))+[a+j for j in S]
        f=(42-sum(pow(inv3,r,U)*2**dd for r,dd in enumerate(pos)))%U
        j0=lg[f]; J=j0+N*((N-j0+N-1)//N) if j0<N else j0
        J=N+(j0-N)%N
        Js.add(J)
    cen.append(dict(n=n,a=a,B=B,q=q,good=good,distinctJ=len(Js),lower=comb(B,q)/B,upper=lam**(log(42,3))*2**(n*h)))
    assert len(Js)==good and good>=comb(B,q)/B
out['census']=cen
out['time']=round(time.time()-t0,1)
print(json.dumps(out,default=str)[:3000])
json.dump(out,open('check136_output.json','w'),indent=1,default=str)
