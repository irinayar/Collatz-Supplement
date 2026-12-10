import random
from fractions import Fraction as F
# (d) terminal congruence
R = 8395937
assert (3*R+1) % 4 == 0 and (3*R+1)//4 == 6296953
for t in (0, 1, 5, 12345):
    x = R + 2**24 * t; d = (3*x+1)//4
    assert d == 6296953 + 3*2**22*t and d % 2**22 == 6296953 % 2**22 and d % (3*2**22) == 6296953 % (3*2**22)
print("terminal congruences d = 6296953 mod 3*2^22: OK; d mod 3 =", 6296953 % 3)
# (a) backward height lemma on real trajectories: v_{j-k}+1 >= (2/3)^k (v_j+1)
def To(v):
    w = 3*v+1; a = 0
    while w % 2 == 0: w //= 2; a += 1
    return w
random.seed(1); bad = 0; tested = 0
for _ in range(2000):
    v = random.randrange(10**3, 10**30) | 1
    path = [v]
    for _ in range(200): path.append(To(path[-1]))
    for j in range(len(path)):
        for k in range(0, min(j, 40)+1):
            tested += 1
            if F(path[j-k]+1) < F(2, 3)**k * (path[j]+1): bad += 1
print("lemma tested on", tested, "(j,k) pairs, violations:", bad)
# multilevel theorem on actual paths: A(F_k(H)) >= A(H) - k
bad = 0; tested = 0
for _ in range(300):
    v = random.randrange(10**6, 10**20) | 1
    path = [v]
    for _ in range(300): path.append(To(path[-1]))
    for H in (path[0]//2, path[0], path[0]*3):
        A = lambda h: sum(1 for u in path if u >= h)
        for k in (1, 2, 5, 10, 30):
            Fk = F(2, 3)**k*(H+1) - 1
            tested += 1
            if sum(1 for u in path if u >= Fk) < A(H) - k: bad += 1
print("multilevel inequality tested", tested, "cases, violations:", bad)
# (b) two-predecessor table
def best(res9, reps=40):
    out = None
    for t in range(reps):
        x = 10**20 + (res9 - 10**20) % 9 + 9*t   # x = res9 mod 9
        assert x % 9 == res9
        cands = []
        for a in range(1, 13):
            if (2**a*x - 1) % 3: continue
            y = (2**a*x - 1)//3
            if y < x or y % 3 == 0: continue
            for c in range(1, 13):
                if (2**c*y - 1) % 3: continue
                z = (2**c*y - 1)//3
                if z < x: continue
                cands.append((F(x, y) + F(x, z), a, c, y, z))
        if cands:
            m = max(cands)
            if out is None or m[0] > out[0]: out = (m[0], m[1], m[2])
    return out
print("x mod 9 | a c | max x/y+x/z (finite x=1e20) | limit")
tab = {1: (2, 2, 1.3125), 2: (3, 1, 0.9375), 4: (2, 3, 1.03125), 5: (3, 2, 0.65625), 7: (4, 2, 0.328125), 8: (5, 2, 0.1640625)}
for r in (1, 2, 4, 5, 7, 8):
    o = best(r)
    print(r, "|", o[1], o[2], "|", float(o[0]), "|", tab[r], "claimed (a,c)=", tab[r][:2], "match:", (o[1], o[2]) == tab[r][:2])
print("residues 0,3,6: no predecessor (2^a x - 1 = -1 mod 3):", all((2**a*x - 1) % 3 for x in (10**20+r for r in (0, 3, 6)) for a in range(1, 13) if x % 3 == 0))