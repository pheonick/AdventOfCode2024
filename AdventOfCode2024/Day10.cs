using AoCHelper;

namespace AdventOfCode2024
{
    public class Day10 : BaseDay
    {
        private readonly int[][] map;

        public Day10()
        {
            map = File.ReadAllLines(InputFilePath).Select(l => l.Select(c => c.ToString()).Select(int.Parse).ToArray()).ToArray();
        }

        public override ValueTask<string> Solve_1()
        {
            return WalkTrailheads(true);
        }

        public override ValueTask<string> Solve_2()
        {
            return WalkTrailheads(false);
        }

        private ValueTask<string> WalkTrailheads(bool checkScoredElements)
        {
            var trailheadTotalScore = 0L;

            for (var y = 0; y < map.Length; y++)
            {
                var line = map[y];

                for (var x = 0; x < line.Length; x++)
                {
                    var character = line[x];

                    if (character == 0)
                    {
                        trailheadTotalScore += WalkTrailhead(y, x, map, checkScoredElements);
                    }
                }
            }

            return ValueTask.FromResult(trailheadTotalScore.ToString());
        }

        private static int WalkTrailhead(int y, int x, int[][] map, bool checkScoredElements)
        {
            var score = 0;

            var scoreElements = new List<(int y, int x)>();

            var rightBound = map[0].Length;
            var bottomBound = map.Length;

            var walkPoints = new List<(int y, int x)> { (y, x) };

            for (var i = 0; i < walkPoints.Count; i++)
            {
                var (walkY, walkX) = walkPoints[i];

                if (map[walkY][walkX] == 9)
                {
                    if (!checkScoredElements || !scoreElements.Contains((walkY, walkX)))
                    {
                        score++;
                        scoreElements.Add((walkY, walkX));
                    }
                }
                else
                {
                    var (topWalkY, topWalkX) = (walkY - 1, walkX);
                    if (topWalkY >= 0 && map[topWalkY][topWalkX] == map[walkY][walkX] + 1)
                    {
                        walkPoints.Add((topWalkY, topWalkX));
                    }

                    var (leftWalkY, leftWalkX) = (walkY, walkX - 1);
                    if (leftWalkX >= 0 && map[leftWalkY][leftWalkX] == map[walkY][walkX] + 1)
                    {
                        walkPoints.Add((leftWalkY, leftWalkX));
                    }

                    var (rightWalkY, rightWalkX) = (walkY, walkX + 1);
                    if (rightWalkX < rightBound && map[rightWalkY][rightWalkX] == map[walkY][walkX] + 1)
                    {
                        walkPoints.Add((rightWalkY, rightWalkX));
                    }

                    var (bottomWalkY, bottomWalkX) = (walkY + 1, walkX);
                    if (bottomWalkY < bottomBound && map[bottomWalkY][bottomWalkX] == map[walkY][walkX] + 1)
                    {
                        walkPoints.Add((bottomWalkY, bottomWalkX));
                    }
                }
            }

            return score;
        }
    }
}
