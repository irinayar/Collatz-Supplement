# Exact inverse-prefix peak profile

For the shortcut map T(x)=x/2 on even x and (3x+1)/2 on odd x, consider legal inverse words from 1 ending at their Nth odd inverse. After j inverse steps with a odd inverses, the homogeneous scale is 2^j/3^a. Let R_N be the minimum possible maximum scale along such a word, with the initial scale included. Initial repetitions of the inverse cycle 1,2,1 are allowed. The cycle-only benchmark is C_N=2(4/3)^(N-1).

The program determines R_N for every 1<=N<=58 by exact integer comparisons. A word that improves on the benchmark can be decomposed into initial cycle rounds followed by a noncycle suffix reversing the first-arrival orbit of an odd integer s>1. If the suffix has a odd inverses and length l, its peak P_s satisfies s<=P_s and 2^l/3^a<=P_s. Improvement requires P_s<C_a, hence s<C_58 and l<=2a<=116. Thus the finite forward scan exhausts all improving possibilities, without assuming convergence of untested inputs. The suffix peak is the full inverse scale times the maximum forward homogeneous prefix coefficient. Initial cycle rounds multiply the peak by (4/3) per round. All comparisons cancel equal powers before using unsigned 128-bit integers.

Build with GCC or Clang supporting unsigned __int128, keeping assertions enabled:

    g++ -O3 -std=c++17 replay.cpp -o replay
    ./replay > actual.csv
    cmp expected.csv actual.csv

The j,a columns encode the exact peak 2^j/3^a; witness is the suffix starting integer and precycles is the number of initial inverse cycle rounds. A witness of 1 denotes the cycle-only word. Scanned counts exclude 1. No floating-point comparisons are used. At N=58 the ratio R_N/C_N is 1/4096. This finite profile is not a claim about universal convergence or an asymptotic bound.
