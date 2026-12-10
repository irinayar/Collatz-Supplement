from fractions import Fraction as F
def atanh2(d):
    t = F(1, d); s = F(0)
    for k in range(120): s += t**(2*k+1)/(2*k+1)
    return 2*s
ln2, ln3 = atanh2(3), atanh2(2)
A, B, C, D = 103768467013, 65470613321, 10439860591, 6586818670
a = A*ln2 - B*ln3; d = C*ln2 - D*ln3
M = 2075*2**60
def qinf(r, x): return 3*x*(a + r*d)/(B + r*D)
for lab, x in (("M", F(M)), ("1.25M", F(5, 4)*M)):
    pts = []
    r = F(46, 100)
    while r <= F(120, 100):
        pts.append("(%s,%s)" % (float(r), round(float(qinf(r, x)), 4))); r += F(2, 100)
    print(lab, "".join(pts))