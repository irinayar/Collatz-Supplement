# Own check of Codex BinaryTernaryTheory Phase 130 (block before the exceptional pair), written separately.
import sys, random
from fractions import Fraction as F
res = []
def chk(name, ok, info=''):
    res.append(bool(ok)); print(('PASS ' if ok else 'FAIL ') + name, info); sys.stdout.flush()
def I(v, t):
    u = (v << t) - 1
    return u // 3 if u % 3 == 0 else None

# ---- A. block replacement for h>=3 on actual integers ----
random.seed(130)
okA = True; nA = 0
for r in range(1, 11):
    for h in range(3, 11):
        for U in (1, 4):
            found = 0
            for s in range(2, 200000, 2):
                Y = (s << r) - 1
                if Y % 9 != U: continue
                A = 3 ** r * s - 1
                if (3 * A + 1) % (1 << h): continue
                Z = (3 * A + 1) >> h
                # original block
                x = I(Z, h); assert x == A
                for _ in range(r): x = I(x, 1)
                assert x == Y
                # replacement
                if r == 1: word = [h - 2, 2]
                else: word = [h - 2, 2] + [1] * (r - 2) + [3]
                x = Z
                for t in word:
                    x = I(x, t)
                    if x is None: okA = False; break
                if x is None: break
                want = (Y - 1) // 2 if r == 1 else 2 * Y - 1
                margin_change = sum(2 - t for t in word) - sum(2 - t for t in [h] + [1] * r)
                okA &= (x == want and x % 4 == 1 and x % 3 != 2 and len(word) == r + 1
                        and margin_change == (1 if r == 1 else -1))
                nA += 1; found += 1
                if found >= 3: break
chk('h>=3: replacement (h-2,2) / (h-2,2,1^(r-2),3) is legal, ends at (Y-1)/2 resp. 2Y-1, 1 mod 4, not 2 mod 3, same gap count, margin 3+1 resp. 3-1', okA, nA)

# ---- B. exhaustive block comparison ----
def block(r, h, extra=2):
    M = 3 ** (r + 3 + extra)
    inv2 = pow(2, -1, M)
    Zs = []
    for U in (1, 4):
        Y = U  # representative mod 9 suffices: A+1 = (3/2)^r (Y+1) is then fixed mod 3^(r+2)
        A = (3 ** r * (Y + 1) * pow(inv2, r, M) - 1) % M
        Z = ((3 * A + 1) * pow(inv2, h, M)) % M
        Zs.append(Z)
    common = []; solo = []
    def visit(xs, mod, left, margin, word):
        for t in range(1, margin + left + 1):
            ys = []
            for x in xs:
                u = (x * pow(2, t, mod) - 1) % mod
                ys.append(u)
            ok = [y % 3 == 0 for y in ys]
            if not all(ok): continue
            nm = mod // 3
            us = [y // 3 % nm for y in ys]
            g = margin + 2 - t
            w2 = word + [t]
            if t >= 2 and g > 0:
                n = sum(1 for u in us if u % 3 != 2)
                if n == 2: common.append(w2)
                elif n == 1: solo.append(w2)
            if left > 1: visit(us, nm, left - 1, g, w2)
    visit(Zs, M, r + 2, 3 - r - (2 - h), [])
    return common, solo
okB2 = True; okB3 = True; nB = 0
for r in range(1, 25):
    for h in range(2, 11):
        c, s = block(r, h)
        nB += 1
        if h == 2:
            okB2 &= (len(c) == 0 and sorted(s) == sorted([[2] + [1] * r + [2], [2] + [1] * r + [4]]))
        else:
            okB3 &= len(c) > 0
chk('h=2: no common nonempty continuation from Z; the only one-sided ones are the full run + final 2 or 4 (r<=24)', okB2)
chk('h>=3: a common continuation exists (r<=24, h<=10)', okB3, nB)
# robustness: precision independent of the extra ternary digits
okE = all(block(r, h, 0) == block(r, h, 3) for r in range(1, 9) for h in range(2, 7))
chk('block results unchanged when the modulus is raised from 3^(r+3) to 3^(r+6)', okE)

# ---- C. arbitrarily long examples, r=1..6 ----
SRC = {1: (66, 1018, 532), 2: (579, 1828, 3286), 3: (255, 9604, 5230), 4: (6330, 8146, 21268), 5: (18723, 104374, 65008), 6: (7788, 248716, 12520)}
okC = True; info = []
for r, (i, H1, H7) in SRC.items():
    L = r + 2; p = 2 * i + 1
    okC &= ((2 ** r * (pow(4, i, 3 ** (r + 5)) - 10) - 270 * 3 ** r) % 3 ** (r + 5) == 0) and p > L + 6
    for c, H in ((1, H1), (7, H7)):
        M = 3 ** (L + 4)
        w0 = (3 ** (L + 1) * (c + 1) * pow(2, -L, M) - 2) * pow(2, -p, M) % 3 ** (L + 3)
        # least positive even H with 2^H = 1+3 w0 mod 3^(L+4)
        Hm = next(k for k in range(2, 2 * 3 ** (L + 4) + 3, 2) if pow(2, k, M) == (1 + 3 * w0) % M)
        w = ((1 << H) - 1) // 3
        q, rem = divmod((w << p) + 2, 3 ** (L + 1))
        y0 = (q << L) - 1
        x = I(w, p); good = (Hm == H and rem == 0 and q % 2 == 0 and y0 % 9 == c and 3 * w + 1 == 1 << H)
        for _ in range(L): x = I(x, 1)
        good &= (x == y0) and I(y0, 2) % 4 == 1
        v = I(I(w, 1), 2 * i - 3); v = I(v, 2)
        for _ in range(r): v = I(v, 1)
        good &= v is not None and v % 9 == (1 if c == 1 else 4)
        a, b = (2, 4) if c == 1 else (4, 2)
        good &= I(v, a) % 3 != 2 and I(v, b) % 3 == 2
        # margin of the alternative at Y: B=3 (first gap 1 = p-2i, loss of the rest 2i-3)
        good &= sum(t - 1 for t in [2 * i - 3, 2] + [1] * r) == 2 * i - 3
        okC &= good
    info.append((r, i, p))
chk('examples r=1..6: congruence for i, p>L+6, least even H, q even, y0=c mod 9, base path, alternative word ends at U=1 resp. 4, one-sided finals', okC, info)
# formulas v_1, v_2, v_L
okV = True
for r, (i, _, _) in SRC.items():
    L = r + 2
    v = F(4 ** i + 2, 3 * 4 ** i)
    ts = [2 * i - 3, 2] + [1] * r
    vs = []
    for t in ts:
        v = (2 ** t * v + 1) / 3; vs.append(v)
    okV &= vs[0] == F(4 ** i + 26, 72) and vs[1] == F(4 ** i + 44, 54) and vs[-1] == 1 + F(2 ** r * (4 ** i - 10), 54 * 3 ** r)
    okV &= all(x.denominator & (x.denominator - 1) == 0 for x in vs) and vs[-1].denominator == 1 and vs[-1] % 9 == 6
chk('v_1=(4^i+26)/72, v_2=(4^i+44)/54, v_L=1+2^r(4^i-10)/(54*3^r)=6 mod 9, all dyadic', okV)
okZ = True
for c in (1, 7):
    q9 = (c + 1) * pow(2, -1, 9)  # placeholder check below
for L in range(3, 12):
    for c in (1, 7):
        q = (c + 1) * pow(2, -L, 9) % 9
        zL = (pow(2, L - 3, 9) * q - 6) % 9
        okZ &= zL == (1 if c == 1 else 4)
chk('z_L = (c+1)/8 - 6 mod 9 gives the pair (1,4)', okZ)

# ---- D. C <= L+4: common words of at most three gaps, gain >= -1 ----
MOD = 3 ** 7
okD = True
for w in range(1, MOD, 2):
    if w % 3 == 0: continue
    best = None
    def srch(x, mod, depth, gain):
        global best
        for t in range(1, 6):
            u = (x * pow(2, t, mod) - 1) % mod
            if u % 3: continue
            nm = mod // 3; y = u // 3 % nm; g = gain + 2 - t
            if t >= 2 and y % 3 != 2 and g >= -1:
                best = g if best is None else max(best, g)
            if depth < 3: srch(y, nm, depth + 1, g)
    srch(w, MOD, 1, 0)
    okD &= best is not None
chk('every unit w mod 3^7 has a normalizing word of at most 3 gaps and gain >= -1 (depends on w mod 27 only)', okD)
okD2 = True
for L in range(2, 12):
    for p in range(2, 30):
        ws = set()
        for c in (1, 7):
            M = 3 ** (L + 3)
            q = (c + 1) * pow(2, -L, 9) % 9
            # w mod 81 depends on q mod 3^(4-(L+1)) only
            w = (3 ** (L + 1) * q - 2) * pow(2, -p, 81) % 81
            ws.add(w)
        okD2 &= len(ws) == 1
chk('for L>=2 the two class endpoints w agree mod 81', okD2)

# ---- E. size bound ----
chk('2^66 < 3^42', 2 ** 66 < 3 ** 42)
okE2 = True
from math import log
for L in range(67, 2000):
    # m even >= 2: 2*3^(r+1) <= 2^L - 2 -> largest r
    r = 0
    while 2 * 3 ** (r + 2) <= 2 ** L - 2: r += 1
    okE2 &= (L - r) >= 27
    rr = 0
    while 3 ** (rr + 2) <= 2 ** L - 2: rr += 1
    okE2 &= (L - rr) >= 4
chk('L>=67: m>=1 gives k>=4, then m even gives k>=27 (checked L=67..1999)', okE2)
okI = True
for _ in range(2000):
    ts = [random.randint(1, 6) for _ in range(random.randint(1, 12))]
    i = random.randint(2, 30)
    v = F(4 ** i + 2, 3 * 4 ** i); S = 0
    for j, t in enumerate(ts, 1):
        v = (2 ** t * v + 1) / 3; S += t
        okI &= v <= 2 ** (S - j)
chk('v_j <= 2^(S_j-j) on random gap words', okI)
print('SUMMARY', sum(res), 'PASS', len(res) - sum(res), 'FAIL')
