namespace Day7 {
    internal class Program {

        public static Dictionary<string, string[]> instructions = new();
        private static Dictionary<string, (long X, long Y)> coords = new();

        private static (long X, long Y) ParseCoords(string text) {
            string[] xy = text.Split(',');
            return (long.Parse(xy[0]), long.Parse(xy[1]));
        }

        public static (long X, long Y) Find(string goal) {
            if (coords.TryGetValue(goal, out var cached))
                return cached;

            string[] parts = instructions[goal];
            (long X, long Y) result;

            if (parts[2] == "at") {
                result = ParseCoords(parts[3]);
            } else if (parts[2] == "between") {
                var a = Find(parts[3]);
                var b = Find(parts[5]);
                result = ((a.X + b.X) / 2, (a.Y + b.Y) / 2);
            } else {
                var offset = ParseCoords(parts[2]);
                var current = Find(parts[4]);
                result = (current.X + offset.X, current.Y + offset.Y);
            }

            coords[goal] = result;
            return result;
        }

        public static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day7\input.txt";

            if (!File.Exists(filePath))
                return;

            foreach (string line in File.ReadLines(filePath)) {
                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                instructions[parts[0]] = parts;
            }

            var shovel = Find("SHOVEL");
            Console.WriteLine($"Part 1: {shovel.X},{shovel.Y}");

            //var X = Find("X");
            //Console.WriteLine($"Part 2: {X.X},{X.Y}");
        }

        public static void Main() {
            Solve();
        }
    }
}