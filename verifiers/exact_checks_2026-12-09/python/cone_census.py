S = 10**100
def atanh2(d):
    lo = sum((2*S) // ((2*k+1)*d**(2*k+1)) for k in range(160))
    up = lo + 161 + (2*S*d*d) // (321*d**321*(d*d-1))
    return lo, up
l2lo, l2up = atanh2(3)
l3lo, l3up = atanh2(2)
A,B,C,D = 103768467013,65470613321,10439860591,6586818670
M = 2075*2**60
am = A*l2lo - B*l3up
dm = C*l2lo - D*l3up
h = 10**15
rows = {}
for name, x in (("1", M), ("1.1", 11*M//10), ("1.25", 5*M//4)):
    for lab, b in (("K634", 633761000000000), ("K802", 633639105986931), ("K803", 633476664473461)):
        P = b*B*S - 3*h*x*am
        Q = 3*h*x*dm - b*D*S
        g = 3**13*(3*x+1)
        H = 13*b*S*g + 3*h*S*(2**22-18708)*x
        tot = 0
        for m in range(1, 10001):
            tot += max(0, (P*m*g - H - 1)//(Q*g))
        rows[(name, lab)] = tot
        print(name, lab, tot)
for n in ("1","1.1","1.25"):
    print("reduction", n, rows[(n,"K634")]-rows[(n,"K802")], rows[(n,"K634")]-rows[(n,"K803")])