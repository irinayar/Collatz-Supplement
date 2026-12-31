# Own check of Codex BinaryTernaryTheory Phase 131 (one more nonunit gap before the exceptional pair), written separately.
import sys, random
from fractions import Fraction as F
sys.setrecursionlimit(10000)
res = []
def chk(name, ok, info=''):
    res.append(bool(ok)); print(('PASS ' if ok else 'FAIL ') + name, info); sys.stdout.flush()
def I(v, t):
    u = (v << t) - 1
    return u // 3 if u % 3 == 0 else None

def start_X(r, s, f, Y, M):
    """X mod M from Y (class digit mod 9) through the suffix X -f-> D_s -1^s-> Z -2-> A -1^r-> Y (inverse order)."""
    inv2 = pow(2, -1, M)
    A = (pow(3, r, M) * (Y + 1) * pow(inv2, r, M) - 1) % M
    Z = ((3 * A + 1) * pow(inv2, 2, M)) % M
    D = (pow(3, s, M) * (Z + 1) * pow(inv2, s, M) - 1) % M
    X = ((3 * D + 1) * pow(inv2, f, M)) % M
    return X

def common_exists(r, s, f, lift=0, cap=3_000_000):
    K = r + s + 6
    M = 3 ** K
    xs = [start_X(r, s, f, U + 9 * lift, M) for U in (1, 4)]
    nodes = [0]
    def visit(xs, mod, left, g):
        for t in range(1, g + left + 1):
            ys = [(x * pow(2, t, mod) - 1) % mod for x in xs]
            if any(y % 3 for y in ys): continue
            nm = mod // 3
            us = [(y // 3) % nm for y in ys]
            h = g + 2 - t
            nodes[0] += 1
            if nodes[0] > cap: raise RuntimeError('cap')
            if t >= 2 and h > 0 and all(u % 3 != 2 for u in us): return True
            if left > 1 and all(u % 3 for u in us) and h + left - 1 > 0:
                if visit(us, nm, left - 1, h): return True
        return False
    return visit(xs, M, r + s + 3, f + 1 - r - s)

def predicted(r, s, f):
    if s == 0: return r <= 2 or (f >= 4 and r <= 4)
    if f == 2: return False
    if f == 3: return r == 1 or (s == 1 and r <= 3)
    return r == 1 or (s == 1 and r <= 3) or (s + r <= 4)

# A. exact table f=2,3,4, r<=16, s<=16, two different lifts of the class digits
okA = True; nA = 0; bad = []
for f in (2, 3, 4):
    for r in range(1, 17):
        for s in range(0, 17):
            a = common_exists(r, s, f, 0); b = common_exists(r, s, f, 1 + (r * 7 + s) % 5)
            if not (a == b == predicted(r, s, f)): okA = False; bad.append((f, r, s, a, b))
            nA += 1
chk('table for f=2,3,4 exact on r<=16, s<=16 (816 cases, two lifts each)', okA, (nA, bad[:5]))

# B. long runs: s=4f+8, 4f+9, f=3..10, r=1..6: common iff r=1
okB = True; nB = 0; badB = []
for f in range(3, 11):
    for s in (4 * f + 8, 4 * f + 9):
        for r in range(1, 7):
            try: a = common_exists(r, s, f)
            except RuntimeError: a = 'cap'
            if a != (r == 1): okB = False; badB.append((f, s, r, a))
            nB += 1
chk('long runs s=4f+8,4f+9 (f=3..10, r=1..6): common iff r=1 (96 cases)', okB, (nB, badB[:5]))

# C. r=1 positive for every f>=3 (f=5..9, s=0..12); f=2 with s>=1 never (r=1, s=1..12)
okC = all(common_exists(1, s, f) for f in range(5, 10) for s in range(0, 13)) and not any(common_exists(1, s, 2) for s in range(1, 13))
chk('r=1: common for f=5..9, s<=12; none for f=2, 1<=s<=12', okC)

# D. realisation after the cutoff and the backward identities
def realise(word):
    d = len(word); S = sum(word); D = S - d; L = d + 1
    mod = 3 ** (d + 4)
    # v_L numerator condition, via Fractions on v: choose i with v_L dyadic and = 6 mod 9
    def vs(i):
        G = [2 * i - 2 - D] + list(word)
        v = [F(4 ** i + 2, 3 * 4 ** i)]
        for t in G: v.append((2 ** t * v[-1] + 1) / 3)
        return G, v
    # solve 4^i = target mod 3^(d+4) by trying residues of i mod 3^(d+3) through the closed form
    A_ = 2 ** (D + 2); J = 3 ** d; E = 0
    for j, t in enumerate(word): E = (E << t) + 3 ** j
    target = None
    x4 = 1
    for i in range(3 ** (d + 3)):
        num = ((x4 + 2 + 3 * A_) << S) + 9 * A_ * E - 54 * A_ * J
        if num % mod == 0: target = i; break
        x4 = x4 * 4 % mod
    i = target; step = 3 ** (d + 3)
    while 2 * i <= D + 2 or 2 * i + 1 <= L + 6: i += step
    p = 2 * i + 1
    G, v = vs(i)
    ok = all(x.denominator & (x.denominator - 1) == 0 for x in v[1:]) and v[L].denominator == 1 and v[L] % 9 == 6
    out = [i, p]
    for c in (1, 7):
        M3 = 3 ** (L + 3)
        ws = ((3 ** (L + 1) * (c + 1) * pow(2, -L, M3) - 2) * pow(2, -p, M3)) % M3
        M4 = 3 ** (L + 4); H = 2; tgt = (1 + 3 * ws) % M4; x = 4 % M4
        while x != tgt: H += 2; x = x * 4 % M4
        w = ((1 << H) - 1) // 3
        qn = (w << p) + 2
        ok &= qn % 3 ** (L + 1) == 0
        q = qn // 3 ** (L + 1)
        ok &= q % 2 == 0 and ((q << L) - 1) % 9 == c
        z = I(w, p); ok &= z == 3 ** L * q - 1
        for _ in range(L): z = I(z, 1)
        ok &= z == (q << L) - 1 and z % 9 == c and I(z, 2) is not None and I(z, 2) % 3 != 2
        y = w
        for t in [1] + G:
            y = I(y, t)
            if y is None: ok = False; break
        ok &= y is not None and y % 9 == (1 if c == 1 else 4)
        # orbit of w reaches 1 by gap H: T-steps from w: (3w+1)/2^H = 1
        ok &= 3 * w + 1 == 1 << H
        out.append(H)
    return ok, out, G, v

def identities(G, v):
    L = len(G); r = 0
    while G[L - 1 - r] == 1: r += 1
    k = L - r
    if r == 0 or G[k - 1] != 2: return None
    s = 0
    while G[k - 2 - s] == 1: s += 1
    N = k - 1 - s; f = G[N - 1]
    m = (v[k] - 1) / 3 ** r
    ok = m.denominator == 1 and m > 0 and v[L] == 1 + 2 ** r * m and (2 ** r * m) % 9 == 5
    ok &= 4 * v[k - 1] == 2 + 3 ** (r + 1) * m and v[N] == 1 + F(3 ** s * (3 ** (r + 1) * m - 2), 2 ** (s + 2))
    extra = None
    if r == 1 and f == 2 and N >= 6:
        x = 9 * m - 2
        ok &= (x - (-1) ** (s + 1) * 2 ** (s + 3)) % 2 ** (s + 5) == 0 and m % 9 == 7
        extra = (N, s, int(m % 9), int(x % 2 ** (s + 5)))
    return ok, extra

src = {'2121': (115, 231, 9592, 5218), '211211': (13831, 27663, 55438, 16072), '31211': (423, 847, 17686, 30808),
       '311211': (10332, 20665, 47008, 7642), '411211': (283, 567, 40732, 1366), '22111': (6199, 12399, 13048, 26170),
       '32111': (3051, 6103, 34588, 8344), '311121': (45, 91, 45064, 5698), '411121': (16483, 32967, 63574, 24208),
       '11112121': (119263, 238527, 1002958, 648664)}
okD = True; same = 0; extras = []
for wd, row in src.items():
    ok, out, G, v = realise([int(ch) for ch in wd])
    okD &= ok; same += tuple(out) == row
    idt = identities(G, v)
    if idt is not None:
        okD &= idt[0]
        if idt[1]: extras.append((wd, idt[1]))
chk('realisation for the ten source suffixes: integral paths, classes 1 and 7, pair digits (1,4), w returns to 1', okD, extras)
chk('i, p, H_1, H_7 equal the source table in all ten rows', same == 10, same)
# more congruence tests: f=2, r=1, s>=1, N>=6
okE = True; nE = 0
random.seed(131)
for s in range(1, 3):
    for _ in range(3):
        pre = [random.choice([1, 1, 2, 3]) for _ in range(4)]
        if s == 1: pre[-1] = 1
        wd = pre + [2] + [1] * s + [2, 1]
        if len(wd) + 1 > 12: continue
        ok, out, G, v = realise(wd)
        idt = identities(G, v)
        okE &= ok and idt is not None and idt[0] and idt[1] is not None
        nE += 1
chk('congruence 9m=2+(-1)^(s+1)2^(s+3) mod 2^(s+5), m=7 mod 9 on further realised f=2, r=1 words (N>=6)', okE, nE)
# E. the contraction inequality and w_0 range
okF = all(F(1, 3) < (1 + F(2, 4 ** d)) / 3 < F(1, 2) for d in range(2, 40)) and F(7, 9) ** 3 < F(1, 2)
okF &= all((2 ** u * w + 1) * 9 <= 7 * 2 ** (u - 1) * w * 3 for u in range(1, 12) for w in range(3, 200))
chk('w_0 in (1/3,1/2) for d>=2, (7/9)^3<1/2, and w_a<=(7/9)2^(u-1)w_(a-1) for w_(a-1)>=3', okF)
print('SUMMARY', sum(res), 'PASS', len(res) - sum(res), 'FAIL')
