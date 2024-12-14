using AoCHelper;
using System.Text.RegularExpressions;

namespace AdventOfCode2024
{
    public partial class Day14 : BaseDay
    {
        private readonly int width = 101;
        private readonly int height = 103;

        public override ValueTask<string> Solve_1()
        {
            var lines = File.ReadAllLines(InputFilePath);

            List<(int px, int py, int vx, int vy)> robots = [];

            foreach (var line in lines)
            {
                var match = RobotRegex().Match(line);
                robots.Add((
                    int.Parse(match.Groups[1].Value),
                    int.Parse(match.Groups[2].Value),
                    int.Parse(match.Groups[3].Value),
                    int.Parse(match.Groups[4].Value)
                    ));
            }

            var robotLocations = new List<(int x, int y)>();

            foreach (var (px, py, vx, vy) in robots)
            {
                var robotLocation = (px, py);
                for (int i = 0; i < 100; i++)
                {
                    robotLocation = (robotLocation.px + vx, robotLocation.py + vy);
                }

                robotLocation = (robotLocation.px % width, robotLocation.py % height);

                if (robotLocation.px < 0)
                {
                    robotLocation.px += width;
                }

                if (robotLocation.py < 0)
                {
                    robotLocation.py += height;
                }

                robotLocations.Add(robotLocation);
            }

            var quad1 = new List<(int, int)>();
            var quad2 = new List<(int, int)>();
            var quad3 = new List<(int, int)>();
            var quad4 = new List<(int, int)>();

            foreach (var (x, y) in robotLocations)
            {
                if (x < width / 2 && y < height / 2)
                {
                    quad1.Add((x, y));
                }
                else if (x > width / 2 && y < height / 2)
                {
                    quad2.Add((x, y));
                }
                else if (x < width / 2 && y > height / 2)
                {
                    quad3.Add((x, y));
                }
                else if (x > width / 2 && y > height / 2)
                {
                    quad4.Add((x, y));
                }
            }

            var total = quad1.Count * quad2.Count * quad3.Count * quad4.Count;
            return ValueTask.FromResult(total.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var lines = File.ReadAllLines(InputFilePath);

            var robots = new List<(int px, int py, int vx, int vy)>();

            foreach (var line in lines)
            {
                var match = RobotRegex().Match(line);
                robots.Add((
                    int.Parse(match.Groups[1].Value),
                    int.Parse(match.Groups[2].Value),
                    int.Parse(match.Groups[3].Value),
                    int.Parse(match.Groups[4].Value)
                    ));
            }

            var iterations = 1;
            while (true)
            {
                for (int i = 0; i < robots.Count; i++)
                {
                    (int px, int py, int vx, int vy) = robots[i];

                    var robotLocation = (px, py);

                    robotLocation = (robotLocation.px + vx, robotLocation.py + vy);

                    robotLocation = (robotLocation.px % width, robotLocation.py % height);

                    if (robotLocation.px < 0)
                    {
                        robotLocation.px += width;
                    }

                    if (robotLocation.py < 0)
                    {
                        robotLocation.py += height;
                    }

                    robots[i] = (robotLocation.px, robotLocation.py, vx, vy);
                }

                if (robots.Any(r => AdjacentRobots(r, robots) > 25))
                {
                    PrintRobots(robots);
                    return ValueTask.FromResult(iterations.ToString());
                }

                iterations++;
            }
        }

        private int AdjacentRobots((int px, int py, int vx, int vy) r, List<(int px, int py, int vx, int vy)> robots)
        {
            var traversalPoints = new List<(int y, int x)> { (r.py, r.px) };

            for (int i = 0; i < traversalPoints.Count; i++)
            {
                var (y, x) = traversalPoints[i];

                void TraversePoint(int yDiff, int xDiff, Func<bool> traversalCheck)
                {
                    if (traversalCheck() && robots.Any(a => a.py == y + yDiff && a.px == x + xDiff))
                    {
                        if (!traversalPoints.Contains((y + yDiff, x + xDiff)))
                        {
                            traversalPoints.Add((y + yDiff, x + xDiff));
                        }
                    }
                }

                TraversePoint(-1, 0, () => r.py - 1 >= 0);
                TraversePoint(0, -1, () => r.px - 1 >= 0);
                TraversePoint(1, 0, () => r.py + 1 < height);
                TraversePoint(0, 1, () => r.px + 1 < width);
            }

            return traversalPoints.Count;
        }

        private void PrintRobots(List<(int px, int py, int vx, int vy)> robots)
        {
            var map = new char[height][];
            for (int i = 0; i < height; i++)
            {
                map[i] = new char[width];
                for (int j = 0; j < width; j++)
                {
                    map[i][j] = '.';
                }
            }

            foreach (var (px, py, vx, vy) in robots)
            {
                map[py][px] = 'X';
            }

            Console.Clear();
            Console.Write(string.Join("\r\n", map.Select(l => string.Concat(l))));
        }

        [GeneratedRegex(@"p=(\d+),(\d+) v=(-?\d+),(-?\d+)")]
        private static partial Regex RobotRegex();
    }
}
