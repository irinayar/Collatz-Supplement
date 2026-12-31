Wednesday 2026-12-30 18:29 (Phoenix). Exact checks for CollatzTwentyThree (Article XXIII, identifiers K1474-K1492), one folder per identifier. Each script is my own Python program, written separately rather than ported from the source package it checks; the source's own programs were read, not run. Each folder also holds the captured output of the run cited in the article.

| Folder | Package | Script(s) | Captured output |
|---|---|---|---|
| K1474 | ghost measure of the -17 fibre (capped recursion) | check_ghost17.py | ghost17_output.txt |
| K1475 | Phase 129 | check_phase129.py | phase129_output.txt |
| K1476 | StemUnion (initial-run meetings) | check_stemunion.py | stemunion_output.txt |
| K1477 | Phase 130 | check_phase130.py | phase130_output.txt |
| K1478 | after-even exits | check_aftereven.py | aftereven_output.txt |
| K1479 | Phase 131 | check_phase131.py | phase131_output.txt |
| K1480 | upward exits | check_upwardexits.py | upwardexits_output.txt |
| K1481 | Phase 132 | check_phase132.py, verify85.py | phase132_output.txt, verify85_output.txt |
| K1482 | E_j witness pools | ej.py, scan.py, pool.py, lowcert.py | scan_12_15.log, scan_16.log, pool_output.txt, lowcert_output.txt |
| K1483 | Phase 133 | check133.py | check133_output.txt |
| K1485 | Phase 134 | check134.py, boundary134.py | check134_output.txt, boundary134_output.txt |
| K1486 | ghost bounds of the 551 r61 classes | ghost_own.py, slopes_own.py, psi_own.py, classes551.txt | all551_V1.txt, tests_V1.txt, slopes_own.txt, psi_own.txt |
| K1487 | Phase 135 | check135.py, scan135.py | check135_output.json, scan135_full.txt |
| K1488 | TqThirdLayerShape r19 | rq_check.py, big_check.py | rq_check_20000.json, big_check_4M.txt |
| K1489 | Phase 136 | check136.py | check136_stdout.txt |
| K1490 | dense cycles | check_dense.py | check_dense_output.json |
| K1491 | Phase 137 (boundary value 14) | check137.py | check137_stdout.txt |
| K1492 | ghost bounds over the pullback fibres, capped input | ghost_cap.py, classes551.txt | all551_capV1.txt, worst_V2.txt, eps_7199.txt |

Python 3 with numpy where imported. `ghost_own.py` and `ghost_cap.py` take `V M @classes551.txt [cutoff]`; `scan.py` takes `j B_j [Q]`; `big_check.py` takes `QMAX [processes]`; the other scripts run without arguments or with the defaults shown in their first lines. Run each script from its own folder.

Not included: a second K1474 script that executes code extracted from the source's own file (it needs that private file), and the K1484 check (it reads a data file of the source package that is not public). Their results are stated and checked in the article itself.
