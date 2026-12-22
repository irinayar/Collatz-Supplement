/-! Collatz XIX, K1306 thread (TqThirdLayerShape r13): the first proved bound on `a_cov` at the
    third layer (`m = 3`) of the `T_q`-covering problem.

    At the extremal class `t*`, for a top exponent `a` not equal to the (unique) top-level waste
    `a_0`, a second-level quantity `u(b)` is affine in `b` over `ZMod q` with slope `w * 2^r`,
    nonzero whenever `w ≠ 0`; being affine with nonzero slope, it is a bijection on `ZMod q`
    (Lemma `xix:lem:tqb0`, checked directly in the article from the bare formula: linear with a
    nonzero coefficient over a field is injective, hence -- `ZMod q` being finite -- bijective;
    not reproved here, since it needs Mathlib's field/`ZMod` machinery and this module keeps to
    core Lean only, per this project's own convention for quick, dependency-free modules, as in
    `CollatzMonotoneSublevel.lean` and `CollatzCarrySeparation.lean`). Having a unique zero,
    discarding `b = 0` from a run of `a - 1` candidates with `b ≥ 1` leaves at most one landing on
    that zero, so at least `a - 2` of them yield a covering word (`Proposition
    xix:prop:tqguarantee`, likewise checked in the article, not reproved here: the exact range of
    valid `b` is `qm3.py`-recursion-specific external machinery). Taking that proposition as a
    hypothesis (`guarantee`, matching how `CollatzMonotoneSublevel.lean` treats K1044's own
    `MonoFrom` hypothesis), `third_layer_bound` below formalizes exactly the article's final
    chaining argument, Theorem `xix:thm:tqbound`: cumulative covering words reach `2` (i.e.
    `a_cov` is attained) by top exponent `4` whenever the top-level waste `a0 ≠ 4`, and in every
    case by top exponent `5`. Core Lean only: no Mathlib import is needed. No `sorry`. -/

/-- Theorem `xix:thm:tqbound`: given the article's own per-exponent word-count guarantee
    (`words a ≥ a - 2` for every top exponent `a` not equal to the top-level waste `a0`),
    cumulative covering words reach `2` by top exponent `4` whenever `a0 ≠ 4`, and in every case
    by top exponent `5`. -/
theorem third_layer_bound (words : Nat → Nat) (a0 : Nat)
    (guarantee : ∀ a : Nat, a ≠ a0 → a - 2 ≤ words a) :
    (a0 ≠ 4 → 2 ≤ words 0 + words 1 + words 2 + words 3 + words 4) ∧
    2 ≤ words 0 + words 1 + words 2 + words 3 + words 4 + words 5 := by
  constructor
  · intro h4
    have h := guarantee 4 (fun heq => h4 heq.symm)
    omega
  · by_cases h4 : a0 = 4
    · have h3 : 3 ≠ a0 := by omega
      have h5 : 5 ≠ a0 := by omega
      have g3 := guarantee 3 h3
      have g5 := guarantee 5 h5
      omega
    · have h := guarantee 4 (fun heq => h4 heq.symm)
      omega
