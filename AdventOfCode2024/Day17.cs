using AoCHelper;
using System.Text.RegularExpressions;

namespace AdventOfCode2024
{
    public partial class Day17 : BaseDay
    {
        private static long registerA;
        private static long registerB;
        private static long registerC;
        private readonly List<long> operations;

        private static long instructionPointer = 0;

        private static List<long> returnValues = [];

        private static long[] Combos => [
            0,
            1,
            2,
            3,
            registerA,
            registerB,
            registerC,
            -1
            ];

        private readonly Action<long>[] actions = [
            Adv,
            Bxl,
            Bst,
            Jnz,
            Bxc,
            Out,
            Bdv,
            Cdv
            ];

        private static void Adv(long combo)
        {
            var operand = Combos[combo];

            registerA = registerA / (long)Math.Pow(2, operand);
        }

        private static void Bxl(long operand)
        {
            registerB ^= operand;
        }

        private static void Bst(long combo)
        {
            var operand = Combos[combo];

            registerB = operand % 8;
        }

        private static void Jnz(long operand)
        {
            if (registerA != 0)
            {
                instructionPointer = operand;
            }
        }

        private static void Bxc(long _)
        {
            registerB ^= registerC;
        }

        private static void Out(long combo)
        {
            var operand = Combos[combo];

            returnValues.Add(operand % 8);
        }

        private static void Bdv(long combo)
        {
            var operand = Combos[combo];

            registerB = registerA / (long)Math.Pow(2, operand);
        }

        private static void Cdv(long combo)
        {
            var operand = Combos[combo];

            registerC = registerA / (long)Math.Pow(2, operand);
        }

        public Day17()
        {
            var file = File.ReadAllText(InputFilePath);
            var match = ProgramRegex().Match(file);

            registerA = long.Parse(match.Groups[1].Value);
            registerB = long.Parse(match.Groups[2].Value);
            registerC = long.Parse(match.Groups[3].Value);
            operations = match.Groups[4].Value.Split(',').Select(long.Parse).ToList();
        }

        public override ValueTask<string> Solve_1()
        {
            RunProgram();

            return ValueTask.FromResult(string.Join(",", returnValues));
        }

        public override ValueTask<string> Solve_2()
        {
            var validA = new List<long>();

            var ops = new List<(long a, long distance)> { (0, operations.Count - 1) };

            for (var i = 0; i < ops.Count; i++)
            {
                var (a, distance) = ops[i];

                for (var j = 0; j < 8; j++)
                {
                    var newA = (a << 3) + j;

                    ResetProgram(newA);
                    RunProgram();

                    if (returnValues[0] == operations[(int)distance])
                    {
                        if (distance == 0)
                        {
                            validA.Add(newA);
                        }
                        else
                        {
                            ops.Add((newA, distance - 1));
                        }
                    }
                }
            }

            var minA = validA.Min();

            return ValueTask.FromResult(minA.ToString());
        }

        private void RunProgram()
        {
            while (instructionPointer < operations.Count)
            {
                var tempInstructionPointer = instructionPointer;

                var operation = operations[(int)instructionPointer];
                var operand = operations[(int)instructionPointer + 1];

                actions[operation](operand);

                if (tempInstructionPointer == instructionPointer)
                {
                    instructionPointer += 2;
                }
            }
        }

        private static void ResetProgram(long a)
        {
            registerA = a;
            registerB = 0;
            registerC = 0;

            returnValues = [];

            instructionPointer = 0;
        }

        [GeneratedRegex(@"Register A: (\d+)\r\nRegister B: (\d+)\r\nRegister C: (\d+)\r\n\r\nProgram: (.+)")]
        private static partial Regex ProgramRegex();
    }
}
