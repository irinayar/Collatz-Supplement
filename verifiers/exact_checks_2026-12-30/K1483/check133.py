# Own check of Codex Phase 133 (written separately, Python, exact integers/fractions)
from fractions import Fraction as Fr
import time
t0=time.time(); res=[]
def rep(name,cond,info=''):
    res.append(cond); print(('PASS ' if cond else 'FAIL ')+name+(' | '+str(info) if info else ''))
U='12231112111121213232923112311111211222312114131112211122111122311131112'
u=[int(ch) for ch in U]
rep('U has 71 gaps of sum 121',len(u)==71 and sum(u)==121,(len(u),sum(u)))
S=0;K=0
for j,t in enumerate(u,1):
    S+=t; K+=3**(j-1)*2**(121-S)
lhs=2**121+2**56+3*K
rep('2^121+2^56+3K = 4503*3^72',lhs==4503*3**72,lhs)
rep('lhs decimal as printed',lhs==101445383150861102376516185880101202423)
# symbolic composition in q: value = a*q + b (Fractions); inverse gap I_t(v)=(2^t v-1)/3
def inverse_word(a,b,gaps):
    for t in gaps:
        a=a*2**t/3; b=(b*2**t-1)/3
    return a,b
ok=True
for L in range(72,90):
    for p in range(67,75):
        a=Fr(3**(L+1),2**p); b=Fr(-2,2**p)
        a,b=inverse_word(a,b,[p-66]+u)
        ok &= (a==2**55*3**(L-71) and b==-4503)
rep('W_p sends w to z=2^55 3^(L-71) q - 4503 (symbolic in q, 72<=L<=89, 67<=p<=74)',ok)
def gaps_forward(x,target,maxsteps=10**5):
    # returns list of exact gaps along odd inputs from x until target (x odd)
    g=[]
    while x!=target:
        assert x%2==1 and x>1
        y=3*x+1; t=0
        while y%2==0: y//=2; t+=1
        g.append(t); x=y
        if len(g)>maxsteps: return None
    return g
def least_q(L,c,p):
    # q even positive, 2^L q-1 = c mod 9, 3^(L+1) q = 2 + 2^p mod 2^(p+1)  (w odd)
    M2=2**(p+1)
    b=(2+2**p)*pow(3**(L+1),-1,M2)%M2
    a=(c+1)*pow(2**L,-1,9)%9
    for k in range(9):
        q=b+M2*k
        if q%9==a: return q
table={(85,1):(2296367620058727267922,654,324),(85,7):(525480188982610312786,671,336),
       (86,1):(2437960669369241769158,838,439),(86,7):(1552516953831183291590,728,370)}
for (L,c),(qs,Fs,ns) in table.items():
    p=67; q=least_q(L,c,p)
    w=(3**(L+1)*q-2)//2**p
    assert (3**(L+1)*q-2)%2**p==0
    y0=2**L*q-1; seed=(4*y0-1)//3
    z=2**55*3**(L-71)*q-4503
    g_old=gaps_forward(seed,w); g_new=gaps_forward(z,w)
    gain=lambda g: sum(2-t for t in g)
    # first arrival counts from w
    x=w;F=0;n=0
    while x!=1:
        if x%2: x=3*x+1; n+=1
        x//=2; F+=1
    cond=(q==qs and q%2==0 and y0%9==c and w%2==1 and seed%4==1 and seed%3!=2 and z%4==1 and z%3==0
          and g_old==[2]+[1]*L+[p] and g_new==u[::-1]+[p-66] and gain(g_old)==L+2-p and gain(g_new)==89-p
          and gain(g_new)-gain(g_old)==87-L and (F,n)==(Fs,ns))
    rep('return L=%d c=%d p=67: q, both forward walks, gains (%d,%d), F(w)=%d n(w)=%d'%(L,c,gain(g_old),gain(g_new),F,n),cond)
# residue/interval checks, 70<=L<=88, both classes, p=67
rows=[]
for L in range(70,89):
    for c in (1,7):
        q=least_q(L,c,67)
        if L>=71:
            z=2**55*3**(L-71)*q-4503
            rows.append((L,c,z%4,z%3,87-L))
        else:
            rows.append((L,c,'q mod 3 = %d'%(q%3)))
okint=all((r[2]==1 and r[3]==(2 if r[0]==71 else 0)) for r in rows if r[0]>=71)
rep('z = 1 mod 4 for 71<=L<=88; z = 2 mod 3 at L=71, 0 mod 3 for L>=72 (both classes)',okint)
rep('at L=70, 3 does not divide q (z not integral)',all('q mod 3 = 0' not in r[2] for r in rows if r[0]==70),[r for r in rows if r[0]==70])
rep('gain margin 87-L: positive for L<=86, tie at 87, loss at 88',[87-L for L in (86,87,88)]==[1,0,-1])
# corollary: next m after 12274 with m=7 mod 9 and 16 | 9m-2
cand=[m for m in range(12275,14564) if m%9==7 and (9*m-2)%16==0]
rep('next admissible m after 12274 is 12418 (m = 34 mod 144); 9m-2 < 2^17 for m < 14564',cand[0]==12418 and 12274%144==34 and 12418%144==34 and 9*14563-2<2**17,cand[:3])
rep('12274 admissible itself (= 34 mod 144)',12274%9==7 and (9*12274-2)%16==0)
print('%d PASS %d FAIL (%.1f s)'%(sum(res),len(res)-sum(res),time.time()-t0))
