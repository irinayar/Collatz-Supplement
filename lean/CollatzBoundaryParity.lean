/-! Collatz XXIII, K1491 (positivity at every forced binary step at the boundary value `14`):
    the parity part of Lemma `xxiii:lem:bpthresh` and the forced bits of Lemma `xxiii:lem:bpforced`.

    For a bit sequence `eps` (the positions of a trial word, with `eps 0 = true` since `d_0 = 0`)
    the article puts `v_0 = 42` and `v_{t+1} = 3^{eps_t} (v_t - eps_t 2^t)`, so that
    `W_t = v_t / 2^t`. This module proves, for every such sequence:
    * `v_1 = 123` (`vseq_one`);
    * `v_t` is odd for every `t ≥ 1` (`vseq_odd`), hence `v_t ≠ 3 * 2^t`, that is `W_t ≠ 3`
      (`W_ne_three`);
    * the two admissible starts `1,0,0` and `1,1,0` give `v_3 = 123` and `v_3 = 363`, that is
      `W_3 = 123/8` and `363/8` (`forced_100`, `forced_110`);
    * `3` has order exactly `2^(n-2)` modulo `2^n` for `3 ≤ n ≤ 16` (`order_three`, by a
      finite check with repeated squaring, `sqmod_eq`), the check behind "`3^{-J} mod 2^n` runs through the residues `≡ 1, 3 (mod 8)`".
    The deficit-growth part of Lemma `xxiii:lem:bpthresh` (real inequalities) and the counting
    theorems of K1491 are not formalized here. Core Lean only: no Mathlib import. No `sorry`,
    no `native_decide`. -/

/-- One step of the article's recursion `v_{t+1} = 3^{eps_t} (v_t - eps_t 2^t)`. -/
def vstep (e : Bool) (t : Nat) (v : Int) : Int :=
  if e then 3 * (v - 2 ^ t) else v

/-- The sequence `v_t = 2^t W_t` of a bit sequence `eps`, starting from `v_0 = 42`. -/
def vseq (eps : Nat → Bool) : Nat → Int
  | 0 => 42
  | t + 1 => vstep (eps t) t (vseq eps t)

theorem vseq_one (eps : Nat → Bool) (h0 : eps 0 = true) : vseq eps 1 = 123 := by
  simp [vseq, vstep, h0]

theorem two_pow_even (t : Nat) (ht : 1 ≤ t) : (2 : Int) ^ t % 2 = 0 := by
  obtain ⟨s, rfl⟩ : ∃ s, t = s + 1 := ⟨t - 1, by omega⟩
  rw [Int.pow_succ]
  generalize (2 : Int) ^ s = p
  omega

/-- Lemma `xxiii:lem:bpthresh`, parity part: `v_t` is odd for every `t ≥ 1`. -/
theorem vseq_odd (eps : Nat → Bool) (h0 : eps 0 = true) :
    ∀ t, 1 ≤ t → vseq eps t % 2 = 1 := by
  intro t ht
  induction t with
  | zero => omega
  | succ t ih =>
    rcases Nat.eq_zero_or_pos t with h | h
    · subst h; rw [vseq_one eps h0]; decide
    · have hv := ih h
      show vstep (eps t) t (vseq eps t) % 2 = 1
      cases he : eps t with
      | false => simpa [vstep] using hv
      | true =>
        have hp := two_pow_even t h
        simp only [vstep, ↓reduceIte]
        generalize vseq eps t = v at hv
        generalize (2 : Int) ^ t = p at hp
        omega

/-- `W_t ≠ 3` for `t ≥ 1`: since `W_t = v_t / 2^t`, this is `v_t ≠ 3 * 2^t`. -/
theorem W_ne_three (eps : Nat → Bool) (h0 : eps 0 = true) (t : Nat) (ht : 1 ≤ t) :
    vseq eps t ≠ 3 * 2 ^ t := by
  intro h
  have hv := vseq_odd eps h0 t ht
  have hp := two_pow_even t ht
  rw [h] at hv
  generalize (2 : Int) ^ t = p at hv hp
  omega

/-- Lemma `xxiii:lem:bpforced`: the start `1,0,0` gives `v_3 = 123` (`W_3 = 123/8`). -/
theorem forced_100 (eps : Nat → Bool) (h0 : eps 0 = true) (h1 : eps 1 = false)
    (h2 : eps 2 = false) : vseq eps 3 = 123 := by
  simp [vseq, vstep, h0, h1, h2]

/-- Lemma `xxiii:lem:bpforced`: the start `1,1,0` gives `v_3 = 363` (`W_3 = 363/8`). -/
theorem forced_110 (eps : Nat → Bool) (h0 : eps 0 = true) (h1 : eps 1 = true)
    (h2 : eps 2 = false) : vseq eps 3 = 363 := by
  simp [vseq, vstep, h0, h1, h2]

/-- `k` successive squarings modulo `m`. -/
def sqmod (m : Nat) : Nat → Nat → Nat
  | 0, x => x % m
  | k + 1, x => sqmod m k (x * x % m)

theorem sqmod_eq (m : Nat) : ∀ k x, sqmod m k x = x ^ (2 ^ k) % m := by
  intro k
  induction k with
  | zero => intro x; simp [sqmod]
  | succ k ih =>
    intro x
    rw [sqmod, ih, ← Nat.pow_mod, Nat.pow_succ, Nat.pow_mul, Nat.pow_two, Nat.mul_pow]

/-- Finite check: `3` has order exactly `2^(n-2)` modulo `2^n` for `3 ≤ n ≤ 16`. -/
theorem order_three_check :
    (List.range 14).all (fun i =>
      sqmod (2 ^ (i + 3)) (i + 1) 3 == 1 && sqmod (2 ^ (i + 3)) i 3 != 1) = true := by
  decide

theorem order_three (n : Nat) (h3 : 3 ≤ n) (h16 : n ≤ 16) :
    3 ^ (2 ^ (n - 2)) % 2 ^ n = 1 ∧ 3 ^ (2 ^ (n - 3)) % 2 ^ n ≠ 1 := by
  have hc := order_three_check
  rw [List.all_eq_true] at hc
  have hi := hc (n - 3) (List.mem_range.mpr (by omega))
  have e1 : n - 3 + 3 = n := by omega
  have e2 : n - 3 + 1 = n - 2 := by omega
  rw [e1, e2, sqmod_eq, sqmod_eq] at hi
  simp only [Bool.and_eq_true, beq_iff_eq, bne_iff_ne, ne_eq] at hi
  exact hi

#print axioms vseq_odd
#print axioms W_ne_three
#print axioms forced_110
#print axioms order_three
