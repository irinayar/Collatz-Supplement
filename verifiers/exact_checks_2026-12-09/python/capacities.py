import sys, time
sys.path.insert(0, sys.argv[1])
from fractions import Fraction as F
from verify import caps, M, rho, Supper, L, b0
t = time.time()
C = caps(48, 64, 290, F(5 * M, 4))['joint']
print("total", sum(C), "C[202]", C[202], "C[290]", C[290], "ok", sum(C) == 1355030721330 and C[290] == 63078514342 and C[202] == 735216642)
A647 = 1343895013431
print("total-A647", sum(C) - A647, "sum C[1..200]", sum(C[1:201]))
U = F((L - 48 + 1) * 290, 48 * 64)
for k in [230, 231]:
    A = A647 - sum(C[201:k + 1])
    cap = rho * (Supper / L - U / L + (F(A, 48 * 64) + L) / b0)
    lo = cap * 10 ** 15 // 1
    print("layer", k, "N_k", C[k], "A_k", A, "coef_upper", lo + 1, "exact_cap_below", cap < F(lo + 1, 10 ** 15))
print("N_216..230 equal to peer table check:", C[216:231])
print("N_231..290 sum", sum(C[231:291]))
print("seconds", round(time.time() - t, 1))
