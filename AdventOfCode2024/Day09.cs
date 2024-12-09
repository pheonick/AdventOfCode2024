using AoCHelper;

namespace AdventOfCode2024
{
    public class Day09 : BaseDay
    {
        public override ValueTask<string> Solve_1()
        {
            var line = File.ReadAllText(InputFilePath).Select(i => int.Parse(i.ToString())).ToList();

            var movedLine = new List<int>();
            var allIndexesOfEmpty = new List<int>();
            var currentId = 0;

            for (var i = 0; i < line.Count; i++)
            {
                var item = line[i];

                if (i % 2 == 0)
                {
                    for (var j = 0; j < item; j++)
                    {
                        movedLine.Add(currentId);
                    }
                    currentId++;
                }
                else
                {
                    for (var j = 0; j < item; j++)
                    {
                        movedLine.Add(-1);
                        allIndexesOfEmpty.Add(i);
                    }
                }
            }

            var lastIndex = movedLine.Count - 1;
            for (var i = 0; i < movedLine.Count; i++)
            {
                if (movedLine[i] == -1)
                {
                    while (movedLine[lastIndex] == -1)
                    {
                        movedLine.RemoveAt(lastIndex);
                        lastIndex--;
                    }

                    movedLine[i] = movedLine[lastIndex];
                    movedLine.RemoveAt(lastIndex);
                    lastIndex--;
                }
            }

            var total = 0L;

            for (var i = 0; i < movedLine.Count; i++)
            {
                total += movedLine[i] * i;
            }

            return ValueTask.FromResult(total.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var line = File.ReadAllText(InputFilePath).Select(i => int.Parse(i.ToString())).ToList();

            var movedLineBlocks = new List<List<int>>();
            var currentId = 0;

            for (var i = 0; i < line.Count; i++)
            {
                var item = line[i];

                if (i % 2 == 0)
                {
                    movedLineBlocks.Add(Enumerable.Repeat(currentId, item).ToList());
                    currentId++;
                }
                else
                {
                    movedLineBlocks.Add(Enumerable.Repeat(-1, item).ToList());
                }
            }

            for (var i = movedLineBlocks.Count - 1; i >= 0; i--)
            {
                var blockToMove = movedLineBlocks[i];
                if (blockToMove.Count > 0 && blockToMove[0] != -1)
                {
                    for (var j = 0; j < i; j++)
                    {
                        var blockOfEmptyToCheck = movedLineBlocks[j];
                        if (blockOfEmptyToCheck.Count > 0 && blockOfEmptyToCheck[0] == -1)
                        {
                            if (blockOfEmptyToCheck.Count >= blockToMove.Count)
                            {
                                movedLineBlocks[i] = Enumerable.Repeat(-1, blockToMove.Count).ToList();
                                movedLineBlocks.Insert(j, blockToMove);
                                for (var k = 0; k < blockToMove.Count; k++)
                                {
                                    blockOfEmptyToCheck.Remove(-1);
                                }

                                i++;

                                break;
                            }
                        }
                    }
                }
            }

            var total = 0L;

            var movedLines = movedLineBlocks.SelectMany(x => x.ToList()).ToList();

            for (var i = 0; i < movedLines.Count; i++)
            {
                if (movedLines[i] != -1)
                {
                    total += movedLines[i] * i;
                }
            }

            return ValueTask.FromResult(total.ToString());
        }
    }
}
