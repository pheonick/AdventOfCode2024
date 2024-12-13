using AoCHelper;

namespace AdventOfCode2024
{
    public class Day12 : BaseDay
    {
        public override ValueTask<string> Solve_1()
        {
            var map = File.ReadAllLines(InputFilePath).Select(l => l.ToArray()).ToArray();
            var traversedItems = new List<(int y, int x)>();

            var totalFencePrice = 0L;

            for (int i = 0; i < map.Length; i++)
            {
                var line = map[i];

                for (int j = 0; j < line.Length; j++)
                {
                    var regionItem = line[j];

                    if (!traversedItems.Contains((i, j)))
                    {
                        var (itemCount, fenceCount, _) = TraverseRegion(map, regionItem, (i, j), traversedItems);
                        totalFencePrice += itemCount * fenceCount;
                    }
                }
            }

            return ValueTask.FromResult(totalFencePrice.ToString());
        }

        private (int itemCount, int fenceCount, int sideCount) TraverseRegion(char[][] map, char regionItem, (int y, int x) currentPosition, List<(int y, int x)> traversedItems)
        {
            var lineLength = map[0].Length;

            var fenceCount = 0;

            var traversalPoints = new List<(int y, int x)> { currentPosition };

            for (int i = 0; i < traversalPoints.Count; i++)
            {
                var (y, x) = traversalPoints[i];

                void TraversePoint(int yDiff, int xDiff, Func<bool> traversalCheck)
                {
                    if (traversalCheck() && map[y + yDiff][x + xDiff] == regionItem)
                    {
                        if (!traversalPoints.Contains((y + yDiff, x + xDiff)))
                        {
                            traversalPoints.Add((y + yDiff, x + xDiff));
                        }
                    }
                    else
                    {
                        fenceCount++;
                    }
                }

                TraversePoint(-1, 0, () => y - 1 >= 0);
                TraversePoint(0, -1, () => x - 1 >= 0);
                TraversePoint(1, 0, () => y + 1 < lineLength);
                TraversePoint(0, 1, () => x + 1 < map.Length);

                traversedItems.Add((y, x));
            }

            var sideCount = 0;

            var top = traversalPoints.Min(p => p.y);
            var bottom = traversalPoints.Max(p => p.y);
            var left = traversalPoints.Min(p => p.x);
            var right = traversalPoints.Max(p => p.x);

            for (var i = top; i <= bottom; i++)
            {
                var topSideCounting = false;
                var bottomSideCounting = false;
                for (var j = left; j <= right; j++)
                {
                    if (map[i][j] == regionItem)
                    {
                        if (i - 1 < 0 || (map[i - 1][j] != regionItem && traversalPoints.Contains((i, j))))
                        {
                            if (!topSideCounting)
                            {
                                topSideCounting = true;
                                sideCount++;
                            }
                        }
                        else
                        {
                            topSideCounting = false;
                        }

                        if (i + 1 == lineLength || (map[i + 1][j] != regionItem && traversalPoints.Contains((i, j))))
                        {
                            if (!bottomSideCounting)
                            {
                                bottomSideCounting = true;
                                sideCount++;
                            }
                        }
                        else
                        {
                            bottomSideCounting = false;
                        }
                    }
                    else
                    {
                        topSideCounting = false;
                        bottomSideCounting = false;
                    }
                }
            }

            for (var j = left; j <= right; j++)
            {
                var leftSideCounting = false;
                var rightSideCounting = false;
                for (var i = top; i <= bottom; i++)
                {
                    if (map[i][j] == regionItem)
                    {
                        if (j - 1 < 0 || (map[i][j - 1] != regionItem && traversalPoints.Contains((i, j))))
                        {
                            if (!leftSideCounting)
                            {
                                leftSideCounting = true;
                                sideCount++;
                            }
                        }
                        else
                        {
                            leftSideCounting = false;
                        }

                        if (j + 1 == map.Length || (map[i][j + 1] != regionItem && traversalPoints.Contains((i, j))))
                        {
                            if (!rightSideCounting)
                            {
                                rightSideCounting = true;
                                sideCount++;
                            }
                        }
                        else
                        {
                            rightSideCounting = false;
                        }
                    }
                    else
                    {
                        leftSideCounting = false;
                        rightSideCounting = false;
                    }
                }
            }

            return (traversalPoints.Count, fenceCount, sideCount);
        }

        public override ValueTask<string> Solve_2()
        {
            var map = File.ReadAllLines(InputFilePath).Select(l => l.ToArray()).ToArray();
            var traversedItems = new List<(int y, int x)>();

            var totalFencePrice = 0L;

            for (int i = 0; i < map.Length; i++)
            {
                var line = map[i];

                for (int j = 0; j < line.Length; j++)
                {
                    var regionItem = line[j];

                    if (!traversedItems.Contains((i, j)))
                    {
                        var (itemCount, _, sideCount) = TraverseRegion(map, regionItem, (i, j), traversedItems);
                        totalFencePrice += itemCount * sideCount;
                    }
                }
            }

            return ValueTask.FromResult(totalFencePrice.ToString());
        }
    }
}
