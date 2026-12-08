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

        private static Dictionary<int, (int r, int c)> BuildGrid() {
            int n = (int)Math.Sqrt(graph.Count);
            int[,] grid = new int[n, n];
            HashSet<int> used = new();

            grid[0, 0] = graph.First(node => node.Value.Count == 2).Key;
            used.Add(grid[0, 0]);

            grid[0, 1] = graph[grid[0, 0]].First();
            used.Add(grid[0, 1]);

            for (int c = 2; c < n; c++) {
                grid[0, c] = graph[grid[0, c - 1]].First(x => !used.Contains(x) && graph[x].Count < 4);
                used.Add(grid[0, c]);
            }

            for (int r = 1; r < n; r++) {
                grid[r, 0] = graph[grid[r - 1, 0]].First(x => !used.Contains(x));
                used.Add(grid[r, 0]);

                for (int c = 1; c < n; c++) {
                    grid[r, c] = graph[grid[r - 1, c]].First(x => !used.Contains(x) && graph[grid[r, c - 1]].Contains(x));
                    used.Add(grid[r, c]);
                }
            }

            var positions = new Dictionary<int, (int r, int c)>();
            for (int r = 0; r < n; r++) {
                for (int c = 0; c < n; c++) {
                    positions[grid[r, c]] = (r, c);
                }
            }
            return positions;
        }

        private static (int x, int y) Transform((int r, int c) p, int mode) => mode switch {
            0 => (p.r, p.c),
            1 => (p.r, -p.c),
            2 => (-p.r, p.c),
            3 => (-p.r, -p.c),
            4 => (p.c, p.r),
            5 => (p.c, -p.r),
            6 => (-p.c, p.r),
            _ => (-p.c, -p.r),
        };

        private static (int x, int y) FindOrientedCoords(Dictionary<int, (int r, int c)> positions, 
            (int x, int y) ID1, (int x, int y) ID2, (int x, int y) ID3, int searchedID) 
        {
            for (int mode = 0; mode < 8; mode++) {
                var t1 = Transform(positions[1], mode);
                var t2 = Transform(positions[2], mode);
                var t3 = Transform(positions[3], mode);

                int dx = ID1.x - t1.x;
                int dy = ID1.y - t1.y;

                if ((t2.x + dx, t2.y + dy) == ID2 && (t3.x + dx, t3.y + dy) == ID3) {
                    var searched = Transform(positions[searchedID], mode);
                    return (searched.x + dx, searched.y + dy);
                }
            }
            return (0, 0);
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

            var positions = BuildGrid();

            //var part2test = FindOrientedCoords(positions, (11, 20), (10, 22), (12, 20), 7);
            //Console.WriteLine($"Part 2: {part2test.x},{part2test.y}");

            var part2 = FindOrientedCoords(positions, (47, 30), (29, 59), (56, 35), 2026);
            Console.WriteLine($"Part 2: {part2.x},{part2.y}");
        }

        public static void Main() {
            Solve();
        }
    }
}