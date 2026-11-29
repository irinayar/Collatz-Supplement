# Closed inverse-completion height certificate

Requires Node.js 18+; no dependencies or input files. Run `node verify.cjs > actual.json` and compare with `expected.json`.

For the shortcut map T(n)=n/2 on even n and (3n+1)/2 on odd n, set x=3^28*u, q=3x+1. A normalized excursion starts at a positive odd z<x with 3z+1>=2x, first reaches q, and all subsequent states are >=x. Height includes both endpoints.

For positive odd u congruent to 982 modulo 6561, the minimum normalized height is at least H=2+6*4^28*u (including infinity if no excursion exists). Equality holds on u=471322236493+564859072962*t, t>=0, by the 82-step witness starting at z=2^25*(1+2^57*u)/3^24-1.

Completeness argument: backward edges E(w)=2w and O(w)=(2w-1)/3 (legal iff w=2 mod 3) match an auxiliary positive integer s starting at 1 until the 29th odd inverse, with physical state w=s+3*x*r, r=2^j/3^i. The ratio s/r starts at 1, stays fixed under E, and decreases under O while remaining positive. Thus r>=1 and w>=q before the compulsory prefix ends. A successful path must reach the 29th odd inverse. A first crossing of the scale cap 2*4^28/3^28 occurs on E with s>=2 and gives physical height >H. The cap implies j<=58 up to the 29th odd inverse. The program enumerates every capped prefix and checks the affine peak uniformly in u>=1. Five of twelve prefixes already reach H or higher. The other seven have a finite closed inverse forest on u=7543+13122*t. Each expanded node includes both legal edges. A cap leaf has height strictly greater than H; a multiple-of-three leaf above x has only doubling ancestors, so cannot reach z<x. Every comparison and residue check holds for all t>=0 by integer affine coefficients, not samples. The depth guard throws an error if reached; it does not reject an unresolved branch. Finally the explicit forward word verifies parity, source band, all floors and heights, first arrival, and attainment.

This is a certificate for the stated progressions, not a universal cutoff, a shortest-path theorem, or a Collatz convergence proof.
