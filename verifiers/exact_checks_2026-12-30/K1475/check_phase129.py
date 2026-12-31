# Own check of Codex Phase 129 (seven terminal cases; C = max(P_1,P_7) through L = 66).
# Written separately in Python, not ported from the source's JavaScript (Node is not installed here).
# Search: the Phase 128 p-by-p DFS over words from the endpoint residues w_1, w_7 (mod 3^{L+3}), both classes in
# parallel, now with my own loss-table pruning (stated and proved in the comment at `prune`).
import sys, time
sys.setrecursionlimit(10000)
results = []
def ok(name, cond, info=""):
    results.append((name, bool(cond)))
    print(("PASS " if cond else "FAIL ") + name + ("  " + str(info) if info else ""), flush=True)

# ---------- 1. terminal table ----------
units = [1, 2, 4, 5, 7, 8]
ok("U' = U + 6*2^{-B} mod 9 equals U+3 (B odd), U+6 (B even)",
   all((6 * pow(2, -B, 9)) % 9 == (3 if B % 2 else 6) for B in range(1, 40)))
def terminal(B, U):
    """classes accepted with a final gap t in [2,B+1]: returns (set of t accepting 1 only, 7 only, both)."""
    U7 = (U + 6 * pow(2, -B, 9)) % 9
    one, sev, both = [], [], []
    for t in range(2, B + 2):
        if (pow(2, t, 9) * U - 1) % 3: continue
        d1 = ((pow(2, t, 9) * U - 1) % 9) // 3
        d7 = ((pow(2, t, 9) * U7 - 1) % 9) // 3
        a1, a7 = d1 != 2, d7 != 2
        if a1 and a7: both.append(t)
        elif a1: one.append(t)
        elif a7: sev.append(t)
    return U7, one, sev, both
rows = []
# B=1,2 all units; B=3 only U = 1 mod 3 (least last gap 2): for B>=3 with least last gap 3, and for B>=4, the
# deletion arguments of the completeness proof give a shorter common word, so only these cases remain.
extra = []
for B in (1, 2, 3, 4):
    for U in units:
        U7, one, sev, both = terminal(B, U)
        if (one or sev) and not both and (B == 4 or (B == 3 and U % 3 == 2)): extra.append((B, U))
        if B == 4 or (B == 3 and U % 3 == 2): continue
        if (one or sev) and not both:
            rows.append((B, U, U7, tuple(one), tuple(sev)))
SRC_ROWS = [(1, 1, 4, (2,), ()), (1, 4, 7, (), (2,)), (2, 2, 8, (), (3,)), (2, 4, 1, (), (2,)),
            (2, 5, 2, (3,), ()), (2, 7, 4, (2,), ()), (3, 1, 4, (2,), (4,))]
ok("for B=1,2,3 the one-sided-without-common terminal cases are exactly the source's seven rows",
   sorted(rows) == sorted(SRC_ROWS), rows)
print("info: one-sided terminal arithmetic that the deletion arguments remove (B,U):", extra)
ok("B=3 with U=1 mod 3 has two legal last gaps 2,4 and only U=1 lacks a common choice",
   [U for U in (1, 4, 7) if not terminal(3, U)[3]] == [1])

# ---------- 2. search ----------
def w_res(L, c, p, M):
    inv2 = pow(2, -1, M)
    return (3 ** (L + 1) * (c + 1) * pow(inv2, L, M) - 2) * pow(inv2, p, M) % M

H = 11
# D[k][x], x mod 3^{k+1}: least total loss sum(t-1) over k consecutive steps x -> (2^t x - 1)/3 that stay integral
# and keep a unit (nonzero mod 3) value after every step. 99 = impossible.
D = [[0 if x % 3 else 99 for x in range(3)]]
for k in range(1, H + 1):
    m = 3 ** (k + 1); prev = D[k - 1]; mp = 3 ** k; row = [99] * m
    for x in range(m):
        if x % 3 == 0: continue
        best = 99; z = x
        for t in range(1, 99):
            if t - 1 >= best: break
            z = z * 2 % m
            if z % 3 != 1: continue
            u = (z - 1) // 3
            if u % 3 == 0: continue
            best = min(best, t - 1 + prev[u % mp])
        row[x] = best
    D.append(row)

def words_at(L, p, pred, prune=True, first=None, cap=3_000_000_000):
    """Stop at the first accepted word whose class mask satisfies pred (1: class 1, 2: class 7, 3: both)."""
    M = 3 ** (L + 3)
    v1, v7 = w_res(L, 1, p, M), w_res(L, 7, p, M)
    goal = L + 3 - p
    nodes = [0]; hit = [None]
    def rec(a, b, r, g, word):
        nodes[0] += 1
        if nodes[0] > cap: raise RuntimeError("cap")
        # prune: S = g + r - goal is the largest total loss a completion may have. A completion with m <= r steps
        # needs loss <= S-(r-m), and its last gap costs >= 1, so m <= r-S is impossible. Hence with
        # k = min(H, r-S, r-1) > 0 the next k steps are all continuing (integral, unit) and cost >= D_k, and
        # the last step costs >= 1 more: no completion if D_k >= S (tested on both class residues).
        S = g + r - goal
        if prune and word:
            k = min(H, r - S, r - 1)
            if k > 0:
                mk = 3 ** (k + 1)
                if D[k][a % mk] >= S and D[k][b % mk] >= S: return False
        za, zb = a, b
        for t in range(1, g + 2 + (r - 1) - goal + 1):
            za = za * 2 % M; zb = zb * 2 % M
            if za % 3 != 1: continue
            if first is not None and not word and t != first: continue
            assert zb % 3 == 1
            ua, ub = (za - 1) // 3, (zb - 1) // 3
            h = g + 2 - t
            if t >= 2 and h >= goal:
                mask = (1 if ua % 3 != 2 else 0) + (2 if ub % 3 != 2 else 0)
                if mask and pred(mask):
                    hit[0] = (mask, word + [t], ua % 3, ub % 3, h); return True
            if r > 1 and ua % 3 != 0:
                assert ub % 3 != 0
                if rec(ua, ub, r - 1, h, word + [t]): return True
        return False
    rec(v1, v7, L + 2, 0, [])
    return hit[0], nodes[0]

A1 = lambda m: m & 1 == 1
A7 = lambda m: m & 2 == 2
BOTH = lambda m: m == 3
def cutoffs(L, P1, P7, prune=True):
    good = True; n = 0; wit = {}
    for key, pr, P in (("1", A1, P1), ("7", A7, P7)):
        if P - 1 >= 2:
            h, k = words_at(L, P - 1, pr, prune); good &= h is None; n += k
        h, k = words_at(L, P, pr, prune); good &= h is not None; n += k; wit[key] = h
    h, k = words_at(L, max(P1, P7), BOTH, prune); good &= h is not None; n += k; wit["C"] = h
    return good, n, wit

SRC = {}
for lo, hi, a, b, c in [(1,1,3,3,3),(2,3,6,6,6),(4,4,7,7,7),(5,8,9,9,9),(9,9,12,12,12),(10,18,13,13,13),
                        (19,24,19,19,19),(25,31,25,25,25),(32,33,27,27,27),(34,35,31,31,31),(36,36,33,31,33),
                        (37,37,31,33,33),(38,41,33,33,33),(42,42,33,37,37),(43,43,37,33,37),(44,46,37,37,37),
                        (47,53,39,39,39),(54,62,43,43,43),(63,64,45,45,45),(65,65,45,51,51),(66,66,55,45,55)]:
    for L in range(lo, hi + 1): SRC[L] = (a, b, c)
ok("source table covers L=1..66 with C = max(P_1,P_7) in every row",
   sorted(SRC) == list(range(1, 67)) and all(c == max(a, b) for a, b, c in SRC.values()))

# pruning sanity: pruned and unpruned searches agree on all boundary tests for L <= 30
agree = True
for L in range(1, 31):
    P1, P7, C = SRC[L]
    for p in sorted({P1 - 1, P1, P7 - 1, P7} - {1}):
        for pr in (A1, A7, BOTH):
            agree &= (words_at(L, p, pr, True)[0] is None) == (words_at(L, p, pr, False)[0] is None)
ok("pruned and unpruned searches agree on every boundary test for L=1..30 (3 predicates each)", agree)

table = {}; allok = True; tot = 0; WIT = {}
for L in range(1, 67):
    P1, P7, C = SRC[L]
    t0 = time.time(); good, n, wit = cutoffs(L, P1, P7); tot += n
    allok &= good; WIT[L] = wit
    if good: table[L] = (P1, P7, max(P1, P7))
    print("L=%d %s nodes %d  %.1fs" % (L, "ok" if good else "FAIL", n, time.time() - t0), flush=True)
ok("boundary tests confirm P_1, P_7 and a common word at max(P_1,P_7) for every L=1..66", allok and len(table) == 66,
   "total nodes %d" % tot)
splits = [L for L in table if table[L][0] != table[L][1]]
ok("single-sided cases at L=36,37,42,43,65,66 only", splits == [36, 37, 42, 43, 65, 66], splits)
# (B,U) of each single-sided witness: B = s + t - 1 with s = gain - (G+1), U from the class-1 digit and t
BU = []
for L in splits:
    P1, P7, C = table[L]; key = "1" if P1 < P7 else "7"
    mask, w, d1, d7, h = WIT[L][key]
    s = h - (L + 3 - (P1 if key == "1" else P7)); t = w[-1]; B = s + t - 1
    Us = [U for U in units if (pow(2, t, 9) * U - 1) % 3 == 0 and ((pow(2, t, 9) * U - 1) % 9) // 3 == d1
          and ((pow(2, t, 9) * (U + 6 * pow(2, -B, 9)) - 1) % 9) // 3 == d7]
    i = ((P1 if key == "1" else P7) - w[0]) // 2
    BU.append((L, B, tuple(Us), i, len(w)))
print("info: (L, B, U candidates, i, gaps):", BU)
ok("(B,U) of the single-sided witnesses equal the source's (1,4),(1,1),(2,7),(1,4),(2,7),(1,4)",
   [(b, u) for _, b, u, _, _ in BU] == [(1, (4,)), (1, (1,)), (2, (7,)), (1, (4,)), (2, (7,)), (1, (4,))])
def min_i(L, p, pr):
    for i in range(1, (p - 1) // 2 + 1):
        if words_at(L, p, pr, True, first=p - 2 * i)[0] is not None: return i
mi = {L: (min_i(L, min(table[L][:2]), A1 if table[L][0] < table[L][1] else A7), min_i(L, table[L][2], BOTH))
      for L in (65, 66)}
ok("least i: earlier witness i=22 and common witness i=25 (L=65), 27 (L=66)", mi == {65: (22, 25), 66: (22, 27)}, mi)
print("TABLE " + " ".join("%d:%d/%d/%d" % ((L,) + table[L]) for L in table))
print("SUMMARY", sum(1 for _, c in results if c), "PASS", sum(1 for _, c in results if not c), "FAIL")
