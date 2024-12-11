using AoCHelper;

namespace AdventOfCode2024
{
    public class Day11 : BaseDay
    {
        public override ValueTask<string> Solve_1()
        {
            var stones = File.ReadAllText(InputFilePath).Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();

            for (var i = 0; i < 25; i++)
            {
                for (var j = 0; j < stones.Count; j++)
                {
                    var stone = stones[j];

                    if (stone == 0)
                    {
                        stones[j] = 1;
                    }
                    else
                    {
                        var stoneString = stone.ToString();
                        if (stoneString.Length % 2 == 0)
                        {
                            var leftStone = long.Parse(stoneString[..(stoneString.Length / 2)]);
                            var rightStone = long.Parse(stoneString[(stoneString.Length / 2)..]);

                            stones.Insert(j, leftStone);
                            stones[++j] = rightStone;
                        }
                        else
                        {
                            stones[j] = stone * 2024;
                        }
                    }
                }
            }

            return new ValueTask<string>(stones.Count.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var stones = File.ReadAllText(InputFilePath).Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();

            var dict = new Dictionary<long, long>();

            foreach (var stone in stones)
            {
                if (dict.TryGetValue(stone, out var count))
                {
                    dict[stone] = count + 1;
                }
                else
                {
                    dict[stone] = 1;
                }
            }

            for (var i = 0; i < 75; i++)
            {
                var newDict = new Dictionary<long, long>();
                foreach (var stoneCount in dict)
                {
                    if (stoneCount.Key == 0)
                    {
                        if (newDict.TryGetValue(1, out var count))
                        {
                            newDict[1] = count + stoneCount.Value;
                        }
                        else
                        {
                            newDict[1] = stoneCount.Value;
                        }
                    }
                    else
                    {
                        var stoneString = stoneCount.Key.ToString();
                        if (stoneString.Length % 2 == 0)
                        {
                            var leftStone = long.Parse(stoneString[..(stoneString.Length / 2)]);
                            var rightStone = long.Parse(stoneString[(stoneString.Length / 2)..]);

                            if (newDict.TryGetValue(leftStone, out var leftCount))
                            {
                                newDict[leftStone] = leftCount + stoneCount.Value;
                            }
                            else
                            {
                                newDict[leftStone] = stoneCount.Value;
                            }

                            if (newDict.TryGetValue(rightStone, out var rightCount))
                            {
                                newDict[rightStone] = rightCount + stoneCount.Value;
                            }
                            else
                            {
                                newDict[rightStone] = stoneCount.Value;
                            }
                        }
                        else
                        {
                            var newStoneKey = stoneCount.Key * 2024;
                            if (newDict.TryGetValue(newStoneKey, out var count))
                            {
                                newDict[newStoneKey] = count + stoneCount.Value;
                            }
                            else
                            {
                                newDict[newStoneKey] = stoneCount.Value;
                            }
                        }
                    }
                }
                dict = newDict;
            }

            return new ValueTask<string>(dict.Values.Sum().ToString());
        }
    }
}
