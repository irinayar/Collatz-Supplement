# Exact low-state parity-word counts

Use the shortcut map T(x)=x/2 for even x and (3x+1)/2 for odd x. A word of length n is counted by N if 3^a>2^i at every nonempty prefix of length i with a odd letters. A counts the words remaining after excluding an odd run starting at coefficient below 2 followed by two even steps. M also excludes an even-length positive even run whose ending coefficient is below 3/2. All coefficient comparisons and counts use exact integers.

The five states record an even-length even run (or start), a high-start odd run, a low-start odd run, its first following even letter, and an odd-length even run. A separate block recurrence cross-checks all three counts at every length 0..156. Actual integer representatives of every residue modulo 2^22 and 2^20 check the indicated local meetings and affordability on those representatives. These controls are not a claim of affordability for every representative of every cylinder.

Run with Node.js 18+:

    node verify.cjs > actual.csv
    sha256sum actual.csv

Expected SHA-256 of the complete stdout (LF endings):
6db10417ff92a8b5d602bc405dfa67742ac286f7b8d5e56b3da615bf4c04617e

| n | N | A | M |
|---:|---:|---:|---:|
| 6 | 8 | 7 | 7 |
| 20 | 27328 | 17943 | 16264 |
| 22 | 93222 | 61267 | 53561 |

At n=500, A/N=0.642834594259 and M/N=0.567479742240 (truncated). At n=6000 the ratios are 0.638793272114 and 0.561663524498. Full counts at selected lengths through 6000 are printed, and M(n+6)>=N(n) is checked for 0<=n<=150, and M(n+5)>=N(n) for 0<=n<=5995. The all-length inequality also follows by injecting each undescended word v into 11110v: the prefix coefficient is 81/32>2, every subsequent coefficient is above 2, and the initial odd run is followed by only one even letter. No ratio limit is claimed. The counts are coefficient-word counts, not convergence percentages.

The 2^22 control reproduces N=93222, A=61267 with zero failed meetings; the 2^20 control finds 38586 predecessor-rule applications with zero failures.
