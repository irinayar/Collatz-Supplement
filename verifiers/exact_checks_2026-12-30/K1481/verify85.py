# Verify the common replacement found inside the decoded word m=12274, L=85 (own code).
from fractions import Fraction as F
def v2(n):
    k=0
    while n%2==0: n//=2; k+=1
    return k
def decode(m,L):
    R=3**(L+1)*(1+2*m)-2**(L-2); b=[]
    for j in range(L,0,-1):
        if R<=0: return None
        e=v2(R); b.append(e); R-=3**j*2**e
    if R<=0 or R&(R-1): return None
    S=R.bit_length()-1
    if S<=b[-1] or (S-L+3)%2 or S-L+3<2: return None
    bb=[S]+b[::-1]; return (S-L+3)//2,[bb[j-1]-bb[j] for j in range(1,L+1)]
i,t=decode(12274,85)
# exact rational check of v_L
v=F(4**i+2,3*4**i)
for x in t: v=(2**x*v+1)/3
assert v==1+2*12274
w=[int(c) for c in '22112461121321213115111111341121111124121132211111112']
ell=56; a=t[-ell:][::-1]
# method 1: precision-tracked residues
def m1():
    out=[]
    for d in (1,4):
        z,K=d,2
        for x in a: K+=1; z=((3*z+1)*pow(2,-x,3**K))%3**K
        g=3+sum(x-2 for x in a)
        for u in w:
            y=(2**u*z-1)%3**K
            if y%3: return None
            z,K=y//3,K-1; g+=2-u
        if K<1: return None
        out.append((g,z%3))
    return out
# method 2: lifts at high precision, then actual integer arithmetic
def m2(c):
    M=3**(ell+80); out=[]
    for d in (1,4):
        z=(d+9*c)%M
        for x in a: z=((3*z+1)*pow(2,-x,M))%M
        for u in w:
            y=2**u*z-1
            if y%3: return None
            z=y//3
        out.append(z%3)
    return out
print('2i =',2*i,'| v_L = 1+2m exactly | ell =',ell,'| forced sum',sum(a),'| margin at start',3+sum(x-2 for x in a),'| len w',len(w),'<= ell+1:',len(w)<=ell+1,'| last gap',w[-1])
print('method 1 (margin, residue) per class:',m1())
print('method 2 residues, lifts 5, 77, 1234:',[m2(c) for c in (5,77,1234)])
