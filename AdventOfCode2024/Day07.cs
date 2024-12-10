using AoCHelper;

namespace AdventOfCode2024
{
    public class Day07 : BaseDay
    {
        private readonly string[] lines;

        public Day07()
        {
            lines = File.ReadAllLines(InputFilePath);
        }

        public override ValueTask<string> Solve_1()
        {
            var total = 0L;

            foreach (var line in lines)
            {
                var split = line.Split(':');

                var expectedEquation = long.Parse(split[0]);

                var parts = split[1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();

                var allPossibleResults = CalculateAllResults(parts);

                if (allPossibleResults.Contains(expectedEquation))
                {
                    total += expectedEquation;
                }
            }

            return ValueTask.FromResult(total.ToString());
        }

        private static List<long> CalculateAllResults(List<long> parts, bool withConcat = false)
        {
            if (parts.Count == 0)
            {
                return [0];
            }

            return CalculateRecursive(parts, 1, parts[0], withConcat);
        }

        private static List<long> CalculateRecursive(List<long> parts, int index, long currentPart, bool withConcat = false)
        {
            var allPossibleResults = new List<long>();

            if (index == parts.Count)
            {
                allPossibleResults.Add(currentPart);
                return allPossibleResults;
            }

            var nextPart = parts[index];

            allPossibleResults.AddRange(CalculateRecursive(parts, index + 1, currentPart + nextPart, withConcat));
            allPossibleResults.AddRange(CalculateRecursive(parts, index + 1, currentPart * nextPart, withConcat));

            if (withConcat)
            {
                // todo
                var concatValue = long.Parse(currentPart.ToString() + nextPart.ToString());
                allPossibleResults.AddRange(CalculateRecursive(parts, index + 1, concatValue, withConcat));
            }

            return allPossibleResults;
        }

        public override ValueTask<string> Solve_2()
        {
            var total = 0L;

            foreach (var line in lines)
            {
                var split = line.Split(':');

                var expectedEquation = long.Parse(split[0]);

                var parts = split[1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();

                var allPossibleResults = CalculateAllResults(parts, true);

                if (allPossibleResults.Contains(expectedEquation))
                {
                    total += expectedEquation;
                }
            }

            return ValueTask.FromResult(total.ToString());
        }
    }
}
