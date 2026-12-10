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
for mode in ("orig", "ext"):
    print("mode", mode)
    for a in range(3, 13):
        passed = 0; maxk = 0
        for w in W:
            n = len(w)
            for k in range(1, 25):
                ext = w + (a,) + (1,)*(k-1)
                c = cost(ext, n, mode)
                if c is not None and c <= ALPHA_Q*(n + k):
                    passed += 1; maxk = max(maxk, k); break
        print("  exit >=", a, ": passing pairs", passed, "max successors", maxk)
print("seconds", round(time.time()-t0, 1))