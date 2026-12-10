from fractions import Fraction as F
# K661: L=1001, U=1011, R=10**6, lengths r=1..20, A=r..2r+10
L, U, R = 1001, 1011, 10**6
passers = []
for r in range(1, 21):
    for A in range(r, 2*r + 11):
        c1 = 2**A*U >= 3**r*L
        c2 = 2**A*L*(3*L)*(3*R)**(r-1) <= 3**r*U*(3*L+1)*(3*R+1)**(r-1)
        if c1 and c2: passers.append((r, A))
print("K661 passing (r,A) pairs among A in [r, 2r+10]:", passers)
# larger A impossible: ratio bound
import math
ok = True
for r in range(1, 21):
    upper_ratio = F(3**r*U*(3*L+1)*(3*R+1)**(r-1), L*(3*L)*(3*R)**(r-1))   # 2^A <= this
    # largest admissible A is floor(log2(upper_ratio)); A must also be >= log2(3^r L/U)
    Amax = upper_ratio.numerator.bit_length() - upper_ratio.denominator.bit_length()
    while F(2)**(Amax+1) <= upper_ratio: Amax += 1
    while F(2)**Amax > upper_ratio: Amax -= 1
    Amin = 0
    while F(2)**Amin * U < 3**r*L: Amin += 1
    if Amin <= Amax: ok = False; print("window nonempty at r=", r, Amin, Amax)
    # the bounded range A<=2r+10 is not a restriction if Amax < 2r+10+1 anyway
    if Amax > 2*r + 10: print("note: Amax", Amax, "exceeds 2r+10 at r=", r)
print("K661: for every r<=20 the admissible window [Amin, Amax] of the exponent A is empty:", ok)
# K662: first r integers prime to 6 at least 101, U=105, L=101 (assumed): 2^a L prod 3b > 3^r U prod (3b+1)
def first_prime_to_6(r, start=101):
    out = []; v = start
    while len(out) < r:
        if v % 2 and v % 3: out.append(v)
        v += 1
    return out
rows = [(5, 8), (22, 35), (34, 54), (39, 62), (44, 70), (51, 81), (56, 89), (61, 97)]
for Lval in (101,):
    print("K662 with L =", Lval, ", U = 105")
    for r, a in rows:
        bs = first_prime_to_6(r)
        num = 2**a*Lval; den = 3**r*105
        for b in bs: num *= 3*b; den *= (3*b + 1)
        print(" r", r, "a", a, "excluded:", num > den)