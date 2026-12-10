// X3: breadth K124-K132 details. (1) the repeated (2,1) block: 9x+25 = 0 mod 2^(3N+4), least representative (a_N 2^(3N+4) - 25)/9, a_N = 8 for odd N, 1 for even N, N = 1..64 (exact replay);
// (2) the mixed word W = (2,1,2,1,1): A = 3^5, D = 2^7, B = 421, delta = 115, 345x + 617 = 0 mod 2^(7N+4), N = 1..64 (exact replay);
// (3) the absorption constants of the blocks (e, 1^s): minimal s with a = 3^(s+1) > d = 2^(s+e), B = 3^s (1+2^e) - d, C = B/(a-d), for e = 2..7.
using System;
using System.Numerics;
using System.Text;

public static class Absorb
{
    static int V2(BigInteger y) { int v = 0; while (y.IsEven) { y >>= 1; v++; } return v; }
    // returns true if the accelerated orbit of x has exactly the valuation word 'word' (each step odd -> (3x+1)/2^v)
    static bool Replays(BigInteger x, int[] word, out BigInteger end)
    {
        BigInteger y = x; end = x;
        foreach (int a in word) { if (y.IsEven) return false; BigInteger t = 3 * y + 1; if (V2(t) != a) return false; y = t >> a; }
        end = y; return true;
    }
    static BigInteger Inv(BigInteger a, BigInteger m) { return BigInteger.ModPow(a, (m >> 1) - 1, m); }   // a odd, m a power of two >= 4: a^(m/2 - 1) = a^-1
    public static string Run()
    {
        StringBuilder sb = new StringBuilder();
        // (1) K124: three valuation-one steps, then N copies of (2,1)
        int bad1 = 0, ok1 = 0;
        for (int N = 1; N <= 64; N++)
        {
            int[] word = new int[3 + 2 * N]; for (int i = 0; i < 3; i++) word[i] = 1; for (int i = 0; i < N; i++) { word[3 + 2 * i] = 2; word[4 + 2 * i] = 1; }
            BigInteger M = BigInteger.One << (3 * N + 4); BigInteger aN = (N % 2 == 1) ? 8 : 1;
            BigInteger x = (aN * M - 25) / 9; bool divisible = ((aN * M - 25) % 9) == 0;
            BigInteger end; bool good = divisible && Replays(x, word, out end) && (x % 16 == 15) && ((9 * x + 25) % M == 0);
            // minimality: the least positive solution of 9x + 25 = 0 mod M, x odd
            BigInteger sol = ((-25 * Inv(9, M)) % M + M) % M; bool least = sol == x || (sol + M == x) ;
            if (good && sol == x) ok1++; else { bad1++; }
        }
        sb.Append("(1) repeated (2,1) block: N=1..64, least representatives equal (a_N 2^(3N+4)-25)/9 and replay exactly: " + ok1 + " of 64; failures " + bad1 + "\n");
        // (2) K125 mixed word
        int[] W = { 2, 1, 2, 1, 1 }; BigInteger c = 0; int s = 0; for (int j = 0; j < 5; j++) { c += BigInteger.Pow(3, 4 - j) * (BigInteger.One << s); s += W[j]; }
        sb.Append("(2) W=(2,1,2,1,1): A=" + BigInteger.Pow(3, 5) + ", D=" + (BigInteger.One << s) + ", B=" + c + ", delta=" + (BigInteger.Pow(3, 5) - (BigInteger.One << s)) + "; 27 delta = 9*345: " + (27 * 115 == 9 * 345) + ", 19 delta + 8 B = 9*617: " + (19 * 115 + 8 * 421 == 9 * 617) + "\n");
        int ok2 = 0, bad2 = 0; BigInteger prevX = 0;
        for (int N = 1; N <= 64; N++)
        {
            int[] word = new int[3 + 5 * N]; for (int i = 0; i < 3; i++) word[i] = 1; for (int i = 0; i < N; i++) for (int j = 0; j < 5; j++) word[3 + 5 * i + j] = W[j];
            BigInteger M = BigInteger.One << (7 * N + 4);
            BigInteger x = ((-617 * Inv(345, M)) % M + M) % M;     // least positive residue of 345x + 617 = 0 mod M
            BigInteger end; bool good = Replays(x, word, out end) && x % 16 == 15 && ((345 * x + 617) % M == 0);
            if (good) ok2++; else bad2++;
            if (N > 1 && x < prevX) { }
            prevX = x;
        }
        sb.Append("(2) N=1..64: the least solution of 345x+617=0 mod 2^(7N+4) replays the word (1,1,1)W^N exactly and is 15 mod 16: " + ok2 + " of 64; failures " + bad2 + "\n");
        // (3) absorption constants
        sb.Append("(3) e, minimal s with 3^(s+1) > 2^(s+e), C = B/(a-d):\n");
        for (int e = 2; e <= 7; e++)
        {
            int sm = 0; while (BigInteger.Pow(3, sm + 1) <= BigInteger.Pow(2, sm + e)) sm++;
            BigInteger a = BigInteger.Pow(3, sm + 1), d = BigInteger.Pow(2, sm + e), B = BigInteger.Pow(3, sm) * (1 + (BigInteger.One << e)) - d, ad = a - d; BigInteger g = BigInteger.GreatestCommonDivisor(B, ad);
            sb.Append("   e=" + e + ": s=" + sm + ", a=" + a + ", d=" + d + ", B=" + B + ", a-d=" + ad + ", C=" + (B / g) + "/" + (ad / g) + "\n");
        }
        // absorption inequality for C = 7: 3^s (2^e - 20) + 6 * 2^(s+e) >= 0 iff s >= 1, 4, 8 for e = 2, 3, 4
        string abs = ""; for (int e = 2; e <= 4; e++) { int sm = 0; while (!(BigInteger.Pow(3, sm) * ((BigInteger.One << e) - 20) + 6 * BigInteger.Pow(2, sm + e) <= 0)) sm++; abs += "e=" + e + ": s>=" + sm + "  "; }
        sb.Append("(3) defect numerator 3^s(2^e-20)+6*2^(s+e) <= 0 (absorption by C=7) first at " + abs + "(reported 1,4,8)\n");
        return sb.ToString();
    }
    public static void Main() { Console.WriteLine(Run()); }
}
