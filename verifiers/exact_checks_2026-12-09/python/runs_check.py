import random
from fractions import Fraction as F
def To(v):
    w = 3*v+1
    while w % 2 == 0: w //= 2
    return w
random.seed(7); bad = 0; tested = 0; strict = 0
for _ in range(600):
    v = random.randrange(10**6, 10**22) | 1
    path = [v]
    for _ in range(300): path.append(To(path[-1]))
    n = len(path)
    for H in (path[0]//3, path[0]//2, path[0], path[0]*2, path[0]*4):
        S = [i for i in range(n) if path[i] >= H]
        runs = []
        for i in S:
            if runs and runs[-1][1] == i-1: runs[-1][1] = i
            else: runs.append([i, i])
        for k in (1, 2, 3, 5, 10, 30):
            Fk = F(2, 3)**k*(H+1) - 1
            lhs = sum(1 for u in path if u >= Fk)
            gaps = []; prev_end = -1
            for (s, t) in runs: gaps.append(s - prev_end - 1); prev_end = t
            rhs = len(S) + sum(min(k, g) for g in gaps)
            tested += 1
            if lhs < rhs: bad += 1
            if lhs > len(S): strict += 1
print("K811 inequality tested on", tested, "cases; violations:", bad, "; cases with A(F_k(H)) > A(H):", strict)