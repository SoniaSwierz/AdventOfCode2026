namespace Day12 {
    internal class Program {

        private const long INF = long.MaxValue;
        private const int N = 0, E = 1, S = 2, W = 3; // 0 = up, 1 = right, 2 = down, 3 = left

        private static readonly (int dr, int dc)[] dirs = {
            (-1, 0), (0, 1), (1, 0), (0, -1)
        };

        private static (Dictionary<char, List<string>> recursive, Dictionary<char, List<string>> mundane) ReadInput(string filePath) {

            var blocks = new List<List<string>>();
            var current = new List<string>();

            foreach (string line in File.ReadLines(filePath)) {
                if (string.IsNullOrWhiteSpace(line)) {
                    if (current.Count > 0) {
                        blocks.Add(current);
                        current = new List<string>();
                    }
                } else {
                    current.Add(line.Trim());
                }
            }
            if (current.Count > 0)
                blocks.Add(current);

            var recursive = new Dictionary<char, List<string>>();
            var mundane = new Dictionary<char, List<string>>();

            for (int i = 0; i < blocks.Count; i += 3) {
                string header = blocks[i][0]; // np. Room "T":
                int quoteIdx = header.IndexOf('"');
                char name = header[quoteIdx + 1];

                recursive[name] = blocks[i + 1];
                mundane[name] = blocks[i + 2];
            }

            return (recursive, mundane);
        }

        private static long[,] ComputeMundaneDistances(List<string> grid) { // BFS
            int n = grid.Count;
            var doors = new (int r, int c)[4];

            // search doors
            for (int i = 0; i < n; i++) {
                if (grid[0][i] == '.') doors[0] = (0, i); // up
                if (grid[i][n - 1] == '.') doors[1] = (i, n - 1); // right
                if (grid[n - 1][i] == '.') doors[2] = (n - 1, i); // down
                if (grid[i][0] == '.') doors[3] = (i, 0); // left
            }

            var dist = new long[4, 4];
            for (int a = 0; a < 4; a++) {
                for (int b = 0; b < 4; b++) {
                    dist[a, b] = INF;
                }
            }

            for (int startSide = 0; startSide < 4; startSide++) {
                var start = doors[startSide];
                var d = new long[n, n];
                for (int r = 0; r < n; r++) {
                    for (int c = 0; c < n; c++) {
                        d[r, c] = INF;
                    }
                }

                var queue = new Queue<(int r, int c)>();
                d[start.r, start.c] = 0;
                queue.Enqueue(start);

                while (queue.Count > 0) {
                    var (r, c) = queue.Dequeue();

                    foreach (var (dr, dc) in dirs) {
                        int nr = r + dr, nc = c + dc;
                        if (nr >= 0 && nr < n && nc >= 0 && nc < n && grid[nr][nc] == '.' && d[nr, nc] == INF) {
                            d[nr, nc] = d[r, c] + 1;
                            queue.Enqueue((nr, nc));
                        }
                    }
                }

                for (int endSide = 0; endSide < 4; endSide++) {
                    var end = doors[endSide];
                    dist[startSide, endSide] = d[end.r, end.c];
                }
            }

            return dist;
        }

        private static long[,,] DijkstraInTemplate(List<string> template, Dictionary<char, long[,]> prevDist, int startR, int startC, int startSide) {

            int templateSize = template.Count;
            var d = new long[templateSize, templateSize, 4];

            for (int r = 0; r < templateSize; r++) {
                for (int c = 0; c < templateSize; c++) {
                    for (int s = 0; s < 4; s++) {
                        d[r, c, s] = INF;
                    }
                }
            }

            var pq = new PriorityQueue<(int r, int c, int side), long>();
            d[startR, startC, startSide] = 0;
            pq.Enqueue((startR, startC, startSide), 0);

            while (pq.TryDequeue(out var cur, out long curDist)) {
                if (curDist > d[cur.r, cur.c, cur.side])
                    continue;

                var roomMatrix = prevDist[template[cur.r][cur.c]];
                for (int nextSide = 0; nextSide < 4; nextSide++) {
                    long w = roomMatrix[cur.side, nextSide];
                    if (w < INF && curDist + w < d[cur.r, cur.c, nextSide]) {
                        d[cur.r, cur.c, nextSide] = curDist + w;
                        pq.Enqueue((cur.r, cur.c, nextSide), curDist + w);
                    }
                }

                // step to neighbour room (1 step)
                int nr = cur.r + dirs[cur.side].dr;
                int nc = cur.c + dirs[cur.side].dc;
                int oppSide = (cur.side + 2) % 4;

                if (nr >= 0 && nr < templateSize && nc >= 0 && nc < templateSize) {
                    if (curDist + 1 < d[nr, nc, oppSide]) {
                        d[nr, nc, oppSide] = curDist + 1;
                        pq.Enqueue((nr, nc, oppSide), curDist + 1);
                    }
                }
            }

            return d;
        }

        private static long[,] ComputeNextLevelRoom(List<string> template, Dictionary<char, long[,]> prevDist) {

            int templateSize = template.Count;
            int mid = templateSize / 2;

            var doors = new (int r, int c, int side)[] {
                (0, mid, N), // up
                (mid, templateSize - 1, E), // right
                (templateSize - 1, mid, S), // down
                (mid, 0, W) // left
            };

            var result = new long[4, 4];

            for (int s = 0; s < 4; s++) {
                var start = doors[s];
                var d = DijkstraInTemplate(template, prevDist, start.r, start.c, start.side);

                for (int t = 0; t < 4; t++) {
                    var end = doors[t];
                    result[s, t] = d[end.r, end.c, end.side];
                }
            }

            return result;
        }

        private static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day12\input.txt";

            if (!File.Exists(filePath))
                return;

            var (recursive, mundane) = ReadInput(filePath);

            // mundane
            var dist = new Dictionary<char, long[,]>();
            foreach (var entry in mundane) {
                dist[entry.Key] = ComputeMundaneDistances(entry.Value);
            }

            // recursive
            for (int level = 1; level <= 9; level++) {
                var nextDist = new Dictionary<char, long[,]>();
                foreach (var entry in recursive) {
                    nextDist[entry.Key] = ComputeNextLevelRoom(entry.Value, dist);
                }
                dist = nextDist;
            }

            Console.WriteLine($"Answer: {dist['T'][W, E]}");
        }

        public static void Main() {
            Solve();
        }
    }
}