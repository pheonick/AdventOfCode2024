using AoCHelper;

namespace AdventOfCode2024
{
    public class Day16 : BaseDay
    {
        public override ValueTask<string> Solve_1()
        {
            var map = File.ReadAllLines(InputFilePath).Select(l => l.ToArray()).ToArray();

            var start = FindStartingPoint(map);

            var traversalPaths = new List<(List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>, int totalPoints)> { ([start], 0) };
            var turnPaths = new List<(List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>, int totalPoints)>();
            var endPaths = new List<(List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>, int totalPoints)>();

            for (int i = 0; i < traversalPaths.Count; i++)
            {
                var currentTraversedPoint = traversalPaths[i];
                var (y, x, currentDirection, switchDirections, point) = traversalPaths[i].Item1.Last();

                void TraversePoint(int yDiff, int xDiff)
                {
                    if (map[y + yDiff][x + xDiff] == '.')
                    {
                        var traversalPath = new List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>(traversalPaths[i].Item1);
                        var newDirection = (yDiff, xDiff) switch
                        {
                            (-1, 0) => Direction.Up,
                            (0, -1) => Direction.Left,
                            (1, 0) => Direction.Down,
                            (0, 1) => Direction.Right,
                            _ => throw new NotSupportedException()
                        };

                        if (!traversalPath.Any(p => p.y == y+yDiff && p.x == x+xDiff))
                        {
                            var switchedDirections = currentDirection != newDirection;
                            traversalPath.Add((y + yDiff, x + xDiff, newDirection, switchedDirections, switchedDirections ? 1001 : 1));
                            var totalPoints = traversalPath.Sum(CalculatePathPoints);
                            if (endPaths.Any(endPath => endPath.totalPoints < totalPoints))
                            {
                                return;
                            }
                            if (!switchDirections)
                            {
                                traversalPaths.Add((traversalPath, totalPoints));
                            }
                            else
                            {
                                turnPaths.Add((traversalPath, totalPoints));
                            }
                        }
                    }
                    else if (map[y + yDiff][x + xDiff] == 'E')
                    {
                        var traversalPath = new List<(int y, int x, Direction currentDirection, bool switchedDirections, int points)>(traversalPaths[i].Item1);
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

                if (i == traversalPaths.Count - 1)
                {
                    if (turnPaths.Count > 0)
                    {
                        traversalPaths.Add(turnPaths.Last());
                        turnPaths.RemoveAt(turnPaths.Count - 1);
                    }
                }

                traversalPaths.RemoveAt(i);
                i--;
                Console.WriteLine($"CurrentLength: {currentTraversedPoint.Item1.Count}, CurrentTotalPoints: {currentTraversedPoint.totalPoints}, DirectPaths: {traversalPaths.Count}, TurnPaths: {turnPaths.Count}{(endPaths.Count > 0 ? $", MinEndPoints: {endPaths.Min(endPath => endPath.totalPoints)}" : "")}");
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
            throw new NotImplementedException();
        }
    }
}
