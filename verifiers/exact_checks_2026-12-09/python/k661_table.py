from fractions import Fraction as F
L, U, R = 1001, 1011, 10**6
print("r Amin Amax  (A in [Amin, Amax] needed; empty if Amin>Amax)")
rows = []
for r in range(1, 21):
    upper = F(3**r*U*(3*L+1)*(3*R+1)**(r-1), L*(3*L)*(3*R)**(r-1))   # 2^A <= upper
    lower = F(3**r*L, U)                                              # 2^A >= lower
    Amin = 0
    while F(2)**Amin < lower: Amin += 1
    Amax = 0
    while F(2)**(Amax+1) <= upper: Amax += 1
    rows.append((r, Amin, Amax)); print(r, Amin, Amax, "EMPTY" if Amin > Amax else "NONEMPTY")
print("all empty:", all(a > b for _, a, b in rows))