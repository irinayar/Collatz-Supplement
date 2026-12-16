/-!
# K999: carry-state separation for the shortcut Collatz map

For the least-significant-bit carry recursion, a state (g,a) is valid
when g < 3^a. The new bit is lifted to z = g + 3^a b, after which
the shortcut step is applied, increasing the exponent on odd input.
-/

namespace CollatzCarry

abbrev State := Nat × Nat

def lifted (s : State) (b : Bool) : Nat :=
  s.1 + 3 ^ s.2 * b.toNat

def step (s : State) (b : Bool) : State :=
  let z := lifted s b
  if z % 2 = 0 then (z / 2, s.2)
  else ((3 * z + 1) / 2, s.2 + 1)

def Valid (s : State) : Prop := s.1 < 3 ^ s.2

theorem pow_three_odd (a : Nat) : 3 ^ a % 2 = 1 := by
  induction a with
  | zero => decide
  | succ a ih =>
    rw [Nat.pow_succ, Nat.mul_mod, ih]

theorem lifted_parity (s : State) (b : Bool) :
    lifted s b % 2 = (s.1 + b.toNat) % 2 := by
  cases b <;> simp [lifted, Nat.add_mod, pow_three_odd]

/-- The implementation agrees exactly with the two branches of K999. -/
theorem step_explicit (s : State) (b : Bool) :
    step s b =
      if (s.1 + b.toNat) % 2 = 0 then
        ((s.1 + 3 ^ s.2 * b.toNat) / 2, s.2)
      else
        ((3 * s.1 + 3 ^ (s.2 + 1) * b.toNat + 1) / 2, s.2 + 1) := by
  unfold step
  dsimp only
  rw [lifted_parity]
  split
  · rfl
  · cases b <;> simp [lifted, Nat.pow_succ] <;> congr 1 <;> omega
/-- The two lifted input intervals partition [0, 2 * 3^a). -/
theorem lifted_lt (s : State) (b : Bool) (h : Valid s) :
    lifted s b < 2 * 3 ^ s.2 := by
  unfold Valid at h
  cases b <;> simp [lifted] <;> omega

/-- The invariant propagates, and the next output's doubled carry
    identifies which half the input came from, even when a changes. -/
theorem step_bounds (s : State) (b : Bool) (h : Valid s) :
    Valid (step s b) ∧
      (if b then 3 ^ (step s b).2 ≤ 2 * (step s b).1
       else 2 * (step s b).1 < 3 ^ (step s b).2) := by
  have hz := lifted_lt s b h
  unfold Valid at h
  unfold Valid step
  dsimp only
  split
  · rename_i he
    simp only
    cases b <;> simp [lifted] at * <;> omega
  · rename_i ho
    simp only [Nat.pow_succ]
    cases b <;> simp [lifted] at * <;> omega

theorem valid_step (s : State) (b : Bool) (h : Valid s) :
    Valid (step s b) := (step_bounds s b h).1

/-- Every reachable state obeys the invariant, at arbitrary depth. -/
inductive Reachable : Nat → State → Prop
  | zero : Reachable 0 (0, 0)
  | next {l : Nat} {s : State} (h : Reachable l s) (b : Bool) :
      Reachable (l + 1) (step s b)

theorem reachable_valid {l : Nat} {s : State} (h : Reachable l s) :
    Valid s := by
  induction h with
  | zero => change 0 < 3 ^ 0; decide
  | next _ b ih => exact valid_step _ b ih

/-- Universal no-cross-bit-collision theorem, stronger than finite checks. -/
theorem cross_bit_ne (s t : State) (hs : Valid s) (ht : Valid t) :
    step s false ≠ step t true := by
  intro he
  have h0 := (step_bounds s false hs).2
  have h1 := (step_bounds t true ht).2
  simp only [Bool.false_eq_true, ↓reduceIte] at h0
  simp only [↓reduceIte] at h1
  rw [he] at h0
  omega

theorem reachable_cross_bit_ne {l m : Nat} {s t : State}
    (hs : Reachable l s) (ht : Reachable m t) :
    step s false ≠ step t true :=
  cross_bit_ne s t (reachable_valid hs) (reachable_valid ht)

/-- Further consequence: each noninitial reachable state itself determines
    the most recent input bit. -/
theorem recover_bit (s t : State) (b c : Bool) (hs : Valid s)
    (ht : Valid t) (he : step s b = step t c) : b = c := by
  cases b <;> cases c
  · rfl
  · exact False.elim (cross_bit_ne s t hs ht he)
  · exact False.elim (cross_bit_ne t s ht hs he.symm)
  · rfl

#print axioms pow_three_odd
#print axioms lifted_parity
#print axioms step_explicit
#print axioms lifted_lt
#print axioms step_bounds
#print axioms valid_step
#print axioms reachable_valid
#print axioms cross_bit_ne
#print axioms reachable_cross_bit_ne
#print axioms recover_bit

end CollatzCarry



