import sys
sys.path.insert(0, sys.argv[1])
from fractions import Fraction as F
from verify import caps, M, rho, Supper, L, b0
C = caps(48, 64, 290, F(5 * M, 4))['joint']
U = F((L - 47) * 290, 48 * 64)
A647 = 1343895013431
def coef(A):
    cap = rho * (Supper / L - U / L + (F(A, 48 * 64) + L) / b0)
    return cap * 10 ** 15 // 1 + 1
for k in [231, 235, 240, 250, 260, 270, 280, 289, 290]:
    A = A647 - sum(C[201:k + 1])
    print(k, C[k], A, coef(A), round(C[k] / C[k - 1], 5))
r = [C[k] / C[k - 1] for k in range(231, 291)]
print("ratio min", round(min(r), 5), "at", 231 + r.index(min(r)), "max", round(max(r), 5), "at", 231 + r.index(max(r)))