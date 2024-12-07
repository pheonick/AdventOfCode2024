using AoCHelper;

namespace AdventOfCode2024
{
    public class Day05 : BaseDay
    {
        private readonly List<(int leftRule, int rightRule)> rules;
        private readonly List<int> allRuleValues;
        private readonly List<string> prints;

        public Day05()
        {
            var file = File.ReadAllLines(InputFilePath);
            rules = file.TakeWhile(l => !l.Equals(string.Empty)).ToList().Select(r => r.Split('|').Select(int.Parse)).Select(r => (r.First(), r.Last())).ToList();
            allRuleValues = [
                .. rules.Select(r => r.leftRule),
                .. rules.Select(r => r.rightRule)];
            allRuleValues = allRuleValues.Distinct().ToList();
            prints = file.SkipWhile(l => !l.Equals(string.Empty)).Skip(1).ToList();

        }

        public override ValueTask<string> Solve_1()
        {
            var middleCheckPrints = new List<List<int>>();

            foreach (var print in prints)
            {
                var goodPrint = true;

                var printValues = print.Split(",").Select(int.Parse).ToList();

                for (var i = 0; i < printValues.Count; i++)
                {
                    var printValue = printValues[i];

                    if (allRuleValues.Contains(printValue))
                    {
                        var applicableRules = rules.Where(r => r.leftRule.Equals(printValue));
                        var printValuesToCheck = applicableRules.Select(r => r.rightRule);

                        for (var j = 0; j < i; j++)
                        {
                            var checkValue = printValues[j];

                            if (printValuesToCheck.Contains(checkValue))
                            {
                                goodPrint = false;
                                break;
                            }
                        }

                        if (!goodPrint)
                        {
                            break;
                        }
                    }
                }

                if (goodPrint)
                {
                    middleCheckPrints.Add(printValues);
                }
            }

            var totalMiddlePages = middleCheckPrints.Sum(m => m.ElementAt(m.Count / 2));

            return ValueTask.FromResult(totalMiddlePages.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var wrongPrints = new List<List<int>>();

            foreach (var print in prints)
            {
                var goodPrint = true;

                var printValues = print.Split(",").Select(int.Parse).ToList();

                for (var i = 0; i < printValues.Count; i++)
                {
                    var printValue = printValues[i];

                    if (allRuleValues.Contains(printValue))
                    {
                        var applicableRules = rules.Where(r => r.leftRule.Equals(printValue));
                        var printValuesToCheck = applicableRules.Select(r => r.rightRule);

                        for (var j = 0; j < i; j++)
                        {
                            var checkValue = printValues[j];

                            if (printValuesToCheck.Contains(checkValue))
                            {
                                wrongPrints.Add(printValues);
                                goodPrint = false;
                                break;
                            }
                        }

                        if (!goodPrint)
                        {
                            break;
                        }
                    }
                }
            }

            var reorderedWrongPrints = new List<List<int>>();

            foreach (var print in wrongPrints)
            {
                var reorderedWrongPrint = new List<int>();

                for (var i = 0; i < print.Count; i++)
                {
                    var printValue = print[i];

                    if (!allRuleValues.Contains(printValue) || i == print.Count - 1)
                    {
                        reorderedWrongPrint.Add(printValue);
                        continue;
                    }

                    // do until nothing's changed
                    // if current value matches right rule, any next left rule matching objects to be moved left of current value
                    bool noChangesMade = true;
                    int changeCount;
                    do
                    {
                        changeCount = 0;

                        var applicableRules = rules.Where(r => r.rightRule.Equals(print[i]));
                        var valuesToCheck = applicableRules.Select(r => r.leftRule);

                        for (var j = i + 1; j < print.Count; j++)
                        {
                            var checkValue = print[j];
                            if (valuesToCheck.Contains(checkValue))
                            {
                                print.RemoveAt(j);
                                print.Insert(i + changeCount, checkValue);
                                changeCount++;
                                noChangesMade = false;
                            }
                        }
                    }
                    while (changeCount != 0);

                    if (!noChangesMade)
                    {
                        i--;
                    }
                    else
                    {
                        reorderedWrongPrint.Add(print[i]);
                    }
                }

                reorderedWrongPrints.Add(reorderedWrongPrint);
            }

            var totalMiddlePages = reorderedWrongPrints.Sum(m => m.ElementAt(m.Count / 2));

            return ValueTask.FromResult(totalMiddlePages.ToString());
        }
    }
}
