# Reproducibility instructions

1. **Integrity.** From the repository root run `sha256sum -c MANIFEST_SHA256.txt` (every listed file must report OK).
2. **Ledger checks (Python 3, standard library only).** Unzip `scripts/ledger_scripts.zip` inside `datasets/` so that `datasets/tmp/targets_E18/*.py` sit next to the JSON files. From `datasets/` run, for example, `python tmp/targets_E18/check_snapshot.py` and `python tmp/targets_E18/check_density.py`. The scripts read the inventories named in `tmp/targets_E18/counting_inventory_with_C110.json` and verify the reported densities with exact rational arithmetic. Respect the hardware limits stated in each script header; none needs more than a few seconds and 1 GB.
3. **ChatGPT scripts.** Unzip `scripts/chatgpt_python_scripts.zip`; each folder corresponds to one attachment and runs with the Python standard library. Many are small finite checks; read each header for its claim and parameters.
4. **C# programs.** Unzip `scripts/claude_csharp_programs.zip`. For each program create an empty folder, copy `template.csproj` there, copy the chosen `.cs` file as `Program.cs` and run `dotnet run -c Release -- <arguments>` (arguments are described in the file's first comment lines where present; ledger checks read `datasets/tmp/...` paths given on the command line).
5. **Lean 4.** `lean/CollatzElementary.lean` formalizes elementary lemmas (growth bounds, collision matching, singleton fibres above multiples of 3, the all-odd family, repeat rigidity, one factor of the product bound, the affine parity identity). It needs Lean 4.35 and Mathlib; run `lean/check_lean.sh CollatzElementary.lean` after setting `LEAN` and `MATHLIB_PACKAGES` as described in `lean/README.md`. A successful check prints exit code 0 and `#print axioms` lists only `propext`, `Classical.choice` and `Quot.sound`.
6. **Verifiers and Lean build.** `verifiers/README.md` describes the PowerShell exact verifiers and the C# scan suite (.NET 8); `lean/build_all.sh` builds the eleven Lean modules (set `LEAN` and `MATHLIB_PACKAGES`).
7. **What is not covered.** Monte Carlo and bounded-range programs corroborate, and do not replace, exact computations; the manuscript states the status of each result.

Status note: the Python scripts were run by their authors in their own environments; they have not all been re-run in this exact layout.

## Smooth odd transitions
Extract `verifiers/smooth_odd_transitions/smooth_replay.zip` into a temporary folder. From that folder run `sha256sum -c SHA256SUMS`, then `node verify.cjs > actual.json` and `cmp expected.json actual.json` (Node.js 18+). Exact Pell enumeration uses the classical Størmer lemma for completeness; the finite scan through 10^30 is a separate check. The catalogue and two wave starts are not a convergence proof.

## Closed inverse-completion height
Run `node verifiers/closed_completion_height/verify.cjs > actual.json` and `cmp verifiers/closed_completion_height/expected.json actual.json`. See the folder README for the all-parameter certificate and scope.

## Exact inverse-prefix peak profile
From `verifiers/inverse_prefix_peak/`, run `g++ -O3 -std=c++17 replay.cpp -o replay && ./replay > actual.csv && cmp expected.csv actual.csv`. GCC or Clang with unsigned 128-bit support is required. See the folder README for the exhaustive finite cutoff.

## Finite inverse-policy mean exponent
From `verifiers/inverse_policy_mean/`, run `g++ -O3 -std=c++17 replay.cpp -o replay && ./replay > actual.log`. See the README for the exact numerator threshold, platform-dependent bias proposal, and separate stationary-law dependency.

## Exact 23-step smaller-origin words
From `verifiers/smaller_origin_words/`, run `node replay.cjs > actual.csv && cmp expected.csv actual.csv`. See the README for the exhaustive congruence and affine progression checks.

## Exact low-state parity-word counts

From `verifiers/low_state_words/`, run `node verify.cjs > actual.csv` and compare `sha256sum actual.csv` with the expected hash in the folder README. Exact integer counts through length 6000 and independent finite controls.

## Exact first-step interval arithmetic and affine pullback

From `verifiers/first_step_interval/`, run `node verify.cjs > actual.txt && cmp expected.txt actual.txt`. See the README for the scope of the integer arithmetic, entropy margin, finite orbit-union control and full affine certificate.

## Restricted affine meeting union

From `verifiers/restricted_meeting_union/`, run `node verify.cjs > actual.json && cmp expected.json actual.json`. The README distinguishes exact class densities from finite controls.

## Good-word overlap and run-budget checks

From `verifiers/good_word_overlap/`, run `node verify.cjs > actual.txt && cmp expected.txt actual.txt`. The README specifies the finite parameter range and the scope of the recurrence evaluations.

## Exact detour certificates

Extract `verifiers/detour_certificates/detour_replay.zip`, verify its internal SHA256SUMS.txt, run `python verify_detour.py > actual.txt` and compare with `replay.txt`. See its README for scope.
