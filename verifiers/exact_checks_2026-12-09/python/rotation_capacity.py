from fractions import Fraction as F
import time
t0 = time.time()
M = 2075*2**60; X = 5*M//4; Qb = 633460684368135; Q = 10**15
def words(n):
    # phase intervals: (l, u, C, B, P, word)
    ivs = [(F(1), F(2), 1, 0, 1, ())]
    for _ in range(n):
        new = []
        for (l, u, C, B, P, w) in ivs:
            th = F(3*P, 2*C)
            parts = []
            if u <= th: parts.append((l, u, 2))
            elif l >= th: parts.append((l, u, 1))
            else: parts.append((l, th, 2)); parts.append((th, u, 1))
            for (a_l, a_u, a) in parts:
                new.append((a_l, a_u, 2**a*C, 2**a*B + P, 3*P, w + (a,)))
        ivs = new
    return ivs
best = {}          # anchor -> max weight over all lengths
per = {}
for n in range(38, 51):
    ivs = words(n); cnt = 0; tot = 0; pos = 0
    for (l, u, C, B, P, w) in ivs:
        z = (B*pow(C, -1, P)) % P
        v = M + ((z - M) % P)
        if v % 2 == 0: v += P
        while v <= 4*M:
            ok = True; states = [v]; cur = v
            for a in w:
                cur = (2**a*cur - 1)//3
                states.append(cur)
            if min(states) < M or len(set(states)) != len(states): ok = False
            if ok:
                XW = min([X] + states)
                s = sum((Q*XW + y - 1)//y for y in states[1:])
                e = max(0, s - Qb*n)
                if e > 0:
                    pos += 1; tot += e
                    if best.get(v, 0) < e: best[v] = e
            cnt += 1
            v += 2*P
    per[n] = (pos, tot)
    print("length", n, "words", len(ivs), "anchors", cnt, "positive", pos, "sum of weights", tot, flush=True)
print("distinct positive anchors across lengths:", len(best), " exact sum of max weights:", sum(best.values()), " = %.15f" % (sum(best.values())/Q))
print("seconds", round(time.time()-t0, 1))