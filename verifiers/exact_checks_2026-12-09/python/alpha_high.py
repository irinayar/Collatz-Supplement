from fractions import Fraction as F
M = 2075*2**60; X = 5*M//4; alpha = F(627, 1000)
nmax = 3*(2*M*alpha - X)/(2*alpha)
print("x/v_j < 0.627 for v >= 4M and balanced length n <", float(nmax), "(%.3e)" % float(nmax))
# ChatGPT's inequality at n=50: (5M/4)/(2M-100/3) < 0.627
print("(5M/4)/(2M-100/3) =", float(F(5*M, 4)/(2*M - F(100, 3))), "< 0.627:", F(5*M, 4)/(2*M - F(100, 3)) < alpha)