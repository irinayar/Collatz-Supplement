# Exact checks, 15 December 2026

Python 3 scripts (no external packages) written during the CollatzSixteen research session of 2026-12-15, independently verifying results from K978 (predecessor-gated packing replay) through K1005. Each script's own recorded output accompanies it (`*_out.txt`/`*_output.txt`), produced by the run referenced in the corresponding turn package under `Claude/2026-12-15/Turns/` of the private archive, with readback-verified hashes there.

Filenames are prefixed with their originating turn's folder name from the private archive for traceability (e.g. `1218_K981mod2187_mod2187_check.py` is from turn `1218_K981mod2187`).

Covers: the K978 batch-replay extension; the K_980/K981 terminal-position and mod-6561 checks; the T_q line (K982-K989, K995, K997, K1000, K1001, K1004: block lengths, exact residue census, deficient-set nesting and strict descent, the m=2/m=3 classifications); the weight-8 endpoint census (K994, K996: the mod-81 dependence and its structural explanation); the carry recursion and endpoint-image line (K998, K999, K1002, K1003: the carry recursion, the size bound, completeness, the partial-fill refinement); and the 3-adic ancestor mechanism (K990-K993).

No claim of convergence, descent, or any Collatz conjecture result. See CollatzSixteen.tex (private, and the public article once published) for the mathematical statements these scripts check.
