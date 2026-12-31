# Own program (Claude, 2026-12-30): E_j(a) from the bare definition via the
# XVIII reduction (first E move splits the word as O^{a-q} E S).
# Backward moves: E(y)=2y always legal; O(y)=(2y-1)/3 legal iff y = 2 mod 3.
# E_j(a) <= B  iff  some q <= min(a, M(B)) and a word S with q+j moves O and
# at most B-1 moves E is legal from 2(2^{a-q}3^q - 1) mod 3^{q+j}.
import sys
sys.setrecursionlimit(10000)
def feasible(z, r, b, fail):
    # can we finish r O-moves from z (mod 3^r) using at most b E-moves?
    while True:
        if r == 0: return True
        t = z % 3
        if t == 0: return False
        if t == 1:                       # forced E
            if b == 0: return False
            z = (2*z) % 3**r; b -= 1; continue
        break
    key = (z, r)
    if fail.get(key, -1) >= b: return False
    # option O (free)
    if feasible(((2*z-1)//3) % 3**(r-1), r-1, b, fail): return True
    # option E E (2y = 1 mod 3, forced second E gives 4y = 2 mod 3)
    if b >= 2 and feasible((4*z) % 3**r, r, b-2, fail): return True
    fail[key] = max(fail.get(key, -1), b)
    return False
def minS(a, j, q, cap):
    r = q + j; z = (2*(pow(2, a-q, 3**r)*pow(3, q, 3**r) - 1)) % 3**r
    fail = {}
    for b in range(cap+1):
        if feasible(z, r, b, fail): return b
    return None
def E(a, j, B, Mtab):
    # smallest value <= B, using q <= min(a, M(value)); None if E_j(a) > B
    best = None
    for v in range(1, B+1):
        Q = min(a, Mtab[v])
        for q in range(Q+1):
            r = q + j; z = (2*(pow(2, a-q, 3**r)*pow(3, q, 3**r) - 1)) % 3**r
            if feasible(z, r, v-1, {}): return v
    return None
