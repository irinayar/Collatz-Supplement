# Exact 23-step smaller-origin enumeration

Use the shortcut map T(n)=n/2 for even n and T(n)=(3n+1)/2 for odd n. For n=4527+5184h (h>=0), T^6(n)=17192+3^9 h and the first six parities are 111101.

Run with Node.js 18 or later:

    node replay.cjs > actual.csv
    cmp expected.csv actual.csv

The program enumerates every binary word of length 23 and odd count 16, using the offset recurrence u'=u for an even letter and u'=3u+2^j for an odd letter at index j (zero based). For a word v with offset u, the candidate satisfies 3^16 m=2^23(17192+3^9 h)-u. Existence of an integral candidate requires 3^9 | (u-2^23*17192); if so, the remaining congruence uniquely determines h=r mod 3^7, since 2^23 is invertible mod 3^7. At the least nonnegative residue r the program checks positivity, m<n, both actual parity words and equality of endpoints. For h=r+3^7 t, t>=0, n increases by 5184*3^7=11337408 per unit t, m by 2^23=8388608, and the shared endpoint by 3^16. Thus the parities stay fixed and the strict inequality persists.

Of 245157 words, exactly ten meet the integrality condition and pass the checks. Four have r=97 mod 243, in the earlier family (three distinct residues, since one has two words). Six others are listed in the output. These are exact progression identities and a complete enumeration at the specified length and odd count, not a claim about all possible meeting lengths or global convergence.
