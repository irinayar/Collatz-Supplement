import sys
sys.path.insert(0, sys.argv[1])
from fractions import Fraction as F
from verify import caps, M, rho, Supper, L, b0
S = 10**120
def atanh2(d):
    t = F(1, d); s = F(0)
    for k in range(200): s += t**(2*k+1)/(2*k+1)
    return 2*s
ln2, ln3 = atanh2(3), atanh2(2)
A, B, C, D = 103768467013, 65470613321, 10439860591, 6586818670
a = A*ln2 - B*ln3; d = C*ln2 - D*ln3
c = F(2**22 - 18708, 3**13)
Cj = caps(48, 64, 290, F(5*M, 4))['joint']
U = F((L - 47)*290, 48*64)
def beta(Aval): return rho*(Supper/L - U/L + (F(Aval, 48*64) + L)/b0)
A647 = 1343895013431
Ak = {}
Acur = A647
for k in range(201, 291):
    Acur -= Cj[k]; Ak[k] = Acur
b231, bfloor = beta(Ak[231]), beta(0)
print("beta231", float(b231), "floor", float(bfloor))
def q(m, n, x):
    p = m*B + n*D; De = m*a + n*d
    return (3*x*De + 3*c*x/(3*x+1))/(p - 13)
def ratio_for(beta_, x):
    # r with q(m,n,x)=beta in the large-m limit: 3x(a+r d) = beta (B + r D)
    return (beta_*B + 3*x*(-a))/(3*x*d - beta_*D)
print("lower edge r0 = -a/d =", float(-a/d))
for xr in [F(1), F(105, 100), F(11, 10), F(11434, 10000), F(115, 100), F(125, 100)]:
    x = xr*M
    print("x/M", float(xr), "r_231", float(ratio_for(b231, x)), "r_floor", float(ratio_for(bfloor, x)))
# exact classification for small m at x = M
x = F(M)
def firstn(thr, m):
    # least n >= 1 with Delta>0 and q >= thr
    n = max(1, int(-m*a/d) + 1)
    while q(m, n, x) < thr:
        n += 1
        if n > 3*m + 10: return None
    return n
print("m, n_lo, n_floor (excluded by layer 290), n_231 (excluded now)")
for m in list(range(1, 25)) + [50, 100, 1000, 10000]:
    n_lo = max(1, int(-m*a/d) + 1)
    nf = firstn(bfloor, m); n231 = firstn(b231, m)
    print(m, n_lo, nf, n231, " never:", (nf - n_lo) if nf else None, " later:", (n231 - nf) if (nf and n231) else None)
# layer needed for the boundary pairs at x = M
print("layer needed (least k with c_k <= q), x = M")
import bisect
def layer_needed(qv):
    if qv >= b231: return 231 if qv >= beta(Ak[231]) else None
    for k in range(231, 291):
        if beta(Ak[k]) <= qv: return k
    return None
for (m, n) in [(11, 12), (12, 13), (13, 14), (13, 15), (14, 15), (14, 16), (20, 22), (22, 24), (30, 33), (100, 108)]:
    qv = q(m, n, x)
    print((m, n), "q =", float(qv), "layer", layer_needed(qv))