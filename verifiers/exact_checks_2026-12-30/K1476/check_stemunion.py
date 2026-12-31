# Own check of Codex StemUnion (initial-run meetings), written separately; source code not run.
# Usage: python -I -B check_stemunion.py
import sys
from fractions import Fraction as F
from math import log
res = []
def chk(name, ok, info=''):
    res.append(ok); print(('PASS ' if ok else 'FAIL ') + name, info); sys.stdout.flush()

def dh(h):
    d = 0
    while 2 ** (h + d) >= 3 ** d: d += 1
    return d

# ---- 1. offsets: forward construction vs the S-map criterion ----
RMAX = 17
def offsets_forward(R):
    # states c reached from 0 by D: c->2c+1, I: c->2c/3 (3|c, c>0); record (r, c) after a final I with least j
    best = {}
    stack = [(1, 1, 0)]  # after leading D: c=1, r=1, j=0 (leading idle I's deleted)
    seen = {}
    while stack:
        c, r, j = stack.pop()
        key = (c, r)
        if key in seen and seen[key] <= j: continue
        seen[key] = j
        if r < R: stack.append((2 * c + 1, r + 1, j))
        if c % 3 == 0 and c > 0:
            c2 = 2 * c // 3
            k2 = (c2, r)
            if k2 not in best or best[k2] > j + 1: best[k2] = j + 1
            stack.append((c2, r, j + 1))
    return best
def offsets_S(R):
    out = {}
    for r in range(1, R + 1):
        for c in range(2, 2 * (2 ** r - 1) // 3 + 1, 2):
            a = c + 1; ev = od = 0
            while a != 1 and ev <= r:
                if a % 2 == 0: a //= 2; ev += 1
                else: a = (3 * a - 1) // 2; od += 1
            if a == 1 and ev == r: out[(c, r)] = od
    return out
fw = offsets_forward(RMAX); sm = offsets_S(RMAX)
chk('offset lemma: forward words = S-map first-hit criterion, r<=17, with least j', fw == sm, len(sm))
cnt = [1] + [sum(1 for (c, r) in sm if r == rr) for rr in range(1, RMAX + 1)]
SRC_CNT = [1,0,1,0,1,1,2,2,5,7,10,14,22,36,54,70,105,158]
chk('offset counts r=0..17 equal source', cnt == SRC_CNT, cnt)
chk('offset counts <= 2^r/3 for r>=1', all(3 * cnt[r] <= 2 ** r for r in range(1, RMAX + 1)))
offs = {0: [(0, 0)]}
for (c, r), j in sm.items(): offs.setdefault(r, []).append((c, j))

# ---- 2. finite union through h=9 ----
H = 9
D = [dh(h) for h in range(0, 700)]
chk('d_h for h=0..9 = 1,2,4,6,7,9,11,12,14,16', D[:10] == [1,2,4,6,7,9,11,12,14,16])
words = {h: [] for h in range(H + 1)}   # (residue of v mod 3^d_h, length j+h+d)
def suffix(A, h, d, j):
    # noncrossed state; extend by D or I
    if h > H: return
    # I step
    if (A - 0) % 1 == 0:
        A2 = 2 * A; d2 = d + 1
        # integrality of the step is the congruence; residue computed at the end
        if 2 ** (h + d2) < 3 ** d2:
            if d2 == D[h]:
                mod = 3 ** d2
                rv = A2 * pow(2, -(h + d2), mod) % mod
                words[h].append((rv, j + h + d2))
        else:
            suffix(A2, h, d2, j)
    # D step
    if h + 1 <= H:
        suffix(2 * A + 3 ** d, h + 1, d, j)
for r in range(0, H + 1):
    for (c, j) in offs.get(r, []):
        suffix(c, r, 0, j)
cov = {}   # level d -> set of residues mod 3^d
SRC_ROWS = [(0,1,1,1,F(2,3),1),(1,2,1,1,F(5,9),3),(2,4,3,1,F(44,81),7),(3,6,11,4,F(392,729),10),(4,7,49,17,F(1159,2187),12),(5,9,191,64,F(10367,19683),16),(6,11,909,296,F(93007,177147),19),(7,12,4675,1486,F(277535,531441),22),(8,14,20505,6343,F(2491472,4782969),26),(9,16,105464,31973,F(22391275,43046721),30)]
def covered(rv, d):
    for dd, s in cov.items():
        if dd <= d and (rv % 3 ** dd) in s: return True
    return False
unc = F(1); rows = []; maxlen = 0; allj = []
for h in range(H + 1):
    d = D[h]; new = set()
    for rv, L in words[h]:
        maxlen = max(maxlen, L)
        if not covered(rv, d): new.add(rv)
    cov[d] = new
    unc -= F(len(new), 3 ** d)
    rows.append((h, d, len(words[h]), len(new), unc, maxlen))
chk('finite-union table h=0..9 equals source (words, new residues, uncovered, max length)', rows == SRC_ROWS, rows[-1])
# least j used
mj = 0
for r in range(1, H + 1):
    for (c, j) in offs.get(r, []): mj = max(mj, j)
chk('every offset with r<=9 needs meeting time j<=5', mj <= 5, mj)

# ---- 3. K1331 reproduction with reverse-length cutoffs ----
def unc_budget(B):
    cv = {}; u = F(1)
    for h in range(H + 1):
        d = D[h]; new = set()
        for rv, L in words[h]:
            if L > B: continue
            if any(dd <= d and (rv % 3 ** dd) in s for dd, s in cv.items()): continue
            new.add(rv)
        cv[d] = new; u -= F(len(new), 3 ** d)
    return u
kv = [unc_budget(B) for B in (4, 8, 10, 16, 20)]
chk('reverse budgets 4,8,10,16,20 give 5/9,44/81,392/729,10367/19683,30844/59049', kv == [F(5,9),F(44,81),F(392,729),F(10367,19683),F(30844,59049)], kv)
chk('least reverse length at h=10 is 10+d_10 = 28 > 20', 10 + D[10] == 28)

# ---- 4. frontier with covered-prefix discards ----
front = [0] * 16
def trace(A, h, d):
    # noncrossed state with h<=9; append I or D
    # I step
    A2 = 2 * A; d2 = d + 1
    mod = 3 ** d2
    rv = A2 * pow(2, -(h + d2), mod) % mod
    if not covered(rv, d2):
        if 2 ** (h + d2) < 3 ** d2:
            pass  # crossing at h<=9: belongs to the finite union
        else:
            trace(A2, h, d2)
    # D step
    if h + 1 == 10: front[d] += 1
    else: trace(2 * A + 3 ** d, h + 1, d)
for r in range(0, H + 1):
    for (c, j) in offs.get(r, []):
        trace(c, r, 0)
SRC_FRONT = [20,40,99,267,624,1365,2698,4857,8338,13146,19825,27308,31973,38316,31973,31973]
chk('frontier counts after the tenth D (d=0..15) equal source', front == SRC_FRONT, front)

# ---- 5. charging recursion ----
def lower(rows_to):
    slots = list(front); charge = F(0)
    for h in range(10, rows_to + 1):
        if h <= RMAX: slots[0] += cnt[h]
        dd = D[h]
        while len(slots) < dd + 1: slots.append(0)
        for i in range(dd):
            slots[i + 1] += slots[i]
        charge += F(slots[dd], 3 ** dd)
        slots = slots[:dd]          # remaining go on by one D
    # after the last row: weight W(h+1,i) = 4^-(h+1) (3/4)^i
    hh = rows_to + 1
    for i, s in enumerate(slots):
        charge += F(s) * F(1, 4 ** hh) * F(3, 4) ** i
    charge += F(1, 3 * 2 ** 17)
    return F(22391275, 43046721) - charge
lb80 = lower(80)
chk('80-row charge leaves > 0.51429084', lb80 > F(51429084, 10 ** 8), float(lb80))
lb600 = lower(600)
chk('600-row charge leaves > 0.51429116', lb600 > F(51429116, 10 ** 8), float(lb600))
chk('upper bound 22391275/43046721 < 0.52017', F(22391275, 43046721) < F(52017, 100000), float(F(22391275, 43046721)))
chk('covered fraction 20655446/43046721 = 1 - upper', F(20655446, 43046721) == 1 - F(22391275, 43046721))

# ---- 6. weight identity and tail inequalities ----
ok = all(F(1, 4 ** h) * F(3, 4) ** d == F(1, 4 ** (h + 1)) * F(3, 4) ** d + F(1, 4 ** h) * F(3, 4) ** (d + 1) for h in range(6) for d in range(6))
chk('W(h,d) = W(h+1,d) + W(h,d+1) and W = 3^-d (3^d/2^(h+d))^2', ok and all(F(1, 4 ** h) * F(3, 4) ** d == F(1, 3 ** d) * F(3 ** d, 2 ** (h + d)) ** 2 for h in range(6) for d in range(6)))
chk('W dominates the crossed cylinder: W(h,d)>=3^-d when 2^(h+d)<3^d', all(F(1, 4 ** h) * F(3, 4) ** D[h] >= F(1, 3 ** D[h]) for h in range(200)))
chk('omitted offsets r>17: sum (2^r/3) W(r,0) = sum (2^r/3) 4^-r = 1/(3*2^17) (partial sums below it)', all(sum(F(2 ** r, 3) * F(1, 4 ** r) for r in range(18, R)) < F(1, 3 * 2 ** 17) for R in (40, 200)) and F(1, 3) * F(1, 2 ** 17) == sum(F(1, 3 * 2 ** r) for r in range(18, 400)) + F(1, 3 * 2 ** 399))
chk('3^63 < 2^100', 3 ** 63 < 2 ** 100)
chk('8^1000 < 2^951 5^630 3^370', 8 ** 1000 < 2 ** 951 * 5 ** 630 * 3 ** 370)
chk('(8/5)(5/3)^0.37 < 2^0.951', log(8 / 5, 2) + 0.37 * log(5 / 3, 2) < 0.951, log(8 / 5, 2) + 0.37 * log(5 / 3, 2))
print('SUMMARY', sum(res), 'PASS', len(res) - sum(res), 'FAIL')
