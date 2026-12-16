/-! Collatz XVII, K1044 (and its corollaries K1042/K1043): for a fixed carry `gamma`, write
    `alpha gamma A` for the least word length realising `gamma` with exactly `A` odd steps.
    The set `S_L = {A ≥ A_min : alpha gamma A ≤ L}` (the realising-A set at length `L`) is an
    initial segment of `[A_min, ∞)` at *every* level `L` exactly when `alpha gamma` is
    non-decreasing on `[A_min, ∞)` -- a two-line equivalence, stated here abstractly for any
    `f : Nat → Int` and any lower bound `A_min`, since nothing in the proof uses the Collatz
    structure. Instantiating `f = alpha gamma` and `A_min = A_min gamma` recovers exactly
    K1044's proposition; `MonoFrom` holding is K1044's hypothesis (checked exhaustively in the
    article, not proved there); the two directions below are the "two-line proof" of K1044,
    and `mono_attains_lower_end` is K1043's "the lower end is always attained" read off as an
    immediate corollary of monotonicity alone. Core Lean only: no Mathlib import is needed. -/

/-- The sublevel-set-is-initial-segment property (K1042's interval property, stated for every
    level at once): for every level `L`, if `a ≤ b` (both at least `A_min`) and `f b ≤ L`, then
    `f a ≤ L` too -- so `{A ≥ A_min : f A ≤ L}` is downward closed from `A_min`, i.e. an initial
    segment, at every `L`. -/
def SublevelInitialSegment (f : Nat → Int) (A_min : Nat) : Prop :=
  ∀ (L : Int) (a b : Nat), A_min ≤ a → a ≤ b → f b ≤ L → f a ≤ L

/-- `f` is monotone (non-decreasing) on `[A_min, ∞)`. -/
def MonoFrom (f : Nat → Int) (A_min : Nat) : Prop :=
  ∀ a b : Nat, A_min ≤ a → a ≤ b → f a ≤ f b

/-- K1044: the interval property at every level is equivalent to monotonicity.
    (⇐) is immediate: if `f` is monotone and `f b ≤ L` with `a ≤ b`, then `f a ≤ f b ≤ L`.
    (⇒) takes `L := f b` itself: the hypothesis `f b ≤ L` is then `le_refl`, and the interval
    property at this particular `L` gives exactly `f a ≤ f b`. No case not covered by either
    direction, and neither direction uses anything beyond `≤`'s reflexivity and transitivity. -/
theorem sublevel_iff_mono (f : Nat → Int) (A_min : Nat) :
    SublevelInitialSegment f A_min ↔ MonoFrom f A_min := by
  constructor
  · intro h a b ha hab
    exact h (f b) a b ha hab (Int.le_refl (f b))
  · intro h L a b ha hab hfb
    exact Int.le_trans (h a b ha hab) hfb

/-- K1043's "attained lower end," as a corollary of monotonicity alone: if `f` is monotone from
    `A_min` and some `a ≥ A_min` has `f a ≤ L`, then `f A_min ≤ L` as well -- the sublevel set at
    level `L`, whenever non-empty, always contains `A_min` itself. -/
theorem mono_attains_lower_end (f : Nat → Int) (A_min a : Nat) (L : Int)
    (hmono : MonoFrom f A_min) (ha : A_min ≤ a) (hfa : f a ≤ L) : f A_min ≤ L :=
  Int.le_trans (hmono A_min a (Nat.le_refl A_min) ha) hfa

/-- Converse direction stated separately for clarity (the easy half of K1044, isolated): a
    monotone `f` has the interval property at every level. Follows at once from
    `sublevel_iff_mono`; kept as its own named theorem since it is the direction actually used
    to *derive* K1042 (the interval property) from the checked hypothesis K1044 assumes. -/
theorem mono_imp_sublevel (f : Nat → Int) (A_min : Nat) (h : MonoFrom f A_min) :
    SublevelInitialSegment f A_min :=
  (sublevel_iff_mono f A_min).mpr h

/-- A concrete corollary matching the article's own worked case, K1027: the specific arrival
    law `alpha_2 A = 2 * A - 1` (for the carry value `2`, `A_min = 1`) is itself monotone, hence
    by `mono_imp_sublevel` automatically has the interval property and attains its lower end --
    recovering, for this one named carry, both K1042 and K1043 from the closed form alone,
    with no case analysis. -/
theorem alpha2_mono : MonoFrom (fun A => 2 * (A : Int) - 1) 1 := by
  intro a b _ hab
  show 2 * (a : Int) - 1 ≤ 2 * (b : Int) - 1
  have : (a : Int) ≤ (b : Int) := by exact_mod_cast hab
  omega
