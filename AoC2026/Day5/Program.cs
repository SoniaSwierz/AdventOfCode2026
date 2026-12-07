namespace Day5 {
    internal class Program {

        public static HashSet<int> possibleOutputs = new HashSet<int>() { 0 };

        private static int Apply(int number, string instruction) {
            switch (instruction[0]) {
                case '*': return number * int.Parse(instruction[1..]);
                case '/': return number / int.Parse(instruction[1..]);
                case 'o': return int.Parse(Convert.ToString(number, 8));
                case 'b': return number / 10;
                default:
                    if (instruction.Length == 1)
                        return number * 10 + (instruction[0] - '0');

                    return int.Parse(number.ToString().Replace(instruction[0], instruction[3]));
            }
        }

        public static bool AddPossibilities(List<string> instructions) {
            bool added = false;

            foreach (int number in possibleOutputs.ToList()) {
                foreach (string instruction in instructions) {
                    int output = Apply(number, instruction);
                    if (output < 10000 && possibleOutputs.Add(output)) {
                        added = true;
                    }
                }
            }

            return added;
        }

        public static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day5\input.txt";

            if (!File.Exists(filePath))
                return;

            string firstLine = File.ReadLines(filePath).First();

            List<string> instructions = new List<string>();

            int start = 0;
            for (int i = 0; i < firstLine.Length; i++) {
                if (firstLine[i] == '[') {
                    start = i + 1;
                } else if (firstLine[i] == ']') {
                    instructions.Add(firstLine.Substring(start, i - start));
                }
            }

            AddPossibilities(instructions);
            AddPossibilities(instructions);
            AddPossibilities(instructions);
            Console.WriteLine($"Part 1: {possibleOutputs.Sum()}");

            while (AddPossibilities(instructions)) { }

            Console.WriteLine($"Part 2: {possibleOutputs.Sum()}");
        }

        public static void Main() {
            Solve();
        }
    }
}