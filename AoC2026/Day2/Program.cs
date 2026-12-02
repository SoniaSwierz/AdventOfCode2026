namespace Day2 {
    internal class Program {

        static readonly Dictionary<char, int> waypoints = new Dictionary<char, int> {
            { 'r', 0 },
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },
        };

        static readonly char[] optimalOrder = { 'r', 'v', 'b', 'g', 'y', 'o' };

        public static void SolvePart1(string line) {
            int distance = 0;
            int position = 0;

            foreach (char c in line) {
                int nextPosition = waypoints[c];

                int toTravel = (nextPosition - position + 6) % 6;
                distance += (toTravel == 0) ? 6 : toTravel;

                position = nextPosition;
            }

            Console.WriteLine("Part 1: " + distance);
        }

        public static void SolvePart2(string line) {
            Dictionary<char, int> counts = new Dictionary<char, int>();

            foreach (char c in line) {
                counts[c] = counts.GetValueOrDefault(c, 0) + 1;
            }

            var presentLetters = optimalOrder.Where(c => counts.ContainsKey(c)).ToList();

            int distance = 0;
            int position = 0;

            foreach (char c in presentLetters) {
                int targetPosition = waypoints[c];
                int count = counts[c];

                int firstStep = (targetPosition - position + 6) % 6;
                distance += (firstStep == 0) ? 6 : firstStep;
                distance += (count - 1) * 6;

                position = targetPosition;
            }

            Console.WriteLine("Part 2: " + distance);
        }

        public static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day2\input.txt";

            if (!File.Exists(filePath))
                return;

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines) {
                SolvePart1(line);
                SolvePart2(line);
            }
        }

        public static void Main() {
            Solve();
        }
    }
}