from fractions import Fraction as F
import time, sys
t0 = time.time()
M = 2075*2**60; X = 5*M//4; Qb = 633460684368135; Q = 10**15
NMAX = int(sys.argv[1]) if len(sys.argv) > 1 else 150
# build the words incrementally: intervals at length n are refinements of those at n-1
ivs = [(F(1), F(2), 1, 0, 1, ())]
found = {}
def step(ivs):
    new = []
    for (l, u, C, B, P, w) in ivs:
        th = F(3*P, 2*C)
        if u <= th: parts = [(l, u, 2)]
        elif l >= th: parts = [(l, u, 1)]
        else: parts = [(l, th, 2), (th, u, 1)]
        for (a_l, a_u, a) in parts: new.append((a_l, a_u, 2**a*C, 2**a*B + P, 3*P, w + (a,)))
    return new
for n in range(1, NMAX + 1):
    ivs = step(ivs)
    if n < 49: continue
    cnt = 0; pos = 0
    for (l, u, C, B, P, w) in ivs:
        z = (B*pow(C, -1, P)) % P
        v = M + ((z - M) % P)
        if v % 2 == 0: v += P
        while v <= 4*M:
            cnt += 1
            states = [v]; cur = v
            for a in w: cur = (2**a*cur - 1)//3; states.append(cur)
            if min(states) >= M and len(set(states)) == len(states):
                XW = min([X] + states)
                s = sum((Q*XW + y - 1)//y for y in states[1:])
                if s - Qb*n > 0: pos += 1
            v += 2*P
    if cnt: print("length", n, "anchors in [M,4M]:", cnt, "positive:", pos, flush=True)
    if n % 25 == 0: print("  length", n, "done; seconds", round(time.time()-t0, 1), flush=True)
print("no anchors in [M,4M] for the other lengths 49..%d" % NMAX)
print("seconds", round(time.time()-t0, 1))