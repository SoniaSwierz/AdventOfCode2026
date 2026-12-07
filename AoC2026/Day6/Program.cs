namespace Day6 {
    internal class Program {

        private static Dictionary<int, HashSet<int>> graph = new();

        private static void AddEdge(int a, int b) {
            if (!graph.ContainsKey(a))
                graph[a] = new HashSet<int>();
            if (!graph.ContainsKey(b))
                graph[b] = new HashSet<int>();

            graph[a].Add(b);
            graph[b].Add(a);
        }

        private static int BFS(List<int> border) {
            var visited = new HashSet<int>();
            var queue = new Queue<int>();

            foreach (var node in border) {
                if (visited.Add(node)) {
                    queue.Enqueue(node);
                }
            }

            int last = -1;

            while (queue.Count > 0) {
                int current = queue.Dequeue();
                last = current;

                if (!graph.TryGetValue(current, out var neighbors))
                    continue;

                foreach (int neighbor in neighbors) {
                    if (visited.Add(neighbor)) {
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return last;
        }

        public static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day6\input.txt";

            if (!File.Exists(filePath))
                return;

            foreach (string line in File.ReadLines(filePath)) {
                string[] parts = line.Split('-');
                int node = int.Parse(parts[0]);

                foreach (string neighbor in parts[1].Split(',')) {
                    AddEdge(node, int.Parse(neighbor));
                }
            }

            // 2 neighbours - corner, 3 - border, 4 - middle
            var border = graph.Where(node => node.Value.Count < 4).Select(node => node.Key).ToList();
            int middle = BFS(border);
            Console.WriteLine($"Part 1: {middle}");
        }

        public static void Main() {
            Solve();
        }
    }
}