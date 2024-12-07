using AoCHelper;

namespace AdventOfCode2024
{
    public class Day01 : BaseDay
    {
        public override async ValueTask<string> Solve_1()
        {
            var totalDistance = 0;

            var (lefts, rights) = await GetLeftsAndRights();

            var joinedOrdered = lefts.Order().Zip(rights.Order());

            foreach (var (first, second) in joinedOrdered)
            {
                totalDistance += int.Abs(first - second);
            }

            return totalDistance.ToString();
        }

        public override async ValueTask<string> Solve_2()
        {
            var similarityTotal = 0;

            var (lefts, rights) = await GetLeftsAndRights();

            foreach (var left in lefts)
            {
                var countInRights = rights.Count(r => r == left);

                similarityTotal += left * countInRights;
            }

            return similarityTotal.ToString();
        }

        private async Task<(List<int> lefts, List<int> rights)> GetLeftsAndRights()
        {
            if (!File.Exists(InputFilePath))
            {
                throw new FileNotFoundException(InputFilePath);
            }

            var input = await File.ReadAllLinesAsync(InputFilePath);

            var lefts = new List<int>();
            var rights = new List<int>();

            foreach (var line in input)
            {
                var split = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse);
                var left = split.First();
                var right = split.Last();

                lefts.Add(left);
                rights.Add(right);
            }

            return (lefts, rights);
        }
    }
}
