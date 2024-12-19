using AoCHelper;

namespace AdventOfCode2024
{
    public class Day19 : BaseDay
    {
        private readonly Dictionary<string, long> patterns = [];
        private readonly string[] towels = [];
        private readonly string[] designs;

        public Day19()
        {
            var file = File.ReadAllLines(InputFilePath);

            towels = file[0].Split(", ");
            designs = file[2..];
        }

        public override ValueTask<string> Solve_1()
        {
            var total = designs.Count(d => Arrangements(d) > 0);

            return ValueTask.FromResult(total.ToString());
        }

        private long Arrangements(string remaining)
        {
            if (patterns.TryGetValue(remaining, out long count))
            {
                return count;
            }

            foreach (var towel in towels)
            {
                if (string.IsNullOrEmpty(remaining))
                {
                    return 1;
                }

                if (remaining.StartsWith(towel))
                {
                    count += Arrangements(remaining[towel.Length..]);
                }
            }

            patterns.Add(remaining, count);

            return count;
        }

        public override ValueTask<string> Solve_2()
        {
            var total = designs.Sum(Arrangements);

            return ValueTask.FromResult(total.ToString());
        }
    }
}
