namespace Day11 {
    internal class Program {

        private static List<(bool isAdd, long x, char condOp, long limit)> ReadInstructions(string filePath) {
            var list = new List<(bool, long, char, long)>();

            foreach (string line in File.ReadAllLines(filePath)) {
                string[] parts = line.Split(' ');

                bool isAdd = parts[3] == "+";
                long x = isAdd ? long.Parse(parts[4]) : long.Parse(parts[2]);

                char condOp = ' ';
                long limit = 0;
                if (parts.Length > 5) {
                    condOp = parts[7][0]; // '<' or '>'
                    limit = long.Parse(parts[8]);
                }

                list.Add((isAdd, x, condOp, limit));
            }

            return list;
        }

        private static long SolvePart1(List<(bool isAdd, long x, char condOp, long limit)> instructions, long start) {
            long acc = start;

            foreach (var (isAdd, x, condOp, limit) in instructions) {
                bool conditionMet = condOp switch {
                    '<' => acc < limit,
                    '>' => acc > limit,
                    _ => true
                };

                if (conditionMet) {
                    acc = isAdd ? acc + x : x - acc;
                }
            }

            return acc;
        }

        private static List<(long a, long b)> Merge(List<(long a, long b)> intervals) {
            if (intervals.Count <= 1)
                return intervals;

            intervals.Sort();

            var merged = new List<(long a, long b)>();
            long curA = intervals[0].a;
            long curB = intervals[0].b;

            for (int i = 1; i < intervals.Count; i++) {
                var (nextA, nextB) = intervals[i];

                if (nextA <= curB + 1) {
                    curB = Math.Max(curB, nextB);
                } else {
                    merged.Add((curA, curB));
                    curA = nextA;
                    curB = nextB;
                }
            }

            merged.Add((curA, curB));
            return merged;
        }

        private static void AddClipped(List<(long a, long b)> target, long a, long b, long min, long max) {
            long clippedA = Math.Max(a, min);
            long clippedB = Math.Min(b, max);
            if (clippedA <= clippedB) {
                target.Add((clippedA, clippedB));
            }
        }

        private static long SolvePart2(List<(bool isAdd, long x, char condOp, long limit)> instructions, long targetOutput) {

            var intervals = new List<(long a, long b)> { (targetOutput, targetOutput) };

            for (int i = instructions.Count - 1; i >= 0; i--) {
                var (isAdd, x, condOp, limit) = instructions[i];

                var prev = new List<(long a, long b)>();

                foreach (var (a, b) in intervals) {
                    // operation reverse
                    long targetA = isAdd ? a - x : x - b;
                    long targetB = isAdd ? b - x : x - a;

                    if (condOp == ' ') {
                        prev.Add((targetA, targetB));
                    } else if (condOp == '<') {
                        AddClipped(prev, a, b, limit, long.MaxValue); // for false value - acc >= limit (instruction didn't happen)
                        AddClipped(prev, targetA, targetB, long.MinValue, limit - 1); // for true - acc < limit
                    } else { // '>'
                        AddClipped(prev, a, b, long.MinValue, limit); // false - ac <= limit
                        AddClipped(prev, targetA, targetB, limit + 1, long.MaxValue); // true - acc > limit
                    }
                }

                intervals = Merge(prev);
            }

            long total = 0;
            foreach (var (a, b) in intervals) {
                total += b - a + 1;
            }

            return total;
        }

        private static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day11\input.txt";

            if (!File.Exists(filePath))
                return;

            var instructions = ReadInstructions(filePath);

            Console.WriteLine($"Part 1: {SolvePart1(instructions, 2026)}");
            Console.WriteLine($"Part 2: {SolvePart2(instructions, 2026)}");
        }

        public static void Main() {
            Solve();
        }
    }
}