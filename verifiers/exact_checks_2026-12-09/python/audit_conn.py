from fractions import Fraction as F
import random, itertools
M = 2075*2**60
# (a) alternative words: 1<=a,c,e<=Amax at residue 10 mod 27
def words(Amax):
    out = []
    for w in itertools.product(range(1, Amax+1), repeat=3):
        C, B = 1, 0; ok = True; s = F(0)
        for j, a in enumerate(w, start=1):
            C, B = 2**a*C, 2**a*B + 3**(j-1)
            if (C*10 - B) % 3**j: ok = False; break
            if (C - 3**j)*M < B: ok = False; break
            s += F(3**j*M, C*M - B)
        if ok: out.append((s/3, w))
    return out
for Amax in (23, 30):
    W = words(Amax)
    W.sort(reverse=True)
    prin = [x for x in W if x[1] == (2, 2, 1)][0]
    alt = [x for x in W if x[1] != (2, 2, 1)]
    print("Amax", Amax, ": admissible words", len(W), ", principal", prin[1], float(prin[0]), ", best alternative", alt[0][1], float(alt[0][0]), ", second", alt[1][1], float(alt[1][0]))
# limiting averages for the table
def lim_avg(w):
    C, B = 1, 0; s = F(0)
    for j, a in enumerate(w, start=1):
        C = 2**a*C; s += F(3**j, C)
    return s/3
for w in ((2,2,1), (2,2,3), (2,2,5), (2,2,7), (2,2,9), (2,2,11)):
    print("word", w, "limiting multiplier C3/27 =", F(2**sum(w), 27), "limiting average %.9f" % float(lim_avg(w)))
# (b) reset costs
R = F(32, 27); P = F(23, 5); rho = F(237, 200); gam = F(71875000000001, 10**14)
for n in (1, 2, 3):
    h = R**n; m = 2*h/3; D = (2*P*(h - 1) + 1)/3
    S = 3*gam*m*sum(rho**(-j) for j in range(n)) + 1
    print("n=%d: h=%.5f m_n=%.5f (m<1: %s)  S bound = %.4f  average over %d states = %.5f" % (n, float(h), float(m), m < 1, float(S), 3*n+1, float(S/(3*n+1))))
# the exact limits quoted: 2.7037037037/4 and 4.7229080933/7
print("limit n=1:", float(F(3*23, 32)*F(64, 81) + 1), " n=2 value:", float(3*F(23, 32)*(2*R**2/3)*(1 + F(200, 237)) + 1))
# (c) reciprocal resource inequality q(u)-q(w) <= (M+1)/(3M+1) q(u) on random reverse steps; and telescoped form
random.seed(3); bad = 0; tested = 0
for _ in range(20000):
    w = random.randrange(M, 10*M) | 1
    a = random.choice([1, 2, 3, 4, 6])
    if (2**a*w - 1) % 3: continue
    u = (2**a*w - 1)//3
    if u % 2 == 0 or u < M: continue
    qu, qw = F(M, u), F(M, w)
    tested += 1
    if not (qu - qw <= F(M + 1, 3*M + 1)*qu): bad += 1
print("reciprocal step inequality tested on", tested, "reverse steps, violations:", bad)
# decreasing step has valuation 1 (reverse step u=(2^a w-1)/3 with u<w needs a=1)
print("a>=2 gives u>w for w>=M:", all(((2**a*M - 1)/3 > M) for a in range(2, 30)))