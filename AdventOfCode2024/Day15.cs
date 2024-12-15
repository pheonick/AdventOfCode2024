using AoCHelper;

namespace AdventOfCode2024
{
    public class Day15 : BaseDay
    {
        public override ValueTask<string> Solve_1()
        {
            var file = File.ReadAllText(InputFilePath);
            var split = file.Split("\r\n\r\n");
            var map = split[0].Split("\r\n").Select(l => l.ToArray()).ToArray();
            var sequence = split[1].Where(c => c != '\r' && c != '\n').ToList();

            var (y, x) = FindStartingRobotPosition(map);

            foreach (var item in sequence)
            {
                (y, x) = item switch
                {
                    '^' => MoveRobotUp(y, x, map),
                    '<' => MoveRobotLeft(y, x, map),
                    '>' => MoveRobotRight(y, x, map),
                    'v' => MoveRobotDown(y, x, map),
                    _ => throw new NotSupportedException()
                };
            }

            var total = 0L;

            for (var i = 0; i < map.Length; i++)
            {
                for (var j = 0; j < map[i].Length; j++)
                {
                    if (map[i][j] == 'O')
                    {
                        total += i * 100 + j;
                    }
                }
            }

            return ValueTask.FromResult(total.ToString());
        }

        private static (int y, int x) MoveRobotUp(int y, int x, char[][] map)
        {
            if (map[y - 1][x] == '#')
            {
                return (y, x);
            }

            if (map[y - 1][x] == '.')
            {
                map[y][x] = '.';
                map[y - 1][x] = '@';
                return (y - 1, x);
            }

            if (map[y - 1][x] == 'O')
            {
                for (var i = y - 1; i >= 0; i--)
                {
                    if (map[i][x] == '#')
                    {
                        return (y, x);
                    }
                    else if (map[i][x] == '.')
                    {
                        map[i][x] = 'O';
                        for (var j = i + 1; j < y - 1; j++)
                        {
                            map[j][x] = 'O';
                        }
                        map[y - 1][x] = '@';
                        map[y][x] = '.';
                        return (y - 1, x);
                    }
                }
            }

            var pointsToMove = new List<(int y, int x)>();
            int cleanY;
            int cleanX;

            if (map[y - 1][x] == '[')
            {
                pointsToMove.Add((y - 1, x));
                pointsToMove.Add((y - 1, x + 1));
                cleanY = y - 1;
                cleanX = x + 1;
            }
            else /*if (map[y - 1][x] == ']')*/
            {
                pointsToMove.Add((y - 1, x - 1));
                pointsToMove.Add((y - 1, x));
                cleanY = y - 1;
                cleanX = x - 1;
            }

            for (var i = 0; i < pointsToMove.Count; i++)
            {
                var point = pointsToMove[i];
                if (map[point.y][point.x] == '[')
                {
                    if (map[point.y - 1][point.x] == '#')
                    {
                        return (y, x);
                    }
                    else if (map[point.y - 1][point.x] == '[')
                    {
                        pointsToMove.TryAdd((point.y - 1, point.x));
                    }
                    else if (map[point.y - 1][point.x] == ']')
                    {
                        pointsToMove.TryAdd((point.y - 1, point.x - 1));
                        pointsToMove.TryAdd((point.y - 1, point.x));
                    }
                    else
                    {
                        continue;
                    }
                }

                if (map[point.y][point.x] == ']')
                {
                    if (map[point.y - 1][point.x] == '#')
                    {
                        return (y, x);
                    }
                    else if (map[point.y - 1][point.x] == ']')
                    {
                        pointsToMove.TryAdd((point.y - 1, point.x));
                    }
                    else if (map[point.y - 1][point.x] == '[')
                    {
                        pointsToMove.TryAdd((point.y - 1, point.x));
                        pointsToMove.TryAdd((point.y - 1, point.x + 1));
                    }
                }
            }

            var reversedPointsToMove = pointsToMove.Reverse<(int, int)>().ToList();
            foreach (var (py, px) in reversedPointsToMove)
            {
                map[py - 1][px] = map[py][px];
                map[py][px] = '.';
            }
            map[y - 1][x] = '@';
            map[cleanY][cleanX] = '.';
            map[y][x] = '.';

            return (y - 1, x);
        }

        private static (int y, int x) MoveRobotDown(int y, int x, char[][] map)
        {
            if (map[y + 1][x] == '#')
            {
                return (y, x);
            }

            if (map[y + 1][x] == '.')
            {
                map[y][x] = '.';
                map[y + 1][x] = '@';
                return (y + 1, x);
            }

            if (map[y + 1][x] == 'O')
            {
                for (var i = y + 1; i < map.Length; i++)
                {
                    if (map[i][x] == '#')
                    {
                        return (y, x);
                    }
                    else if (map[i][x] == '.')
                    {
                        map[i][x] = 'O';
                        for (var j = i - 1; j < y + 1; j--)
                        {
                            map[j][x] = 'O';
                        }
                        map[y + 1][x] = '@';
                        map[y][x] = '.';
                        return (y + 1, x);
                    }
                }
            }

            var pointsToMove = new List<(int y, int x)>();
            int cleanY;
            int cleanX;

            if (map[y + 1][x] == '[')
            {
                pointsToMove.Add((y + 1, x));
                pointsToMove.Add((y + 1, x + 1));
                cleanY = y + 1;
                cleanX = x + 1;
            }
            else /*if (map[y + 1][x] == ']')*/
            {
                pointsToMove.Add((y + 1, x - 1));
                pointsToMove.Add((y + 1, x));
                cleanY = y + 1;
                cleanX = x - 1;
            }

            for (var i = 0; i < pointsToMove.Count; i++)
            {
                var point = pointsToMove[i];
                if (map[point.y][point.x] == '[')
                {
                    if (map[point.y + 1][point.x] == '#')
                    {
                        return (y, x);
                    }
                    else if (map[point.y + 1][point.x] == '[')
                    {
                        pointsToMove.TryAdd((point.y + 1, point.x));
                    }
                    else if (map[point.y + 1][point.x] == ']')
                    {
                        pointsToMove.TryAdd((point.y + 1, point.x - 1));
                        pointsToMove.TryAdd((point.y + 1, point.x));
                    }
                    else
                    {
                        continue;
                    }
                }

                if (map[point.y][point.x] == ']')
                {
                    if (map[point.y + 1][point.x] == '#')
                    {
                        return (y, x);
                    }
                    else if (map[point.y + 1][point.x] == ']')
                    {
                        pointsToMove.TryAdd((point.y + 1, point.x));
                    }
                    else if (map[point.y + 1][point.x] == '[')
                    {
                        pointsToMove.TryAdd((point.y + 1, point.x));
                        pointsToMove.TryAdd((point.y + 1, point.x + 1));
                    }
                }
            }

            var reversedPointsToMove = pointsToMove.Reverse<(int, int)>().ToList();
            foreach (var (py, px) in reversedPointsToMove)
            {
                map[py + 1][px] = map[py][px];
                map[py][px] = '.';
            }
            map[y + 1][x] = '@';
            map[cleanY][cleanX] = '.';
            map[y][x] = '.';

            return (y + 1, x);

            throw new Exception("Didn't exit properly");
        }

        private static (int y, int x) MoveRobotLeft(int y, int x, char[][] map)
        {
            if (map[y][x - 1] == '#')
            {
                return (y, x);
            }

            if (map[y][x - 1] == '.')
            {
                map[y][x] = '.';
                map[y][x - 1] = '@';
                return (y, x - 1);
            }

            if (map[y][x - 1] == 'O')
            {
                for (var i = x - 1; i >= 0; i--)
                {
                    if (map[y][i] == '#')
                    {
                        return (y, x);
                    }
                    else if (map[y][i] == '.')
                    {
                        map[y][i] = 'O';
                        for (var j = i + 1; j < x - 1; j++)
                        {
                            map[y][j] = 'O';
                        }
                        map[y][x - 1] = '@';
                        map[y][x] = '.';
                        return (y, x - 1);
                    }
                }
            }

            if (map[y][x - 1] == ']')
            {
                var open = true;
                for (var i = x - 1; i >= 0; i--)
                {
                    if (map[y][i] == '#')
                    {
                        return (y, x);
                    }
                    else if (map[y][i] == '.')
                    {
                        map[y][i] = open ? '[' : ']';
                        open = !open;
                        for (var j = i + 1; j < x - 1; j++)
                        {
                            map[y][j] = open ? '[' : ']';
                            open = !open;
                        }
                        map[y][x - 1] = '@';
                        map[y][x] = '.';
                        return (y, x - 1);
                    }
                }
            }

            throw new Exception("Didn't exit properly");
        }

        private static (int y, int x) MoveRobotRight(int y, int x, char[][] map)
        {
            if (map[y][x + 1] == '#')
            {
                return (y, x);
            }

            if (map[y][x + 1] == '.')
            {
                map[y][x] = '.';
                map[y][x + 1] = '@';
                return (y, x + 1);
            }

            if (map[y][x + 1] == 'O')
            {
                for (var i = x + 1; i < map[0].Length; i++)
                {
                    if (map[y][i] == '#')
                    {
                        return (y, x);
                    }
                    else if (map[y][i] == '.')
                    {
                        map[y][i] = 'O';
                        for (var j = i - 1; j > x + 1; j--)
                        {
                            map[y][j] = 'O';
                        }
                        map[y][x + 1] = '@';
                        map[y][x] = '.';
                        return (y, x + 1);
                    }
                }
            }

            if (map[y][x + 1] == '[')
            {
                var open = false;
                for (var i = x + 1; i < map[0].Length; i++)
                {
                    if (map[y][i] == '#')
                    {
                        return (y, x);
                    }
                    else if (map[y][i] == '.')
                    {
                        map[y][i] = open ? '[' : ']';
                        open = !open;
                        for (var j = i - 1; j > x + 1; j--)
                        {
                            map[y][j] = open ? '[' : ']';
                            open = !open;
                        }
                        map[y][x + 1] = '@';
                        map[y][x] = '.';
                        return (y, x + 1);
                    }
                }
            }

            throw new Exception("Didn't exit properly");
        }

        private static (int y, int x) FindStartingRobotPosition(char[][] map)
        {
            for (int i = 0; i < map.Length; i++)
            {
                for (int j = 0; j < map[i].Length; j++)
                {
                    if (map[i][j] == '@')
                    {
                        return (i, j);
                    }
                }
            }

            throw new Exception("@ not found in map");
        }

        public override ValueTask<string> Solve_2()
        {
            var file = File.ReadAllText(InputFilePath);
            var split = file.Split("\r\n\r\n");
            var map = split[0].Split("\r\n").Select(l => l.SelectMany(c => c == '.' ? ".." : c == 'O' ? "[]" : c == '#' ? "##" : c == '@' ? "@." : string.Empty).ToArray()).ToArray();
            var sequence = split[1].Where(c => c != '\r' && c != '\n').ToList();

            var (y, x) = FindStartingRobotPosition(map);

            foreach (var item in sequence)
            {
                (y, x) = item switch
                {
                    '^' => MoveRobotUp(y, x, map),
                    '<' => MoveRobotLeft(y, x, map),
                    '>' => MoveRobotRight(y, x, map),
                    'v' => MoveRobotDown(y, x, map),
                    _ => throw new NotSupportedException()
                };
            }

            var total = 0L;

            for (var i = 0; i < map.Length; i++)
            {
                for (var j = 0; j < map[i].Length; j++)
                {
                    if (map[i][j] == '[')
                    {
                        total += i * 100 + j;
                    }
                }
            }

            return ValueTask.FromResult(total.ToString());
        }
    }
}
