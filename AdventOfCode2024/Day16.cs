using AoCHelper;

namespace AdventOfCode2024
{
    public class Day16 : BaseDay
    {
        public override ValueTask<string> Solve_1()
        {
            var map = File.ReadAllLines(InputFilePath).Select(l => l.ToArray()).ToArray();

            var start = FindStartingPoint(map);

            var traversalPaths = new PriorityQueue<(List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>, int totalPoints), int>();
            traversalPaths.Enqueue(([start], 0), 0);
            var visited = new List<(int y, int x, Direction direction)>();
            var endPaths = new List<(List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>, int totalPoints)>();

            while (true)
            {
                var currentTraversedPoint = traversalPaths.Dequeue();

                var (y, x, currentDirection, switchDirections, point) = currentTraversedPoint.Item1.Last();

                if (!visited.TryAdd((y, x, currentDirection)))
                {
                    continue;
                }

                void TraversePoint(int yDiff, int xDiff)
                {
                    if (map[y + yDiff][x + xDiff] == '.')
                    {
                        var traversalPath = new List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>(currentTraversedPoint.Item1);
                        var newDirection = (yDiff, xDiff) switch
                        {
                            (-1, 0) => Direction.Up,
                            (0, -1) => Direction.Left,
                            (1, 0) => Direction.Down,
                            (0, 1) => Direction.Right,
                            _ => throw new NotSupportedException()
                        };

                        if (!traversalPath.Any(p => p.y == y + yDiff && p.x == x + xDiff))
                        {
                            var switchedDirections = currentDirection != newDirection;
                            traversalPath.Add((y + yDiff, x + xDiff, newDirection, switchedDirections, switchedDirections ? 1001 : 1));
                            var totalPoints = traversalPath.Sum(CalculatePathPoints);
                            if (endPaths.Any(endPath => endPath.totalPoints < totalPoints))
                            {
                                return;
                            }

                            traversalPaths.Enqueue((traversalPath, totalPoints), totalPoints);
                        }
                    }
                    else if (map[y + yDiff][x + xDiff] == 'E')
                    {
                        var traversalPath = new List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>(currentTraversedPoint.Item1);
                        var newDirection = (yDiff, xDiff) switch
                        {
                            (-1, 0) => Direction.Up,
                            (0, -1) => Direction.Left,
                            (1, 0) => Direction.Down,
                            (0, 1) => Direction.Right,
                            _ => throw new NotSupportedException()
                        };
                        var switchedDirections = currentDirection != newDirection;
                        traversalPath.Add((y + yDiff, x + xDiff, newDirection, switchedDirections, switchedDirections ? 1001 : 1));
                        var totalPoints = traversalPath.Sum(CalculatePathPoints);
                        endPaths.Add((traversalPath, totalPoints));
                    }
                }

                if (currentDirection != Direction.Down)
                    TraversePoint(-1, 0);
                if (currentDirection != Direction.Right)
                    TraversePoint(0, -1);
                if (currentDirection != Direction.Up)
                    TraversePoint(1, 0);
                if (currentDirection != Direction.Left)
                    TraversePoint(0, 1);

                if (traversalPaths.Count == 0)
                {
                    break;
                }
            }

            var minPoints = endPaths.Min(endPath => endPath.totalPoints);

            return ValueTask.FromResult(minPoints.ToString());
        }

        private static int CalculatePathPoints((int y, int x, Direction currentDirection, bool switchedDirections, int points) item)
        {
            return item.points;
        }

        private static (int y, int x, Direction currentDirection, bool switchedDirections, int points) FindStartingPoint(char[][] map)
        {
            for (int i = 0; i < map.Length; i++)
            {
                for (int j = 0; j < map[i].Length; j++)
                {
                    if (map[i][j] == 'S')
                    {
                        return (i, j, Direction.Right, false, 0);
                    }
                }
            }

            throw new Exception("@ not found in map");
        }

        private enum Direction
        {
            Up,
            Right,
            Down,
            Left,
        }

        public override ValueTask<string> Solve_2()
        {
            var map = File.ReadAllLines(InputFilePath).Select(l => l.ToArray()).ToArray();

            var start = FindStartingPoint(map);

            var traversalPaths = new PriorityQueue<(List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>, int totalPoints), int>();
            traversalPaths.Enqueue(([start], 0), 0);
            var visited = new List<(int y, int x, Direction direction)>();
            var endPaths = new List<(List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>, int totalPoints)>();

            FindShortestPath(map, traversalPaths, visited, endPaths);

            traversalPaths = new PriorityQueue<(List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>, int totalPoints), int>();
            traversalPaths.Enqueue(([start], 0), 0);

            var minPoints = endPaths[0].totalPoints;

            for (var i = 0; i < endPaths.Count; i++)
            {
                var endPath = endPaths[i];

                var subPath = new List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>(endPath.Item1);

                if (subPath.Count > 1)
                {
                    subPath.RemoveAt(subPath.Count - 1);
                    var totalPoints = subPath.Sum(CalculatePathPoints);

                    endPaths.Add((subPath, totalPoints));
                }
            }

            var visitedWithPoints = new List<(int y, int x, Direction direction, int points)>();

            while (true)
            {
                var currentTraversedPath = traversalPaths.Dequeue();

                var (y, x, currentDirection, switchDirections, point) = currentTraversedPath.Item1.Last();

                if (endPaths.Any(endPath => {
                    var last = endPath.Item1.Last();
                    return last.y == y && last.x == x && last.currentDirection == currentDirection && endPath.totalPoints == currentTraversedPath.totalPoints;
                }))
                {
                    if (!endPaths.Any(endPath => endPath.Item1.SequenceEqual(currentTraversedPath.Item1)))
                    {
                        var subPath = new List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>(currentTraversedPath.Item1);

                        if (subPath.Count > 1)
                        {
                            subPath.RemoveAt(subPath.Count - 1);
                            var totalPoints = subPath.Sum(CalculatePathPoints);

                            endPaths.Add((subPath, totalPoints));
                        }

                        endPaths.Add(currentTraversedPath);
                    }
                }

                visitedWithPoints.TryAdd((y, x, currentDirection, currentTraversedPath.totalPoints));
                if (visitedWithPoints.Any(v => v.y == y && v.x == x && v.direction == currentDirection && v.points < currentTraversedPath.totalPoints))
                {
                    if (traversalPaths.Count == 0)
                    {
                        break;
                    }

                    continue;
                }

                void TraversePoint(int yDiff, int xDiff)
                {
                    if (map[y + yDiff][x + xDiff] == '.')
                    {
                        var traversalPath = new List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>(currentTraversedPath.Item1);
                        var newDirection = (yDiff, xDiff) switch
                        {
                            (-1, 0) => Direction.Up,
                            (0, -1) => Direction.Left,
                            (1, 0) => Direction.Down,
                            (0, 1) => Direction.Right,
                            _ => throw new NotSupportedException()
                        };

                        if (!traversalPath.Any(p => p.y == y + yDiff && p.x == x + xDiff))
                        {
                            var switchedDirections = currentDirection != newDirection;
                            traversalPath.Add((y + yDiff, x + xDiff, newDirection, switchedDirections, switchedDirections ? 1001 : 1));
                            var totalPoints = traversalPath.Sum(CalculatePathPoints);

                            traversalPaths.Enqueue((traversalPath, totalPoints), totalPoints);
                        }
                    }
                    else if (map[y + yDiff][x + xDiff] == 'E')
                    {
                        var traversalPath = new List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>(currentTraversedPath.Item1);
                        var newDirection = (yDiff, xDiff) switch
                        {
                            (-1, 0) => Direction.Up,
                            (0, -1) => Direction.Left,
                            (1, 0) => Direction.Down,
                            (0, 1) => Direction.Right,
                            _ => throw new NotSupportedException()
                        };
                        var switchedDirections = currentDirection != newDirection;
                        traversalPath.Add((y + yDiff, x + xDiff, newDirection, switchedDirections, switchedDirections ? 1001 : 1));
                        var totalPoints = traversalPath.Sum(CalculatePathPoints);
                        endPaths.Add((traversalPath, totalPoints));
                    }
                }

                if (currentDirection != Direction.Down)
                    TraversePoint(-1, 0);
                if (currentDirection != Direction.Right)
                    TraversePoint(0, -1);
                if (currentDirection != Direction.Up)
                    TraversePoint(1, 0);
                if (currentDirection != Direction.Left)
                    TraversePoint(0, 1);

                Console.WriteLine($"CurrentLength: {currentTraversedPath.Item1.Count}, CurrentTotalPoints: {currentTraversedPath.totalPoints}, Paths: {traversalPaths.Count}{(endPaths.Count > 0 ? $", MinEndPoints: {endPaths.Min(endPath => endPath.totalPoints)}" : "")}");

                if (traversalPaths.Count == 0)
                {
                    break;
                }
            }

            var allUniqueSpots = new List<(int y, int x)>();

            foreach (var endPath in endPaths)
            {
                foreach (var (y, x, currentDirection, switchedDirections, points) in endPath.Item1)
                {
                    allUniqueSpots.TryAdd((y, x));
                }
            }

            return ValueTask.FromResult(allUniqueSpots.Count.ToString());
        }

        private static void FindShortestPath(char[][] map, PriorityQueue<(List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>, int totalPoints), int> traversalPaths, List<(int y, int x, Direction direction)> visited, List<(List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>, int totalPoints)> endPaths)
        {
            while (true)
            {
                var currentTraversedPath = traversalPaths.Dequeue();

                var (y, x, currentDirection, switchDirections, point) = currentTraversedPath.Item1.Last();

                if (!visited.TryAdd((y, x, currentDirection)))
                {
                    continue;
                }

                void TraversePoint(int yDiff, int xDiff)
                {
                    if (map[y + yDiff][x + xDiff] == '.')
                    {
                        var traversalPath = new List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>(currentTraversedPath.Item1);
                        var newDirection = (yDiff, xDiff) switch
                        {
                            (-1, 0) => Direction.Up,
                            (0, -1) => Direction.Left,
                            (1, 0) => Direction.Down,
                            (0, 1) => Direction.Right,
                            _ => throw new NotSupportedException()
                        };

                        if (!traversalPath.Any(p => p.y == y + yDiff && p.x == x + xDiff))
                        {
                            var switchedDirections = currentDirection != newDirection;
                            traversalPath.Add((y + yDiff, x + xDiff, newDirection, switchedDirections, switchedDirections ? 1001 : 1));
                            var totalPoints = traversalPath.Sum(CalculatePathPoints);
                            if (endPaths.Any(endPath => endPath.totalPoints < totalPoints))
                            {
                                return;
                            }

                            traversalPaths.Enqueue((traversalPath, totalPoints), totalPoints);
                        }
                    }
                    else if (map[y + yDiff][x + xDiff] == 'E')
                    {
                        var traversalPath = new List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>(currentTraversedPath.Item1);
                        var newDirection = (yDiff, xDiff) switch
                        {
                            (-1, 0) => Direction.Up,
                            (0, -1) => Direction.Left,
                            (1, 0) => Direction.Down,
                            (0, 1) => Direction.Right,
                            _ => throw new NotSupportedException()
                        };
                        var switchedDirections = currentDirection != newDirection;
                        traversalPath.Add((y + yDiff, x + xDiff, newDirection, switchedDirections, switchedDirections ? 1001 : 1));
                        var totalPoints = traversalPath.Sum(CalculatePathPoints);
                        endPaths.Add((traversalPath, totalPoints));
                    }
                }

                if (currentDirection != Direction.Down)
                    TraversePoint(-1, 0);
                if (currentDirection != Direction.Right)
                    TraversePoint(0, -1);
                if (currentDirection != Direction.Up)
                    TraversePoint(1, 0);
                if (currentDirection != Direction.Left)
                    TraversePoint(0, 1);

                Console.WriteLine($"CurrentLength: {currentTraversedPath.Item1.Count}, CurrentTotalPoints: {currentTraversedPath.totalPoints}, Paths: {traversalPaths.Count}{(endPaths.Count > 0 ? $", MinEndPoints: {endPaths.Min(endPath => endPath.totalPoints)}" : "")}");

                if (traversalPaths.Count == 0)
                {
                    break;
                }
            }
        }
    }
}
