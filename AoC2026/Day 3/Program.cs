namespace Day3 {
    internal class Program {
        public static void Solve() {
            string filePath = @"C:\Users\sonia\Documents\GitHub\AdventOfCode2026\AoC2026\Day 3\input.txt";

            if (!File.Exists(filePath))
                return;

            string[] lines = File.ReadAllLines(filePath);
            int size = lines.Length;

            int squares = 0;
            for (int i = 0; i < size - 1; ++i) {
                for (int j = 0; j < size - 1; ++j) {
                    if (lines[i][j] == '.')
                        continue;

                    for (int k = j + 1; k < size; ++k) {
                        if (lines[i][k] == '.')
                            continue;

                        int diff = k - j;

                        if (i + diff >= size)
                            break;
                                
                        if (lines[i + diff][j] == '#' && lines[i + diff][k] == '#')
                            squares++;
                    }
                }
            }

            Console.WriteLine("Part 1: " + squares);

            List<(int, int)> trees = new List<(int, int)>();
            for (int i = 0; i < size; ++i) {
                for (int j = 0; j < size; ++j) {
                    if (lines[i][j] == '#')
                        trees.Add((i, j));
                }
            }

            squares = 0;
            for (int i = 0; i < trees.Count; ++i) {
                var (r1, c1) = trees[i];

                for (int j = i + 1; j < trees.Count; ++j) {
                    var (r2, c2) = trees[j];

                    int dr = r2 - r1;
                    int dc = c2 - c1;

                    int r3 = r2 - dc;
                    int c3 = c2 + dr;

                    int r4 = r1 - dc;
                    int c4 = c1 + dr;

                    if (r3 >= 0 && r3 < size && c3 >= 0 && c3 < size &&
                        r4 >= 0 && r4 < size && c4 >= 0 && c4 < size) {

                        if (lines[r3][c3] == '#' && lines[r4][c4] == '#') {
                            squares++;
                        }
                    }
                }
            }

            Console.WriteLine("Part 2: " + (squares / 2));
        }

        public static void Main() {
            Solve();
        }
    }
}