import time
import math

# Independent check (own code, not the source's partial_fill.py) of the
# partial-fill refinement to the exponential lower bound.

def f_A(g, A):
    M = 3**A
    return g // 2 if g % 2 == 0 else (g + M) // 2

def e_A(g, A):
    M = 3**A
    return (3*g + 1) // 2 if g % 2 == 1 else (3*g + M + 1) // 2

t0 = time.time()
maxA = 12
R = [set() for _ in range(maxA+1)]
R[0] = {0}
Ufull = {A: {g for g in range(3**A) if g % 3 != 0} for A in range(1, maxA+1)}
sizeU = {A: len(Ufull[A]) for A in range(1, maxA+1)}

# theta_c(A): least L such that |R_A(L)| >= c * |U_A|
thresholds = {c: {} for c in (1/3, 1/2, 0.9)}
theta_full = {}
fill_at_prevA_complete = {}  # fraction of U_A filled at the L when level A-1 completes
missing_at_Lminus1 = {}  # |U_A \ R_A(theta(A)-1)|

L = 0
Lmax = 40
prev_theta = {0: 0}
while L < Lmax and len(theta_full) < maxA:
    newR = [None]*(maxA+1)
    newR[0] = {0}
    for A in range(1, maxA+1):
        s1 = {f_A(g, A) for g in R[A]}
        s2 = {e_A(g, A) for g in R[A-1]} if A-1 >= 0 else set()
        newR[A] = s1 | s2
    Rprev = R
    R = newR
    L += 1
    for A in range(1, maxA+1):
        sz = len(R[A])
        for c in thresholds:
            if A not in thresholds[c] and sz >= c*sizeU[A]:
                thresholds[c][A] = L
        if A not in theta_full and R[A] == Ufull[A]:
            theta_full[A] = L
            missing_at_Lminus1[A] = len(Ufull[A] - Rprev[A])
        if A not in prev_theta and (A-1) in theta_full and L == theta_full[A-1]:
            # fraction of level A filled exactly when level A-1 just completed
            fill_at_prevA_complete[A] = len(R[A]) / sizeU[A]
            prev_theta[A] = True

print("theta_1/3(A):", [thresholds[1/3].get(A) for A in range(7, 13)])
print("theta_1/2(A):", [thresholds[1/2].get(A) for A in range(7, 13)])
print("theta_0.9(A):", [thresholds[0.9].get(A) for A in range(7, 13)])
print("theta(A) (full):", [theta_full.get(A) for A in range(7, 13)])

print("\nmissing elements at theta(A)-1, A=2..12:", [missing_at_Lminus1.get(A) for A in range(2, 13)])
print("\nfill fraction of level A when level A-1 just completed, A=2..12:")
print([round(fill_at_prevA_complete.get(A, float('nan')), 5) for A in range(2, 13)])

# least-squares slopes over A=7..12
import statistics
def slope(data_dict, arange):
    xs = list(arange); ys = [data_dict[a] for a in xs]
    n = len(xs); mx = sum(xs)/n; my = sum(ys)/n
    num = sum((x-mx)*(y-my) for x,y in zip(xs,ys))
    den = sum((x-mx)**2 for x in xs)
    return num/den

arange = range(7, 13)
s13 = slope(thresholds[1/3], arange)
s12 = slope(thresholds[1/2], arange)
s09 = slope(thresholds[0.9], arange)
sfull = slope(theta_full, arange)
print(f"\nslopes (least squares, A=7..12): 1/3={s13:.4f}, 1/2={s12:.4f}, 0.9={s09:.4f}, full={sfull:.4f}")
print(f"3^(1/s): 1/3={3**(1/s13):.7f}, 1/2={3**(1/s12):.7f}, 0.9={3**(1/s09):.7f}, full={3**(1/sfull):.7f}")

print(f"\nelapsed {time.time()-t0:.2f}s")
