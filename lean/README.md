# Lean 4 formalization of the Collatz lemmas (15 modules)

Lean 4.35.0 with Mathlib (specific imports only; `import Mathlib.Tactic` is too slow for these checks). Every module compiles with exit code 0, no `sorry`,
and every theorem depends only on `propext`, `Classical.choice`, `Quot.sound` (some on fewer; `#print axioms` lines are at the end of the files).

Build everything from scratch in dependency order (about 4 minutes): `LEAN=/path/to/lean MATHLIB_PACKAGES=/path/to/.lake/packages ./build_all.sh`
(oleans in `./build`, logs `build_<Module>.log`). A single module (earlier modules built first): `... ./build_all.sh CollatzCrossing`.
`check_lean.sh` checks one file that imports only Mathlib (e.g. `CollatzSeparation.lean`).

Dependency order: `CollatzElementary` -> {`CollatzSeparation`, `LemmaE`, `CollatzCrossing`, `CollatzPhase`} -> `CollatzFirstReturn` -> `CollatzExamples`;
independent of Elementary: `CollatzConstants`, `CollatzRuns`, `CollatzCylinders`, `CollatzSpend`.

| Module | Content |
|---|---|
| `CollatzElementary` | `T`, `Tit`, `oddc`, `numr`; growth bounds, `T_collision`, fibres, all-odd barrier, repeat rigidity (`Tit_congr`, `Tit_gap`), `product_factor`, `Tit_affine`, `Tit_add`, block defect divisibility |
| `CollatzSeparation` | origin slope / separation lemmas, `block_identity`, `block_absorb`, `periodic_word_dvd` |
| `LemmaE` | arithmetic core of the successor-count inequality (`lemma_E`, `lemma_E_pos`) |
| `CollatzCrossing` | horizon lemma `crossing_descent`: if the coefficient has not crossed before step `j`, crosses at `j`, and `a 2^j < 3n(2^j - 3^a)`, then `T^j n < n`; `bernoulli_nat`, `state_ge`, `correction_bound` (integer form of `G <= (1+1/(3n))^a`) |
| `CollatzPhase` | phase `Q_i = U_i/3^(a_i)`: `phase_affine`, `phase_step_odd/even`, `phase_mono`, correction product `phase_prod`, `rho_formula`, `rho_nonpos_Q_lt_five`, signed flux `flux_step/flux_sum`, `numr_not_dvd_three` |
| `CollatzRuns` | maximal runs: `xr`, exact correction `run_correction`, `run_output`, `run_b_le`, signed budget `psi_bound` (`a psi <= [2-3z]_+`), `psi_single`, `expanding_growth` (`b/a >= 9/8`), `expanding_psi` (`psi <= 6(1/a-1/b)`), `Kcoef_antitone`, `block_bound` |
| `CollatzCylinders` | one power of two in a window of ratio < 2, `residue_spacing`, `cylinder_odd_arrival`, `cylinder_unique_mod`, `first_exponent_one`, explicit blocks `blockA1`/`blockA2`, polynomial certificates, mixed pairs `pair_du`/`pair_ud`/`pair_expands` |
| `CollatzSpend` | `span_telescope`, `span_budget`, `weighted_sum_le`, `split_identity`, `split_nonneg`, `window_count`, `central_mass_bound` |
| `CollatzFirstReturn` | `Genuine n u j`; `genuine_unique_length`, `genuine_states_distinct`, `genuine_source_odd`, `genuine_source_mod4`, `genuine_of_bounds` |
| `CollatzConstants` | every exact numeric comparison (`norm_num`): `3^99 < 2^160`, `3000^22 < 2^256`, `4*193^39 < 200^39`, the 21/125 allocations, `159c < T < 160c`, the mixed-sector inequality, the K3/K4/K(e=3)/K(two shorts) coefficients, the K179 constants, the exponential majorant `< 367/250`, and the real-log certificate `log(47/32) > 189480/493039` |
| `CollatzExamples` | by `decide +kernel`: the 80-bit nonempty-core return is a genuine first return for all 5321822482652343082370 odd thresholds in its interval with phase `> 13`; the g = 46 high-phase witness (phase `> 11`); the n = 55 control |

Not formalized: the canonical packing computation (7.9 million groups; external exact certificate), the finite bases, the profile-count theorems, and the unproved aggregate bounds.
The exact and numerical counterparts are in `../verifiers`.

## CollatzMeetings.lean (added 27 November 2026)

A self-contained module using core Lean 4.35.0 only (no Mathlib); check it with `lean CollatzMeetings.lean` (a few seconds). No `sorry`, no `native_decide`, no added axioms; the `#print axioms` lines at the end show at most `propext` and `Quot.sound`.

It proves that a finite check at the base values certifies a meeting family `T^k(n0 + N h) = T^l(m0 + M h)` with `0 < m < n` and fixed parity words for every `h`; applies this to 151 listed families (`all_families`); proves two families with the common partner `m = 717 + 729 h` at arbitrarily late source times, for every length of the intervening odd run (`delayed_short`, `delayed_long`); and records even padding and several integer comparisons. It does not show that every integer lies in a family, and it does not formalize any census, density or analytic bound.

## Audit of 9 December 2026

A clean rebuild of all twelve modules and an axiom check of every declaration (521 declarations; no `sorryAx`, only `propext`, `Classical.choice`, `Quot.sound`) are recorded in `AUDIT_2026-12-09.md`.

## CollatzCarrySeparation.lean (added 15 December 2026)

A self-contained module using core Lean 4.35.0 only (no Mathlib); check it with `lean CollatzCarrySeparation.lean` (a few seconds). No `sorry`, no `native_decide`, no added axioms; the `#print axioms` lines at the end show at most `propext`, `Classical.choice`, `Quot.sound`.

For the least-significant-bit carry recursion computing the shortcut Collatz map `T` on `{0,...,2^L-1}` (state `(gamma, A)`, `gamma` the running value and `A` the odd-step count), it proves the carry transition matches the two-branch formula exactly (`step_explicit`); that the invariant `gamma < 3^A` propagates at every depth (`reachable_valid`); and, as the main result, that two colliding states always use the *same* bit (`cross_bit_ne`, `reachable_cross_bit_ne`): a bit-zero child and a bit-one child can never coincide, for any pair of valid states, not only a finite checked range. A corollary (`recover_bit`) is that a non-initial reachable state determines its own last input bit.

This closes, unconditionally and by machine-checked proof, a gap that two independent Collatz research notes of the same day (archived privately) had each closed only by a separate argument -- one a direct size-bound induction, the other a numerical check to a finite depth. The three are independent and agree. It does not certify the census, growth-constant, or multiplicity results built on top of this fact; those remain as reported in the private research record, not here.

## CollatzMonotoneSublevel.lean (added 16 December 2026)

A self-contained module using core Lean 4.35.0 only (no Mathlib); check it with `lean CollatzMonotoneSublevel.lean` (a few seconds). No `sorry`, no `native_decide`, no added axioms; `#print axioms` shows only `propext` (`alpha2_mono` also uses `Quot.sound`) -- not even `Classical.choice`.

For a carry's arrival-time function `alpha_gamma : A -> length`, the realising-`A` set `{A >= A_min : alpha_gamma(A) <= L}` being an initial segment of `[A_min, infinity)` at *every* length `L` is equivalent to `alpha_gamma` being non-decreasing on `[A_min, infinity)`. The module states and proves this abstractly, for any `f : Nat -> Int` and lower bound `A_min` (`sublevel_iff_mono`; nothing in the two-line proof uses Collatz structure), isolates the easy direction separately (`mono_imp_sublevel`), and draws the "lower end is always attained" fact as an immediate corollary of monotonicity alone (`mono_attains_lower_end`). A worked instance (`alpha2_mono`) checks that the closed form `alpha_2(A) = 2A - 1` for the carry value 2 is itself monotone, so both other facts hold for that carry with no case analysis.

It formalizes the general equivalence and its corollaries only; it does not certify that any particular carry's arrival time is monotone (checked exhaustively in the private research record for the carries examined there, not here) beyond the one worked instance `alpha_2`.

## CollatzThirdLayerBound.lean (added 22 December 2026)

A self-contained module using core Lean 4.37.1 only (no Mathlib); check it with `lean CollatzThirdLayerBound.lean` (a few seconds). No `sorry`, no `native_decide`, no added axioms; `#print axioms third_layer_bound` shows only `propext`, `Classical.choice`, `Quot.sound`.

For the `m = 3` layer of the `T_q`-covering problem's own covering recursion, this formalizes the final chaining step of the first *proved* (not computed or empirical) bound on `a_cov` in that thread: given a per-top-exponent word-count guarantee (`words a >= a - 2` for every top exponent `a` not equal to the top-level waste `a0`), cumulative covering words reach `2` (i.e. `a_cov` is attained) by top exponent `4` whenever `a0 != 4`, and in every case by top exponent `5` (`third_layer_bound`). The guarantee hypothesis itself -- that an affine function over `ZMod q` with nonzero slope has a unique zero, so at most one of `a - 1` candidate offsets is wasted -- is checked directly from the bare formula in the private research record, not reproved here, since it needs `ZMod`/field machinery this module avoids by staying core-Lean-only.

It formalizes the final counting argument only; it does not certify the guarantee hypothesis itself, nor any of the `qm3.py`-recursion-specific bookkeeping (the exact range of valid offsets, the origin of the affine formula) that the private research record's own computation relies on.

## CollatzBoundaryParity.lean (added 30 December 2026)

A self-contained module using core Lean 4.37.1 only (no Mathlib); check it with `lean CollatzBoundaryParity.lean` (about a second). No `sorry`, no `native_decide`, no added axioms; `#print axioms` shows only `propext`, `Classical.choice`, `Quot.sound`.

For the K1491 thread of Collatz XXIII (positivity at every forced binary step at the boundary value `14`), it formalizes the exact integer part of the threshold lemma and of the forced-bit lemma. For any bit sequence `eps` with `eps 0 = true`, the sequence `v_0 = 42`, `v_{t+1} = 3^{eps_t}(v_t - eps_t 2^t)` (so `W_t = v_t/2^t`) has `v_1 = 123` (`vseq_one`), `v_t` odd for all `t >= 1` (`vseq_odd`), hence `W_t != 3` (`W_ne_three`), and the two admissible starts `1,0,0` and `1,1,0` give `v_3 = 123` and `363` (`forced_100`, `forced_110`). A finite check by repeated squaring (`sqmod_eq`, `order_three`) proves that `3` has order exactly `2^(n-2)` modulo `2^n` for `3 <= n <= 16`.

It does not formalize the deficit-growth inequality of the threshold lemma (a real inequality) or the counting theorems of K1491; those are proved in the article.
