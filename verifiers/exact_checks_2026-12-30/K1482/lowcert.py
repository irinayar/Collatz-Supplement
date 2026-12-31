# Certify the low E_19 values by explicit words, replayed separately (Claude, 2026-12-30).
import json
P18=2*3**17
d=json.load(open('pool_result.json')); e19={int(k):v for k,v in d['e19'].items()}
low=sorted(x for x in d['rest'] if e19[x]<=18)
def find_word(z, r, b):
    # DFS returning an explicit word (string of 'O'/'E') with r O-moves and <= b E-moves
    if r==0: return ''
    t=z%3
    if t==0: return None
    if t==1:
        if b==0: return None
        w=find_word((2*z)%3**r, r, b-1); return None if w is None else 'E'+w
    w=find_word(((2*z-1)//3)%3**(r-1), r-1, b)
    if w is not None: return 'O'+w
    if b>=2:
        w=find_word((4*z)%3**r, r, b-2)
        if w is not None: return 'EE'+w
    return None
def replay(a, j, q, word):
    # separate replay in the style of the B_18 certificate: modulus shrinks by 3 at each O
    M=3**(q+j); y=(2*(pow(2,a-q,M)*pow(3,q,M)-1))%M; cur=M; o=0
    for ch in word:
        if ch=='O':
            if y%3!=2: return False
            cur//=3; y=((2*y-1)//3)%cur; o+=1
        else: y=(2*y)%cur
    return o==q+j
out=[]
for x in low:
    a=x+P18; j=19; v=e19[x]; got=None
    for q in range(0,31):
        r=q+j; z=(2*(pow(2,a-q,3**r)*pow(3,q,3**r)-1))%3**r
        w=find_word(z,r,v-1)
        if w is not None: got=(q,w); break
    q,w=got; ok=replay(a,j,q,w)
    out.append((x,v,q,w.count('E')+1,ok))
    print('x=%d  E_19(x+P_18)<=%d  q=%d  E-moves 1+%d  replay %s  word %s'%(x,v,q,w.count('E'),ok,w))
print('all replays legal:', all(o[4] for o in out), '| count', len(out))
