from fractions import Fraction as F
beta = F(633460684368135, 10**15)
# (1) predecessor chain algebra and the 442 mod 729 claim
v = F(1000003)
p1 = (4*v - 1)/3; p2 = (4*p1 - 1)/3; p3 = (2*p2 - 1)/3
assert p2 == (16*v - 7)/9 and p3 == (32*v - 23)/27
lifts = [r for r in range(729) if r % 27 == 10 and (32*r - 23) % 27 == 0 and (((32*r - 23)//27) % 27) == 10]
print("v = 10 mod 27 with (32v-23)/27 = 10 mod 27, v mod 729:", lifts)
# (2) F^n identity and the run condition 5v-23 = 0 mod 27^(n+1)
def Fn(v, n):
    for _ in range(n): v = (32*v - 23)//27 if (32*v - 23) % 27 == 0 else None
    return v
ok = True
for n in range(1, 7):
    mod = 27**(n+1)
    v0 = next(v for v in range(10, 10**9, 27) if (5*v - 23) % mod == 0) if n <= 3 else (23*pow(5, -1, mod)) % mod
    v = v0; chain = [v]
    good = True
    for k in range(n):
        if (32*v - 23) % 27: good = False; break
        v = (32*v - 23)//27; chain.append(v)
    good = good and all(c % 27 == 10 for c in chain)
    ok = ok and good
    print("n=%d: v0 = 23/5 mod 27^%d = %d ; all %d endpoints integral and = 10 mod 27: %s" % (n, n+1, v0, n+1, good))
print("run equivalence verified for n<=6:", ok)
# (3) identity F^n(v) = 23/5 + (32/27)^n (v - 23/5)
v = F(123456789); w = v
for n in range(1, 8):
    w = (32*w - 23)/27
    assert w == F(23, 5) + F(32, 27)**n*(v - F(23, 5))
print("closed form of F^n verified")
# (4) rho_x and g(n)
M = 2075*2**60
rho = F(32, 27) - F(23, 27*M)
print("rho_x > 237/200 at x=M:", rho > F(237, 200), " float", float(rho))
gE = F(71875, 100000)  # 0.71875 = average of 3/4, 9/16, 27/32
print("gamma_E = avg(3/4, 9/16, 27/32) =", (F(3, 4) + F(9, 16) + F(27, 32))/3, "= 0.71875")
r = F(200, 237)
def g(n): return F(71875000000001, 10**14)*(1 - r**n)/(n*(1 - r))
print("g(n) with gamma_E = 0.718750000000001, ratio 200/237, versus beta_231 =", float(beta))
prev = None; dec = True
for n in range(1, 41):
    gn = g(n)
    if prev is not None and not gn < prev: dec = False
    prev = gn
    if n <= 8 or n in (12, 20, 30): print(" n=%2d g=%.6f %s" % (n, float(gn), "< beta" if gn < beta else ">= beta"))
print("g decreasing on 1..40:", dec, "; smallest n with g(n)<beta:", next(n for n in range(1, 50) if g(n) < beta))