using AoCHelper;

namespace AdventOfCode2024
{
    public class Day02 : BaseDay
    {
        public async override ValueTask<string> Solve_1()
        {
            var lines = await File.ReadAllLinesAsync(InputFilePath);

            var safePaths = 0;

            foreach (var line in lines)
            {
                var elements = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

                if (elements.Count <= 1)
                {
                    safePaths++;
                }

                if (CheckLine(elements))
                {
                    safePaths++;
                }
            }

            return safePaths.ToString();
        }

        private static bool CheckLine(List<int> elements)
        {
            var directionAsc = elements[1] > elements[0];

            for (int i = 1; i < elements.Count; i++)
            {
                var previousElement = elements[i - 1];
                var currentElement = elements[i];

                var distance = directionAsc
                    ? currentElement - previousElement
                    : previousElement - currentElement;

                if (distance <= 3 && distance >= 1)
                {
                    if (i == elements.Count - 1)
                    {
                        return true;
                    }

                    continue;
                }
                else
                {
                    break;
                }
            }

            return false;
        }

        public async override ValueTask<string> Solve_2()
        {
            var lines = await File.ReadAllLinesAsync(InputFilePath);

            var safePaths = 0;

            foreach (var line in lines)
            {
                var elements = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();

                if (elements.Count <= 1)
                {
                    safePaths++;
                }

                var lineVariations = new List<List<int>>
                {
                    elements
                };

                for (int i = 0; i < elements.Count; i++)
                {
                    var lineVariation = new List<int>(elements);
                    lineVariation.RemoveAt(i);
                    lineVariations.Add(lineVariation);
                }

                foreach (var lineVariation in lineVariations)
                {
                    if (CheckLine(lineVariation))
                    {
                        safePaths++;
                        break;
                    }
                }
            }

            return safePaths.ToString();
        }
    }
}
