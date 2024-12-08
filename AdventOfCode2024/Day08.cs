using AoCHelper;
using System.Linq;

namespace AdventOfCode2024
{
    public class Day08 : BaseDay
    {
        public override ValueTask<string> Solve_1()
        {
            var map = File.ReadAllLines(InputFilePath).Select(l => l.ToArray()).ToArray();

            var yBound = map.Length;
            var xBound = map[0].Length;
            var pointsTaken = new List<(int y, int x)>();

            var dictionary = new Dictionary<char, List<(int y, int x)>>();
            for (var yPos = 0; yPos < map.Length; yPos++)
            {
                var line = map[yPos];
                for (var xPos = 0; xPos < line.Length; xPos++)
                {
                    var c = line[xPos];

                    if (!dictionary.TryGetValue(c, out List<(int, int)>? value))
                    {
                        value = [(yPos, xPos)];
                        dictionary.Add(c, value);
                    }
                    else
                    {
                        value.Add((yPos, xPos));
                    }

                    if (c != '.')
                    {
                        pointsTaken.Add((yPos, xPos));
                    }
                }
            }

            var antiNodes = new List<(int y, int x)>();

            foreach (var item in dictionary)
            {
                if (item.Key == '.')
                {
                    continue;
                }

                for (var i = 0; i < item.Value.Count; i++)
                {
                    for (var j = i + 1; j < item.Value.Count; j++)
                    {
                        var (p1Y, p1X) = item.Value[i];
                        var (p2Y, p2X) = item.Value[j];

                        var (disY, disX) = (p1Y - p2Y, p1X - p2X);

                        var (anti1Y, anti1X) = (p1Y + disY, p1X + disX);
                        var (anti2Y, anti2X) = (p2Y - disY, p2X - disX);

                        if (anti1Y >= 0 && anti1Y < yBound && anti1X >= 0 && anti1X < xBound)
                        {
                            if (!antiNodes.Contains((anti1Y, anti1X)))
                            {
                                antiNodes.Add((anti1Y, anti1X));
                            }
                        }

                        if (anti2Y >= 0 && anti2Y < yBound && anti2X >= 0 && anti2X < xBound)
                        {
                            if (!antiNodes.Contains((anti2Y, anti2X)))
                            {
                                antiNodes.Add((anti2Y, anti2X));
                            }
                        }
                    }
                }
            }

            return ValueTask.FromResult(antiNodes.Count.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var map = File.ReadAllLines(InputFilePath).Select(l => l.ToArray()).ToArray();

            var yBound = map.Length;
            var xBound = map[0].Length;
            var pointsTaken = new List<(int y, int x)>();

            var dictionary = new Dictionary<char, List<(int y, int x)>>();
            for (var yPos = 0; yPos < map.Length; yPos++)
            {
                var line = map[yPos];
                for (var xPos = 0; xPos < line.Length; xPos++)
                {
                    var c = line[xPos];

                    if (!dictionary.TryGetValue(c, out List<(int, int)>? value))
                    {
                        value = [(yPos, xPos)];
                        dictionary.Add(c, value);
                    }
                    else
                    {
                        value.Add((yPos, xPos));
                    }

                    if (c != '.')
                    {
                        pointsTaken.Add((yPos, xPos));
                    }
                }
            }

            var antiNodes = new List<(int y, int x)>();

            foreach (var item in dictionary)
            {
                if (item.Key == '.')
                {
                    continue;
                }

                for (var i = 0; i < item.Value.Count; i++)
                {
                    for (var j = i + 1; j < item.Value.Count; j++)
                    {
                        var (p1Y, p1X) = item.Value[i];
                        var (p2Y, p2X) = item.Value[j];

                        var (disY, disX) = (p1Y - p2Y, p1X - p2X);

                        if (!antiNodes.Contains((p1Y, p1X)))
                        {
                            antiNodes.Add((p1Y, p1X));
                        }
                        if (!antiNodes.Contains((p2Y, p2X)))
                        {
                            antiNodes.Add((p2Y, p2X));
                        }

                        var (anti1Y, anti1X) = (p1Y + disY, p1X + disX);
                        while (anti1Y >= 0 && anti1Y < yBound && anti1X >= 0 && anti1X < xBound)
                        {
                            if (!antiNodes.Contains((anti1Y, anti1X)))
                            {
                                antiNodes.Add((anti1Y, anti1X));
                            }
                            (anti1Y, anti1X) = (anti1Y + disY, anti1X + disX);
                        }

                        var (anti2Y, anti2X) = (p2Y - disY, p2X - disX);
                        while (anti2Y >= 0 && anti2Y < yBound && anti2X >= 0 && anti2X < xBound)
                        {
                            if (!antiNodes.Contains((anti2Y, anti2X)))
                            {
                                antiNodes.Add((anti2Y, anti2X));
                            }
                            (anti2Y, anti2X) = (anti2Y - disY, anti2X - disX);
                        }
                    }
                }
            }

            return ValueTask.FromResult(antiNodes.Count.ToString());
        }
    }
}
