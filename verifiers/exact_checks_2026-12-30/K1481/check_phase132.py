# Own check of Codex Phase 132 (written separately; the source JavaScript is not run or ported).
import random
from fractions import Fraction as F
res=[]
def rec(name,ok,info=''):
    res.append(ok); print(('PASS ' if ok else 'FAIL ')+name+(' | '+info if info else ''))
ROWS=[(178,3,22,"2121212123"),(466,2,14,"325121112"),(898,1,18,"143231121112"),(1618,2,23,"121322224121112"),
(2050,1,13,"12"),(2482,3,19,"13"),(2770,2,23,"351112111112"),(3058,4,14,"13"),(3202,1,12,"2"),(3922,2,14,"12"),
(4210,7,22,"144211212121112"),(4354,1,10,"12"),(4786,3,20,"2"),(5074,2,34,"12511213212112112"),(5506,1,22,"2"),
(6226,2,64,"6323621212111111131222211121131121213"),(6514,5,17,"112"),(6658,1,16,"112"),(7090,3,12,"2"),(7378,2,11,"12"),
(7666,4,36,"24241321112131112121112"),(7810,1,16,"2"),(8530,2,17,"221112"),(8818,6,46,"16321115111121132124211112"),
(8962,1,13,"2"),(9394,3,20,"413211112"),(9682,2,63,"2424212341212111112124411112222212"),(10834,2,18,"1211123"),
(11266,1,20,"122261121112"),(11698,3,35,"41212215112212"),(11986,2,22,"532111113"),
(12274,4,87,"22322223161222211222111211132211141113121121113112")]
W97="12526113141411211331111211162311113212121131121111111112111212"
def v2(n):
    k=0
    while n%2==0: n//=2; k+=1
    return k
# --- 1. forward recurrence (exact rationals) and the identity M = 2^S + sum 3^j 2^{b_j}
def vlist(i,t):
    v=[F(4**i+2,3*4**i)]
    for x in t: v.append((2**x*v[-1]+1)/3)
    return v
ok=True
random.seed(132)
for _ in range(3000):
    L=random.randint(2,40); t=[random.randint(1,5) for _ in range(L)]
    S=sum(t); twoi=S-L+3
    if twoi<2 or twoi%2: continue
    i=twoi//2; vL=vlist(i,t)[-1]
    b=[S-sum(t[:j]) for j in range(1,L+1)]
    if 3**(L+1)*vL-2**(L-2)!=2**S+sum(3**j*2**b[j-1] for j in range(1,L+1)): ok=False
rec('identity 3^{L+1} v_L - 2^{L-2} = 2^S + sum 3^j 2^{b_j} on random B=3 words',ok)
# --- 2. own decoder (greedy by 2-adic valuation)
def decode(m,L):
    R=3**(L+1)*(1+2*m)-2**(L-2); b=[]
    for j in range(L,0,-1):
        if R<=0: return None
        e=v2(R); b.append(e); R-=3**j*2**e
    if R<=0 or R&(R-1): return None
    S=R.bit_length()-1
    if S<=b[-1] or (S-L+3)%2 or S-L+3<2: return None
    bb=[S]+b[::-1]            # b_0=S, b_1..b_L
    t=[bb[j-1]-bb[j] for j in range(1,L+1)]
    return (S-L+3)//2,t
# decode round trip on random words that are made integral: pick word, compute v_L, if v_L=1+2m integer decode must return it
ok=True; cnt=0
for _ in range(200000):
    L=random.randint(3,14); t=[random.choice([1,1,1,2,2,3,4]) for _ in range(L)]
    S=sum(t); twoi=S-L+3
    if twoi<2 or twoi%2: continue
    vL=vlist(twoi//2,t)[-1]
    if vL.denominator==1 and vL%2==1 and vL>1:
        cnt+=1; m=(int(vL)-1)//2
        if decode(m,L)!=(twoi//2,t): ok=False
rec('decoder recovers every integral random word (uniqueness at fixed L, m)',ok and cnt>0,'%d integral words'%cnt)
# --- 3. candidate pairs
pairs=[]
for m in range(7,12275,9):
    x=9*m-2
    for s in range(1,40):
        if x%(2**s): break
        mod=128 if s==1 else 2**(s+5)
        if (x-(-1)**(s+1)*2**(s+3))%mod==0: pairs.append((m,s))
rec('exactly 33 pairs (m,s) pass the filters for m<=12274, all with s<=16',len(pairs)==33 and max(s for _,s in pairs)<=16, 'pairs=%d'%len(pairs))
rec('pairs equal the 32 table rows plus m=10114',sorted(pairs)==sorted([(r[0],r[1]) for r in ROWS]+[p for p in pairs if p[0]==10114]) and len([p for p in pairs if p[0]==10114])==1,
    'm=10114 has s=%s'%[s for m,s in pairs if m==10114])
# K1479 congruence equivalence: d integral and d = (-1)^{s+1} mod 4
ok=all(((9*m-2)//2**(s+3)-(-1)**(s+1))%4==0 and (9*m-2)%2**(s+3)==0 for m,s in pairs)
rec('every pair satisfies d=(9m-2)/2^{s+3} integral, d=(-1)^{s+1} mod 4, m=7 mod 9',ok and all(m%9==7 for m,_ in pairs))
# --- 4. forced tails and replacements, with precision-tracked 3-adic residues
def tail(m,H):
    x=1+2*m; a=[]; h=0
    while h<H:
        y=3*x-1; t=v2(y); x=y>>t; a.append(t); h+=t
    return a,x,h
def back(z,t,K):        # z known mod 3^K -> (3z+1)/2^t known mod 3^{K+1}
    M=3**(K+1); return ((3*z+1)*pow(2,-t,M))%M, K+1
def test(a,w,lift=0):
    out=[]
    for d in (1,4):
        z,K=(d+9*lift)%9,2
        for t in a: z,K=back(z,t,K)
        g=3+sum(t-2 for t in a)
        for t in w:
            y=(2**t*z-1)%3**K
            if y%3: return None
            z,K=(y//3)%3**(K-1),K-1
            g+=2-t
        if K<1 or g<=0 or w[-1]<2 or len(w)>len(a)+1 or z%3==2: return None
        out.append((g,z%3))
    return out
ok=True; info=[]
for m,s,H,w in ROWS:
    a,_,h=tail(m,H)
    if h!=H or a[:s+3]!=[1,2]+[1]*s+[2]: ok=False; info.append(('shape',m))
    r=test(a,[int(c) for c in w])
    if r is None or r[0][0]!=r[1][0]: ok=False; info.append(('fail',m))
    if H>(87 if m==12274 else 64): ok=False
rec('32 witnesses: forced tail of sum H has the suffix (1,2,1^s,2) and the word is a common replacement',ok,str(info))
# independent second evaluation: work with an actual integer lift at large precision (lift-independent verdict)
def test_lift(a,w,c):
    K=len(a)+2+60; M=3**K
    for d in (1,4):
        z=(d+9*c)%M
        for t in a: z=((3*z+1)*pow(2,-t,M))%M
        for t in w:
            y=2**t*z-1
            if y%3: return False
            z=y//3
        if z%3==2: return False
    return True
rec('same verdict with two other 3-adic lifts of the class digits',all(test_lift(tail(m,H)[0],[int(c) for c in w],c) for m,s,H,w in ROWS for c in (5,77)))
# --- 5. m=10114
a,x,h=tail(10114,149)
rec('m=10114: shortcut from x=20229 reaches 1 in 85 gaps of sum 149',x==1 and len(a)==85 and h==149,'len=%d sum=%d end=%d'%(len(a),h,x))
# v_j never equals 1 when i>=2 (v_0 in (1/3,1/2), later >1/2, first hit impossible) - check on random words
ok=True
for _ in range(3000):
    L=random.randint(2,30); t=[random.randint(1,4) for _ in range(L)]; i=random.randint(2,8)
    if any(v==1 for v in vlist(i,t)): ok=False
rec('no v_j equals 1 for i>=2 on 3000 random words',ok)
dec={}
for m,Lmax in ((10114,151),(12274,89)):
    for L in range(67,Lmax+1):
        r=decode(m,L)
        if r: dec[(m,L)]=r
rec('exact reconstruction leaves only (10114,97,2i=72), (12274,85,66), (12274,86,66)',
    sorted((k[0],k[1],2*v[0]) for k,v in dec.items())==[(10114,97,72),(12274,85,66),(12274,86,66)],str(sorted((k[0],k[1],2*v[0]) for k,v in dec.items())))
ok=True
for (m,L),(i,t) in dec.items():
    vL=vlist(i,t)[-1]
    if vL!=1+2*m: ok=False
    if t[-1]!=1 or t[-2]!=2: ok=False
rec('decoded words give v_L=1+2m exactly and end with gaps (2,1)',ok,'; '.join('%s: suffix %s'%(k,''.join(map(str,v[1][-12:]))) for k,v in sorted(dec.items())))
i,t=dec[(10114,97)]; a=t[-62:][::-1]
r=test(a,[int(c) for c in W97])
rec('L=97 for m=10114: last 62 gaps sum 104, start margin -17, the replacement gives margin 1 and residues 0,0',
    sum(a)==104 and 3+sum(x-2 for x in a)==-17 and r==[(1,0),(1,0)],str(r))
# forced tail consistency with decoded words where H<L-2
ok=True
for (m,L),(i,t) in dec.items():
    a,_,_=tail(m,L-3)
    a2,_,h2=tail(m,1)
    # gaps accepted by the shortcut while H<L-2
    x=1+2*m; h=0; acc=[]
    while True:
        y=3*x-1; tt=v2(y)
        if h+tt>=L-2: break
        acc.append(tt); h+=tt; x=y>>tt
    if t[::-1][:len(acc)]!=acc: ok=False
rec('forced short suffix agrees with every decoded word below the boundary H<L-2',ok)
# 12274 at L=85,86: where do decoded word and forced 87-tail first differ?
a87,_,_=tail(12274,87)
for L in (85,86):
    tb=dec[(12274,L)][1][::-1]
    k=next((j for j in range(min(len(a87),len(tb))) if a87[j]!=tb[j]),None)
    print('INFO 12274 L=%d: decoded word (backward) and forced tail agree for the first %s gaps; decoded s-run: %s'%(L,k,''.join(map(str,tb[:12]))))
# s<=16 gives N>=49 for L>=67
rec('2^s | 9m-2 < 2^17 for m<=12274, so s<=16 and N=L-2-s>=49',9*12274-2<2**17)
print('SUMMARY %d PASS %d FAIL'%(sum(res),len(res)-sum(res)))
