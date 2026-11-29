# Good-word overlap and run-budget checks

Run `node verify.cjs > actual.txt && cmp expected.txt actual.txt` (Node.js 22; no dependencies).

Enumerate odd positions p_i (zero-based positions, i starting at 1) with 2*p_i <= 3*i+2*B and length floor(log2(3^k))-L, for B,L in {1,2}, 4<=k<=9, 1<=t<=5, k+t<=13. All length decisions, congruences, overlaps and comparisons use exact integer arithmetic. The test checks the suffix projection and exponent-shift congruence for every compatible word pair; it also checks the stated finite overlap bound by clearing denominators. The exact overlap is a union of residues, not a count of pairs. Summed counts across parameter cases are not deduplicated across cases.

The two run-budget sequences are arithmetic evaluations of the stated recurrence, not a proof of its universal applicability. The reported paths to 244 use the specified finite initial-origin range and stopping rule. No unrestricted overlap theorem or convergence claim follows from this finite replay.
