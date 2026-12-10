from fractions import Fraction as F
import random, math
M = 2075*2**60
beta231 = F(633460684368135, 10**15); floor_ = F(627638791326889, 10**15)
def cbp(word):
    C, B, P = 1, 0, 1; pre = [(C, B, P)]
    for a in word:
        C, B, P = 2**a*C, 2**a*B + P, 3*P; pre.append((C, B, P))
    return pre
def stats(word):
    pre = cbp(word); C, B, P = pre[-1]
    T = sum(F(Pj*M, Cj*M - Bj) for (Cj, Bj, Pj) in pre[1:])
    m = min(F(Cj, Pj) for (Cj, Bj, Pj) in pre)
    rho = F(C*M - B, P*M)
    return pre, T, m, rho
W1 = (2,2,1,1,2); W2 = (2,2,1,2,2,1,1,2)
for name, W in (("W1", W1), ("W2", W2)):
    pre, T, m, rho = stats(W); C, B, P = pre[-1]
    br = T - 8*(1 - 1/rho)
    adj = m*br/len(W)
    single = m*T/len(W)
    print(name, "(C,B,P) =", (C, B, P), " m =", m, " single avg %.15f" % float(single), " bracket>0:", br > 0, " adjusted avg %.15f" % float(adj), " <= 0.627:", adj <= F(627, 1000))
J = 1 + F(8*(M + 1), 3*M + 1); eta = 8 - F(27*M, 4*M - 1)
D = J - F(627, 1000)
print("J = %.12f  D = J - .627 = %.12f  eta = %.9f (>0: %s)" % (float(J), float(D), float(eta), eta > 0))
print("allowed fraction vs K806: %.14f ; vs floor: %.14f" % (float((beta231 - F(627,1000))/D), float((floor_ - F(627,1000))/D)))
# potential inequality tested on real occurrences: v >= M with the congruences of the reverse word
def occurrences(word, count, base):
    out = []
    v = base
    while len(out) < count:
        ok = True; vals = []
        for j, a in enumerate(word, start=1):
            C, B, P = cbp(word[:j])[-1]
            num = C*v - B
            if num % P: ok = False; break
            vals.append(num//P)
        if ok and all(u % 2 == 1 for u in vals): out.append((v, vals))
        v += 1
    return out
random.seed(11); bad = 0; tested = 0; worst = 0
for name, W in (("W1", W1), ("W2", W2)):
    pre, T, m, rho = stats(W); n = len(W)
    for trial in range(300):
        base = random.randrange(M, 40*M)
        # find a v near base with the congruence by stepping over residue classes mod 3^n
        v = base
        for _ in range(3**n*2):
            ok = True; vals = []
            for j, a in enumerate(W, start=1):
                C, B, P = pre[j]; num = C*v - B
                if num % P: ok = False; break
                vals.append(num//P)
            if ok and all(u % 2 for u in vals) : break
            v += 1
        else: continue
        u = vals[-1]
        # x is the global minimum: any x <= min(v, vals); use the best (largest) allowed x
        x = min([v] + vals)
        S = sum(F(x, y) for y in vals)
        lhs = S + 8*F(x, u) - 8*F(x, v)
        bound = (F(x, v))*(T - 8*(1 - 1/rho))
        adj = lhs/n
        tested += 1
        if lhs > bound: bad += 1
        worst = max(worst, adj)
    print(name, "tested occurrences so far", tested, "inequality violations", bad, " largest adjusted average seen %.6f" % float(worst))
# (d) the high-occupation word at x = 2392312122060423830689
Wh = (2,3,1,1,1,2,2,1); x = 2392312122060423830689
pre = cbp(Wh); C, B, P = pre[-1]
v8 = F(C*x - B, P)
print("v8 =", v8, " expected 2987017360755828687851:", v8 == 2987017360755828687851, "(C,B,P) =", (C, B, P))
states = [F(Cj*x - Bj, Pj) for (Cj, Bj, Pj) in pre[1:]]
print("eight-state average %.15f" % float(sum(F(x, s) for s in states)/8))
print("endpoint mod 3:", int(v8) % 3, " valuation-1 predecessor:", (2*int(v8) - 1)//3, "< x:", (2*int(v8) - 1)//3 < x)
# ninth state continuation bounds
def bound9(word, a9):
    w = tuple(word) + (a9,); pre = cbp(w)
    return sum(F(Pj*M, Cj*M - Bj) for (Cj, Bj, Pj) in pre[1:])/len(w)
print("general ninth bound (a9=2): %.15f" % float(bound9(Wh, 2)), " residue bound (a9=3): at actual x:", float(sum(F(x,y) for y in (states + [F(2**3*int(v8)-1,3)]))/9))
# (e) interior thresholds
pre, T, m, rho = stats(Wh)
S8 = sum(F(Pj*M, Cj*M - Bj) for (Cj, Bj, Pj) in pre[1:])
print("S8 coefficient %.15f ; threshold v/x > %.15f" % (float(S8), float(S8/(8*beta231))))
print("ninth valuation-one would be below x iff v/x < 19683/16384 = %.12f" % (19683/16384))
print("eight-state average at v >= 1.003 x: %.15f" % float(S8/(F(1003,1000)*8)))
# (f) the sole nonpassing chain
st = [3189749496080565107585, 8505998656214840286893, 5670665770809893524595, 3780443847206595683063, 2520295898137730455375, 3360394530850307273833, 4480526041133743031777, 2987017360755828687851]
x2 = 2392312122060423830689
print("sole non-passing chain average %.15f (> beta231: %s)" % (float(sum(F(x2, s) for s in st)/8), sum(F(x2, s) for s in st)/8 > beta231))