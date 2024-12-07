using AoCHelper;

namespace AdventOfCode2024
{
    public class Day04 : BaseDay
    {
        private readonly char[][] chars;

        public Day04()
        {
            var lines = File.ReadAllLines(InputFilePath);
            chars = lines.Select(l => l.ToArray()).ToArray();
        }

        public override ValueTask<string> Solve_1()
        {
            var totalXmas = 0;

            var mas = new char[] { 'M', 'A', 'S' };

            for (var i = 0; i < chars.Length; i++)
            {
                for (var j = 0; j < chars[i].Length; j++)
                {
                    if (chars[i][j] == 'X')
                    {
                        var isForwardEnough = j + 3 < chars[i].Length;
                        var isBackwardEnough = j - 3 >= 0;
                        var isUpEnough = i - 3 >= 0;
                        var isDownEnough = i + 3 < chars.Length;

                        // forward
                        if (isForwardEnough && (new char[] { chars[i][j + 1], chars[i][j + 2], chars[i][j + 3] }).SequenceEqual(mas))
                        {
                            totalXmas += 1;
                        }
                        // backward
                        if (isBackwardEnough && (new char[] { chars[i][j - 1], chars[i][j - 2], chars[i][j - 3] }).SequenceEqual(mas))
                        {
                            totalXmas += 1;
                        }
                        // up
                        if (isUpEnough && (new char[] { chars[i - 1][j], chars[i - 2][j], chars[i - 3][j] }).SequenceEqual(mas))
                        {
                            totalXmas += 1;
                        }
                        // down
                        if (isDownEnough && (new char[] { chars[i + 1][j], chars[i + 2][j], chars[i + 3][j] }).SequenceEqual(mas))
                        {
                            totalXmas += 1;
                        }
                        // diag bottom right
                        if (isDownEnough && isForwardEnough && new char[] { chars[i + 1][j + 1], chars[i + 2][j + 2], chars[i + 3][j + 3] }.SequenceEqual(mas))
                        {
                            totalXmas += 1;
                        }
                        // diag bottom left
                        if (isDownEnough && isBackwardEnough && new char[] { chars[i + 1][j - 1], chars[i + 2][j - 2], chars[i + 3][j - 3] }.SequenceEqual(mas))
                        {
                            totalXmas += 1;
                        }
                        // diag top right
                        if (isUpEnough && isForwardEnough && new char[] { chars[i - 1][j + 1], chars[i - 2][j + 2], chars[i - 3][j + 3] }.SequenceEqual(mas))
                        {
                            totalXmas += 1;
                        }
                        // diag top left
                        if (isUpEnough && isBackwardEnough && new char[] { chars[i - 1][j - 1], chars[i - 2][j - 2], chars[i - 3][j - 3] }.SequenceEqual(mas))
                        {
                            totalXmas += 1;
                        }
                    }
                }
            }

            return ValueTask.FromResult(totalXmas.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var totalXmas = 0;

            for (var i = 0; i < chars.Length; i++)
            {
                for (var j = 0; j < chars[i].Length; j++)
                {
                    if (chars[i][j] == 'A')
                    {
                        var isForwardEnough = j + 1 < chars[i].Length;
                        var isBackwardEnough = j - 1 >= 0;
                        var isUpEnough = i - 1 >= 0;
                        var isDownEnough = i + 1 < chars.Length;

                        var enoughInAllDirections = isForwardEnough && isBackwardEnough && isUpEnough && isDownEnough;

                        if (enoughInAllDirections)
                        {
                            var topLeftChar = chars[i - 1][j - 1];
                            var topRightChar = chars[i - 1][j + 1];
                            var bottomLeftChar = chars[i + 1][j - 1];
                            var bottomRightChar = chars[i + 1][j + 1];

                            // forward
                            if (topLeftChar == 'M' && topRightChar == 'S' && bottomLeftChar == 'M' && bottomRightChar == 'S')
                            {
                                totalXmas += 1;
                            }
                            // backward
                            if (topLeftChar == 'S' && topRightChar == 'M' && bottomLeftChar == 'S' && bottomRightChar == 'M')
                            {
                                totalXmas += 1;
                            }
                            // up
                            if (topLeftChar == 'S' && topRightChar == 'S' && bottomLeftChar == 'M' && bottomRightChar == 'M')
                            {
                                totalXmas += 1;
                            }
                            // down
                            if (topLeftChar == 'M' && topRightChar == 'M' && bottomLeftChar == 'S' && bottomRightChar == 'S')
                            {
                                totalXmas += 1;
                            }
                        }
                    }
                }
            }

            return ValueTask.FromResult(totalXmas.ToString());
        }
    }
}
