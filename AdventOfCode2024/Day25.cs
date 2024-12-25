using AoCHelper;

namespace AdventOfCode2024
{
    public class Day25 : BaseDay
    {
        public override ValueTask<string> Solve_1()
        {
            var file = File.ReadAllText(InputFilePath);

            var items = file.Split("\r\n\r\n").Select(i => i.Split("\r\n").Select(l =>
            {
                var array = l.ToArray();
                return (array[0], array[1], array[2], array[3], array[4]);
            }).ToArray()).ToArray();

            var locks = new Dictionary<(int, int, int, int, int), int>();
            var keys = new HashSet<(int, int, int, int, int)>();

            foreach (var item in items)
            {
                var isLock = item[0] == ('#', '#', '#', '#', '#');

                var notches = (0, 0, 0, 0, 0);

                foreach (var row in item)
                {
                    notches.Item1 += row.Item1 == '#' ? 1 : 0;
                    notches.Item2 += row.Item2 == '#' ? 1 : 0;
                    notches.Item3 += row.Item3 == '#' ? 1 : 0;
                    notches.Item4 += row.Item4 == '#' ? 1 : 0;
                    notches.Item5 += row.Item5 == '#' ? 1 : 0;
                }

                if (isLock)
                {
                    locks.Add(notches, 0);
                }
                else
                {
                    keys.Add(notches);
                }
            }

            foreach (var @lock in locks)
            {
                foreach (var key in keys)
                {
                    if (key.Item1 + @lock.Key.Item1 <= 7 &&
                        key.Item2 + @lock.Key.Item2 <= 7 &&
                        key.Item3 + @lock.Key.Item3 <= 7 &&
                        key.Item4 + @lock.Key.Item4 <= 7 &&
                        key.Item5 + @lock.Key.Item5 <= 7)
                    {
                        locks[@lock.Key]++;
                    }
                }
            }

            return ValueTask.FromResult(locks.Sum(l => l.Value).ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            return ValueTask.FromResult("Merry Christmas!");
        }
    }
}
