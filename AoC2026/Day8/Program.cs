using System.Text;

namespace Day8 {
    internal class Program {

        private static string ReverseString(string s) {
            char[] array = s.ToCharArray();
            Array.Reverse(array);
            return new string(array);
        }

        private static void SolvePart1() {

            string seed = "nrjgmfpv";
            int start = 1492;
            int len = 16;

            int N = 1;
            StringBuilder sb = new StringBuilder(seed);
            while (sb.Length < start + len) {
                string toAdd = sb.ToString().Substring(N - 1, N);
                toAdd = ReverseString(toAdd);
                sb.Append(toAdd);
                N++;
            }

            Console.WriteLine(sb.ToString().Substring(start - 1, len));
        }

        private static char GetCharAt(string seed, long pos) {
            long L0 = seed.Length;

            while (pos > L0) {
                long diff = pos - L0;

                long n = (long)Math.Ceiling((-1.0 + Math.Sqrt(1.0 + 8.0 * diff)) / 2.0);

                long sN = L0 + n * (n + 1) / 2;
                pos = n + sN - pos;
            }

            return seed[(int)(pos - 1)];
        }

        private static void SolvePart2() {

            string seed = "nrjgmfpv";
            long start = 1492;
            int len = 16;
            start += 100000000000000;

            for (long i = start; i < start + len; i++) {
                Console.Write(GetCharAt(seed, i));
            }
        }

        private static void Solve() {
            SolvePart1();
            SolvePart2();
        }

        public static void Main() {
            Solve();
        }
    }
}