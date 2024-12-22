using AoCHelper;

namespace AdventOfCode2024
{
    public class Day22 : BaseDay
    {
        private static long Step1(long item)
        {
            var mul = item << 6;
            var mixRes = item.Mix(mul);
            var pruneRes = mixRes.Prune();

            return pruneRes;
        }

        private static long Step2(long item)
        {
            var div = item >> 5;
            var mixRes = item.Mix(div);
            var pruneRes = mixRes.Prune();

            return pruneRes;
        }

        private static long Step3(long item)
        {
            var mul = item << 11;
            var mixRes = item.Mix(mul);
            var pruneRes = mixRes.Prune();

            return pruneRes;
        }

        private static long GenerateNewNumber(long item)
        {
            var step1 = Step1(item);
            var step2 = Step2(step1);
            var step3 = Step3(step2);

            return step3;
        }

        public override ValueTask<string> Solve_1()
        {
            var items = File.ReadAllLines(InputFilePath).Select(long.Parse);

            var total = 0L;

            foreach (var item in items)
            {
                var itemResult = item;

                for (var i = 0; i < 2000; i++)
                {
                    itemResult = GenerateNewNumber(itemResult);
                }

                total += itemResult;
            }

            return ValueTask.FromResult(total.ToString());
        }

        private readonly Dictionary<(int, int, int, int), long> prices = [];

        public override ValueTask<string> Solve_2()
        {
            var items = File.ReadAllLines(InputFilePath).Select(long.Parse).ToList();

            for (int i = 0; i < items.Count; i++)
            {
                var itemResult = items[i];

                var list = new (int val, int diff)[2001];
                list[0] = ((int)(itemResult % 10), 0);

                for (var j = 1; j <= 2000; j++)
                {
                    itemResult = GenerateNewNumber(itemResult);
                    list[j] = ((int)(itemResult % 10), (int)(itemResult % 10) - list[j - 1].val);
                }

                for (var x1 = -9; x1 <= 9; x1++)
                {
                    for (var x2 = -9; x2 <= 9; x2++)
                    {
                        for (var x3 = -9; x3 <= 9; x3++)
                        {
                            for (var x4 = -9; x4 <= 9; x4++)
                            {
                                for (var j = 4; j <= 2000; j++)
                                {
                                    if (list[j-3].diff == x1
                                        && list[j-2].diff == x2
                                        && list[j-1].diff == x3
                                        && list[j].diff == x4)
                                    {
                                        prices.TryAdd((x1,x2,x3,x4), 0);
                                        prices[(x1, x2, x3, x4)] += list[j].val;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }

                Console.WriteLine($"Done {i + 1}/{items.Count}");
            }

            return ValueTask.FromResult(prices.Max(p => p.Value).ToString());
        }
    }

    public static class LongExtensions
    {
        public static long Mix(this long item, long mul)
        {
            return item ^ mul;
        }

        public static long Prune(this long item)
        {
            return item % 16777216;
        }
    }
}
