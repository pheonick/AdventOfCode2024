using AoCHelper;

namespace AdventOfCode2024
{
    public class Day21 : BaseDay
    {
        private readonly char[,] numericKeypad;
        private readonly char[,] directionalKeypad;

        private readonly Dictionary<char, (int x, int y)> numDict = new()
        {
            { '7', (0, 0) },
            { '8', (1, 0) },
            { '9', (2, 0) },
            { '4', (0, 1) },
            { '5', (1, 1) },
            { '6', (2, 1) },
            { '1', (0, 2) },
            { '2', (1, 2) },
            { '3', (2, 2) },
            { '0', (1, 3) },
            { 'A', (2, 3) },
        };

        private readonly Dictionary<char, (int x, int y)> dirDict = new()
        {
            { '^', (1, 0) },
            { 'A', (2, 0) },
            { '<', (0, 1) },
            { 'v', (1, 1) },
            { '>', (2, 1) },
        };

        public Day21()
        {
            numericKeypad = new char[3, 4];
            numericKeypad[0, 0] = '7';
            numericKeypad[1, 0] = '8';
            numericKeypad[2, 0] = '9';
            numericKeypad[0, 1] = '4';
            numericKeypad[1, 1] = '5';
            numericKeypad[2, 1] = '6';
            numericKeypad[0, 2] = '1';
            numericKeypad[1, 2] = '2';
            numericKeypad[2, 2] = '3';
            numericKeypad[0, 3] = '#';
            numericKeypad[1, 3] = '0';
            numericKeypad[2, 3] = 'A';

            directionalKeypad = new char[3, 2];
            directionalKeypad[0, 0] = '#';
            directionalKeypad[1, 0] = '^';
            directionalKeypad[2, 0] = 'A';
            directionalKeypad[0, 1] = '<';
            directionalKeypad[1, 1] = 'v';
            directionalKeypad[2, 1] = '>';
        }

        public override ValueTask<string> Solve_1()
        {
            var numericKeypadPaths = FindAllPaths(numericKeypad);
            var directionalKeypathPaths = FindAllPaths(directionalKeypad);

            var codes = File.ReadAllLines(InputFilePath);

            var total = 0L;

            foreach (var code in codes)
            {
                var numPaths = GetNumericPaths(numericKeypadPaths, code);
                var dirPaths = GetDirectionalPaths(directionalKeypathPaths, numPaths);

                for (int i = 0; i < 1; i++)
                {
                    dirPaths = GetDirectionalPaths(directionalKeypathPaths, dirPaths);
                }

                var codeInt = int.Parse(code[..(code.Length - 1)]);
                total += dirPaths.Count * codeInt;
            }

            return ValueTask.FromResult(total.ToString());
        }

        private List<char> GetDirectionalPaths(Dictionary<((int sx, int sy), (int ex, int ey)), List<(int x, int y, char c)>> directionalKeypathPaths, List<char> paths)
        {
            var dirPathCombinations = new List<List<char>>();

            var currentDirPoint = dirDict['A'];

            foreach (var c in paths)
            {
                var newDirPoint = dirDict[c];
                dirPathCombinations.Add(directionalKeypathPaths[(currentDirPoint, newDirPoint)].Select(p => p.c).ToList());
                currentDirPoint = newDirPoint;
            }

            var dirPaths = CombinePaths(dirPathCombinations);
            return dirPaths;
        }

        private List<char> GetNumericPaths(Dictionary<((int sx, int sy), (int ex, int ey)), List<(int x, int y, char c)>> numericKeypadPaths, string code)
        {
            var numPathCombinations = new List<List<char>>();

            var currentNumPoint = numDict['A'];

            foreach (var c in code)
            {
                var newPoint = numDict[c];
                numPathCombinations.Add(numericKeypadPaths[(currentNumPoint, newPoint)].Select(p => p.c).ToList());
                currentNumPoint = newPoint;
            }

            var numPaths = CombinePaths(numPathCombinations);
            return numPaths;
        }

        private static List<char> CombinePaths(List<List<char>> pathCombinations)
        {
            return CombinePathRecursive(pathCombinations, 1, pathCombinations[0]);
        }

        private static List<char> CombinePathRecursive(List<List<char>> parts, int index, List<char> currentPart)
        {
            var combinedPath = new List<char>();

            if (index == parts.Count)
            {
                combinedPath.AddRange(currentPart);
                return combinedPath;
            }

            var nextPart = parts[index];

            var newParts = new List<char>(currentPart);
            newParts.AddRange(nextPart);
            combinedPath.AddRange(CombinePathRecursive(parts, index + 1, newParts));

            return combinedPath;
        }

        private static Dictionary<((int sx, int sy), (int ex, int ey)), List<(int x, int y, char c)>> FindAllPaths(char[,] map)
        {
            var (traversiblePoints, finishPoint) = FindTraversiblePoints(map);

            var paths = new Dictionary<((int sx, int sy), (int ex, int ey)), List<(int x, int y, char c)>>();

            for (var i = 0; i < traversiblePoints.Count; i++)
            {
                for (var j = 0; j < traversiblePoints.Count; j++)
                {
                    var startPoint = traversiblePoints[i];
                    var endPoint = traversiblePoints[j];

                    paths.Add((startPoint, endPoint), FindAllPaths(map, startPoint, endPoint, finishPoint));
                }
            }

            return paths;
        }

        private static (List<(int x, int y)>, (int x, int y, char c)) FindTraversiblePoints(char[,] map)
        {
            var width = map.GetLength(0);
            var height = map.GetLength(1);

            var traversiblePoints = new List<(int x, int y)>();
            var endPoint = (-1, -1, 'A');
            for (var x = 0; x < width; x++)
            {
                for (var y = 0; y < height; y++)
                {
                    if (map[x, y] != '#')
                    {
                        traversiblePoints.Add((x, y));
                    }

                    if (map[x, y] == 'A')
                    {
                        endPoint = (x, y, 'A');
                    }
                }
            }

            return (traversiblePoints, endPoint);
        }

        private static List<(int, int, char)> FindAllPaths(char[,] map, (int x, int y) start, (int x, int y) end, (int x, int y, char c) finishPoint)
        {
            var paths = new List<List<(int, int, char)>>();

            var width = map.GetLength(0);
            var height = map.GetLength(1);

            var directions = new List<(int dx, int dy, char c)> { (-1, 0, '<'), (0, -1, '^'), (1, 0, '>'), (0, 1, 'v') };

            var queue = new Queue<(int x, int y, List<(int, int, char)> path, HashSet<(int, int)> visited)>();

            queue.Enqueue((start.x, start.y, new List<(int, int, char)>(), new HashSet<(int, int)> { start }));

            while (queue.Count > 0)
            {
                var (currentX, currentY, path, visited) = queue.Dequeue();

                if ((currentX, currentY) == end)
                {
                    path.Add(finishPoint);
                    paths.Add(path);
                    continue;
                }

                foreach (var (dx, dy, c) in directions)
                {
                    var newX = currentX + dx;
                    var newY = currentY + dy;

                    if (newX >= 0 && newX < width && newY >= 0 && newY < height &&
                        map[newX, newY] != '#' && !visited.Contains((newX, newY)))
                    {
                        var newPath = new List<(int, int, char)>(path) { (newX, newY, c) };
                        var newVisited = new HashSet<(int, int)>(visited) { (newX, newY) };
                        queue.Enqueue((newX, newY, newPath, newVisited));
                    }
                }
            }

            var allShortestPaths = paths.GroupBy(p => p.Count).OrderBy(g => g.Key).First().ToList();

            var theShortestPath = allShortestPaths.Count < 2
                ? allShortestPaths[0]
                : FindShortestPath(allShortestPaths);

            return theShortestPath;
        }

        private static List<(int x, int y, char c)> FindShortestPath(List<List<(int x, int y, char c)>> allShortestPaths)
        {
            var pointedPaths = new List<(List<(int, int, char)>, int)>();

            foreach (var path in allShortestPaths)
            {
                var points = 0;

                for (var i = 1; i < path.Count; i++)
                {
                    var prevC = path[i - 1].c;
                    var c = path[i].c;

                    if (prevC == c)
                    {
                        points += 0;
                    }
                    else if (c == '<')
                    {
                        points += 6;
                    }
                    else if (c == 'v')
                    {
                        points += 4;
                    }
                    else if (c == '^')
                    {
                        points += 2;
                    }
                    else if (c == '>')
                    {
                        points += 2;
                    }
                }

                pointedPaths.Add((path, points));
            }

            return pointedPaths.OrderBy(p => p.Item2).First().Item1;
        }

        public override ValueTask<string> Solve_2()
        {
            var numericKeypadPaths = FindAllPaths(numericKeypad);
            var directionalKeypathPaths = FindAllPaths(directionalKeypad);

            var codes = File.ReadAllLines(InputFilePath);

            var total = 0L;

            foreach (var code in codes)
            {
                var numPaths = GetNumericPaths(numericKeypadPaths, code);
                var dirPaths = GetDirectionalPaths(directionalKeypathPaths, numPaths);

                for (int i = 0; i < 24; i++)
                {
                    dirPaths = GetDirectionalPaths(directionalKeypathPaths, dirPaths);
                }

                var codeInt = int.Parse(code[..(code.Length - 1)]);
                total += dirPaths.Count * codeInt;
            }

            return ValueTask.FromResult(total.ToString());
        }
    }
}
