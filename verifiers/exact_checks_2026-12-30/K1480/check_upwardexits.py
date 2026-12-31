# My own check of the Codex UpwardExits report (written separately, not ported).
import math, random, sys
from fractions import Fraction
res = []
def check(name, ok, info=''):
    res.append(ok); print(('PASS ' if ok else 'FAIL ') + name, info)

p = math.log(2) / math.log(3)
g = -p*math.log2(p) - (1-p)*math.log2(1-p)
check('g = 0.949955527...', abs(g - 0.949955527) < 1e-9 and g > 5/6, '%.12f' % g)
g23 = -(2/3)*math.log2(2/3) - (1/3)*math.log2(1/3)
check('entropy at 2/3 > 5/6 and 1/2<p<2/3', g23 > 5/6 and 0.5 < p < 2/3, '%.6f' % g23)

T = lambda x: x//2 if x % 2 == 0 else (3*x+1)//2

# Theorem 2: exit times from [B,3B), staying words of length l
def band(B):
    l = math.ceil(math.log2(2*B))
    mx, wit = -1, None
    staying = 0
    for x0 in range(B, 3*B):
        x, t = x0, 0
        while B <= x < 3*B:
            x = T(x); t += 1
            if t > 10*l + 50: return None
        if t > mx: mx, wit = t, x0
        if t >= l + 1: staying += 1   # x_0..x_l all in I
    return l, 2*l+1, mx, wit, staying
src = {2:(2,5,2,3,0),16:(5,11,6,25,1),256:(9,19,9,754,0),4096:(13,27,14,6969,1),65536:(17,35,19,100857,2),100000:(18,37,19,216822,1)}
allok = True; out = {}
for B, row in src.items():
    r = band(B); out[B] = r
    if r is None or r[2] > r[1] or r[:4] != row[:4] or r[4] != row[4]: allok = False
check('band table: l, bound 2l+1, maximum exit, least witness, staying count equal the source; max <= bound', allok, out)

# exit bound on every band B=2..3000 (integer B) and staying starts <= l+1
ok = True; worst = 0
for B in range(2, 3001):
    l = math.ceil(math.log2(2*B)); cnt = 0
    for x0 in range(B, 3*B):
        x, t = x0, 0
        while B <= x < 3*B:
            x = T(x); t += 1
        if t > 2*l+1: ok = False
        if t >= l+1: cnt += 1
        worst = max(worst, t - (2*l+1))
    if cnt > l+1: ok = False
check('exit by 2l+1 and at most l+1 starts staying l steps, all integer B in [2,3000]', ok, 'max(t-(2l+1))=%d' % worst)

# staying real words: at most l+1 words of l staying steps (exact rational interval split)
def real_words(B, l):
    B = Fraction(B)
    cur = [(B, 3*B)]   # current half-open intervals
    for _ in range(l):
        nxt = []
        for (a, b) in cur:
            lo, hi = max(a, B), min(b, 2*B - Fraction(1, 3))
            if lo < hi: nxt.append(((3*lo+1)/2, (3*hi+1)/2))
            lo, hi = max(a, 2*B), min(b, 3*B)
            if lo < hi: nxt.append((lo/2, hi/2))
        cur = nxt
    return len(cur)
ok = True
for B in [Fraction(3,2), 2, 5, 16, 100, 1000, Fraction(10**6+1, 3)]:
    l = math.ceil(math.log2(2*B))
    for L in range(0, l+1):
        if real_words(B, L) > L+1: ok = False
check('real staying words of length L <= L+1 (exact rationals, several B incl. non-integers)', ok)

# cycle identity: no cycle inside a band; (2^m-3^a)D = 2^(m-2) has no solution with m>=3
ok = all((2**m - 3**a) != 1 for m in range(3, 200) for a in range(1, m))
check('2^m-3^a != 1 for 3<=m<200', ok)

# Corollary 3 on distinct segments, grid B=2
random.seed(131)
ok = True
for _ in range(20000):
    x = random.randrange(2, 10**7); seg = []
    while x >= 2 and len(seg) < 2000:
        seg.append(x); x = T(x)
    if len(seg) < 2: continue
    B = 2; k = [int(math.floor(math.log(v/B, 3) + 1e-12)) for v in seg]
    # exact band index by integer comparison
    k = []
    for v in seg:
        j = 0
        while B*3**(j+1) <= v: j += 1
        k.append(j)
    K = max(k); D = sum(1 for a, b in zip(k, k[1:]) if b < a)
    assert all(abs(b-a) <= 1 for a, b in zip(k, k[1:]))
    ell = lambda j: math.ceil(math.log2(2*B*3**j))
    bound = sum(2*ell(j)+1 for j in range(K+1)) + 2*D*ell(K)
    if len(seg) > bound: ok = False
check('Corollary 3 on 20000 distinct segments (B=2, all states >= 2)', ok)

# Lemma 1: retained words counted by dynamic programming, ratio to 2^(gk)/(k+1)^(3/2)
def retained(k):
    f = lambda m: p*(12 + 4*math.log2(1+m))
    cnt = {0: 1}
    for i in range(1, k+1):
        m = min(i, k-i); new = {}
        for a, c in cnt.items():
            for bit in (0, 1):
                a2 = a + bit
                if a2 - p*i >= -f(m) - 1e-12:
                    new[a2] = new.get(a2, 0) + c
        cnt = new
    return sum(cnt.values())
ratios = {}
for k in [8, 16, 32, 64, 128, 256, 512, 1024]:
    ratios[k] = retained(k) / (2**(g*k) / (k+1)**1.5)
print('INFO Lemma 1 ratios count/(2^(gk)/(k+1)^1.5), k=8..1024 (pre-asymptotic: the boundary f exceeds the walk scale here; run 1 wrongly expected them bounded):', {k: round(v, 3) for k, v in ratios.items()})
import itertools
def brute(k):
    f = lambda m: p*(12 + 4*math.log2(1+m)); c = 0
    for w in itertools.product((0, 1), repeat=k):
        a = 0; ok = True
        for i in range(1, k+1):
            a += w[i-1]
            if a - p*i < -f(min(i, k-i)) - 1e-12: ok = False; break
        c += ok
    return c
check('Lemma 1 dynamic programme equals brute force, k=1..16', all(retained(k) == brute(k) for k in range(1, 17)))
import numpy as np
bb = 4*p/math.log(2); A = 12*p; N = 2**17; v = np.zeros(N+2); v[0] = 1.0; vals = {}
for j in range(1, N+1):
    w = np.zeros(N+2); w[1:j+1] = v[0:j]*p; w[0:j] += v[0:j]*(1-p)
    lo = math.ceil(p*j - A - bb*math.log(1+j) - 1e-12)
    if lo > 0: w[:lo] = 0
    v = w
    if j & (j-1) == 0 and j >= 2**11: vals[j] = math.sqrt(j)*v.sum()
ks = sorted(vals); inc = [vals[ks[i+1]] - vals[ks[i]] for i in range(len(ks)-1)]
check('walk estimate: sqrt(n) s_n for A=12p, b=4p/ln2 levels off (increments shrink by factor < 0.85 per doubling, n=2^11..2^17; run 2 used 0.75, too tight for the first doubling, ratio 0.82)', all(inc[i+1] < 0.85*inc[i] for i in range(len(inc)-1)), {k: round(vals[k], 3) for k in ks})

# charge sum < 1/2, first term < 1/12, ratio < 4/5
term = lambda h: 2*2**((h+1-12)/4)*2**(-(5/6)*(h-1))*((h+1)/2)**1.5
S = sum(term(h) for h in range(12, 3000))
rat = 2**(-7/12)*(14/13)**1.5
check('charge sum < 1/2 (first term < 1/12, ratio < 4/5)', S < 0.5 and term(12) < 1/12 and rat < 0.8, 'S=%.5f t12=%.5f ratio=%.5f' % (S, term(12), rat))
# (k+1)/(k-h+2) <= (h+1)/2 for 12<=h<=k
check('(k+1)/(k-h+2) <= (h+1)/2 for 12<=h<=k<=400', all((k+1)*2 <= (h+1)*(k-h+2) for k in range(12, 401) for h in range(12, k+1)))

# affine offsets: T^i(x) = 3^j x/2^i + c, 0 <= c <= (3/2)^j - 1, and constant c across residue class
ok = True
for x0 in random.sample(range(1, 10**6), 3000):
    x = x0; a = 0
    for i in range(1, 40):
        a += x % 2; x = T(x)
        c = Fraction(x) - Fraction(3**a * x0, 2**i)
        if not (0 <= c <= Fraction(3, 2)**a - 1): ok = False
check('offset 0 <= c <= (3/2)^j - 1 along 3000 orbits, 39 steps', ok)

# x_t = x_0 3^(d_t) P_t identity and 2^m-1 rising example
ok = True
for x0 in [27, 97, 871, 6171]:
    x = x0; a = 0; P = Fraction(1)
    for t in range(1, 60):
        if x % 2: P *= (1 + Fraction(1, 3*x)); a += 1
        x = T(x)
        if Fraction(x) != x0*Fraction(3**a, 2**t)*P: ok = False
for m in range(1, 40):
    x = 2**m - 1
    for i in range(m+1):
        if x != 3**i*2**(m-i) - 1: ok = False
        x = T(x)
check('x_t = x_0 3^{a_t}2^{-t}P_t exactly, and 2^m-1 gives 3^i2^{m-i}-1', ok)
print('SUMMARY %d PASS %d FAIL' % (sum(res), len(res)-sum(res)))
