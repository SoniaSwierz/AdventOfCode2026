namespace Day9 {
    internal class Program {

        private static readonly Dictionary<char, string> Pipes = new() {
            ['|'] = "UD", ['-'] = "LR", ['F'] = "DR",
            ['7'] = "DL", ['L'] = "UR", ['J'] = "UL"
        };

        private static char GetCell(char[][] grid, int i, int j) {
            return i < 0 || i >= grid.Length || j < 0 || j >= grid[i].Length ? '#' : grid[i][j];
        }

        private static bool Matches(char neighbor, char myDir, char oppDir, string testedPipeDirs) {
            if (neighbor == '.') 
                return true;

            bool neighborConnects = false;
            if (neighbor != '#') {
                neighborConnects = Pipes[neighbor].Contains(oppDir);
            }

            return testedPipeDirs.Contains(myDir) == neighborConnects;
        }
        private static List<char> GetCandidates(char[][] grid, int i, int j) {
            char up = GetCell(grid, i - 1, j);
            char down = GetCell(grid, i + 1, j);
            char left = GetCell(grid, i, j - 1);
            char right = GetCell(grid, i, j + 1);

            List<char> fittingPipes = new List<char>();
            foreach (var pipe in Pipes) {
                if (Matches(up, 'U', 'D', pipe.Value) && Matches(down, 'D', 'U', pipe.Value) &&
                    Matches(left, 'L', 'R', pipe.Value) && Matches(right, 'R', 'L', pipe.Value))
                    fittingPipes.Add(pipe.Key);
            }

            return fittingPipes;
        }

        private static readonly Dictionary<char, long> PrintTimes = new() {
            ['|'] = 2, ['-'] = 3, ['F'] = 5,
            ['7'] = 7, ['L'] = 11, ['J'] = 13
        };

        private static long CalculatePrintTime(char[][] grid) {
            long output = 0;
            for (int i = 0; i < grid.Length; i++) {
                for (int j = 0; j < grid[i].Length; j++) {
                    if (PrintTimes.TryGetValue(grid[i][j], out long t))
                        output += t * (1 + i + 1000L * j);
                }
            }

            return output;
        }

        private static void SolvePart1(char[][] grid) {

            bool changed = true;

            while (changed) {
                changed = false;

                for (int i = 0; i < grid.Length; i++) {
                    for (int j = 0; j < grid[i].Length; j++) {
                        if (grid[i][j] == '.') {
                            List<char> fittingPipes = GetCandidates(grid, i, j);

                            if (fittingPipes.Count == 1) {
                                grid[i][j] = fittingPipes[0];
                                changed = true;
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"Part 1: {CalculatePrintTime(grid)}");
        }




        // PART 2 CODE ---------------------------------------------------

        private static bool IsValidWithBfs(char[][] grid, int startRow, int startColumn, int totalPipes) {
            var visited = new HashSet<(int, int)> { (startRow, startColumn) };
            var queue = new Queue<(int, int)>();
            queue.Enqueue((startRow, startColumn));

            while (queue.Count > 0) {
                var (r, c) = queue.Dequeue();
                string dirs = Pipes[grid[r][c]];

                foreach (char d in dirs) {
                    int nextRow = r + (d == 'D' ? 1 : d == 'U' ? -1 : 0);
                    int nextColumn = c + (d == 'R' ? 1 : d == 'L' ? -1 : 0);

                    if (grid[nextRow][nextColumn] == '.')
                        return true; // path reached dot, so there is no loop

                    if (visited.Add((nextRow, nextColumn)))
                        queue.Enqueue((nextRow, nextColumn));
                }
            }

            // there is loop
            return visited.Count == totalPipes;
        }

        private static bool Propagate(char[][] grid, int totalPipes) {
            bool changed = true;

            while (changed) {
                changed = false;
                for (int i = 0; i < grid.Length; i++) {
                    for (int j = 0; j < grid[i].Length; j++) {
                        if (grid[i][j] == '.') {
                            var fittingPipes = GetCandidates(grid, i, j);
                            if (fittingPipes.Count == 0)
                                return false; // dead end

                            if (fittingPipes.Count == 1) {
                                grid[i][j] = fittingPipes[0];
                                if (!IsValidWithBfs(grid, i, j, totalPipes))
                                    return false;

                                changed = true;
                            }
                        }
                    }
                }
            }

            return true;
        }

        private static char[][]? SolvePart2(char[][] grid, int totalPipes) {
            int bestRow = -1, bestColumn = -1;
            List<char>? bestCandidates = null;

            // dot with smallest number of possibilities
            for (int r = 0; r < grid.Length; r++) {
                for (int c = 0; c < grid[r].Length; c++) {
                    if (grid[r][c] == '.') {
                        var candidates = GetCandidates(grid, r, c);
                        if (candidates.Count == 0)
                            return null;

                        if (bestCandidates == null || candidates.Count < bestCandidates.Count) {
                            bestRow = r;
                            bestColumn = c;
                            bestCandidates = candidates;
                        }
                    }
                }
            }

            // no dots on grid
            if (bestCandidates == null)
                return grid;

            foreach (char candidate in bestCandidates) {
                char[][] copy = grid.Select(row => (char[])row.Clone()).ToArray();
                copy[bestRow][bestColumn] = candidate;

                if (IsValidWithBfs(copy, bestRow, bestColumn, totalPipes) && Propagate(copy, totalPipes)) {
                    var solved = SolvePart2(copy, totalPipes);
                    if (solved != null)
                        return solved;
                }
            }

            return null;
        }

        private static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day9\input.txt";

            if (!File.Exists(filePath))
                return;

            char[][] grid = File.ReadAllLines(filePath)
                    .Select(line => line.ToCharArray())
                    .ToArray();

            SolvePart1(grid);

            int totalPipes = grid.Sum(row => row.Count(c => c != '#'));
            var solvedGrid = SolvePart2(grid, totalPipes);
            if (solvedGrid != null) {
                Console.WriteLine($"Part 2: {CalculatePrintTime(solvedGrid)}");
            }
        }

        public static void Main() {
            Solve();
        }
    }
}