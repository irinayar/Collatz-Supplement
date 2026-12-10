import sys
sys.path.insert(0, sys.argv[1])
from fractions import Fraction as F
from verify import rho, Supper, Slower, L, b0, M
q = {"floor (K807, K=290)": None, "1.05": 0.5966, "1.0": 0.5489, "0.9": 0.4522, "0.8": 0.3537, "0.7": 0.2534, "0.6": 0.1511, "0.5": 0.0469}
Sp = float(Supper)/L; Sl = float(Slower)
print("S+/L =", Sp, " S-(1-1/1.15) =", Sl*(1-1/1.15), " U/L at K=290:", (L-47)*290/(48*64)/L)
for name, qq in q.items():
    if qq is None:
        K = 290.0
    else:
        # need Sp - U/L + L/b0 <= qq with U = (L-47) K/(48*64)
        UL = Sp + L/b0 - qq
        K = UL*L*48*64/(L-47)
    U = (L-47)*K/(48*64)
    lam = 1/(1 - U/Sl)
    print("%-22s q=%s  K=%.0f  D=K/64=%.2f  band lambda=%.4f" % (name, "-" if qq is None else qq, K, K/64, lam))