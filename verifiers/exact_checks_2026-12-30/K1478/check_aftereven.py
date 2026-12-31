# Own check of Codex AfterEven (2026-12-28 22:54), written separately (not ported from Join.java/Direct.java/code.py).
import sys, random
import numpy as np
from fractions import Fraction as F
res = []
def chk(name, ok, info=''):
    res.append(bool(ok)); print(('PASS ' if ok else 'FAIL ') + name, info); sys.stdout.flush()
def T(x): return x // 2 if x % 2 == 0 else (3 * x + 1) // 2
def Ca(w):
    C = 0; a = 0
    for i, ch in enumerate(w):
        if ch == '0': C += 1 << i
        else: C *= 3; a += 1
    return C, a

# 1. identity and concatenation rule
random.seed(1228)
ok = True
for _ in range(3000):
    y = random.randrange(0, 1 << 60); k = random.randint(0, 40)
    x = y; w = ''
    for _ in range(k): w += str(x % 2); x = T(x)
    C, a = Ca(w); ok &= (1 << k) * (x + 1) == 3 ** a * (y + 1) + C
chk('2^k(T^k(y)+1) = 3^a(y+1)+C(w) on 3000 random y<2^60, k<=40', ok)
ok = True
for _ in range(3000):
    w = ''.join(random.choice('01') for _ in range(random.randint(0, 20)))
    s = ''.join(random.choice('01') for _ in range(random.randint(0, 20)))
    Cw, aw = Ca(w); Cs, as_ = Ca(s); Cws, aws = Ca(w + s)
    ok &= Cws == 3 ** as_ * Cw + (1 << len(w)) * Cs and aws == aw + as_
chk('C(ws)=3^a(s)C(w)+2^|w|C(s)', ok)
chk('examples: C(010000)=63, C(010111)=189; C(01000001)=C(01011100), counts differ by 2',
    Ca('010000') == (63, 1) and Ca('010111') == (189, 4) and Ca('01000001')[0] == Ca('01011100')[0] and Ca('01011100')[1] - Ca('01000001')[1] == 2)

# 2. retained maxima DP through length 25 with first-discard advantages
C = np.array([1], dtype=np.int64); A = np.array([0], dtype=np.int16)
advmin, advmax = 99, -99
for k in range(1, 25):  # from length k to k+1
    C2 = np.concatenate([C + (1 << k), 3 * C]); A2 = np.concatenate([A, A + 1])
    del C, A
    o = np.lexsort((-A2, C2)); C2 = C2[o]; A2 = A2[o]; del o
    first = np.ones(len(C2), dtype=bool); first[1:] = C2[1:] != C2[:-1]
    # discarded entries: not first; advantage = kept a - discarded a (each tie group has size <= 2? check)
    idx = np.nonzero(~first)[0]
    if len(idx):
        grpstart = np.maximum.accumulate(np.where(first, np.arange(len(C2)), 0))
        adv = A2[grpstart[idx]].astype(np.int32) - A2[idx]
        advmin = min(advmin, int(adv.min())); advmax = max(advmax, int(adv.max()))
        del grpstart
    C = C2[first]; A = A2[first]; del C2, A2, first
    print('  length', k + 1, 'retained', len(C)); sys.stdout.flush()
chk('retained maxima at length 25: 7160480 of 2^24', len(C) == 7160480, len(C))
chk('every discard advantage through length 25 lies in [1,8]', advmin >= 1 and advmax <= 8, (advmin, advmax))
chk('offsets C <= 3^24 at length 25', int(C.max()) <= 3 ** 24)
# brute-force cross-check of distinct offsets for small lengths
ok = True
for L in range(1, 17):
    offs = {}
    for v in range(1 << (L - 1)):
        w = '0' + format(v, '0%db' % (L - 1))[::-1] if L > 1 else '0'
        c, a = Ca(w); offs[c] = max(offs.get(c, -1), a)
    # rerun DP for length L
    Cs = {1: 0}
    for k in range(1, L):
        n = {}
        for c, a in Cs.items():
            for c2, a2 in ((c + (1 << k), a), (3 * c, a + 1)):
                if n.get(c2, -1) < a2: n[c2] = a2
        Cs = n
    ok &= Cs == offs
chk('DP maxima equal brute-force maxima for lengths 1..16', ok)

# 3. marks e=1..5 and N_e (best rate = least mark)
o = np.argsort(C); C = C[o]; A = A[o]
best = np.zeros(len(C), dtype=np.int8)
for e in range(5, 0, -1):
    t = C * 3 ** e
    j = np.searchsorted(C, t); j2 = np.minimum(j, len(C) - 1)
    hit = (j < len(C)) & (C[j2] == t)
    dlt = A[j2].astype(np.int32) - A - e
    mark = hit & (dlt >= 1) & (dlt <= 8)
    best[mark] = e
N = [int((best == e).sum()) for e in range(1, 6)]
chk('N_e = 123464, 77997, 13317, 3557, 458', N == [123464, 77997, 13317, 3557, 458], N)

# 4. H_e, R_e by minimal blocks up to length 17
pairs = {}
for L in range(1, 18):
    S = set()
    for v in range(1 << L):
        w = format(v, '0%db' % L)
        S.add(Ca(w))
    pairs[L] = S
HR = {}
for e in range(1, 6):
    H = R = 0
    R += 1 << 16  # blocks starting with 1: repeat block '1' (C=0 = 3^e*0)
    active = ['0']
    for L in range(1, 18):
        nxt = []
        for s in active:
            c, a = Ca(s)
            if (c, a - e) in pairs[L]: H += 1 << (17 - L)
            elif (3 ** e * c, a) in pairs[L]: R += 1 << (17 - L)
            elif L < 17: nxt += [s + '0', s + '1']
        active = nxt
    HR[e] = (H, R)
want = {1: (35960, 65841), 2: (6520, 65542), 3: (3353, 65536), 4: (186, 65536), 5: (93, 65536)}
chk('H_e, R_e table (finishing tested before repeat)', HR == want, HR)
# both-at-once check: are any minimal blocks both finishing and repeating?
both = 0
for e in range(1, 6):
    active = ['0']
    for L in range(1, 18):
        nxt = []
        for s in active:
            c, a = Ca(s); f = (c, a - e) in pairs[L]; r = (3 ** e * c, a) in pairs[L]
            both += f and r
            if not (f or r) and L < 17: nxt += [s + '0', s + '1']
        active = nxt
chk('no minimal block is both finishing and repeating (order irrelevant)', both == 0, both)

# 5. the density A
Afr = 1 - F(7160480, 2 ** 24) + F(1, 2 ** 24) * sum(N[e - 1] * F(HR[e][0], 2 ** 17 - HR[e][1]) for e in range(1, 6))
SRC = F(271546106554919484023, 469995858323012845568)
chk('A = 271546106554919484023/469995858323012845568', Afr == SRC, float(Afr))
extra = Afr - (1 - F(7160480, 2 ** 24))
chk('repeated-extension term = 0.0045606316...', abs(float(extra) - 0.0045606316) < 1e-10, float(extra))
U = F(22391275, 43046721)
chk('(1-A)*22391275/43046721 < 0.219632', (1 - Afr) * U < F(219632, 10 ** 6), float((1 - Afr) * U))
chk('A*0.51429 > 0.29713 (new exclusions beyond the initial-run search)', Afr * F(51429, 10 ** 5) > F(29713, 10 ** 5), float(Afr * F(51429, 10 ** 5)))
chk('rates: 35960/65231, 652/6553, 3353/65536, 93/32768, 93/65536',
    [F(HR[e][0], 2 ** 17 - HR[e][1]) for e in range(1, 6)] == [F(35960, 65231), F(652, 6553), F(3353, 65536), F(93, 32768), F(93, 65536)])

# 6. example
n = 2 ** 16 * 107 - 1; p = 2 ** 14 * 107 - 1
def It(x, k):
    for _ in range(k): x = T(x)
    return x
chk('n=7012351, p=1753087: T^24(n)=T^22(p)=161929658; n does not descend through time 24',
    n == 7012351 and p == 1753087 and It(n, 24) == It(p, 22) == 161929658 and all(It(n, j) > n for j in range(1, 25)))
# zero followed by 24 ones: offset 3^24, no mark
c, a = Ca('0' + '1' * 24)
i = np.searchsorted(C, c); ok = C[i] == c and A[i] == 24
marks = [int(np.searchsorted(C, c * 3 ** e) < len(C) and C[min(np.searchsorted(C, c * 3 ** e), len(C) - 1)] == c * 3 ** e) for e in range(1, 6)]
chk('word 0 1^24: offset 3^24, retained, no mark', ok and c == 3 ** 24 and sum(marks) == 0 and best[i] == 0)

# 7. ShortMeetings: the seven progressions
rows = [(1, 19683, 16146, 75195, 62591, 15), (1, 177147, 100683, 100683, 74495, 18), (1, 177147, 130092, 307239, 227327, 18),
        (1, 177147, 134244, 311391, 230399, 18), (2, 19683, 3690, 141471, 117759, 16), (2, 177147, 121788, 298935, 221183, 19),
        (2, 177147, 158463, 158463, 117247, 19)]
ok = True
for t, P, xm, x0, z0, E in rows:
    L = 2 ** (t + 1) * P
    dS = 0; q = P
    while q > 1: q //= 3; dS += 1
    zz = z0; oz = 0
    for _ in range(E): oz += zz % 2; zz = T(zz)
    ok &= (x0 % 2 ** (t + 1) == 2 ** (t + 1) - 1 and x0 % P == xm and 1 < z0 < x0 and 2 ** (E + 1) < L and oz == t + dS
           and 177147 % P == 0 and x0 % 4 == 3)
    for nn in list(range(0, 300)) + [random.randrange(1, 10 ** 12) for _ in range(200)]:
        x = x0 + L * nn; z = z0 + 2 ** (E + 1) * nn
        ok &= It(z, E) == It(x, t) and z < x
chk('seven ShortMeetings progressions: x0=-1 mod 2^(t+1), z0<x0, 2^(E+1)<L, partner odd count t+log3 P, T^E(z)=T^t(x) for 500 n each; moduli divide 3^11', ok)
print('SUMMARY', sum(res), 'PASS', len(res) - sum(res), 'FAIL')
