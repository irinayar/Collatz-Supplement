# Own check of the ThreePrimes report GhostFibreMinusSeventeen (ghosts over the -17 cycle).
# Written separately from the source's ghost_basin_gen.py (not in its package), generalising my own
# check of K1471 (check_ghostfive.py) to an arbitrary cycle.
import sys, math
import numpy as np
results = []
def ok(name, cond, info=""):
    results.append((name, bool(cond)))
    print(("PASS " if cond else "FAIL ") + name + ("  " + str(info) if info else ""), flush=True)
L1, L2, L3 = math.log(1.5), math.log(2.0), math.log(3.0)
def T(n): return n // 2 if n % 2 == 0 else (3 * n + 1) // 2

def cycle_from(x0):
    c = [x0]
    while True:
        z = T(c[-1])
        if z == x0: return c
        c.append(z)

# ---------- 1. cycle data, slopes, descent lemma
C17 = cycle_from(-17)
ok("-17 cycle: 11 points, 7 odd", len(C17) == 11 and sum(x % 2 for x in C17) == 7, C17)
def min_slope(x0, P):
    c = cycle_from(x0); o = 0; best = None
    for j in range(1, P + 1):
        o += c[(j - 1) % len(c)] % 2
        s = (3 ** o, 2 ** j)
        if best is None or s[0] * best[1] < best[0] * s[1]: best = (s[0], s[1], j)
    return best
mins = {x: min_slope(x, 11) for x in (-17, -25, -37, -41, -61)}
for x, (a, b, j) in mins.items():
    g = math.gcd(a, b); print("info: from %d the smallest slope over one period is %d/%d at j=%d" % (x, a // g, b // g, j))
ok("smallest slopes 2187/2048 (j=11), 729/1024 (10), 243/512 (9), 27/64 (6), 9/32 (5) as in the source",
   [(mins[x][0], mins[x][1], mins[x][2]) for x in (-17, -25, -37, -41, -61)] ==
   [(2187, 2048, 11), (729, 1024, 10), (243, 512, 9), (27, 64, 6), (9, 32, 5)])
# all slopes from -17 exceed 1 for every j (period argument checked for j <= 11*40)
o = 0; allpos = True
for j in range(1, 441):
    o += C17[(j - 1) % 11] % 2
    allpos &= 3 ** o > 2 ** j
ok("every forward slope from -17 exceeds 1 for j <= 440 (and the period gain 2187/2048 > 1 gives all j)", allpos and 3 ** 7 > 2 ** 11)
# descent lemma check on integers: for x0=-25, j=10, s=729/1024: T^10(n) = s n + c on n = -25 mod 2^10
def Tj(n, j):
    for _ in range(j): n = T(n)
    return n
good = True
for x0, (a, b, j) in [(x, mins[x]) for x in (-25, -37, -41, -61)]:
    cst = (Tj(x0, j) * b - a * x0)  # c*b
    for k in range(1, 400):
        n = x0 + k * 2 ** j
        good &= Tj(n, j) * b == a * n + cst
ok("descent lemma: on n = x0 mod 2^j, T^j(n) = (3^o/2^j) n + c exactly for x0 = -25,-37,-41,-61 (400 members each)", good)

o_j = [0]; B_j = [0.0]
for j in range(1, 11 * 4000 + 12):
    o_j.append(o_j[-1] + C17[(j - 1) % 11] % 2); B_j.append(o_j[-1] * L3 - j * L2)
CYCIDX = {x: k for k, x in enumerate(C17)}

# ---------- 2. capped fixed point
def solve(delta, iters, GMAX):
    K = int(round(GMAX / delta)); G = -delta * np.arange(K + 1)
    h = np.minimum(1.0, np.exp(2 * G)); A = int(math.ceil((GMAX + L1) / L2)) + 3
    def F_at(harg, hcur):
        idx = np.floor(-harg / delta - 1e-9).astype(np.int64)
        out = np.empty_like(harg); pos = idx < 0; far = idx > K; mid = ~pos & ~far
        out[pos] = 1.0; out[far] = np.exp(2 * harg[far]); out[mid] = hcur[idx[mid]]
        return out
    te = sum(4.0 ** -a for a in range(A, A + 80) if a % 2 == 0); to = sum(4.0 ** -a for a in range(A, A + 80) if a % 2 == 1)
    for _ in range(iters):
        se = np.zeros(K + 1); so = np.zeros(K + 1)
        for a in range(A):
            val = F_at(G + L1 - a * L2, h)
            if a % 2 == 0: se += val
            else: so += val
        se += np.exp(2 * (G + L1)) * te; so += np.exp(2 * (G + L1)) * to
        h = np.minimum(h, (np.minimum(1.0, se) + np.minimum(1.0, so)) / 3.0)
    return h, F_at, K, delta
AMAX = 160
def capped(Gend, par, FS):
    if par is None: return 0.0
    h, F_at, K, d = FS
    a = np.arange(par, AMAX, 2)
    return min(1.0, float(F_at(Gend + L1 - a * L2, h).sum()))
def parity_of(s):
    s %= 3
    return None if s == 0 else (0 if s == 2 else 1)

# ---------- 3. basin census, array memo for |z| <= M
M = 10 ** 6
OTHER = {-1, -2, -5, -7, -10, 0}
mo = np.full(M + 1, -2, dtype=np.int32); me = np.zeros(M + 1, dtype=np.int32); mi = np.zeros(M + 1, dtype=np.int8)
# mo = -2 unknown, -1 other attractor
def walk(u):
    path = []; z = u
    while True:
        if z in CYCIDX: res = (0, 0, CYCIDX[z]); break
        if z in OTHER: res = None; break
        if -z <= M and mo[-z] != -2:
            res = None if mo[-z] == -1 else (int(mo[-z]), int(me[-z]), int(mi[-z])); break
        path.append(z); z = T(z)
    for z in reversed(path):
        if res is not None:
            o_, e_, i_ = res
            res = (o_ + 1, e_, i_) if z % 2 else (o_, e_ + 1, i_)
        if -z <= M:
            if res is None: mo[-z] = -1
            else: mo[-z], me[-z], mi[-z] = res
    return res
Bs = []
for u in range(-3, -M - 1, -2):
    if u in CYCIDX: continue
    r = walk(u)
    if r is not None: Bs.append((u,) + r)
ent = sorted(set(b[3] for b in Bs))
ok("basin census: 174385 odd basin integers of the -17 cycle with |u| <= 10^6 (source)", len(Bs) == 174385, len(Bs))
ok("entry positions 1,2,3,4,6,7,8,10 (source)", ent == [1, 2, 3, 4, 6, 7, 8, 10], ent)
print("info: longest path (o+e) %d (source 345)" % max(b[1] + b[2] for b in Bs))

# ---------- 4. weight lemma, S_i(v), tails
pis = [1.0]
for m in range(1, 20001): pis.append(pis[-1] * (1 + 1 / (6 * m + 2)))
ok("Lemma weight (sharper pi): (3/2)^o 2^-e <= |x_i| pi(o)/|u| on all enumerated basin integers",
   all(o_ * L1 - e_ * L2 <= math.log(abs(C17[i_]) * pis[o_] / abs(u)) + 1e-12 for u, o_, e_, i_ in Bs))
cper = math.log(2187 / 2048); r = math.exp(-2 * cper)
def S(i, v):
    best = 0.0
    for o_ in range(1, 20001):
        # j = i + 11 q, j >= 1, o_j = o_i + 7 q >= o_ - v
        qmin = 0 if i >= 1 else 1
        need = o_ - v - o_j[i]
        q0 = max(qmin, -(-need // 7)) if need > 0 else qmin
        s = math.exp(-2 * B_j[i]) * r ** q0 / (1 - r)
        best = max(best, pis[o_] ** 2 * s)
    return best
Sv = {(i, v): S(i, v) for i in range(11) for v in range(7)}
far = max(abs(C17[i]) * math.sqrt(Sv[i, v]) for i in range(11) for v in range(7))
ok("t-free certificates impossible beyond M: max |x_i| sqrt(S_i(v)) = %.1f < 10^6" % far, far < M)
def tailb(v, Mx): return 12 / 5 * sum(C17[i] ** 2 * Sv[i, v] for i in range(11)) / (2 * (Mx - 1))
print("info: basin tails at M=1e6: " + " ".join("%.4f" % tailb(v, M) for v in range(7)) + " (source 0.0589..0.0659)")

# ---------- 5. slice bounds
def route2(v, u0, Blist, FS):
    tfree = False; tot = 0.0
    for u, o_, e_, i_ in Blist:
        j = i_ if i_ >= 1 else 11
        while o_j[j] + v < o_: j += 11
        G = o_ * L1 - e_ * L2 - B_j[j]
        if G > 0: tfree = True
        if o_j[j] + v == o_:
            tot += capped(G, parity_of(u + pow(2, (o_ + e_ - j) % 2, 3) * u0), FS)
    return tot, tfree
E0 = 30
def route3(v, u0, FS):
    x0 = -17
    if v == 0: return capped(0.0, parity_of(x0 + u0), FS), False
    tot = 0.0; tfree = False
    stack = [(x0, 0, 0)]  # value, #O, #D
    while stack:
        z, k, e = stack.pop()
        if e < E0: stack.append((2 * z, k, e + 1))
        if z % 3 == 2:
            z2 = (2 * z - 1) // 3; k2 = k + 1; G = k2 * L1 - e * L2
            if G > 0: tfree = True
            if k2 == v: tot += capped(G, parity_of(z2 + pow(2, (k2 + e) % 2, 3) * u0), FS)
            else: stack.append((z2, k2, e))
    tail = sum(math.comb(e + v + 1, v + 1) * 12 / 5 * (9 / 4) ** (v + 1) * 4.0 ** -e for e in range(E0 + 1, 2000))
    return tot + tail, tfree
src = {(0, 2): 0.218412, (1, 2): 0.163245, (2, 1): 0.139414, (2, 2): 0.279436, (3, 2): 0.420761, (4, 1): 0.154884,
       (4, 2): 0.150238, (5, 1): 0.191715, (5, 2): 0.127228, (6, 1): 0.175577, (6, 2): 0.364553}
full = [(0, 1), (1, 1), (3, 1)]
FS1 = solve(0.001, 60, 22.0)
bnd = {}
for v in range(7):
    for u0 in (1, 2):
        t2, tf2 = route2(v, u0, Bs, FS1); t3, tf3 = route3(v, u0, FS1)
        b = min(1.0, t2 + t3 + tailb(v, M)); bnd[v, u0] = 1.0 if (tf2 or tf3) else b
        print("info: slice (%d,%d): basin %.6f  j=0 %.6f  tail %.4f  bound %.6f  t-free %s/%s" % (v, u0, t2, t3, tailb(v, M), bnd[v, u0], tf2, tf3), flush=True)
        if (v, u0) in src:
            ok("slice (%d,%d): no t-free certificate, my bound %.6f <= source %.6f + 1e-5" % (v, u0, bnd[v, u0], src[v, u0]),
               not tf2 and not tf3 and bnd[v, u0] <= src[v, u0] + 1e-5)
ok("slices (0,1),(1,1),(3,1) covered (bound 1) as in the source", all(bnd[s] >= 1.0 for s in full))
# v >= 7: backward word once round the cycle is t-free (7 O, 4 D)
z = -17; word = []
for k in range(11):
    pred = C17[(-k - 1) % 11]  # backward along the cycle
    word.append('O' if pred % 2 else 'D'); z = pred
ok("backward word once round the cycle: 7 O, 4 D, gain log(2187/2048) > 0, legal on integers",
   word.count('O') == 7 and word.count('D') == 4 and 7 * L1 - 4 * L2 > 0)
lost = sum(3 ** (-v - 1) * bnd[v, u0] for v in range(7) for u0 in (1, 2))
ghost = 1 - lost - 3 ** -7
ok("ghost measure of {-17} x Z_3 >= %.6f >= 0.4291 (source 0.429163; the v>=7 slices have measure 3^-7, not 3^-9)" % ghost, ghost >= 0.4291)
print("info: with the source's printed 3^-9 the bound would read %.6f" % (1 - lost - 3 ** -9))

# ---------- 6. the -5 recheck with the sharper pi (as the source claims 0.457887)
# (done in check_ghostfive.py with the weaker pi; here only the tail factor changes)

# ---------- 7. class arithmetic for the corollary
def cls(x0): return {(x0 % 2 ** K, K) for K in range(2, 14)}
A1, A5, A17 = cls(-1), cls(-5), cls(-17)
new17 = sorted((r_, K) for r_, K in A17 - A1 - A5)
ok("classes 2^K-17 mod 2^K, K=2..13: 12 classes, 9 new against -1 and -5, 23 from -1,-5, 32 distinct",
   len(A17) == 12 and len(new17) == 9 and len(A1 | A5) == 23 and len(A1 | A5 | A17) == 32,
   [("%d mod 2^%d" % x) for x in new17])
print("SUMMARY", sum(1 for _, c in results if c), "PASS", sum(1 for _, c in results if not c), "FAIL")
