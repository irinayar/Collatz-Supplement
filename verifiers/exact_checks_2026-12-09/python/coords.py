import sys
sys.path.insert(0, sys.argv[1])
from fractions import Fraction as F
from verify import caps, M, rho, Supper, L, b0
C = caps(48, 64, 290, F(5 * M, 4))['joint']
U = F((L - 47) * 290, 48 * 64)
A = 1343895013431
out = []
for k in range(201, 291):
    A -= C[k]
    v = rho * (Supper / L - U / L + (F(A, 48 * 64) + L) / b0)
    if k >= 231: out.append((k, round(float(v), 7)))
print("".join(f"({k},{v})" for k, v in out))