using System.Text;

namespace Day4 {
    internal class Program {

        public static int FindShortest(string line) {
           for (int patternLength = 1; patternLength <= line.Length; patternLength++) {
                bool valid = true;

                for (int offset = 0; offset < patternLength; offset++) {
                    char requiredChar = '?';

                    for (int i = offset; i < line.Length; i += patternLength) {
                        if (line[i] != '?') {
                            if (requiredChar == '?') {
                                requiredChar = line[i];
                            }
                            else if (requiredChar != line[i]) {
                                valid = false;
                                break;
                            }
                        }
                    }

                    if (!valid) break;
                }

                if (valid) 
                    return patternLength;
           }

            return line.Length;
        }

        public static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day4\input.txt";

            if (!File.Exists(filePath))
                return;

            StringBuilder stringBuilder = new StringBuilder();

            int output = 0;
            foreach (string line in File.ReadLines(filePath)) {
                stringBuilder.Append(line);
                output += FindShortest(line);
            }

            Console.WriteLine($"Part 1: {output}");
            Console.WriteLine($"Part 2: {FindShortest(stringBuilder.ToString())}");
        }

        public static void Main() {
            Solve();
        }
    }
}