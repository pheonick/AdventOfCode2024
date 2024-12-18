using AoCHelper;

namespace AdventOfCode2024
{
    public class Day18 : BaseDay
    {
        private static readonly int width = 71;
        private static readonly int height = 71;

        private static readonly int startX = 0;
        private static readonly int startY = 0;
        private static readonly int endX = width - 1;
        private static readonly int endY = height - 1;

        public override ValueTask<string> Solve_1()
        {
            var waitCount = 1024;

            var (map, _) = InitializeMap(waitCount);

            var path = FindPath(map, (startX, startY), (endX, endY));

            return ValueTask.FromResult(path.Count.ToString());
        }

        private (char[,], (int x, int y)) InitializeMap(int waitCount)
        {
            var map = new char[width, height];

            for (var i = 0; i < width; i++)
            {
                for (var j = 0; j < height; j++)
                {
                    map[i, j] = '.';
                }
            }

            var file = File.ReadAllLines(InputFilePath);

            if (file.Length < waitCount)
            {
                throw new Exception("Wait count too long.");
            }

            var lines = file.Take(waitCount).ToList();

            foreach (var line in lines)
            {
                var split = line.Split(',').Select(int.Parse).ToArray();
                map[split[0], split[1]] = '#';
            }

            var lastPointSplit = lines.Last().Split(',').Select(int.Parse).ToArray();
            var lastPoint = (lastPointSplit[0], lastPointSplit[1]);

            return (map, lastPoint);
        }

        private static List<(int, int)> FindPath(char[,] grid, (int x, int y) start, (int x, int y) end)
        {
            var directions = new List<(int dx, int dy)> { (-1, 0), (0, -1), (1, 0), (0, 1) };

            var visited = new HashSet<(int, int)>();
            var queue = new Queue<(int x, int y, List<(int, int)> path)>();

            queue.Enqueue((start.x, start.y, new List<(int, int)>()));

            visited.Add(start);

            while (queue.Count > 0)
            {
                var (currentX, currentY, path) = queue.Dequeue();

                if ((currentX, currentY) == end)
                {
                    return path;
                }

                foreach (var (dx, dy) in directions)
                {
                    var newX = currentX + dx;
                    var newY = currentY + dy;

                    if (newX >= 0 && newX < height && newY >= 0 && newY < width &&
                        grid[newX, newY] == '.' && !visited.Contains((newX, newY)))
                    {
                        visited.Add((newX, newY));
                        var newPath = new List<(int, int)>(path) { (newX, newY) };
                        queue.Enqueue((newX, newY, newPath));
                    }
                }
            }

            return [];
        }

        public override ValueTask<string> Solve_2()
        {
            for (var i = 1024; ; i++)
            {
                var (map, lastPoint) = InitializeMap(i);

                var path = FindPath(map, (startX, startY), (endX, endY));
                if (path.Count == 0)
                {
                    return ValueTask.FromResult($"{lastPoint.x},{lastPoint.y}");
                }
            }
        }
    }
}
