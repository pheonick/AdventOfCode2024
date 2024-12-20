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

            var costs = FindCostsWithCheat(map, pathCosts, (startX, startY), (endX, endY), 2);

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

            var costs = FindCostsWithCheat(map, pathCosts, (startX, startY), (endX, endY), 20);

            var costDiffs = costs.Select(cost => longestPath.Count - cost).Order().GroupBy(c => c).Select(g => (g.Key, g.Count())).ToList();

            var total = costDiffs.Where(costDiff => costDiff.Key >= 100).Sum(costDiff => costDiff.Item2);
            return ValueTask.FromResult(total.ToString());
        }

        private static List<(int dx, int dy)> GenerateLines(int size)
        {
            var directions = new List<(int dx, int dy)>();

            for (int x = -size; x <= size; x++)
            {
                for (int y = -size; y <= size; y++)
                {
                    if ((Math.Abs(x) + Math.Abs(y) == size) && !(x == 0 && y == 0))
                    {
                        directions.Add((x, y));
                    }
                }
            }

            return directions;
        }

        private List<int> FindCostsWithCheat(char[,] map, Dictionary<(int x, int y), int> pathCosts, (int x, int y) start, (int x, int y) end, int maxCheatCount)
        {
            var costs = new List<int>();

            var directions = GenerateLines(1);

            var cheatDirections = new List<List<(int dx, int dy)>>();
            for (var i = 1; i <= maxCheatCount; i++)
            {
                cheatDirections.Add(GenerateLines(i));
            }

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
                    for (var i = 2; i <= maxCheatCount; i++)
                    {
                        foreach (var (dx, dy) in cheatDirections[i - 1])
                        {
                            var newX = currentX + dx;
                            var newY = currentY + dy;

                            if (newX >= 0 && newX < height && newY >= 0 && newY < width &&
                                map[newX, newY] != '#' && !visited.Contains((newX, newY)))
                            {
                                var costUntilCheat = path.Count + i;
                                var costAfterCheat = pathCosts[(newX, newY)];
                                costs.Add(costUntilCheat + costAfterCheat);
                            }
                        }
                    }
                }
            }

            return costs;
        }

        private List<(int x, int y)> FindPath(char[,] map, (int x, int y) start, (int x, int y) end)
        {
            var directions = GenerateLines(1);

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
