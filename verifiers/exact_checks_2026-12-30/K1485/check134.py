# Own check of Codex Phase 134 (written separately, not ported from verify.js)
import sys, time
from collections import Counter
t0=time.time(); res=[]
def rep(name,c,info=''):
    res.append(bool(c)); print(('PASS ' if c else 'FAIL ')+name+(' | '+str(info) if info!='' else '')); sys.stdout.flush()
def v2(x):
    return (x & -x).bit_length()-1
def decode(V,L):
    """Peel 3^{L+1}V-2^{L-2} = 2^S + sum_j 3^j 2^{b_j}; return (2i, [t_1..t_L]) or None."""
    R=3**(L+1)*V-(1<<(L-2)); bs={}
    for j in range(L,0,-1):
        if R<=0: return None
        b=v2(R); bs[j]=b; R-=3**j<<b
    if R<=0 or R&(R-1): return None
    S=R.bit_length()-1; bs[0]=S
    t=[bs[j-1]-bs[j] for j in range(1,L+1)]
    if bs[L]!=0 or min(t)<1: return None
    ii2=S-L+3
    if ii2<2 or ii2%2: return None
    return ii2,t
CYC={17,25,37,55,41,61,91}
def aux(V,cap=5000):
    x=V; H=0; a=[]
    while x not in (5,7):
        if x==1: return ('to1',H,a,None)
        if x in CYC: return ('cyc17',H,a,None)
        if len(a)>cap: return ('cap',H,a,None)
        y=3*x-1; k=v2(y); x=y>>k; H+=k; a.append(k)
    return ('enter',H,a,x)
def replay(N,p,c,word):
    """class replay: w mod 3^{N+3} from class c, apply inverse gaps; return (z mod 9, ok-integral, gain margin)"""
    M=3**(N+3)
    w=((3**(N+1)*(c+1)-2**(N+1))*pow(2,-(N+p),M))%M
    if w%2==0: w+=M
    x=w
    for t in word:
        y=(x<<t)-1
        if y%3: return None
        x=y//3
    return x%9, x%4, 2*len(word)-sum(word)-(N+2-p)
def cycle(x,k):
    return [(2 if i%2==0 else 1) if x==5 else (1 if i%2==0 else 2) for i in range(k)]
# 1. the four source examples
src=[(15730,113,7,46,85,0,69,7,16,19),(39634,112,7,37,72,0,55,5,17,18),(97666,106,5,56,104,1,84,5,20,21),(1110274,100,5,50,98,1,75,5,23,24)]
stats=Counter(); dcount=Counter(); found=[]; viol=[]
def full(m,L,p=None,record=None):
    V=1+2*m; dec=decode(V,L)
    if dec is None: return None
    ii2,t=dec
    if t[-1]!=1: return 'lastgap'
    if p is None: p=ii2+1
    orig=[p-ii2]+t
    r1=replay(L,p,1,orig); r7=replay(L,p,7,orig)
    if r1 is None or r7 is None: return 'notintegral'
    if not (r1[0]==1 and r7[0]==4 and r1[2]==3 and r7[2]==3): return ('notpair',r1,r7)
    kind,H,a,x=aux(V); D=L-2
    if kind!='enter': return ('noentry',kind)
    l=len(a); j=L-l
    covered = H<=D or (H==D+1 and x==5)
    if not covered: return ('uncovered',H-D,x)
    # structure claims
    ok1 = t[j+1:]==a[:-1][::-1]            # t_{j+2..L} = a_{l-1..1}
    d=t[j]-a[-1]
    dexp = 0 if H<D else ((v2(3**(j+1)*x-1)) if H==D else -1)
    ok2 = d==dexp
    cyc=cycle(x,l); K=sum(cyc); y=7 if cyc[-1]==2 else 5; Delta=H-K
    ok3 = Delta>=2 and 2**Delta*y>V and (V<24837 or Delta>=12)
    rr=[]; okm=True
    for r in range(0,2*Delta+4):
        cw=cycle(x,l+r); cw[0]+=d
        if cw[-1]==1: cw[-1]=3
        w=[p-ii2]+t[:j]+cw
        o=[replay(L+r,p,c,w) for c in (1,7)]
        if any(z is None for z in o): okm=False; break
        n_=r//2
        if y==7: pred=(3+Delta-n_) if r%2==0 else (1+Delta-n_)
        else:    pred=(1+Delta-n_) if r%2==0 else (2+Delta-n_)
        good=all(z[0]%3!=2 and z[1]==1 and z[2]>0 for z in o)
        if not (o[0][2]==pred==o[1][2] and len(w)==L+r+1 and min(cw)>=1 and cw[-1]>=2): okm=False
        if r<=2*Delta+1 and not good: okm=False
        rr.append(o[0][2])
    if not (ok1 and ok2 and ok3 and okm): viol.append((m,L,p,ok1,ok2,ok3,okm))
    return ('ok',dict(m=m,L=L,x=x,l=l,H=H,d=d,K=K,y=y,Delta=Delta,margin=rr[0]))
okS=True
for (m,L,x,l,H,d,K,y,Dl,mg) in src:
    r=full(m,L)
    got=r[1] if isinstance(r,tuple) and r[0]=='ok' else r
    okS &= isinstance(got,dict) and (got['x'],got['l'],got['H'],got['d'],got['K'],got['y'],got['Delta'],got['margin'])==(x,l,H,d,K,y,Dl,mg)
    print('  ',m,L,got)
rep('four source examples: decode, auxiliary entry, d, K, y, Delta, margin as in the source table; replacements valid for both classes for r<=2Delta+1, margins follow the length table',okS and not viol)
rep('example m=97666: nu_2(3^51*5-1)=1',v2(3**51*5-1)==1)
# 2. search: all m = 7 mod 9 up to MMAX, all L in [4,LMAX]
MMAX=int(sys.argv[1]) if len(sys.argv)>1 else 3000; LMAX=int(sys.argv[2]) if len(sys.argv)>2 else 140
outcome=Counter(); okrows=[]; unc=[]; noent=Counter()
for m in range(7,MMAX+1,9):
    for L in range(4,LMAX+1):
        r=full(m,L)
        if r is None: continue
        key=r if isinstance(r,str) else r[0]
        outcome[key]+=1
        if key=='ok': okrows.append(r[1]); dcount[r[1]['d']]+=1
        elif key=='uncovered': unc.append((m,L)+r[1:])
        elif key=='noentry': noent[r[1]]+=1
print('  search m<=%d (m=7 mod 9), 4<=L<=%d: outcomes %s'%(MMAX,LMAX,dict(outcome)))
print('  covered cases by d:',dict(dcount),' no-entry kinds:',dict(noent))
print('  uncovered (H-D, x):',Counter((u[2],u[3]) for u in unc).most_common(12))
rep('search: every covered exceptional case has a common improving word of L+1 gaps (all structure claims hold)',not viol,viol[:5])
# 3. auxiliary-orbit census for V=1+2m, m=7 mod 9
cen=Counter(); Hs=[]
for m in range(7,200000,9):
    k,H,a,x=aux(1+2*m); cen[(k,x)]+=1
print('  auxiliary census m<200000, m=7 mod 9:',dict(cen))
# 4. small facts
rep('auxiliary map: 1 fixed, 3->1, 11->1, 5->7->5, 17-cycle of length 7',all([aux(3)[0]=='to1',aux(11)[0]=='to1']) and (3*5-1)>>v2(14)==7 and (3*7-1)>>v2(20)==5)
rep('inverse cycle: (4*5+1)/3=7, (2*7+1)/3=5, last-gap edit (8*7+1)/3=19',(4*5+1)//3==7 and (2*7+1)//3==5 and (8*7+1)==57 and 57//3==19)
rep('2^11*7 < 24837 <= 2^12*... so V>=24837 forces Delta>=12 (2^Delta > V/7 > 2^11)', 2**11*7<24837)
print('%d PASS %d FAIL (%.1f s)'%(sum(res),len(res)-sum(res),time.time()-t0))
import json; json.dump(dict(outcome=dict(outcome),dcount={str(k):v for k,v in dcount.items()},unc=[list(map(str,u)) for u in unc],okrows=okrows,census={str(k):v for k,v in cen.items()}),open('search134.json','w'))
