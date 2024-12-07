using AoCHelper;
using System.Text.RegularExpressions;

namespace AdventOfCode2024
{
    public partial class Day03 : BaseDay
    {
        public async override ValueTask<string> Solve_1()
        {
            var text = await File.ReadAllTextAsync(InputFilePath);

            var mulTotal = 0;

            var muls = MulRegex().Matches(text);

            foreach (Match mul in muls)
            {
                var left = int.Parse(mul.Groups["left"].Value);
                var right = int.Parse(mul.Groups["right"].Value);

                mulTotal += left * right;
            }

            return mulTotal.ToString();
        }

        public async override ValueTask<string> Solve_2()
        {
            var text = await File.ReadAllTextAsync(InputFilePath);

            var cleanText = DontRegex().Replace(text, string.Empty);
            var finalText = FinalDontRegex().Replace(cleanText, string.Empty);

            var mulTotal = 0;

            var muls = MulRegex().Matches(finalText);

            foreach (Match mul in muls)
            {
                var left = int.Parse(mul.Groups["left"].Value);
                var right = int.Parse(mul.Groups["right"].Value);

                mulTotal += left * right;
            }

            return mulTotal.ToString();
        }

        [GeneratedRegex(@"mul\((?<left>\d{1,3}),(?<right>\d{1,3})\)")]
        private static partial Regex MulRegex();
        [GeneratedRegex(@"don't\(\)(.|\r|\n)*?do\(\)")]
        private static partial Regex DontRegex();
        [GeneratedRegex(@"don't\(\)(.|\r|\n)*")]
        private static partial Regex FinalDontRegex();
    }
}
