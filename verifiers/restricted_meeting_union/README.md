# Restricted affine meeting union

For the shortcut map T(n)=n/2 for even n and (3n+1)/2 for odd n, take x=27+10368h, h>=0. This independent exact-integer replay constructs 49 affine smaller origins in the listed cylinders, verifying T^d(m)=T^4(x) and 0<m<x for every nonnegative progression parameter. The path lengths are 18 (one), 21 (seven), and 23 (41). The 49 disjoint cylinders occupy 89 residues modulo 6561. Each row of cert in expected.json gives [modulus, residue, forward word, origin constant, origin slope]; the source is x=27+10368*(residue+modulus*g). All affine parities, constants and slopes are checked, not merely samples.

Write P for the condition that, if 2+729h=2^s*u with u odd, then u=1 mod 4 for even s and u=3 mod 4 for odd s. The measure of P is 1/2: each specified valuation/odd-part pair is one class modulo 2^(s+2) since 729 is odd, and summing gives 1/2. The classes h=1 mod 16 and h=16,25,29 mod 64 are mutually disjoint and disjoint from P (direct mod 4 or mod 8 checks). Their union with P has density 39/64. The independent ternary union has density 89/6561; the Chinese remainder theorem gives combined density 32263/52488. For P, pass from finite valuation truncations to the limit, bounding the omitted tail by 2^(-s). The progression h=0 mod 288 avoids the union: h=0 mod 32 and mod 9, and no listed ternary residue is divisible by 9.

For h=r+128g, g>=1, the slope of x is divisible by 2^14. Thus all first 14 parities are fixed. The verifier checks that at each step before a first descent both the slope of T^j(x)-x and its value at g=1 are nonnegative; for descent both are negative. This proves exactly 46 residues descend within 14 steps for all g>=1, and the remaining 82 never descend within those steps for g>=1. Every descending class is contained in the dyadic union above; membership outside the explicit classes is constant by the valuation check s<=5. No assertion is made about g=0 in this descent classification.

Run with Node.js 18 or later:
    node verify.cjs > actual.json
    cmp expected.json actual.json

This verifies the listed restricted families and their overlap, not completeness of all smaller-origin meetings or convergence for every integer. The finite 2^20 control is separate from the exact density proof.
