from fractions import Fraction as F
import time
t0 = time.time()
M = 2075*2**60; Q = 10**15; ALPHA_Q = 627*10**12   # alpha*Q
def words(maxn):
    ivs = [(F(1), F(2), 1, 0, 1, ())]; out = []
    for n in range(1, maxn + 1):
        new = []
        for (l, u, C, B, P, w) in ivs:
            th = F(3*P, 2*C)
            if u <= th: parts = [(l, u, 2)]
            elif l >= th: parts = [(l, u, 1)]
            else: parts = [(l, th, 2), (th, u, 1)]
            for (a_l, a_u, a) in parts: new.append((a_l, a_u, 2**a*C, 2**a*B + P, 3*P, w + (a,)))
        ivs = new
        for (l, u, C, B, P, w) in ivs: out.append(w)
    return out
W = words(30)
print("word-length pairs:", len(W))
def prefixes(word):
    C, B, P = 1, 0, 1; pre = [(C, B, P)]
    for a in word:
        C, B, P = 2**a*C, 2**a*B + P, 3*P; pre.append((C, B, P))
    return pre
def cost(word, n, mode):
    pre = prefixes(word)
    if mode == "ext": use = pre
    else: use = pre[:n+1]
    m = min(F(c, p) for (c, b, p) in use)
    total = 0
    for j in range(1, len(pre)):
        c, b, p = pre[j]
        den = c*M - b
        if den <= 0: return None
        # ceil(Q * m * p * M / (c M - b))
        num = Q*m.numerator*p*M; d = m.denominator*den
        r = -(-num//d)
        if j > n: r = min(r, Q)
        total += r
    return total
# single exit (k=1) at thresholds 3 and 4, with the appended step clipped at 1 (as in the census) and at cost 0
for a in (3, 4):
    pas = []; pas0 = []
    for w in W:
        n = len(w)
        ext = w + (a,)
        c = cost(ext, n, "orig")
        if c is not None and c <= ALPHA_Q*(n + 1): pas.append(n)
        # zero-cost appended step: subtract its clipped term
        pre = prefixes(ext); m = min(F(cc, pp) for (cc, bb, pp) in pre[:n+1])
        cc, bb, pp = pre[n+1]
        last = min(-(-(Q*m.numerator*pp*M)//(m.denominator*(cc*M - bb))), Q)
        if c is not None and c - last <= ALPHA_Q*(n + 1): pas0.append(n)
    print("exit", a, ": single-exit passes", len(pas), "lengths", sorted(set(pas)), " ; zero-cost single exit passes", len(pas0), "lengths", sorted(set(pas0)))
# soundness of the surrogate: heights increase with the valuations (monotone inverse map)
import random
random.seed(5); bad = 0; tests = 0
for _ in range(2000):
    v = random.randrange(M, 3*M)
    h = [F(v)]; g = [F(v)]
    for step in range(10):
        a_small = random.choice([1, 2]); a_big = a_small + random.choice([0, 1, 2, 5])
        h.append((2**a_small*h[-1] - 1)/3); g.append((2**a_big*g[-1] - 1)/3)
        tests += 1
        if g[-1] < h[-1]: bad += 1
print("monotonicity (larger valuations give larger heights) tested", tests, "steps, violations", bad)