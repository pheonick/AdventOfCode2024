using AoCHelper;

namespace AdventOfCode2024
{
    public class Day20 : BaseDay
    {
        private readonly char[,] map;

        private readonly int width;
        private readonly int height;

        private readonly int startX;
        private readonly int startY;
        private readonly int endX;
        private readonly int endY;

        public Day20()
        {
            var file = File.ReadAllLines(InputFilePath);

            width = file[0].Length;
            height = file.Length;

            map = new char[width, height];

            for (var y = 0; y < file.Length; y++)
            {
                var line = file[y];

                for (var x = 0; x < line.Length; x++)
                {
                    var c = line[x];

                    map[x, y] = c;

                    if (c == 'S')
                    {
                        startX = x;
                        startY = y;
                    }

                    if (c == 'E')
                    {
                        endX = x;
                        endY = y;
                    }
                }
            }
        }

        public override ValueTask<string> Solve_1()
        {
            var longestPath = FindPath(map, (startX, startY), (endX, endY));

            var pathCosts = new Dictionary<(int x, int y), int>();
            for (var i = longestPath.Count - 1; i >= 0; i--)
            {
                (int x, int y) = longestPath[i];

                pathCosts.Add((x, y), longestPath.Count - 1 - i);
            }

            var costs = FindCostsWithCheat(map, pathCosts, (startX, startY), (endX, endY));

            var costDiffs = costs.Select(cost => longestPath.Count - cost).Order().GroupBy(c => c).Select(g => (g.Key, g.Count())).ToList();

            var total = costDiffs.Where(costDiff => costDiff.Key >= 100).Sum(costDiff => costDiff.Item2);
            return ValueTask.FromResult(total.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var longestPath = FindPath(map, (startX, startY), (endX, endY));

            var pathCosts = new Dictionary<(int x, int y), int>();
            for (var i = longestPath.Count - 1; i >= 0; i--)
            {
                (int x, int y) = longestPath[i];

                pathCosts.Add((x, y), longestPath.Count - 1 - i);
            }

            var costs = FindCostsWithCheat(map, pathCosts, (startX, startY), (endX, endY));

            var costDiffs = costs.Select(cost => longestPath.Count - cost).Order().GroupBy(c => c).Select(g => (g.Key, g.Count())).ToList();

            var total = costDiffs.Where(costDiff => costDiff.Key >= 100).Sum(costDiff => costDiff.Item2);
            return ValueTask.FromResult(total.ToString());
        }

        private List<int> FindCostsWithCheat(char[,] map, Dictionary<(int x, int y), int> pathCosts, (int x, int y) start, (int x, int y) end)
        {
            var costs = new List<int>();

            var directions = new List<(int dx, int dy)> {
                (-1, 0), // left
                (0, -1), // top
                (1, 0), // right
                (0, 1) // bottom
            };
            var cheatDirections = new List<(int d1x, int d1y, int d2x, int d2y)> {
                //(0, -1, -1, 0), // top+left
                //(-1, 0, 0, -1), // left+top
                (0, -1, 0, -1), // top+top
                //(0, -1, 1, 0), // top+right
                //(1, 0, 0, -1), // right+top
                (1, 0, 1, 0), // right+right
                //(0, 1, 1, 0), // bottom+right
                //(1, 0, 0, 1), // right+bottom
                (0, 1, 0, 1), // bottom+bottom
                //(0, 1, -1, 0), // bottom+left
                //(-1, 0, 0, 1), // left+bottom
                (-1, 0, -1, 0), // left+left
            };

            var queue = new Queue<(int x, int y, List<(int, int)> path, HashSet<(int, int)> visited, bool cheatUsed)>();

            queue.Enqueue((start.x, start.y, new List<(int, int)>(), new HashSet<(int, int)> { start }, false));

            while (queue.Count > 0)
            {
                var (currentX, currentY, path, visited, cheatUsed) = queue.Dequeue();

                foreach (var (dx, dy) in directions)
                {
                    var newX = currentX + dx;
                    var newY = currentY + dy;

                    if (newX >= 0 && newX < height && newY >= 0 && newY < width &&
                        map[newX, newY] != '#' && !visited.Contains((newX, newY)))
                    {
                        var newPath = new List<(int, int)>(path) { (newX, newY) };
                        var newVisited = new HashSet<(int, int)>(visited) { (newX, newY) };
                        queue.Enqueue((newX, newY, newPath, newVisited, cheatUsed));
                    }
                }

                if (!cheatUsed)
                {
                    foreach (var (d1x, d1y, d2x, d2y) in cheatDirections)
                    {
                        var midX = currentX + d1x;
                        var midY = currentY + d1y;

                        var newX = midX + d2x;
                        var newY = midY + d2y;

                        if (newX >= 0 && newX < height && newY >= 0 && newY < width &&
                            map[midX, midY] == '#' && map[newX, newY] != '#' && !visited.Contains((newX, newY)))
                        {
                            var costUntilCheat = path.Count + 2;
                            var costAfterCheat = pathCosts[(newX, newY)];
                            costs.Add(costUntilCheat + costAfterCheat);
                        }
                    }
                }
            }

            return costs;
        }

        private List<(int x, int y)> FindPath(char[,] map, (int x, int y) start, (int x, int y) end)
        {
            var directions = new List<(int dx, int dy)> {
                (-1, 0), // left
                (0, -1), // top
                (1, 0), // right
                (0, 1) // bottom
            };

            var queue = new Queue<(int x, int y, List<(int, int)> path, HashSet<(int, int)> visited)>();

            queue.Enqueue((start.x, start.y, new List<(int, int)>(), new HashSet<(int, int)> { start }));

            while (queue.Count > 0)
            {
                var (currentX, currentY, path, visited) = queue.Dequeue();

                if ((currentX, currentY) == end)
                {
                    return path;
                }

                foreach (var (dx, dy) in directions)
                {
                    var newX = currentX + dx;
                    var newY = currentY + dy;

                    if (newX >= 0 && newX < height && newY >= 0 && newY < width &&
                        map[newX, newY] != '#' && !visited.Contains((newX, newY)))
                    {
                        var newPath = new List<(int, int)>(path) { (newX, newY) };
                        var newVisited = new HashSet<(int, int)>(visited) { (newX, newY) };
                        queue.Enqueue((newX, newY, newPath, newVisited));
                    }
                }
            }

            return [];
        }
    }
}
