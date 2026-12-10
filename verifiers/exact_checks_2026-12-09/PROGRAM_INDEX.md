# Program index (9 December 2026)

Description = the first comment line of the file. Build: how the program was compiled in the audit (see README).

| File | Build | Description |
|---|---|---|
| `a1_persistence_binomial_check.cs` | program with Main | A1: numerical sanity of the two cited standard facts and of Theorem A with explicit constants. |
| `a1_turning_band_check.cs` | program with Main | A1: audit of seven:turning (turning band, rotation index) and of the reduction /w/ <= N(delta0) of seven:wind-typical. |
| `a1_turning_low_values_variant.cs` | program with Main | A1: audit of seven:turning (turning band, rotation index) and of the reduction /w/ <= N(delta0) of seven:wind-typical. |
| `a1_walk_bridge_exact_check.cs` | program with Main | A1: numerical audit of seven:wind-typical: Theorem A sum, Theorem B steps (exact small L), exact DP for L*P(E) and ratio to (1+d)(1+d+eps) |
| `a1_word_orbit_excursion_types.cs` | program with Main | word 1110100: orbit, excursion types, w, rho, exact |
| `a2_k366_failures_x12_largek.cs` | program with Main | A2 program 3: failures of strict monotonicity for x in {1,2} (and optionally x up to xmax) at large k, and |
| `a2_k366_inverse_tree_pairs.cs` | program with Main | A2 program 1: inverse-tree least origins H_k(x,r); reproduces the K366 count (x<=600, k<=11, r<=14) |
| `a2_k366_replacement_and_stops.cs` | program with Main | A2 program 2: for every m <= N in the K366 classes, build q as in the proof, check q<m, that the forward |
| `a4_k358_meeting_layer_47_64t.cs` | program with Main | A4: meeting layer n=47+64t (source word 111101), targets of length 12 with 9 odd letters; and residues of t mod 81. |
| `a4_k358_origin_repair_376_15_934.cs` | program with Main | A4: origin-changing repair: 376 whole removals, 15 partial overlaps, 934 candidates inside the normalized D12195 rule. |
| `a4_k358_pair_ranges_and_9v15.cs` | program with Main | A4: small checks: (a) h-ranges 443/443/279 of Proposition five:base-pairs; (b) the 9-versus-15 compact row reduces to C121 by cancelling suffix 110. |
| `a4_k358_six_unit_families_in_c44.cs` | program with Main | A4: the six unit families of the roster paragraph: validity, and containment in the retained C44 rows (same target word). |
| `a4_k358_successor_union_v_crosscheck.cs` | program with Main |  |
| `a4_k358_successor_unions_c44_progression.cs` | program with Main | A4 audit of K358 successor unions (CollatzSeven, section "Intermediate results"): independent recomputation. |
| `a4_k358_templates_overlay_caps.cs` | program with Main | A4: ternary overlay: 961 templates 1^k 0^e 1 0^(2s), tail bound, positive 3-adic complement (49.961%), V_{L,r} and caps. |
| `additive_ancestor_replay.cs` | program with Main | Replay: 120 affine certificates and band, 73 count pairs, suffix envelope, finite origin check, tail constants. |
| `admissible_815_check.cs` | program with Main | count A<=1e12 with an integer L in (A*alpha, A*beta], alpha=log2(3), beta=alpha+1/(3*2^68*ln2) |
| `admissible_sizes_cf_check.cs` | program with Main | smallest A (odd steps) with 0 < L log 2 - A log 3 <= A/(3M), L = ceil(A log2 3): the smallest denominator of a fraction L/A in (alpha, alpha + 1/(3 M ln 2)] |
| `all_length_first_step_checks.cs` | program with Main | Unrestricted first-step partners: finite interval certificate, tail constants, and the short pullback. |
| `all_member_reciprocal_check.cs` | program with Main |  |
| `analytic_transfer_checks.cs` | program with Main | Codex 13:46: minimum partner in one odd run, the height bound, the finite-cutoff densities for 13 mod 32, |
| `ancestor_envelope_caps.cs` | program with Main | a_r = 3^r/2^l_r, S_r = (1/3) sum_{i<=r} 3^i/2^l_i, l_i = bit length of 3^i |
| `ancestor_floor_and_layer_graph.cs` | program with Main | (1) Sharper all-length floor for the expanding-ancestor catalogue. (2) Finite carry graph for the (k+2,r+4) layer. |
| `any_prefix_and_neighbours.cs` | program with Main | Arbitrary free prefixes (affordability, square-weight capacity), the larger two-block head, |
| `audit_B3_beatty_shell_check.cs` | program with Main | B3 audit program 2: subsection seven:beatty of CollatzSeven_v7. |
| `audit_B3_thresholds_check.cs` | program with Main | B3 audit program 1: subsection seven:thresholds-proofs of CollatzSeven_v7. |
| `audit_figures_checks.cs` | program with Main | Audit figures: 62-family interval, retained C44 overlap, C131 ternary union, twenty-step extension. |
| `b_mod_3m_restore_check.cs` | program with Main | distribution of B mod 3^m over all compositions (e_1..e_g) of E into positive parts; B = sum_{i<g} 3^(g-1-i) 2^(E_i), E_0 = 0 |
| `b1_census_audit.cs` | program with Main | letters: bit i of w is the parity of input i |
| `b1_cls_audit.cs` | program with Main | C08 |
| `b1_dens_audit.cs` | program with Main |  |
| `b1_dep_audit.cs` | program with Main |  |
| `b1_extra_audit.cs` | program with Main | 1. finite-field transfer: all frequencies, profiles of length <=8 |
| `b1_mask_audit.cs` | program with Main | does a positive m<x with S^l(m)=y exist, l<=depth |
| `b2_adaptive_ledger_reconstruction.cs` | program with Main | Reconstruction of the early adaptive ledger at M = 2075*2^60 (shortcut map) |
| `b2_early_block_second_reading.cs` | program with Main |  |
| `b4_audit_survivor_laminar.cs` | program with Main | B4 second-reading audit of seven:survivor-proofs and seven:laminar (CollatzSeven_v7). |
| `binary_digits_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of the binary-digits-to-parity formulas. |
| `binary_survivor_replay.cs` | program with Main | independent replay: binary survivor model of K360 (D = 181 cylinders), compressions, safe classes |
| `bundle_profile_restore_check.cs` | program with Main | bundle of shortcut orbits: N_k = #{T^{k-1}(n): n<=N}; tau(n) = least k at which a smaller start has the same value |
| `c143_residue_prefixcut_audit_A3.cs` | program with Main | A3 audit program: C143 residue bounds, precision 27, prefix cut 81, next gap. |
| `c4_product_corollaries_check.cs` | program with Main | C4 = genuine first returns to [n,H] with at most ten odd steps or at most four resets. Direct check of the product corollaries. |
| `c44_ledger_contribution.cs` | program with Main | Regenerate C44 (inverse target words through length 24 behind the forward words 1101 and 11101) and compute what its |
| `canonical_floor_cutoffs.cs` | program with Main | 32 q^6 < (9q^3-3)^2 with q=193/200 |
| `carry_budget18_replay.cs` | program with Main | Budget 18 filtered displacement set with a compact bit layout (carry range depends on i,j); plus the budget-19 witness. |
| `carry_cylinder_test.cs` | program with Main | Random test of the carry-cylinder identities: C_t, binary integrality, ternary endpoint, shifted target. |
| `carry_fifteen_even_replay.cs` | program with Main | Independent replay: equal-count carry classification (own implementation) and the stated word identities. |
| `carry_history_and_accounting_check.cs` | program with Main | fixed-source backward recursion |
| `carry_lift_eight_odd.cs` | program with Main | Actual lift of the e=19 witness through the prefix 1^8. |
| `carry_lift_seven_odd.cs` | program with Main | Actual lift of the e=17 witness through the prefix 1^7. |
| `carry_pruned_budget19.cs` | program with Main | Filtered displacement sets with dead states pruned: at layers b>=1 carries are divisible by 3, so store s=R/3. |
| `carry_reverse_pruned_control.cs` | program with Main | Reverse filtered carry graph with the mod-3 pruning at positive layers; states and displacement counts for e=2..10. |
| `carry_sixteen_seventeen.cs` | program with Main | Filtered equal-count displacement set for a given even budget e (bit-array reverse closure), with an explicit witness check. |
| `carryover_checks_2026-11-29.cs` | program with Main | Checks of results that were set aside from earlier articles. |
| `certified_and_rounding_check.ps1` | PowerShell script (not C#) | PowerShell program (saved as text), 2026-11-30: replay of the two rounding families and the unit-target construction. |
| `chat13_certificates_check.cs` | program with Main | S24/S25 potential barrier 2(2/3)^r(2^k n+1) < 3(m+1) (n>=3, k<=25); S25 cylinders to depth 18; S29 band excursion; W24 two-even classification |
| `chat13_items_check.cs` | program with Main | checks: (a) S09 987-input bound; (b) maximal odd-orbit correction product for starts <= 524285; (c) fivefold band constant; (d) pure (2,1)^N |
| `class26_and_cores.cs` | program with Main | The class-26 progression outside the enlarged successor list, and the core census and expansion at endpoint 19. |
| `class26_and_cores_rounding.cs` | program with Main | The class-26 progression outside the enlarged successor list, and the core census and expansion at endpoint 19. |
| `closed_completions_check.cs` | program with Main | all words from auxiliary 1 with scale <= C29, stopped at 29th odd move |
| `coalescence_mean_restore_check.cs` | program with Main | exact d_k, k<=15, from one period 3*2^j (j=k-1) of the minimality indicator beyond 2^j/12; then the rational bounds for E[tau] |
| `collatzfive_first_records_check.cs` | program with Main | Checks for the first records of the fifth notebook: successor rules, long one-zero horizons at the fixed base, |
| `companion_rule_bruteforce32.cs` | program with Main | Brute-force check of the depth-32 increment of the rule n = 2247 mod 2592: enumerate every n = 7 mod 32 below 2^32, |
| `companion_rule_bruteforce32_corrected.cs` | program with Main | Brute-force check of the depth-32 increment of the rule n = 2247 mod 2592: enumerate every n = 7 mod 32 below 2^32, |
| `companion_rule_marginal.cs` | program with Main | Candidate rule: n = 2247 + 2592 h, m = 1775 + 2048 h, T^5(n) = T^11(m), m < n.  (1) brute-force check; |
| `companion_rule_marginal_corrected.cs` | program with Main | Candidate rule: n = 2247 + 2592 h, m = 1775 + 2048 h, T^5(n) = T^11(m), m < n.  (1) brute-force check; |
| `core_type_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): which complete runs of the common tail pass the stated core conditions? |
| `crt_sensitivity_restore_check.cs` | program with Main | independent check of the reconstructed 21 Nov CRT-sensitivity results from the 119-rule inventory |
| `cycle_tails_check.cs` | program with Main | replay: from z forward to q, all states >= x, return (steps, peak) or (-1,0) |
| `defect_switch_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): second reading of the defect-switch law and of the bounded-reset construction. |
| `depth8_audit_recomputed.cs` | program with Main | Depth-8 two-sided audit (16 November 2026 note), recomputed: mask, counts, cylinder list, refinement by depth. |
| `detour_limit_capacity.cs` | program with Main | How much inverse meetings at a state can cover: capacity of the proper cores, and the word mass at ratio 4^-s. |
| `detour_limit_second.cs` | program with Main | Second computation: backward recursion with lower and upper truncation values; union by the isometry. |
| `drawup_restore_check.cs` | program with Main | drawup D_eps(n) = max_{i<j} (X_j - X_i + eps (j-i)), X_j = A_j ln3 - j ln2, shortcut orbit of n until it reaches 1; n <= N |
| `early_block_induction_checks_R20.cs` | program with Main | symbolic trace of A*u+B under the ordinary map while parity is parameter independent |
| `eight_nine_even_census_bounds_check.cs` | class library + replay_fraction_type.cs | Independent check of the eight- and nine-even censuses, marginals and uniform parent-share bounds. |
| `eleven_anchors_check.cs` | class library (static methods, started by run_class.cs) | Shifted anchors: counts of classes with D_k < 1 / > 1 for k <= 9, worst class, extendible optimum E_9 (> 1), |
| `eleven_blocks_check.cs` | class library (static methods, started by run_class.cs) | (1) Step 41 meeting-only certificates and the three covered shares. |
| `eleven_boxes_check.cs` | class library (static methods, started by run_class.cs) | Boxes r mod 2^k (k <= 11): (1) the eleven stated whole-box meetings; (2) complete search for a whole-box |
| `eleven_breadth16_check.cs` | class library (static methods, started by run_class.cs) | n = 3 mod 4, residues mod 65536: first uniform direct descent up to step 16, compressed cylinders at |
| `eleven_breadth5_check.cs` | class library (static methods, started by run_class.cs) | n = 3 mod 4 cylinders n = r + 2^j v, j = 2..18, with k = j - a <= 6 even letters; v = d + 3t. Same number of |
| `eleven_bridge2_check.cs` | class library (static methods, started by run_class.cs) | Exclusive high-bridge closure of odd-run chains, z=63, x=81, u=1079, q=244: for each H and D the numbers of |
| `eleven_bridge207_check.cs` | class library (static methods, started by run_class.cs) | Family F(k,s): j = k+s, r0 >= 2 least with 3^(r0+j) > 2^(r0+2j+1), r = k+r0 <= H, P = 2^(r0+2j+1), |
| `eleven_bridges_check.cs` | class library (static methods, started by run_class.cs) | Adjacent-cut bridges between A=[5,Y), B=[Y,2Y), C=[2Y,inf) on simple paths of unit states >= 5. |
| `eleven_chaindual_check.cs` | class library (static methods, started by run_class.cs) | Closed chains of odd-run macros for z=63, x=81, u=1079, q=244: zero-price cap below H, and the rebate on |
| `eleven_clusters_check.cs` | class library (static methods, started by run_class.cs) | Checks of the compact-cycle lemmas on actual simple paths of unit states >= 5, cuts Y = 2^h, h >= 2. |
| `eleven_cutflux_check.cs` | class library (static methods, started by run_class.cs) | Check of the 2026-12-04 20:18 odd-clock occupation and balanced-interior bounds. |
| `eleven_cycles815_check.cs` | class library (static methods, started by run_class.cs) |  |
| `eleven_deeper_check.cs` | class library (static methods, started by run_class.cs) | Certificates "n = rb mod 2^d and n = rt mod 3^h: T^j(n) = T^l(m), m = A + Q u < n" checked as affine |
| `eleven_depthfloor_check.cs` | class library (static methods, started by run_class.cs) | tau(n) = first j >= 0 with T^j(n) on the shortcut orbit of a smaller positive number (values below n included). |
| `eleven_equalcensus_check.cs` | class library (static methods, started by run_class.cs) | n = 3 mod 4. Classes mod 2^j without coefficient crossing, split by n mod 3: is there a smaller number with |
| `eleven_equalstep_check.cs` | class library (static methods, started by run_class.cs) | Open classes n = r + 2^k v: has ANY member a smaller m with T^j(m) = T^j(n), j <= k (same number of steps)? |
| `eleven_exit_check.cs` | class library (static methods, started by run_class.cs) | Signed-exit packet: occupation recurrence to L=400 with halving rule, interval covers, partial summation |
| `eleven_exitimages_check.cs` | class library (static methods, started by run_class.cs) | Signed low chains of a successful stretch with shifted (terminal-aware) images, prefix reservation, |
| `eleven_farey_check.cs` | class library (static methods, started by run_class.cs) | Farey cone for the fourth cell: enclosures of log2(3) in integers scaled by 10^80, the two fractions |
| `eleven_figdata_check.cs` | class library (static methods, started by run_class.cs) | Data for the Collatz XI figures: least origins H_k(x,r) (x=4,5,7; k=27,28), two exact paths, meeting classes. |
| `eleven_fixedtargets_check.cs` | class library (static methods, started by run_class.cs) | Fixed-target lower counts: depths and certificates for the affine family y=486t+364, z=128t+95, x=162t+121; |
| `eleven_fourthcell_check.cs` | class library (static methods, started by run_class.cs) | Fourth cell: M <= z < 2M, z = 8395935 mod 2^24, x = z+2, q = 3z+7; prefix of 22 letters to w = (Az+B)/2^22; |
| `eleven_imagesets_check.cs` | class library (static methods, started by run_class.cs) | Source-63 comparison: H = 64000, floor x = 81, u = 1079, q = 244, B = checked states before u, plus u and q. |
| `eleven_inverse_check.cs` | class library (static methods, started by run_class.cs) | Compact returns at a cut Y = 2^h: words 10, 110, 101, unique predecessor, shallow-start count; ratios of the sum cap. |
| `eleven_jointmacro_check.cs` | class library (static methods, started by run_class.cs) | Joint singleton/bridge resources of complete odd-run macros: z=63, x=81, u=1079, q=244, corridor [128,H), |
| `eleven_junction_check.cs` | class library (static methods, started by run_class.cs) | Independent check of the junction-precision bounds (ChatGPT delivery of 2026-12-04 22:17). |
| `eleven_meeting_check.cs` | class library (static methods, started by run_class.cs) | n = 47 + 64t, T^6(n) = 182 + 243t = T^12(m), words of length 12 with nine odd inputs. |
| `eleven_meetings1325_check.cs` | class library (static methods, started by run_class.cs) | Certificates "box r mod 2^k, v = v0 mod 3^h: T^j(n) = T^l(m), 0 < m = A + Q u < n" (CSV rows), checked as |
| `eleven_necessary_check.cs` | class library (static methods, started by run_class.cs) | Open classes r mod 2^k. (2) ternary residues n mod 3^8 excluded by the verified certificates: common to all |
| `eleven_older_check.cs` | class library (static methods, started by run_class.cs) | Older omitted items: (1) affordable inverse search class counts at M=2075*2^60, E=5..8; |
| `eleven_phase_check.cs` | class library (static methods, started by run_class.cs) | Recursion with image width H_r = 3^r + ceil((3/2)^r) (H_0 = 1) for all states and for odd states, |
| `eleven_prefix_check.cs` | class library (static methods, started by run_class.cs) | Prefix-restricted versions of the word-count recursion for W(2^L): prefixes 1, 10, 11, against |
| `eleven_prefixgroups_check.cs` | class library (static methods, started by run_class.cs) | Compositions of r (9 <= r <= 18) into p = 9 positive exponents, affine constant c = sum 3^(p-1-j) 2^(s_j), |
| `eleven_r75_check.cs` | class library (static methods, started by run_class.cs) | Partial check of the R75 B table: least origins H_k(x,r), k = 27, 28, by inverse trees. |
| `eleven_rootlog_check.cs` | class library (static methods, started by run_class.cs) | Recursion for W(2^L): B(L) = min(2^L, L + sum_r min(binom(L,r), B(ceil(log2(2*3^r))))). |
| `eleven_rootlog_steps.cs` | class library (static methods, started by run_class.cs) | Checks each inequality used in the induction for W(2^L) <= 19 f(L), f(L) = 2^(gL)/sqrt(L+1), 100 <= L <= max. |
| `eleven_runfans_check.cs` | class library (static methods, started by run_class.cs) | Complete odd-run macros and landing fans on the sample z=63, x=81, u=1079, q=244, interfaces h=7..13. |
| `eleven_shifted_check.cs` | class library (static methods, started by run_class.cs) | Shifted targets: lift counts A_k, anchor optima D_k(4), D_k(7) by a table over residues mod 3^(k-1), |
| `eleven_singleton_check.cs` | class library (static methods, started by run_class.cs) | Exact checks for the singleton-run bounds (m = occurrences of 010 in a parity word of length j, a = ones). |
| `eleven_step39cap_check.cs` | class library (static methods, started by run_class.cs) | Partner words of lengths 15-19 at source steps 1-10 on all 5184 progressions (variant of eleven_step39full_check). |
| `eleven_step39full_check.cs` | class library (static methods, started by run_class.cs) | All 5184 progressions n = N_j + B*b + 81*B*w (j < 64, b < 81): direct descent, or a fixed smaller origin |
| `eleven_step39inv_check.cs` | class library (static methods, started by run_class.cs) | Backward search on all 5184 progressions: origins A + Q*w (0 < Q <= 81B, 0 < A < smallest member) with a |
| `eleven_step39long_check.cs` | class library (static methods, started by run_class.cs) | Partner words of lengths 13 and 14 on all 5184 progressions (variant of eleven_step39full_check). |
| `eleven_step39neg_check.cs` | class library (static methods, started by run_class.cs) | Depth-92 search on the 64 slices n = n_h + S*w: direct descent, or a fixed smaller origin A + B*w |
| `eleven_step40_check.cs` | class library (static methods, started by run_class.cs) | Step 40: t = 100663434 + 11132555231232*(h + 64 v), n = R + M t; fixed affine smaller origins with |
| `eleven_step41_junct_check.cs` | class library (static methods, started by run_class.cs) | (1) Step 41: children n = N + S*h (stride 64*S), direct descents and fixed affine smaller origins (partner <= 14), s <= 104. |
| `eleven_step42_check.cs` | class library (static methods, started by run_class.cs) | Step 42: n = N + S*h (child stride 64*S) with S = 729*2^104; direct descents and fixed affine smaller |
| `eleven_step43_check.cs` | class library (static methods, started by run_class.cs) | Step 43: n = N + S*h (child stride 64*S) with S = 729*2^110; direct descents and fixed affine smaller |
| `eleven_step44_check.cs` | class library (static methods, started by run_class.cs) | Step 44: n = N + S*h (child stride 64*S) with S = 729*2^116; direct descents and fixed affine smaller |
| `eleven_step45_check.cs` | class library (static methods, started by run_class.cs) | Step 45: n = N + S*h (child stride 64*S) with S = 729*2^116; direct descents and fixed affine smaller |
| `eleven_step46_check.cs` | class library (static methods, started by run_class.cs) | Step 46: n = N + S*h (child stride 64*S) with S = 729*2^116; direct descents and fixed affine smaller |
| `eleven_step47_check.cs` | class library (static methods, started by run_class.cs) | Step 47: n = N + S*h (child stride 64*S) with S = 729*2^116; direct descents and fixed affine smaller |
| `eleven_step48_check.cs` | class library (static methods, started by run_class.cs) | Step 48: n = N + S*h (child stride 64*S) with S = 729*2^116; direct descents and fixed affine smaller |
| `eleven_terminal_check.cs` | class library (static methods, started by run_class.cs) | Terminal correction packet: eligible hits of odd sources, exact terminal bounds for anchors 1,4,7, |
| `eleven_twomacro_check.cs` | class library (static methods, started by run_class.cs) | Second passage after the fourth cell: for survivors y >= x of the first (k,e) passage, the odd run of |
| `eleven_unbalanced_check.cs` | class library (static methods, started by run_class.cs) | Unbalanced-junction packet: exact matrix conditions and power comparisons, brute word sums, |
| `eleven_witness132_check.cs` | class library (static methods, started by run_class.cs) | Explicit strict witness at centres (6,6,7), radius 1/32, in z = 128t+95, x = 162t+121, y = 486t+364: |
| `endpoint19_census_check.cs` | program with Main | Inverse words from T^19(x(t)), length <= 56, at most 16 even letters, on progressions t = r + P h. |
| `equal_count_depth22_check.cs` | class library + replay_fraction_type.cs | Independent check of the equal-count depth-22 census and the all-depth residual bound (Article III rec:equal22). |
| `exact_order_overlap_checks.cs` | program with Main | (1) overlap bound between good-word unions with k and k+t odd letters; (2) run counts at x=81; run-budget cutoffs. |
| `excursion_product_bound_check.cs` | program with Main | Check of the excursion bound 2^L/3^k <= (3z+1)/(3q) (1+3k/(x-3))^(1/9) on all successful normalized excursions, odd x<=20001. |
| `expanding_ancestor_replay.cs` | program with Main | Independent replay: expanding ancestor catalogue, all-length residual floor, first-crossing bounds, zero-tail height table. |
| `explorer_step05_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of the explorer step-05 accounting (C83, C84, C81). |
| `explorer_step06_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of explorer step 06 (two thirteen-step descents). |
| `explorer_step07_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of explorer step 07 (descents inside 871 mod 9216). |
| `explorer_step08_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of explorer step 08 (descents inside 871 mod 589824). |
| `explorer_step09_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of explorer step 09 (descents inside 871 mod 150994944). |
| `finite_clock_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): second reading of the finite-path occupation bound and the terminal-clock gap. |
| `finite_profile_count_check.cs` | program with Main | active first-return words at threshold n against the two finite counting bounds |
| `first_meeting_eligible_counts_R1.cs` | program with Main | R1: first smaller-origin meetings among pre-descent prefixes; counts for the registered numbers |
| `first_step_share_and_interval.cs` | program with Main | Checks of ChatGPT 14:51 (certified mass, height lemma, interval bound) and the actual union of first-step cylinders. |
| `first_step_share_second.cs` | program with Main | Second computation: each stopped word gives its class by a closed affine formula; union by an antichain of classes. |
| `five_even_chat_count_search_R6.cs` | program with Main | R6: search for the chat's counts 5,805 / 990 / 600 / 14,665 under natural readings (five-even, k=5). |
| `five_even_valuation_two_reduction_R6.cs` | program with Main | R6 program 2: five-even valuation-two reduction, short-branch maximum, valuation-one failure window, finite tables. |
| `fixed_step_depth8_replay.cs` | program with Main | Smaller meetings at T^j(x): direct integer counts, and exact ternary measures of falling backward words. |
| `fixed_step_meeting_checks.cs` | program with Main | Smaller meetings at T^j(x): direct integer counts, and exact ternary measures of falling backward words. |
| `flat_words_restore_check.cs` | program with Main | flat primitive necklaces (values >= 1, every excursion peak-right and valley-left), L <= 27 |
| `full_ledger.cs` | program with Main | Fixed-depth conditional-rule ledger: density of integers covered by coefficient crossing within T steps or by a listed |
| `full_ledger_montecarlo.cs` | program with Main | Fixed-depth conditional-rule ledger: density of integers covered by coefficient crossing within T steps or by a listed |
| `full_ledger_montecarlo100.cs` | program with Main | Fixed-depth conditional-rule ledger: density of integers covered by coefficient crossing within T steps or by a listed |
| `full_winding_family_check.cs` | program with Main | exact check: word W_m = (1^7 0^5)^m 1^7 0^4 : periodic rational orbit, values > 1, every peak right and every valley left of the centre |
| `gain_crossing_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of the gain-activated meeting set and the reverse exponent bound. |
| `gap114_shell_replay.cs` | class library (static methods, started by run_class.cs) | Replay 2026-12-02 (Claude): (A) the 114 parameter/modulus combinations of the |
| `greedy_history_tests.cs` | program with Main | Greedy inverse positions from G_s(n), s=0..3, for the listed least members n. |
| `harmonic_ratio_limit_check.cs` | class library + replay_fraction_type.cs | Harmonic (conserved-weight) bounds for the limiting residual factor: depth-53 bound, exact recurrence to 10000, double recurrence to 10^6. |
| `harmonic_residual_bound_check.cs` | class library + replay_fraction_type.cs | Harmonic (conserved-weight) bounds for the limiting residual factor: depth-53 bound, exact recurrence to 10000, double recurrence to 10^6. |
| `high_run_survey.cs` | program with Main | interruptions between high runs (odd states > 255) for all starts m <= 5e6; and the run-group bound examples |
| `high_start_crossing_threshold.cs` | program with Main | smallest g with some integer j: 0 < j/g - log2(3) <= 1/(3 ln2 2^71) |
| `impure_density_check.cs` | program with Main | Shaw's impure numbers (usual map C) versus the smaller-ancestor density of the shortcut map T. |
| `integer_test_step_limits.cs` | program with Main | Direct integer test: for random x = 3 mod 4, which smaller m reach T^2(x), and along which kind of path? |
| `interval_overlap_detour_replay_part1.cs` | program with Main | N70, S70, H, P, V |
| `interval_overlap_detour_replay_part2.cs` | class library (static methods, started by run_class.cs) |  |
| `inverse_detour_checks.cs` | program with Main | Inverse detours for 13 mod 32 (Codex 14:12). Args: barrier_finite_ledger.json meetings22.csv |
| `inverse_monotonicity_finite_origin_R6.cs` | program with Main | R6 program 3: finite-origin strict monotonicity of the minimum origin H_k(x,r), budgets k=0..24; first failure at k=20. |
| `k282_global_allowance_replay.cs` | program with Main | Corrected certificate. State (k, z mod 3^n with n=K-k, l). Boundary when digits are known: min(1, 3^n / lambda^2). |
| `k293_restricted_union_check.cs` | program with Main | Independent check of K293: x = 27 + 10368 h. |
| `k335_scan_check_part1.cs` | program with Main | K335: starts x=47+64r, r<=3000; first coefficient crossing 3^b<2^j; descent there; C08 suffix inside the word |
| `k335_scan_check_part2.cs` | class library (static methods, started by run_class.cs) |  |
| `k356_fraction_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of the crossing horizon (K356). |
| `k652_export_port.cs` | program with Main | C# port of fast.cpp (K652 residual enumerator, SourceClip archive, fast.cpp sha256 8aaef166...). |
| `k654_mask_replay.cs` | program with Main | k654_mask_replay.cs  (Claude, writer, 2026-12-09) |
| `k654_mask_replay_periodic.cs` | program with Main | k654_mask_replay.cs  (Claude, writer, 2026-12-09) |
| `k695_k696_replay.cs` | program with Main | k695_k696_replay.cs (Claude, writer, 2026-12-09): independent replay of the census of K695 and K696 from the definitions |
| `k7_k777_resonance_check.cs` | program with Main | Check of K776/K777 (current article): for a legal connector W(x)=(3^d x+b)/2^B between centres u/v and u'/v', |
| `k7_k778_minimum_check.cs` | program with Main | K778 checks (current article): hockey-stick count of expanding words, compulsory length, the 9^D form, and the example N=2^40. |
| `k7_k779_lemmaC_check.cs` | program with Main | Check of Lemma C (ThreePrimes chat, 2026-12-07 23:50): n = 2^k t - 1 with t odd, t = 3^k (mod 4), meets n-1 at step k+2 |
| `k7_k781_k782_check.cs` | program with Main | k7_k781_k782_check.cs  (Claude, 2026-12-08) |
| `k7_k783_register_check.cs` | program with Main | k7_k783_register_check.cs  (Claude, writer, 2026-12-08) - independent check of the register automaton |
| `k7_k784_source_certificate_check.cs` | program with Main | k7_k784_source_certificate_check.cs  (Claude, writer, 2026-12-08) |
| `later_endpoints_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of the search at the 21 later endpoints (pairs (d_i,j_i), height parameter H). |
| `later_meetings_branches.cs` | program with Main | Later meetings on successor classes: third-iterate rule, the endpoint-19 inverse search, and the two recurrence cores. |
| `later13_and_three_rule_counts.cs` | program with Main | Codex's later-meeting results: the 34-pattern union and the thirteen families; and counts with the normalized rule. |
| `least_ancestor_counts.cs` | program with Main | Law of the least ancestor A(x): direct shares of A(x) < x/t, and exact unions of the classes with 2^l/3^k <= 1/t. |
| `least_ancestor_good_words.cs` | program with Main | Lower-bound construction: good words with k=3n odd letters in l=4n, multiplicity of their classes, union measure. |
| `local_replacement_check.cs` | program with Main | minimum origins H_k(x,r) by the inverse tree; test the local replacement classes |
| `low_state_rules_block_count.cs` | program with Main | Second count, by blocks (odd run, even run), with exact integers; and a direct check of the predecessor rule. |
| `low_state_rules_dp.cs` | program with Main | How many never-descended parity words survive C08 applied at every state whose coefficient is below 2, |
| `macro_join_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of the bounded repeated-block (macro) bound, the defect identity, |
| `macro_reset_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of the "macro reset" family: normalized first-hit paths with gain near 1 |
| `meeting_families_check.cs` | program with Main | Check of the meeting families n = n0 + N h, m = m0 + M h with T^k(n) = T^l(m), 0 < m < n, T the shortcut map. |
| `meeting_layer_111101.ps1` | PowerShell script (not C#) | PowerShell program (saved as text). Independent inverse check of the layer: |
| `meeting_versus_descent_time.cs` | program with Main | tau(x) = first j with T^j x on the orbit of a smaller number; sigma(x) = first j with T^j x < x. |
| `merge_ratio_sampling.cs` | program with Main | Monte Carlo estimate of p_t = a_t / s_t : among x whose first t prefixes do not contract, |
| `merging_ratio_identity_check.cs` | program with Main |  |
| `minimal_share_mod6_restore_check.cs` | program with Main | share of each class n mod 6 still minimal in its fibre of T^{K-1} (not yet synchronously certified), n <= 2e6 |
| `mixed_detour_checks.cs` | program with Main | Mixed detours 1^k 0^e 1 0^(2s). Args: barrier_finite_ledger.json meetings22.csv |
| `mixed_detour_union_second.cs` | program with Main | Second computation of the union over s >= 1, e >= 0: classes as intervals of reversed ternary digits. |
| `mod81_minima_check.cs` | program with Main | Minimal positive origin H_k(x,r) of a path ending at x with k even-input and r odd-input steps, by exact inverse recursion |
| `mono_higher_x_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): second check of extended monotonicity data: failures at endpoints x>=3 for k=27,28. |
| `mono_k27_28_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of the partial data for budgets k=20..28 at endpoints 1 and 2, |
| `mono_permanent_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): permanent failures of monotonicity at endpoints 1 and 2. |
| `multi_connector_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): second reading of the multi-connector rank budget examples. |
| `neighbour_meeting_census_q29.cs` | program with Main | Meetings T^l(n) = T^j(n+2), n = 13 mod 32, all 1<=j,l<=29, counted at layer Q = max(j,l). |
| `nine_blocks_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): check of the contraction-block charge, of the two defect decoders, and of the example z=63. |
| `nine_forest_check.cs` | class library (static methods, started by run_class.cs) | chain |
| `nine_lowcost_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): check of the occupation bound for low-cost pieces. |
| `nine_regroup_check.cs` | class library (static methods, started by run_class.cs) | identities used for pairs and quadruples |
| `nine_resets_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): check of the run decomposition and of the two-sided restrictions on high resets. |
| `nine_sourceclock_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): check of the binary source clock and of the two-ended budget screen. |
| `no_crossing_ceiling_check.cs` | program with Main | H_k = floor((E_k-1)/(2^q_k - 3^k)), E_k = 2^(q_k-q_{k-1}) E_{k-1} + 3^(k-1) |
| `normalized_family_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of the balanced normalized-excursion family |
| `odd_reciprocal_and_lifted_family_check.cs` | program with Main | odd members of one orbit: U_D = D + min_b [2*3^(b-1) + sum_{j=b}^{D-1} C(D-1,j)]; sum_{D=72}^{599} U_D/2^D |
| `odd_share_certificate.cs` | program with Main | Odd inverse maps I_e(x) = (2^e x - 1)/3, e <= 6, between 3-adic units. Each unit x has exactly two legal e. |
| `odd_share_chain_check.cs` | program with Main |  |
| `odd_share_irreducible.cs` | program with Main |  |
| `odd_surplus_window_game.cs` | program with Main | V_n(s) = best guaranteed value of (#O - #E) over n inverse moves from a 3-adic unit known mod 3^W; |
| `one_block_core_limit.cs` | program with Main | Upper bound for the density of all first-free one-block constructions on the endpoint-19 branch, |
| `page_link_update.cs` | program with Main | Recompute page links between the Collatz articles from LaTeX .aux label data. |
| `periodic_connector_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): second reading of the periodic reverse connector identities. |
| `pointwise_census_check.cs` | program with Main | Independent check of the proper-partner census for odd 3 <= x <= 100001, and of the local certificate on every x <= 3001. |
| `post_v32_cycle_words.cs` | program with Main | independent replay: all parity words of lengths 1..16 for positive periodic points; inverse residue coverage |
| `prefix_capacity_check.cs` | program with Main |  |
| `prefix5_families_check.cs` | program with Main | Independent check of the five-step meeting families n = n0 + N t, m = m0 + M t, T^5(n) = T^ell(m), and of their |
| `pullback_and_ancestor_counterexample.cs` | program with Main | Codex 15:12 pullback, and whether its starting numbers have smaller ancestors. Args: barrier_finite_ledger.json meetings22.csv |
| `pullback_replay.cs` | program with Main | Independent replay of the pullback of the 120 affine certificates through prefixes p<=12. |
| `r10_crt_sensitivity_laminar.cs` | program with Main | R10: independent C# redevelopment of chat-21 reports 30-33 (119-rule CRT sensitivity, all-subsets formula, rosters, C79, B100). |
| `r2_c85_children_weights_signature.cs` | program with Main | R2 redevelopment, part 1: C85 children, survivor accounting (E_T \ D), weight categories, signature theorem. |
| `r2_c85_depth32_36_extension_gains.cs` | program with Main | R2 redevelopment, part 2: depth-32 and depth-36 extensions of the C85 certificates, Q, S, conditional gains. |
| `r2_c85_maximal_prefixes.cs` | program with Main | R2 part 4: maximal dyadic prefixes of the depth-27 certified set (680), by merging siblings; sizes by depth and type. |
| `r2_c85_signature_cramer_solver.cs` | program with Main | R2 part 3: second, independent solver for the C85 category signature (elimination by Cramer's rule instead of nested search). |
| `r21_cycle_census_len18.cs` | program with Main | word letters: bit i (LSB first) = parity of input at step i |
| `r3_family_constants_exact_check.cs` | program with Main | exact family-1 residues |
| `r3_flat_words_through_L22.cs` | program with Main |  |
| `r3_minimum_sieve_burnside_signed_phase.cs` | program with Main |  |
| `r3_peak_window_signature_counts.cs` | program with Main |  |
| `r3_phase_automaton_state_counts.cs` | program with Main |  |
| `r3_prime_power_families_phase_moments_bound.cs` | program with Main |  |
| `r3_run_order_dp_audit_replay.cs` | program with Main | run formula: sum 2^{s_i} 3^{n_i} (3^{r_i} - 2^{r_i}) |
| `r4_third_iterate_c08_redevelop.cs` | program with Main | R4: redevelopment of the third-iterate C08 rule (sector n = 26 mod 32), the 56-case table, |
| `r5_all_seam_window_pairwise_and_controls.cs` | program with Main | R5 program D: all-seam peak-window subsets (window of R3 section 7 evaluated on every block rotation) for the benchmark signatures, |
| `r5_control_118_74_and_mixed_signed_phase_table.cs` | program with Main | R5 program B: (118,74,2,2) control through the moments S_1,S_2; regenerated "mixed signed phase" table by (L,A,k,h,o). |
| `r5_correlated_residue_sets.cs` | program with Main | R5 program E: correlated residue sets of the affine numerator U over all anchored words of a signature: |
| `r5_sharp_extrema_two_ended_min_sieve.cs` | program with Main | R5 program C: sharp middle-numerator extrema DP (validated against brute force) and the two-ended minimum-anchor sieve |
| `r5_signed_moments_theoremG_even_moments.cs` | program with Main | R5 program A: general signed 5-adic moment expansion (Theorem G), canonical binomial moments S_j for even-run words, |
| `r7_beatty_sturmian_series.cs` | program with Main | R7 p2: Beatty digit formula, Sturmian structure of the ternary digits of S, factor complexity, frequency, series enclosures and published C110/C113 numbers |
| `r7_parent_residual.cs` | program with Main | R7 p3: parent survivor weight B_T (C85 parent 103 mod 8192), residual B_T(Q-2S), reduction 2 S B_T, positivity of B_T |
| `r7_published_intervals_Q.cs` | program with Main | R7 p4: structure of the published C110 tail interval, the improved interval (333/242), exact width ratio, uncovered ternary density Q and the tails inside it |
| `r7_shell_rules_tails.cs` | program with Main | R7 p1: C110/C113 shells from the 119 rules: early absorption, high-tail exclusion, shift, three-step tail bound, binary union |
| `r8_meeting_first_certificate_sets.cs` | program with Main | a: meeting strictly first |
| `r8_meeting_only_structure.cs` | program with Main | R8 part 7: structure of the meeting-only first certificates: at which steps j does the meeting test hold, with which odd count a_j, |
| `r8_meeting_prefix_certificates.cs` | program with Main | R8 part 6: the 78 meeting-only prefixes with their certificates (step j, partner m, slope 3^a/2^j), read from first_certified_prefixes.csv |
| `r8_Q_S_gain_enclosures.cs` | program with Main | R8 part 4: Q by a ternary trie (independent of the array sieve), S = sum_{s>=5} 3^-e_s with a rigorous rational enclosure, |
| `r8_roster_meeting_definitions.cs` | program with Main | R8 part 1: roster of the successful depth-27 children of 103 mod 8192; meeting definitions; output roster file. |
| `r8_survivors_weights_direct.cs` | program with Main | R8 part 3: direct enumeration of the survivors (T=32, 36) inside the parent 103 mod 8192, grouping by first certified depth, |
| `r8_theta0_32_direct_enumeration.cs` | program with Main | R8 part 5: direct enumeration (no dynamic programming) of the pre-C85 survivor density theta^0_32 = 69610690838463/2^53. |
| `r8_trie_blocks_minimality.cs` | program with Main | R8 part 2: full trie of the parent 103 mod 8192 down to depth 36 (2^24-1 nodes). First certified prefixes, up-set check, |
| `r9_a_projection_181_148_86_minimality.cs` | program with Main | R9 common code: binary survivor model of Collatz K360 (parity words, cylinders, coefficient test, C08 family, C85 children) |
| `r9_b_rate_cycle_lemma_seeds.cs` | program with Main | R9 common code: binary survivor model of Collatz K360 (parity words, cylinders, coefficient test, C08 family, C85 children) |
| `r9_c_safe21_offparent_frontier.cs` | program with Main | R9 common code: binary survivor model of Collatz K360 (parity words, cylinders, coefficient test, C08 family, C85 children) |
| `r9_d_tail_bound_29_30.cs` | program with Main | R9 common code: binary survivor model of Collatz K360 (parity words, cylinders, coefficient test, C08 family, C85 children) |
| `r9_e1_cyclic_seed_bound_check.cs` | program with Main | variants: shift s in the threshold; and variant "strict from the seed": thresholds relative |
| `r9_e2_minA_ratio_check.cs` | program with Main | check G(m)/2^m * m(m+1)/rho^m minimum over m>=1 |
| `regen_predecessor_labels.cs` | program with Main | Independent regeneration of the predecessor labels (budgets 0..9) for sources r = 103 + 8192*i, i < 2^28. |
| `repair_and_neighbour_checks.cs` | program with Main | Independent checks of the neighbour filter/census, affine non-closure, repair families and the repair obstruction. |
| `reset_decoder_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): second reading of the reset numerator decoder. |
| `reset_mass_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): second reading of the valuation-filtered correction bound. |
| `residual_interval_certificate.cs` | program with Main | Interval certification of the residual-factor bounds. Input: depth-53 table "a,N,H,P" (exact integers, pending counted once in N). |
| `residual_stabilization_check.cs` | class library + replay_fraction_type.cs | Independent check of the residual stabilization claim: depth-53 joint rows, order, six polynomial certificates, |
| `reverse_block_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): independent check of the reverse-block lifting and the terminal sieve. |
| `reverse_sieve_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): second reading of the source-affordable reverse connector sieve. |
| `rounded_chain_check.ps1` | PowerShell script (not C#) | Checks that each displayed chain of rounded figures really implies the stated bound. Unit: 1e-12, upper bounds rounded up. |
| `rule_deletion_effects.cs` | program with Main | single-rule and joint deletion effects of the finite mixed rules on the parent 103 mod 8192 |
| `run_budget_and_unions_checks.cs` | program with Main | Run-budget figures (ChatGPT 15:21), the first-affordable ceiling on samples, and the seven/eight unions. Args: affine_ledger.csv |
| `sampling_error_check.cs` | program with Main |  |
| `second_step_bound.cs` | program with Main | The detour (6,1) inside the hard cylinder, and the exact second-step bound. Args: barrier_finite_ledger.json meetings22.csv |
| `seven_transfer_carry_check.cs` | class library + replay_fraction_type.cs | Independent check of the seven-even inverse-prefix transfer and the all-length carry claims. |
| `shadow_peaks.cs` | program with Main | compare 2^j/3^i with 2^J/3^I |
| `shadow_peaks_table.cs` | program with Main |  |
| `sharper_certified_bound_check.cs` | program with Main | sharper certified representative: n=(2^e-U)/3^a with e < J+1+ceil(J log2 3)+2*3^(J+B), all classes J<=6, B<=3 |
| `sharper_upper_bound_recursion.cs` | program with Main | Rigorous upper bounds for the ancestor densities by a union-bound recursion over 3-adic states, in integer fixed point. |
| `sharper_upper_bound_recursion_v2.cs` | program with Main | Corrected certificate. State (k, z mod 3^n with n=K-k, l). Boundary when digits are known: min(1, 3^n / lambda^2). |
| `sharper_upper_bound_second_check.cs` | program with Main | Second implementation: memoised depth-first recursion in double; "zero" mode must reproduce the exact lower union. |
| `sharper_upper_bound_second_check_k12.cs` | program with Main | Second implementation: memoised depth-first recursion in double; "zero" mode must reproduce the exact lower union. |
| `sharper_upper_bound_second_check_v2.cs` | program with Main | Second implementation: memoised depth-first recursion in double; "zero" mode must reproduce the exact lower union. |
| `shell_c44_overlap_check.cs` | program with Main | Overlap of the twenty-step neighbour extension with the retained catalogue behind 1101 (class C44). |
| `shell_thresholds_M.cs` | class library (static methods, started by run_class.cs) | 2026-12-02 (Claude): for M = 2075*2^60, which depths k have T_k < M, and the |
| `single_odd_run_check.cs` | program with Main | r = 1 excursions: is the peak chord always left of centre?  values >= 1, primitive closed words, L <= Lmax |
| `steps_generic_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): generic check of explorer step tables. |
| `steps13_15_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-03 (Claude): independent check of explorer steps 13-15 as printed in the night working copy. |
| `successor_combined_union.cs` | program with Main | Combined union of successor rules for x = n+1, n mod 32 in {6,14,26,30}. Args: coverage_j4_L24.json coverage_j5_L24.json |
| `successor_combined_union_third.cs` | program with Main | Combined union of successor rules for x = n+1, n mod 32 in {6,14,26,30}. Args: coverage_j4_L24.json coverage_j5_L24.json |
| `survivor_tree_restore_check.cs` | program with Main | words of length j <-> least realizers r in [1,2^j]; E = T^j(r). count E<=j^2 (all-even word counted as E=0), and guards at every k in 8..j |
| `sync_meeting_majorant_sanity_R1.cs` | program with Main | R1 supplementary checks: (G) majorants hold on every real convergent prefix n<=100000 (endpoint>=3); |
| `sync_meeting_thresholds_814_29795_8369330_R1.cs` | program with Main | R1: thresholds 814, 1531(?), 29795, 8369330 (+ cross-check of 76929449, 586464555) with exact BigInteger arithmetic. |
| `sync_thresholds_76929449_586464555_R6.cs` | program with Main | R6 program 1: thresholds 76,929,449 (convergent partner) and 586,464,555 (nonperiodic common future). |
| `sync_thresholds_larger_base_R6.cs` | program with Main |  |
| `tail57_accounting_part1.cs` | program with Main | independent rebuild of the 57-step marginal tail accounting |
| `tail57_accounting_part2.cs` | class library (static methods, started by run_class.cs) |  |
| `takeback_20261128_atlas_recount.cs` | program with Main | Intermediate atlas counts and the restricted-family row claims. |
| `takeback_20261128_k294_and_figures.cs` | program with Main | Take-back checks: K294 (later endpoints of the 21 long-horizon starts) and the new rational figures. |
| `ten_adjkey_check.cs` | class library (static methods, started by run_class.cs) | max log f(h)f(w): w in fan of t with w>=lo, h least high predecessor of w |
| `ten_allendpoint_check.cs` | class library (static methods, started by run_class.cs) | Proposition 1: least representatives per endpoint equal the residue description |
| `ten_allhorizons_check.cs` | class library (static methods, started by run_class.cs) | fixed-point logarithm: x = a/b, returns floor-ish value scaled by 10^60 using atanh series with 120 terms |
| `ten_anchor_check.cs` | class library (static methods, started by run_class.cs) | Check of the ternary floor barriers for 3^(k-1) / x, x-1, x-2 and of the exact minimum L_k. |
| `ten_bridge_check.cs` | class library (static methods, started by run_class.cs) | returns L as fraction num/den for odd s, target t, floor x, tail from K |
| `ten_c13union_check.cs` | class library (static methods, started by run_class.cs) | measure (odd-relative, in units of 2^-T) of union inside the 2-adic cylinder (pr mod 2^pk), pk>=1 |
| `ten_comp41_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_concentrated_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_cylinder_check.cs` | class library (static methods, started by run_class.cs) | Check of the partial-cylinder occupation bound (2026-12-04 19:07) and compulsory chains. |
| `ten_depth86_children.cs` | class library (static methods, started by run_class.cs) | Parent 13: n = R + M t, t = 138 + 2^19 k + 2^25 u + 2^31 x. Independent recomputation of |
| `ten_exclusion_check.cs` | class library (static methods, started by run_class.cs) | 2026-12-02: E=16 length-ten words: 1287 words, 476 with all prefixes growing, 811 failing, none with x_j(r)>r at the first failing j. |
| `ten_exclusion89_check.cs` | class library (static methods, started by run_class.cs) | z = T^53(n) on t = 3 + 128 s |
| `ten_freq_check.cs` | class library (static methods, started by run_class.cs) | Independent check of the 2026-12-04 18:37 source-frequency report. |
| `ten_gates_check.cs` | class library (static methods, started by run_class.cs) | Independent check of the 2026-12-04 17:52 gap-gate, landing-pool, two-run decision |
| `ten_hit_census.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_hour16_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_increasing_check.cs` | class library (static methods, started by run_class.cs) | longest chain of hits (in time order) with increasing floors, over odd sources up to limit |
| `ten_keycomp_check.cs` | class library (static methods, started by run_class.cs) | component id: root key or minimal key of cycle |
| `ten_margins_exact.cs` | class library (static methods, started by run_class.cs) | q>9/2 => q > 9/2 + 5/12000000 |
| `ten_ninereturn_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_normhits_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_normtargets_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_occupation95_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_oddclock_check.cs` | class library (static methods, started by run_class.cs) | Check of the 2026-12-04 20:18 odd-clock occupation and balanced-interior bounds. |
| `ten_pairgreedy_check.cs` | class library (static methods, started by run_class.cs) | best adjacent pair h -> w for keys k and successor |
| `ten_parent13_check.cs` | class library (static methods, started by run_class.cs) | Step 32 |
| `ten_post39_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_returnfan_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_rise_exact.cs` | class library (static methods, started by run_class.cs) | state i value (3^O[i] z + C[i]) / 2^i |
| `ten_rise4.cs` | class library (static methods, started by run_class.cs) | narrow [lo,hi] by a*z >= b, with slack so that no true solution is lost |
| `ten_rise5.cs` | class library (static methods, started by run_class.cs) | narrow [lo,hi] by a*z >= b, with slack so that no true solution is lost |
| `ten_rising_far.cs` | class library (static methods, started by run_class.cs) | pieces: a ratio below 1 (resp. below 3) must stay below even after the largest correction a/(3z), z>6e6 |
| `ten_rising_profiles.cs` | class library (static methods, started by run_class.cs) | later pieces: minimal a with ratio>1 and ratio<3/2, even inputs >=2 |
| `ten_secondkey_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_step31_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_step34_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_step35_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_step36_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_terminal_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_tworun_check.cs` | class library (static methods, started by run_class.cs) | word 1^A 0 1^t 0^f : least source class mod 2^(m+1) with last state even; find a member giving a normalized first hit |
| `ten_twosuccessor_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_variable_half_check_part1.cs` | class library (static methods, started by run_class.cs) | class t = r mod 2^e. returns reduction type/step or null |
| `ten_variable_half_check_part2.cs` | class library (static methods, started by run_class.cs) |  |
| `ten_waiting_check.cs` | class library (static methods, started by run_class.cs) | Independent check of the 2026-12-04 18:16 waiting-time report. Exact integers. |
| `ten_word100_check.cs` | class library (static methods, started by run_class.cs) |  |
| `ternary_closure_check.cs` | program with Main | Independent check of the depth-41 ternary closure (e <= 9, arbitrary number of odd inverses). |
| `ternary_extra_witness_shapes.cs` | class library (static methods, started by run_class.cs) | For a = 34 sources: the lifts with a witness but no expanding ancestor of their own. Report how their inverse words |
| `ternary_masks.cs` | program with Main | Exact ternary witness masks (e <= 9, any number of odd inverses) for all eligible sources r = 103 + 8192 i, |
| `ternary_masks_rotation_check.cs` | class library (static methods, started by run_class.cs) | every mask (least even cost by t, 10 = none) must be a cyclic rotation, within its least period, of the first mask with the same a |
| `ternary_structure_check.cs` | program with Main | For every eligible capped-label-10 source r (a >= 32): compare the witness set (e <= 9, any b) with the translate of |
| `thin_orbit_and_certified_interval_check.cs` | program with Main | exponent: H(beta) = beta*log2(3) |
| `thirteen_async22.cs` | program with Main | Asynchronous same-count meetings. A class s + 2^j v (s = 3 mod 4) meets a smaller number at different times if a positive m0 < s and i <= j satisfy |
| `thirteen_async24.cs` | program with Main | K696/K697 extended: census of the root (3 mod 4) by direct descents, synchronous and asynchronous same-count meetings up to depth J (memory-lean, sort-based least partner... |
| `thirteen_asynclemma.cs` | program with Main | K697 lemma test: whenever a residue s = 3 mod 4 modulo 2^j has an asynchronous same-count partner (m0 < s, i < j, T^i(m0) = T^j(s), same odd count), |
| `thirteen_asyncproof.cs` | program with Main | K697 proof attempt, empirical side: for residues s = 3 mod 4 modulo 2^j (j <= J) WITHOUT a direct descent at any depth k <= j |
| `thirteen_census22.cs` | program with Main | Census of the root n = 3 mod 4 by direct descents and same-count meetings up to depth J (J <= 22). |
| `thirteen_crossshare.cs` | program with Main | Share of the root class 3 mod 4 whose first coefficient crossing (least k with 3^{a_k} < 2^k) occurs at a step k <= T, |
| `thirteen_cyclesD_check.cs` | program with Main | Independent check of the ThreePrimes chat's note (2026-12-07 10:50) on cycle sizes and D = 2^L - 3^A: |
| `thirteen_cyclesizes.cs` | program with Main | K703 recheck: all admissible cycle sizes A <= X (0 < L - A log2 3 < A log2(1 + 1/(3(N0+1))), L = ceil(A log2 3), N0 = 2^71). |
| `thirteen_cylfourier_check.cs` | program with Main | Check of ChatGPT's cylinder-Fourier and growth-complexity results (2026-12-07): |
| `thirteen_explorer_census24.cs` | program with Main | Explorer r66: per-class root census at J=24 (K696/K697/K740). For every class r mod 2^d, 2<=d<=13, r=3 mod 4, |
| `thirteen_green_check.cs` | program with Main | First audit of the assessment of L. Green's papers (2026-12-07): independent recomputation. |
| `thirteen_halfcensus.cs` | program with Main | Census row 'below n/2' (suggested by the literature summary of 2026-12-07): residues mod 2^J of the root 3 mod 4 whose parity word never |
| `thirteen_hamdous_ks_check.cs` | program with Main | First audit of the assessment of Hamdous "Structural Approach" and Kronholm-Schmidt 2019 (2026-12-07): independent recomputation. |
| `thirteen_hamdousgen_check.cs` | program with Main | First audit of the assessment of Hamdous "Methodological Generalization" (2026-12-07): map G_k(n) = n/2^k if 2^k / n, else (1+2^k)n + (2^k - n mod 2^k). |
| `thirteen_j35_and_cL_check.cs` | program with Main | (1) Exact check of the lag-1 failing pairs found at depth 35, a = 23: s = residue of word w mod 2^35, m1 = s + delta (delta = 3), |
| `thirteen_jointmax.cs` | program with Main | Check of ChatGPT's joint-admissible-maximum finite tests (2026-12-07 11:40): odd map F(x)=(3x+1)/2^{v2(3x+1)}, from z until the first |
| `thirteen_k759_k764_check.cs` | program with Main | Checks for K759-K764 (ChatGPT, 2026-12-07). |
| `thirteen_k765_k768_check.cs` | program with Main | Checks for K765 (Lemma B) and K766-K768 (ChatGPT, 2026-12-07). |
| `thirteen_k769_carryrun_check.cs` | program with Main | K769 check: carry runs of X_r = M(3/2)^r (ChatGPT, 2026-12-07) and the link |
| `thirteen_k770_k772_check.cs` | program with Main | Checks for K770-K772 (ChatGPT, 2026-12-07). |
| `thirteen_lagheur.cs` | program with Main | K701 heuristic: expected number of coincidences C_w = C_w' (mod 3^a) under a random model. |
| `thirteen_lagmod.cs` | program with Main | K701 obstruction search: at which modulus 3^b do the residues C_w (w an (H)-word with a ones) and C_w' (w' = 0u with a ones, |
| `thirteen_lagsearch.cs` | program with Main | K700 open case, exact word search. A counterexample to the lemma at lag k0 and depth j exists iff there are |
| `thirteen_lagsearch2.cs` | program with Main | Argument "test": drops (H) and the 3^a>2^j filter and the sigma bound, to confirm that the search finds known failures (s=99, j=8, lag 2). |
| `thirteen_lagsearch3.cs` | program with Main | thirteen_lagsearch3: memory-lean variant of lagsearch2 (no stored word bits; keys and sums sorted together); a hit is reported with its residue and must be reconstructed ... |
| `thirteen_lagsearch3b.cs` | program with Main | thirteen_lagsearch3b: as lagsearch3 with an optional fifth argument amax (odd counts amin..amax only). thirteen_lagsearch3: memory-lean variant of lagsearch2 (no stored w... |
| `thirteen_mincyl_check.cs` | program with Main | Check of ChatGPT's minimum-cylinder-representative result (2026-12-07): for an odd valuation word W (odd map, valuations a_1..a_n, A = sum), |
| `thirteen_minus_control.cs` | program with Main | Positive control on the 3x-1 map for the cycle tests of K703/K710/K726 (TwoPrimesVI item (d)). |
| `thirteen_smooth_catalogue_check.cs` | program with Main | All odd 13-smooth n up to 10^30 with (3n+1)/2 also 13-smooth; and the two path exceptions n = 3, 7. |
| `thirteen_syncpartner_check.cs` | program with Main | For the K701 counterexample s = 11843133435 (depth 34, word w): does the residue s mod 2^L have a synchronous same-count partner |
| `three_mod_four_sieve_replay.cs` | program with Main | Independent replay of the 3 mod 4 sieve: depth-first over parity words of x = 4K+3, first prefix with 3^b < 2^j. |
| `transfer_disjointness_family_factor_check.cs` | class library + replay_fraction_type.cs | Disjointness of the 821 survivors and the j>=15 family from the earlier removals, and the finite-rule factor on the family. |
| `transport_certificates_rebuilt_census_replay.cs` | class library + replay_fraction_type.cs | Independent replay of the signed-transport bounds: martingale (no local masks), after masks through budget 8 and 9. |
| `twelve_a03_check.cs` | program with Main | A03: three classes of original sources z = r + 2^24 t for which the frontier of the low-return theorem holds; exact affine replay and the linear identities. |
| `twelve_a05_check.cs` | program with Main | A05: grouped-image bound V (and the raw bound V0) against the actual number of distinct images above Y of the b-th odd successors of the odd starts n in [l,t], 3 not divi... |
| `twelve_a2block64_check.cs` | class library (static methods, started by run_class.cs) | A2 block 64: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block65_check.cs` | class library (static methods, started by run_class.cs) | A2 block 64: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block66_check.cs` | class library (static methods, started by run_class.cs) | A2 block 64: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block67_check.cs` | class library (static methods, started by run_class.cs) | A2 block 64: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block68_check.cs` | class library (static methods, started by run_class.cs) | A2 block 64: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block69_check.cs` | class library (static methods, started by run_class.cs) | A2 block 64: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block70_check.cs` | class library (static methods, started by run_class.cs) | A2 block 64: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block71_check.cs` | class library (static methods, started by run_class.cs) | A2 block 64: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block72_check.cs` | class library (static methods, started by run_class.cs) | A2 block 64: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block73_check.cs` | class library (static methods, started by run_class.cs) | A2 block 73: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block74_check.cs` | class library (static methods, started by run_class.cs) | A2 block 74: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block75_check.cs` | class library (static methods, started by run_class.cs) | A2 block 75: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block76_check.cs` | class library (static methods, started by run_class.cs) | A2 block 76: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block77_check.cs` | class library (static methods, started by run_class.cs) | A2 block 77: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_a2block78_check.cs` | class library (static methods, started by run_class.cs) | A2 block 78: depth-32 survivors per period, the longest witness, and descent of samples at both ends of the block. |
| `twelve_absorb_check.cs` | program with Main | X3: breadth K124-K132 details. (1) the repeated (2,1) block: 9x+25 = 0 mod 2^(3N+4), least representative (a_N 2^(3N+4) - 25)/9, a_N = 8 for odd N, 1 for even N, N = 1..6... |
| `twelve_additive168_check.cs` | class library (static methods, started by run_class.cs) | Direct additive cutoff for the first coefficient crossing: n > a 3^a / (3 (2^j - 3^a)), a = max{a: 3^a < 2^j}, j <= D. |
| `twelve_anchor_check.cs` | program with Main | G2: anchor errors D_k(4), D_k(7) through depth 22 and the composition D_{k+5}(4) >= 347/512 + (243/512) D_k(7). |
| `twelve_bandreturns_check.cs` | class library (static methods, started by run_class.cs) | First returns to the low band [n, floor((4n-2)/3)] with g = 2..10 odd transitions, n = 3 mod 4. |
| `twelve_breadth147_check.cs` | class library (static methods, started by run_class.cs) | Breadth root K147-K159: two-edge inverse contraction (alpha, beta, moment) and bounded census at thresholds 3,7,...,1023. |
| `twelve_breadth194_check.cs` | program with Main | Own check of the explicit items of breadth conditions K196, K198, K200, K201, K203-K206 (data only, no code from the reports). |
| `twelve_census160_check.cs` | class library (static methods, started by run_class.cs) | Bounded census for thresholds n = 1027, 1031, ..., 2047, horizon 48 odd transitions: genuine first returns to [n, H]. |
| `twelve_crossing168_check.cs` | class library (static methods, started by run_class.cs) | K165-K168: first coefficient crossing census for n = 3 mod 4 below 860947, cutoffs, and the exact residual of the 4096-step rule. |
| `twelve_crossoffset_check.cs` | program with Main | Own checks: K566 inactivity numbers, return-window table, compulsory-demand table, and an independent port of the cross-offset census (data only). |
| `twelve_dualcert_check.cs` | program with Main | U052: weak-duality certificate for the fractional count allocation, tested on random instances in exact integer arithmetic (all masses and allocations are multiples of 1/... |
| `twelve_envelope_check.cs` | class library (static methods, started by run_class.cs) | Exact envelope S/L of the phase weights (rolling sum, integers) and the six conservative caps. |
| `twelve_final_audit_check.cs` | program with Main | Final audit items A07 (effective lift), A08 (forced exit on every progression), A16 (original controls), A17 (second-key counterexample), |
| `twelve_firstpair_check.cs` | class library (static methods, started by run_class.cs) | Cone consequences of the layered coefficients: exact comparisons with logarithms to 600 bits. |
| `twelve_floor583_check.cs` | program with Main | tau(n) = first j >= 0 with T^j(n) on the shortcut orbit of a smaller positive number (values below n included), n <= 2^23. |
| `twelve_fullwindow_check.cs` | class library (static methods, started by run_class.cs) | Narrow intervals for the first good value (K630) and the forced successor bit (K632): exact integer dynamic programmes, W=48. |
| `twelve_globalproduct_check.cs` | program with Main | G3: replay of the finite parts of the adapted reciprocal-sum bound for paths above D (exact rationals), the rounded-state count (1000 steps), |
| `twelve_growprec_check.cs` | program with Main | Own check of the finite claims of the recovered "Growing ternary precision" development (data only). |
| `twelve_hist_check.cs` | program with Main | H2/H3/H4: arithmetic of the recovered development histories. (a) the bounds M_R of balanced pieces for u = 1079; (b) c_B for B = 64000, the caps for R = 2, 10, 100, 1000 ... |
| `twelve_intervalunion_check.cs` | class library (static methods, started by run_class.cs) | Narrow intervals for the first good value (K630) and the forced successor bit (K632): exact integer dynamic programmes, W=48. |
| `twelve_inversechecks.cs` | class library (static methods, started by run_class.cs) | Caps from the printed sums A (K=290, conservative S_upper/L = 721577528/1e9) and the mod-9 inverse lemma. |
| `twelve_k207_check.cs` | program with Main | Own check of K207-K212 explicit items (crossing horizon, weighted bound) and of the K640/magnitude/common-phase caps. Data only. |
| `twelve_k213_check.cs` | program with Main | Own check of explicit items of K213, K215, K218, K219 (data only, nothing taken from the report's program). |
| `twelve_k227_check.cs` | program with Main | Own check of K227-K234 explicit items, the terminal-slot capacities and the horizon-scope control. Data only. |
| `twelve_k235_check.cs` | program with Main | Own check: K235-K241 explicit items, the IX successor decimal, the layer-202 cap and the real-scale W=3 control. Data only. |
| `twelve_k242_check.cs` | program with Main | Own check of explicit items of K242-K249 (data only). Compile: csc /r:System.Numerics.dll twelve_k242_check.cs.txt (C# 5) |
| `twelve_layercone_check.cs` | class library (static methods, started by run_class.cs) | Cone consequences of the layered coefficients: exact comparisons with logarithms to 600 bits. |
| `twelve_layercone2_check.cs` | class library (static methods, started by run_class.cs) | Cone consequences of the layered coefficients: exact comparisons with logarithms to 600 bits. |
| `twelve_layercone4_check.cs` | class library (static methods, started by run_class.cs) | Cone consequences of the layered coefficients: exact comparisons with logarithms to 600 bits. |
| `twelve_layercone5_check.cs` | class library (static methods, started by run_class.cs) | Cone consequences of the layered coefficients: exact comparisons with logarithms to 600 bits. |
| `twelve_layeredphase_check.cs` | class library (static methods, started by run_class.cs) | Layered phase-weighted scarcity: histogram of low-cost windows (W=48, Q=256) by exact integer dynamic programming. |
| `twelve_meet16_check.cs` | program with Main | K682 follow-up: same-count meetings of the root cylinders at depth 16. For the 16384 residues r = 3 mod 4 modulo 65536 (n = r + 65536 v), a same-count partner is a positi... |
| `twelve_meet16x_check.cs` | program with Main | K682 follow-up: extra-count refinements. For a root residue r (n = r + 65536 v) without a same-count partner, look at the subprogressions v = v0 + 3^d u (d = 1, 2, 3): |
| `twelve_midpoint_check.cs` | program with Main | Own check of the midpoint CRT, Fourier/support, entropy and logarithmic-budget notes of 6 December (data only). |
| `twelve_minrank_check.cs` | program with Main | Own check of the periodic prefix mask and the one-sided supports of the minimum-support / directed-rank results. Data only. |
| `twelve_nonunit_check.cs` | program with Main | G4: conditioning lemma. For an affine form a t + b with v_p(a) = h, the number of t mod p^(k^2) passing the first k tests |
| `twelve_normlevels_check.cs` | program with Main | V1/V3: the explicit witness t = 45908515398943028017764636050818178614463 at the centres (6,6,7), radius 1/32: exact norm levels and tails; waits; the three hit lists. |
| `twelve_notes1745_check.cs` | program with Main | Checks of the notes of 2026-12-06 17:32-17:55: (A) two-sided correction identity; (B) the midpoint-set example 119 -> 179 -> 269 -> 101 and the empty cases; |
| `twelve_opentests_check.cs` | class library (static methods, started by run_class.cs) | tau(n) = first j >= 0 with T^j(n) on the shortcut orbit of a smaller positive number (values below n included). |
| `twelve_phasecells_check.cs` | program with Main | U092: supporting details of the layered phase-weight theorem (K627), exact integers. |
| `twelve_phasedebit_check.cs` | class library (static methods, started by run_class.cs) | Arithmetic of the phase envelope with an integer-word debit (fourth-cell count cone). |
| `twelve_r75_check.cs` | class library (static methods, started by run_class.cs) | Partial check of the R75 B table: least origins H_k(x,r), k = 27, 28, by inverse trees. |
| `twelve_rebase168_check.cs` | class library (static methods, started by run_class.cs) | K168 rebase: exact survival fractions p(24,a) of continuations from depth 24 to D=4096 without crossing; screen H and bound U. |
| `twelve_rootreset_check.cs` | class library (static methods, started by run_class.cs) | Root n = 3 mod 4, thresholds 3..65535: distinct-source charge sums of genuine first returns (two families). |
| `twelve_slidingunion_check.cs` | class library (static methods, started by run_class.cs) | Sliding phase-weighted scarcity and adjacent phase-cell union debit: exact integer dynamic programmes (W=48). |
| `twelve_step49_check.cs` | class library (static methods, started by run_class.cs) | Step 49: n = N + S*h (child stride 64*S) with S = 729*2^116; direct descents and fixed affine smaller |
| `twelve_step50_check.cs` | class library (static methods, started by run_class.cs) | Step 49: n = N + S*h (child stride 64*S) with S = 729*2^152; direct descents and fixed affine smaller |
| `twelve_step51_check.cs` | class library (static methods, started by run_class.cs) | Step 49: n = N + S*h (child stride 64*S) with S = 729*2^152; direct descents and fixed affine smaller |
| `twelve_step52_check.cs` | class library (static methods, started by run_class.cs) | Step 49: n = N + S*h (child stride 64*S) with S = 729*2^152; direct descents and fixed affine smaller |
| `twelve_step53_check.cs` | class library (static methods, started by run_class.cs) | Step 49: n = N + S*h (child stride 64*S) with S = 729*2^152; direct descents and fixed affine smaller |
| `twelve_step54_check.cs` | class library (static methods, started by run_class.cs) | Step 49: n = N + S*h (child stride 64*S) with S = 729*2^152; direct descents and fixed affine smaller |
| `twelve_stopped_check.cs` | program with Main | Own check of the supporting examples of K194-K202 (constant C_64, cell count, K195, K196 minimiser, K197 maxima, K202). Data only. |
| `twelve_symbolic_check.cs` | program with Main | Own check: symbolic terminal-landing table (independent re-implementation of the affine-cylinder partition), K645 control, |
| `twelve_tp_certs_check.cs` | program with Main | Own check of the smaller-meeting certificates (depth 24, ternary depth 10) of the ThreePrimes chat. Data only. |
| `twelve_trees179_check.cs` | class library (static methods, started by run_class.cs) | K179/K180: backward residue trees of pair words and macro words; minima, maxima, residues mod 4, fee inequalities. |
| `twelve_twolag_check.cs` | program with Main | U083: two-lag distinct-image model. Rows i = bins of the lag-k images, columns j = bins of the lag-l images, m_ij = number of compatible starts, capacities A_i, B_j. |
| `twelve_x1x2_check.cs` | program with Main | X1: the Step 29 parent n = n0 + N u, first descents of the 32 subclasses (all t >= 0 by affine coefficient comparison) and the three-run segment of the residual progressi... |
| `twelve_zeroprefix_check.cs` | program with Main | G1: minimum over J (nonnegative integers) of max_p  prod_q q^(J_q^2) / p^((J_p+1)^2), exact rational, for prime sets S. |
| `two_block_checks.cs` | program with Main | Two free odd blocks on the endpoint-19 branch: certificates, density separation and ceiling, |
| `unbounded_valuation_examples.cs` | program with Main | Explicit equal-count synchronous meetings whose displacement is divisible by high powers of 3 (birthday search). |
| `verify_overnight_2026-11-27.cs` | program with Main | Claude's independent check of the finite claims added to the article overnight (27 November 2026). |
| `verify_phases_census_certificates.cs` | program with Main | (1) Codex six phases: replay and the complete (7 even, 16 odd) layer |
| `wave_primes_example_check.cs` | program with Main | Check the P = {2,...,13} example: odd t, t and T(t) 13-smooth, t = 2 mod 3 (so mu = (2t-1)/3 starts a wave). |
| `weighted_window_phase_localized.cs` | program with Main | Independent implementation of the phase-localized weighted window capacity (window 44, charges 0,2,3, budget 28). |
| `winding_restore_check.cs` | program with Main | winding of the full-circle sign polygon of closed words: independent check of the 19 Nov bounds |
| `zero_tail_template_replay.cs` | program with Main | Independent replay of the zero-tail template bounds against the 119-rule ledger and C121. |
