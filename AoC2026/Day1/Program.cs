namespace Day1 {
    internal class Program {

        public static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day1\input.txt";

            if (!File.Exists(filePath))
                return;

            Dictionary<int, int> ids = new Dictionary<int, int>();

            foreach (string line in File.ReadLines(filePath)) {
                int id = int.Parse(line);
                ids[id] = ids.GetValueOrDefault(id, 0) + 1;
            }

            var sorted = ids.OrderBy(x => x.Value).ToList();

            long least3 = sorted.Take(3).Aggregate(1L, (output, x) => output * x.Key);
            long top3 = sorted.TakeLast(3).Aggregate(1L, (output, x) => output * x.Key);

            Console.WriteLine($"Part 1: {top3}");
            Console.WriteLine($"Part 2: {least3}");
        }

        public static void Main() {
            Solve();
        }
    }
}