# Finite inverse-policy mean-exponent certificate

For unit residues x modulo 3^(M+1), consider the two exponents e in {1,...,6} for which 2^e x-1 is divisible by 3 but not 9. The legal inverse step is y=(2^e x-1)/3. For a function H on units modulo 3^M, take the branch minimizing e+H(y)/S with probability 999/1000 and the other with probability 1/1000, where S=10^9 and ties may be broken deterministically. Each residue r modulo 3^M has three unit lifts. For each r the verifier computes the exact sum of the weighted branch costs, minus 3000 H(r), over those lifts, in integer units. Dividing by 3000 S gives the corresponding upper bound on the average exponent plus bias increment for uniform lifts.

Floating-point relative value iteration proposes a rounded integer bias. The subsequent exhaustive check, not the optimizer or its convergence, proves the finite inequalities for the resulting policy. At M=13, all 1,062,882 unit residues and 3,188,646 unit lifts are checked; the reference exact maximum numerator is 5402565977490 with denominator 3000000000000, strictly below 1.80086. The bounds asserted in the code keep integer costs within signed 64-bit range.

Build and run with assertions enabled (GCC 14.2 reference):

    g++ -O3 -std=c++17 replay.cpp -o replay
    ./replay > actual.log

The reference output is expected.log. Floating proposals may differ across compilers; a different exact maximum is acceptable for the stated upper bound only if the M=13 exact maximum numerator is strictly below 5402580000000. The printed indicator alone allows equality, so check the exact numerator. The finite certificate is independent of any stationary-law classification. An inference about an actual integer-root inverse process requires a separate theorem justifying uniform conditional tails for its stationary measures and the transfer to trajectories. See L. Weaver, "Stationary inverse laws, optimal window limits, and slow terminating Collatz families" (2026), https://rstation.ai/problems/collatz/papers/127/v1 (unrefereed). Neither that theorem nor the Collatz conjecture is verified by this program.
