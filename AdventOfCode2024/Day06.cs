using AoCHelper;

namespace AdventOfCode2024
{
    public class Day06 : BaseDay
    {
        public override ValueTask<string> Solve_1()
        {
            var map = File.ReadAllLines(InputFilePath).Select(l => l.ToArray()).ToArray();

            var xCount = 0;

            var yLength = map[0].Length;
            var xLength = map.Length;
            var (positionY, positionX) = FindCurrentPosition(map);
            var currentDirection = Direction.Up;

            var exitReached = false;

            while (!exitReached)
            {
                var (incrementY, incrementX) = currentDirection switch
                {
                    Direction.Up => (-1, 0),
                    Direction.Right => (0, 1),
                    Direction.Down => (1, 0),
                    Direction.Left => (0, -1),
                    _ => throw new NotSupportedException($"{currentDirection} is not supported")
                };

                var wallReached = false;

                while (!wallReached)
                {
                    if (map[positionY][positionX] != 'X')
                    {
                        map[positionY][positionX] = 'X';
                        xCount++;
                    }

                    exitReached = currentDirection switch
                    {
                        Direction.Up => positionY - 1 < 0,
                        Direction.Right => positionX + 1 >= xLength,
                        Direction.Down => positionY + 1 >= yLength,
                        Direction.Left => positionX - 1 < 0,
                        _ => throw new NotImplementedException()
                    };
                    
                    if (exitReached)
                    {
                        break;
                    }

                    var (newPositionY, newPositionX) = (positionY + incrementY, positionX + incrementX);

                    if (map[newPositionY][newPositionX] == '#')
                    {
                        wallReached = true;
                        currentDirection = (Direction)(((int)currentDirection + 1) % 4);
                    }
                    else
                    {
                        (positionY, positionX) = (newPositionY, newPositionX);
                    }
                }
            }

            return ValueTask.FromResult(xCount.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var map = File.ReadAllLines(InputFilePath).Select(l => l.ToArray()).ToArray();

            var oCount = 0;

            var yLength = map[0].Length;
            var xLength = map.Length;
            var (positionY, positionX) = FindCurrentPosition(map);
            var currentDirection = Direction.Up;

            var visitedChars = new List<char> { '-', '|', '+' };
            var yDirections = new List<Direction> { Direction.Up, Direction.Down };
            var xDirections = new List<Direction> { Direction.Right, Direction.Left };

            var exitReached = false;

            while (!exitReached)
            {
                var (incrementY, incrementX) = GetIncrements(currentDirection);

                var wallReached = false;

                while (!wallReached)
                {
                    if (map[positionY][positionX] == '-' && yDirections.Contains(currentDirection)
                        || map[positionY][positionX] == '|' && xDirections.Contains(currentDirection))
                    {
                        map[positionY][positionX] = '+';
                    }
                    else if (map[positionY][positionX] == '+')
                    {
                        // do nothing
                    }
                    else
                    {
                        map[positionY][positionX] = xDirections.Contains(currentDirection) ? '-' : '|';
                    }
                    exitReached = IsNextStepExit(yLength, xLength, positionY, positionX, currentDirection);

                    if (exitReached)
                    {
                        break;
                    }

                    var (newPositionY, newPositionX) = (positionY + incrementY, positionX + incrementX);

                    if (map[newPositionY][newPositionX] == '#')
                    {
                        wallReached = true;
                        currentDirection = RotateDirection(currentDirection);
                        map[positionY][positionX] = '+';
                    }
                    else if (map[newPositionY][newPositionX] == '.')
                    {
                        var temporaryDirection = RotateDirection(currentDirection);

                        var temporaryVisitedPreWalls = new List<(int, int, Direction)>
                        {
                            (positionY, positionX, currentDirection)
                        };
                        var loopSpotted = false;

                        var temporaryY = positionY;
                        var temporaryX = positionX;

                        var temporaryExitReached = false;

                        while (!temporaryExitReached)
                        {
                            var (temporaryIncrementY, temporaryIncrementX) = GetIncrements(temporaryDirection);

                            var temporaryWallReached = false;

                            while (!temporaryWallReached)
                            {
                                temporaryExitReached = IsNextStepExit(yLength, xLength, temporaryY, temporaryX, temporaryDirection);
                                if (temporaryExitReached)
                                {
                                    break;
                                }

                                var (newTemporaryY, newTemporaryX) = (temporaryY + temporaryIncrementY, temporaryX + temporaryIncrementX);

                                if (map[newTemporaryY][newTemporaryX] == '#' || (newTemporaryY, newTemporaryX) == (newPositionY, newPositionX))
                                {
                                    if (temporaryVisitedPreWalls.Contains((temporaryY, temporaryX, temporaryDirection)))
                                    {
                                        oCount++;
                                        loopSpotted = true;
                                        break;
                                    }
                                    temporaryVisitedPreWalls.Add((temporaryY, temporaryX, temporaryDirection));
                                    temporaryWallReached = true;
                                    temporaryDirection = RotateDirection(temporaryDirection);
                                }

                                if (!temporaryWallReached)
                                {
                                    (temporaryY, temporaryX) = (newTemporaryY, newTemporaryX);
                                }
                            }
                            if (loopSpotted)
                            {
                                break;
                            }
                        }
                    }

                    if (!wallReached)
                    {
                        (positionY, positionX) = (newPositionY, newPositionX);
                    }
                }
            }

            return ValueTask.FromResult(oCount.ToString());
        }

        private static bool IsNextStepExit(int yLength, int xLength, int positionY, int positionX, Direction currentDirection)
        {
            return currentDirection switch
            {
                Direction.Up => positionY - 1 < 0,
                Direction.Right => positionX + 1 >= xLength,
                Direction.Down => positionY + 1 >= yLength,
                Direction.Left => positionX - 1 < 0,
                _ => throw new NotImplementedException()
            };
        }

        private static Direction RotateDirection(Direction currentDirection) => (Direction)(((int)currentDirection + 1) % 4);

        private static (int, int) GetIncrements(Direction currentDirection) => currentDirection switch
        {
            Direction.Up => (-1, 0),
            Direction.Right => (0, 1),
            Direction.Down => (1, 0),
            Direction.Left => (0, -1),
            _ => throw new NotSupportedException($"{currentDirection} is not supported")
        };

        private static (int, int) FindCurrentPosition(char[][] map)
        {
            for (var i = 0; i < map.Length; i++)
            {
                for (var j = 0; j < map[i].Length; j++)
                {
                    if (map[i][j] == '^')
                    {
                        return (i, j);
                    }
                }
            }

            throw new NotSupportedException("^ not found.");
        }

        private enum Direction
        {
            Up,
            Right,
            Down,
            Left,
        }
    }
}
