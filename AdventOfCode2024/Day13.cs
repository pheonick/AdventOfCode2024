using AoCHelper;

namespace AdventOfCode2024
{
    public class Day13 : BaseDay
    {
        private readonly List<(long ax, long ay, long bx, long by, long px, long py)> prizes;

        public Day13()
        {
            var text = File.ReadAllText(InputFilePath);

            var tasks = text.Split("\r\n\r\n");

            prizes = [];

            foreach (var task in tasks)
            {
                var split = task.Split("\r\n");

                var buttonAText = split[0].Split(' ').ToList();
                var buttonBText = split[1].Split(' ').ToList();
                var prizeText = split[2].Split(' ').ToList();

                var ax = buttonAText.Skip(2).First().Replace("X+", "").Replace(",", "");
                var ay = buttonAText.Skip(2).Last().Replace("Y+", "");

                var bx = buttonBText.Skip(2).First().Replace("X+", "").Replace(",", "");
                var by = buttonBText.Skip(2).Last().Replace("Y+", "");

                var px = prizeText.Skip(1).First().Replace("X=", "").Replace(",", "");
                var py = prizeText.Skip(1).Last().Replace("Y=", "");

                prizes.Add((
                    long.Parse(ax),
                    long.Parse(ay),
                    long.Parse(bx),
                    long.Parse(by),
                    long.Parse(px),
                    long.Parse(py)
                ));
            }
        }

        public override ValueTask<string> Solve_1()
        {
            var total = 0L;

            foreach (var prize in prizes)
            {
                for (var aCount = 0; aCount < 101; aCount++)
                {
                    var px = prize.px - prize.ax * aCount;
                    var py = prize.py - prize.ay * aCount;

                    if (px < 0 || py < 0)
                    {
                        break;
                    }

                    if (px % prize.bx == 0 && py % prize.by == 0)
                    {
                        if (px / prize.bx != py / prize.by)
                        {
                            continue;
                        }

                        var bCount = px / prize.bx;

                        var tokenCount = bCount + aCount * 3;
                        total += tokenCount;
                        break;
                    }
                }
            }

            return ValueTask.FromResult(total.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var total = 0L;

            foreach (var (ax, ay, bx, by, px, py) in prizes)
            {
                var startPx = px + 10000000000000;
                var startPy = py + 10000000000000;

                var y = (startPy * (double)ax - startPx * (double)ay) / (by * (double)ax - bx * (double)ay);
                var x = (startPx - y * bx) / ax;

                if (x % 1 != 0 || y % 1 != 0)
                {
                    continue;
                }

                var toAdd = (long)x * 3 + (long)y;
                total += toAdd;
            }

            return ValueTask.FromResult(total.ToString());
        }
    }
}
