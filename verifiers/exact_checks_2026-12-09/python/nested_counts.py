from fractions import Fraction as F
import time
t0 = time.time()
M = 2075*2**60; b0 = 72057431978
beta = F(633460684368135, 10**15); alpha = F(627, 1000)
ks = (2, 4, 8, 16)
claimed = {
31: (61969635,185908900,433787435,929544501), 32: (21302063,63906185,149114433,319530926), 33: (7315860,21947578,51211017,109737892),
34: (2510344,7531034,17572407,37655158), 35: (860690,2582071,6024825,12910340), 36: (294863,884598,2064058,4422985),
37: (100944,302834,706615,1514174), 38: (34531,103598,241734,518008), 39: (11806,35419,82645,177098), 40: (4040,12104,28241,60512),
41: (1378,4133,9641,20664), 42: (469,1409,3288,7052), 43: (159,480,1120,2403), 44: (56,166,386,821), 45: (14,55,130,277),
46: (5,17,45,94), 47: (2,5,11,30), 48: (0,1,4,8), 49: (0,0,0,3), 50: (0,0,0,1), 51: (0,0,0,0)}
ivs = [(F(1), F(2), 1, 0, 1)]
counts = {}
for n in range(1, 56):
    new = []
    for (l, u, C, B, P) in ivs:
        th = F(3*P, 2*C)
        if u <= th: parts = [(l, u, 2)]
        elif l >= th: parts = [(l, u, 1)]
        else: parts = [(l, th, 2), (th, u, 1)]
        for (a_l, a_u, a) in parts: new.append((a_l, a_u, 2**a*C, 2**a*B + P, 3*P))
    ivs = new
    if n < 31: continue
    zs = set()
    for (l, u, C, B, P) in ivs: zs.add(((B*pow(C, -1, P)) % P, P))
    row = []
    for k in ks:
        tot = 0
        for (z, P) in zs:
            v0 = M + ((z - M) % P)
            if v0 % 2 == 0: v0 += P
            if v0 <= k*M: tot += (k*M - v0)//(2*P) + 1
        row.append(tot)
    counts[n] = tuple(row)
mism = [(n, counts[n], claimed[n]) for n in claimed if counts[n] != claimed[n]]
print("depth rows compared:", len(claimed), " mismatches:", len(mism), mism[:3])
print("length 52..55 counts:", [counts[n] for n in range(52, 56)])
T = []
for i, k in enumerate(ks):
    t = 31*counts[31][i] + sum(counts[n][i] for n in range(32, 56))
    T.append(t)
print("T for 2M,4M,8M,16M:", T, " claimed [1953495909, 5860487587, 13674471085, 29302437977]")
# conditional coefficients from the report (E_31 taken from the report)
E31 = F("259164601.331805724950923")
def coef(Tv): 
    S = beta*b0 - (beta - alpha)*(b0 - Tv) + E31
    return S/b0
import math
def up15(q): return math.ceil(q*10**15)/10**15
T16 = T[3]; Tlow = T[1]
print("complement at b0 (16M): %d ; coefficient upper %.15f (claimed 0.633223902129277)" % (b0 - T16, up15(coef(T16))))
print("margin: %s" % float((beta - alpha)*(b0 - T16) - E31))
print("low split: complement %d ; coefficient upper %.15f (claimed 0.631122091971936) ; margin %s" % (b0 - Tlow, up15(coef(Tlow)), float((beta - alpha)*(b0 - Tlow) - E31)))
print("naive 50 x c31 at 16M:", 50*counts[31][3], " target (beta-alpha)-based b0 - E31/(beta-alpha):", float(b0 - E31/(beta - alpha)))
print("seconds", round(time.time()-t0, 1))