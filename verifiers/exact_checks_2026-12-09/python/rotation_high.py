from fractions import Fraction as F
M = 2075*2**60; X = 5*M//4; beta = F(633460684368135, 10**15)
# exact threshold for the length: X/(2M - 2n/3) < beta  <=>  n < 3(2*M*beta - X)/(2*beta)
nmax = 3*(2*M*beta - X)/(2*beta)
print("beta-bound holds for lengths n <", float(nmax), " (= %.3e)" % float(nmax))
# test v_j > v/2 - 2j/3 and X/v_j < beta on balanced words, anchors in [4M,16M], lengths 20..45
def words(n):
    ivs = [(F(1), F(2), 1, 0, 1, ())]
    for _ in range(n):
        new = []
        for (l, u, C, B, P, w) in ivs:
            th = F(3*P, 2*C)
            if u <= th: parts = [(l, u, 2)]
            elif l >= th: parts = [(l, u, 1)]
            else: parts = [(l, th, 2), (th, u, 1)]
            for (a_l, a_u, a) in parts: new.append((a_l, a_u, 2**a*C, 2**a*B + P, 3*P, w + (a,)))
        ivs = new
    return ivs
tested = bad1 = bad2 = 0
for n in (20, 30, 38, 45):
    for (l, u, C, B, P, w) in words(n):
        z = (B*pow(C, -1, P)) % P
        v = 4*M + ((z - 4*M) % P)
        if v % 2 == 0: v += P
        k = 0
        while v <= 16*M and k < 40:
            st = [v]; cur = v
            for a in w: cur = (2**a*cur - 1)//3; st.append(cur)
            for j, y in enumerate(st):
                tested += 1
                if not (F(y) > F(v, 2) - F(2*j, 3)): bad1 += 1
                if j >= 1 and not (F(X, y) < beta): bad2 += 1
            v += 2*P; k += 1
print("states tested", tested, "violations of v_j > v/2 - 2j/3:", bad1, "; violations of X/v_j < beta:", bad2)