namespace Day10 {
    internal class Program {

        private static readonly (int dr, int dc)[] dirs = { (-1, 0), (1, 0), (0, -1), (0, 1) };

        private static List<List<string>> ReadRegions(string filePath) {
            var regions = new List<List<string>>();
            var current = new List<string>();

            foreach (string line in File.ReadLines(filePath)) {
                if (string.IsNullOrWhiteSpace(line)) {
                    if (current.Count > 0) {
                        regions.Add(current);
                        current = new List<string>();
                    }
                } else {
                    current.Add(line.Trim());
                }
            }

            if (current.Count > 0) {
                regions.Add(current);
            }

            return regions;
        }

        private static int BFS(List<string> grid, (int r, int c) start) {
            int rows = grid.Count;
            int columns = grid[0].Length;

            var visited = new HashSet<(int r, int c)> { start };
            var queue = new Queue<(int r, int c, int dist)>();
            queue.Enqueue((start.r, start.c, 0));

            while (queue.Count > 0) {
                var (r, c, dist) = queue.Dequeue();

                if (grid[r][c] == 'S')
                    return dist;

                foreach (var (dr, dc) in dirs) {
                    int nr = r + dr;
                    int nc = c + dc;

                    if (nr >= 0 && nr < rows && nc >= 0 && nc < columns &&
                        grid[nr][nc] != '#' && visited.Add((nr, nc))) {
                        queue.Enqueue((nr, nc, dist + 1));
                    }
                }
            }

            return -1;
        }

        private static long SolveRegion(List<string> grid) {
            long sum = 0;

            for (int i = 0; i < grid.Count; i++) {
                for (int j = 0; j < grid[i].Length; j++) {
                    if (grid[i][j] == '@') {
                        sum += BFS(grid, (i, j));
                    }
                }
            }

            return sum;
        }

        private static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day10\input.txt";

            if (!File.Exists(filePath))
                return;

            var regions = ReadRegions(filePath);

            long part1 = 1;
            foreach (var region in regions) {
                part1 *= SolveRegion(region);
            }

            Console.WriteLine($"Part 1: {part1}");
        }

        public static void Main() {
            Solve();
        }
    }
}