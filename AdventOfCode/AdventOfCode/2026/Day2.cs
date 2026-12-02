namespace AdventOfCode._2026
{
    public class Day2
    {
        private readonly Dictionary<char, char[]> maxDistances = new()
        {
            {'r', new[] {'v','b','g','y','o'} },
            {'o', new[] {'r','v','b','g','y'} },
            {'y', new[] {'o','r','v','b','g'} },
            {'g', new[] {'y','o','r','v','b'} },
            {'b', new[] {'g','y','o','r','v'} },
            {'v', new[] {'b','g','y','o','r'} }
        };

        private readonly Dictionary<char, int> stepValues = new()
        {
            {'r', 0 },
            {'o', 1 },
            {'y', 2 },
            {'g', 3 },
            {'b', 4 },
            {'v', 5 }
        };

        public int Run(string input, bool rearrange = false)
        {
            var instructions = ("r" + input).ToCharArray();

            if (rearrange)
            {
                var currentChar = 'r';
                var remainder = instructions.Where(c => c != currentChar).ToList();
                var rearranged = instructions.Where(c => c == currentChar).ToList();

                while (remainder.Count > 0)
                {
                    var nextChars = maxDistances[currentChar];
                    foreach (var nextChar in nextChars)
                    {
                        if (remainder.Contains(nextChar))
                        {
                            currentChar = nextChar;
                            remainder = [.. remainder.Where(c => c != currentChar)];
                            rearranged.AddRange(instructions.Where(c => c == currentChar));
                            break;
                        }
                    }
                }

                instructions = [.. rearranged];
            }

            var count = 0;
            for (int step = 0; step < instructions.Length - 1; step++)
            {
                var diff = stepValues[instructions[step + 1]] - stepValues[instructions[step]];
                count += diff > 0 ? diff : (6 + diff);
            }

            return count;
        }
    }
}
