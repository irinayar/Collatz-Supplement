import sys, bisect
sys.path.insert(0, sys.argv[1])
from fractions import Fraction as F
from verify import caps, M, rho, Supper, L, b0
def atanh2(d):
    t = F(1, d); s = F(0)
    for k in range(120): s += t**(2*k+1)/(2*k+1)
    return 2*s
ln2, ln3 = atanh2(3), atanh2(2)
A, B, C, D = 103768467013, 65470613321, 10439860591, 6586818670
a = A*ln2 - B*ln3; d = C*ln2 - D*ln3
c = F(2**22 - 18708, 3**13)
Cj = caps(48, 64, 290, F(5*M, 4))['joint']
U = F((L - 47)*290, 48*64)
def beta(Aval): return rho*(Supper/L - U/L + (F(Aval, 48*64) + L)/b0)
A647 = 1343895013431; Ak = {}; Acur = A647
for k in range(201, 291): Acur -= Cj[k]; Ak[k] = Acur
bk = {k: beta(Ak[k]) for k in range(231, 291)}
x = F(M)
def q(m, n):
    p = m*B + n*D
    return (3*x*(m*a + n*d) + 3*c*x/(3*x+1))/(p - 13)
# demand profile in the large-m limit at x=M and 1.25M
def qinf(r, xx): return 3*xx*(a + r*d)/(B + r*D)
print("profile q_inf(r) at x=M:", [(r, round(float(qinf(F(r), x)), 4)) for r in ("0.5","0.6","0.7","0.8","0.9","1.0","1.05","1.08")])
print("profile q_inf(r) at x=1.25M:", [(r, round(float(qinf(F(r), F(5, 4)*M)), 4)) for r in ("0.5","0.6","0.7","0.8","0.9","0.95")])
# pairs becoming excluded between layer 231 and 290, m <= MM
MM = 3000
cum = {k: 0 for k in range(231, 291)}; total_later = 0; total_never = 0; total_pairs = 0
first_later = []
for m in range(1, MM + 1):
    n_lo = max(1, int(-m*a/d) + 1)
    # edge near r ~ 1.083..1.089
    n0 = int(F(108, 100)*m)
    n = max(n_lo, n0 - 3)
    while q(m, n) < bk[290]: n += 1
    nf = n                                   # first n excluded by layer 290
    total_never += nf - n_lo
    # pairs from nf upward until excluded at layer 231
    nn = nf
    while q(m, nn) < bk[231]:
        qv = q(m, nn)
        ks = [k for k in range(231, 291) if bk[k] <= qv]
        k = ks[0]; cum[k] += 1; total_later += 1
        if len(first_later) < 12: first_later.append((m, nn, k))
        nn += 1
    total_pairs += nn - n_lo
print("m<=%d: pairs allowed by the cone at layer 231: %d; never excludable (q<floor): %d; excludable only by layers 232..290: %d" % (MM, total_pairs, total_never, total_later))
print("first 'later' pairs (m,n,layer):", first_later)
run = 0; out = []
for k in range(231, 291):
    run += cum[k]
    if k in (231, 240, 250, 260, 270, 280, 285, 289, 290): out.append((k, run))
print("cumulative later pairs excluded by layer k:", out)