# Collatz supplement

Supplementary material for the Collatz manuscripts (version v8 onward) by Irina Yaroshevskaya: computational certificates, datasets, CRT inventories, packaged scripts and reproducibility instructions. The manuscript itself, research notes and audit reports are not part of this repository.

| Path | Contents |
|---|---|
| `datasets/` | Rule inventories, CRT inventories, family certificates, result files (JSON/log), with the original `tmp/...` structure |
| `scripts/ledger_scripts.zip` | Python accounting and checking scripts for the ledger (unzip into `datasets/` so `tmp/...` paths resolve) |
| `scripts/chatgpt_python_scripts.zip` | Independent Python check scripts written by ChatGPT, unchanged (463 files, grouped by source attachment) |
| `scripts/claude_csharp_programs.zip` | Check programs written by Claude (C#, 289 files) with `template.csproj` |
| `lean/` | Lean 4 formalization (15 modules: elementary lemmas, first-crossing horizon lemma, phase/run/cylinder identities, exact constants, explicit examples) with build script and README; plus self-contained core-Lean modules on smaller-origin meeting families, carry-bit separation, sublevel monotonicity, and (added 22 December 2026) the first proved bound at the m=3 layer of the T_q-covering problem |
| `verifiers/` | PowerShell exact verifiers and a C# suite of exhaustive scans of the first-return band, with README (section 5 describes the K182-K190 Python checkers and certificates, which live in `datasets/` and `scripts/ledger_scripts.zip`) |
| `verifiers/exact_checks_2026-12-09/` | Programs of 25 November to 9 December 2026: 469 C# programs, 3 PowerShell scripts, 28 Python scripts with outputs, a compile audit of every file and an index (see its README) |
| `verifiers/exact_checks_2026-11-25/` | C# checks added 25 November 2026: equal-count displacements, smaller-origin rule families, ancestor and crossing bounds, certificate pullbacks and a residual counting model; see its README |
| `verifiers/exact_checks_2026-11-26/` | C# checks added 26 November 2026: first-crossing windows, the depth-41 ternary closure, smaller-origin and meeting families, union densities of the listed classes and equal-count checks; see its README |
| `verifiers/exact_checks_2026-11-27/` | C# checks added 27 November 2026: meeting families, count-layer and later-endpoint censuses, exclusions, local cell counts and fixed-base recounts; see its README |
| `verifiers/smooth_odd_transitions/smooth_replay.zip` | Exact smooth odd-transition catalogue and wave-start enumeration (Node.js; see reproduction instructions) |
| `verifiers/closed_completion_height/` | Exact closed inverse-completion height certificate (Node.js) |
| `verifiers/inverse_prefix_peak/` | Exact minimum inverse-prefix peak profile through 58 odd inverses (C++17) |
| `verifiers/inverse_policy_mean/` | Finite inverse-policy mean-exponent certificate (C++17) |
| `verifiers/smaller_origin_words/` | Exact 23-step smaller-origin word enumeration (Node.js) |
| `verifiers/low_state_words/` | Exact low-state parity-word counts (Node.js) |
| `verifiers/first_step_interval/` | Exact first-step interval arithmetic and affine pullback (Node.js) |
| `verifiers/restricted_meeting_union/` | Exact affine smaller-origin and restricted union check (Node.js) |
| `verifiers/good_word_overlap/` | Exact good-word overlap and run-budget checks (Node.js) |
| `verifiers/detour_certificates/` | Exact detour mass, proper-core capacity and rounding checks (Python ZIP) |
| `REPLAY_INDEX_CURRENT_ARTICLES.md` | Which program verifies which section of the current articles |
| `REPRODUCE.md` | How to verify hashes and rerun the checks |
| `MANIFEST_SHA256.txt` | SHA-256 of every file except itself |

Densities reported with the ledger are natural densities of a named union of descent and conditional smaller-start rules, not percentages of integers certified to converge. Scripts are published as produced and are not audited line by line. Mathematical discussion, review and calculations were assisted by OpenAI's ChatGPT and Codex and Anthropic's Claude. License: MIT.
