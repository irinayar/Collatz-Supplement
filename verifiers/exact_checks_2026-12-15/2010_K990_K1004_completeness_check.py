import time

# Independent check (own code, not the source's completeness.py) of the
# Completeness note's claims: f_A = mult by 2^{-1} mod 3^A, order of 2 mod 3^A,
# the entry map e_A and its covering-by-4 claim, and theta(A) via an
# independently-written level-slice recursion.

def f_A(g, A):
    M = 3**A
    if g % 2 == 0:
        return g // 2
    else:
        return (g + M) // 2

def e_A(g, A):
    # entry map level A-1 -> A
    M = 3**A
    if g % 2 == 1:
        return (3*g + 1) // 2
    else:
        return (3*g + M + 1) // 2

t0 = time.time()
# (1) f_A = mult by 2^{-1} mod 3^A, bijection, for A<=10
print("(1) f_A check:")
total = 0; viol = 0
for A in range(1, 11):
    M = 3**A
    inv2 = pow(2, -1, M)
    seen = set()
    for g in range(M):
        v = f_A(g, A)
        total += 1
        if v != (inv2 * g) % M:
            viol += 1
        seen.add(v)
    bij = (len(seen) == M)
    if A in (1,5,10):
        print(f"  A={A}: bijective={bij}")
print(f"  total checked={total}, violations={viol}")

# (2) order of 2 mod 3^A
print("\n(2) order of 2 mod 3^A:")
for A in range(1, 16):
    M = 3**A
    expected = 2*3**(A-1)
    order = 1
    v = 2 % M
    while v != 1:
        v = (v*2) % M
        order += 1
    print(f"  A={A}: ord={order}, expected={expected}, match={order==expected}")

# (3) orbit of 3^A - 1 under f_A equals U_A
print("\n(3) orbit of 3^A-1 under f_A = U_A:")
for A in range(1, 11):
    M = 3**A
    U_A = {g for g in range(M) if g % 3 != 0}
    g = M - 1
    orbit = set()
    while g not in orbit:
        orbit.add(g)
        g = f_A(g, A)
    print(f"  A={A}: |orbit|={len(orbit)}, |U_A|={len(U_A)}, equal={orbit==U_A}")

# (4) e_A image, classes mod 9, covering count
print("\n(4) e_A covering check:")
for A in range(3, 11):
    M = 3**A
    Mm1 = 3**(A-1)
    U_Am1 = [g for g in range(Mm1) if g % 3 != 0]
    image = {e_A(g, A) for g in U_Am1}
    classes = {(2*x) % 9 for x in image}
    U_A = {g for g in range(M) if g % 3 != 0}
    # covering by f_A translates
    covered = set(image)
    count_needed = None
    for j in range(1, 10):
        newcov = {f_A(x, A) for x in covered}
        covered |= newcov
        if covered == U_A:
            count_needed = j
            break
    three_translates_miss = None
    cov3 = set(image)
    for j in range(3):
        cov3 = {f_A(x, A) for x in cov3} | cov3
    three_translates_miss = (cov3 != U_A)
    print(f"  A={A}: |image|={len(image)}, |U_A|/3={len(U_A)//3}, classes mod9={sorted(classes)}, "
          f"translates needed={count_needed+1 if count_needed else None}, 3 translates miss={three_translates_miss}")

# (5) theta(A) via independent level-slice recursion
print("\n(5) theta(A) via own level-slice recursion:")
maxA = 13
R = [set() for _ in range(maxA+1)]
R[0] = {0}
theta = {}
L = 0
Ufull = {A: {g for g in range(3**A) if g % 3 != 0} for A in range(1, maxA+1)}
Lmax = 40
while L < Lmax and len(theta) < maxA:
    newR = [None]*(maxA+1)
    newR[0] = {0}
    for A in range(1, maxA+1):
        s1 = {f_A(g, A) for g in R[A]}
        s2 = {e_A(g, A) for g in R[A-1]} if A-1 >= 0 else set()
        newR[A] = s1 | s2
    R = newR
    L += 1
    for A in range(1, maxA+1):
        if A not in theta and R[A] == Ufull[A]:
            theta[A] = L
print("  theta(A) for A=1..13:", [theta.get(A) for A in range(1, maxA+1)])
expected_theta = [2,6,9,11,14,16,18,20,22,25,27,29,31]
print("  expected:                ", expected_theta)
print("  match:", [theta.get(A) for A in range(1,maxA+1)] == expected_theta)

print(f"\nelapsed {time.time()-t0:.2f}s")
