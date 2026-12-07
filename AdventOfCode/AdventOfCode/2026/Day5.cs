namespace AdventOfCode._2026
{
    public class Day5
    {
        private readonly Func<int, List<int>, int> _backspace = (input, operands) =>
        {
            // removes the rightmost digit of the displayed value
            // if the displayed value only had one digit, the value becomes 0 instead
            var blah = input.ToString();
            if (blah.Length == 1)
            {
                return 0;
            }

            blah = blah[..^1];

            return int.Parse(blah);
        };

        private readonly Func<int, List<int>, int> _octal = (input, operands) =>
        {
            // replaces the displayed value with the digits of its octal representation
            if (input == 0)
            {
                return 0;
            }

            var octalParts = new List<int>();
            var blah = input;
            while (blah != 0)
            {
                octalParts.Insert(0, blah % 8); // remainder
                blah /= 8; // quotient
            }


            return int.Parse(string.Join("", octalParts));
        };

        private readonly Func<int, List<int>, int> _replace = (input, operands) =>
        {
            // replaces all instances of A in the displayed value with B
            var A = operands[0];
            var B = operands[1];
            var blah = input.ToString();
            blah = blah.Replace(A.ToString(), B.ToString());

            return int.Parse(blah);
        };

        private readonly Func<int, List<int>, int> _append = (input, operands) =>
        {
            // appends A to the displayed value
            // if the displayed value was 0, it is replaced with A instead
            var A = operands[0];
            if (input == 0)
            {
                return A;
            }

            var blah = input.ToString() + A.ToString();

            return int.Parse(blah);
        };

        private readonly Func<int, List<int>, int> _multiply = (input, operands) =>
        {
            // multiplies the displayed value by A
            var A = operands[0];

            return input * A;
        };

        private readonly Func<int, List<int>, int> _divide = (input, operands) =>
        {
            // divides the displayed value by A, rounded down
            var A = operands[0];

            return (int)Math.Floor((double)(input / A));
        };

        private List<(Func<int, List<int>, int> method, List<int> operands)> Instructions { get; set; } = [];

        public int Run(string input)
        {
            Instructions = GetInstructions(input);
            var distinctResults = GetDistinctResults([0], [0], 1, 3);

            return distinctResults.Sum();
        }

        private List<(Func<int, List<int>, int> method, List<int> operands)> GetInstructions(string input)
        {
            var instructions = new List<(Func<int, List<int>, int> method, List<int> operands)>();

            foreach (var item in input.Split(' '))
            {
                string button = item.Trim('[').Trim(']');
                if (button == "bksp")
                {
                    instructions.Add((_backspace, []));
                }
                else if (button == "oct")
                {
                    instructions.Add((_octal, []));
                }
                else if (button.Contains("->"))
                {
                    var parts = button.Split("->");
                    var A = int.Parse(parts[0]);
                    var B = int.Parse(parts[1]);
                    instructions.Add((_replace, new List<int> { A, B }));
                }
                else if (button.StartsWith('*'))
                {
                    var A = int.Parse(button[1..]);
                    instructions.Add((_multiply, new List<int> { A }));
                }
                else if (button.StartsWith('/'))
                {
                    var A = int.Parse(button[1..]);
                    instructions.Add((_divide, new List<int> { A }));
                }
                else
                {
                    var A = int.Parse(button);
                    instructions.Add((_append, new List<int> { A }));
                }
            }

            return instructions;
        }

        private List<int> GetDistinctResults(List<int> bankedResults, List<int> newResults, int iteration, int lastIteration)
        {
            // bankedResults keeping and don't want to reassess
            // inputs new numbers from last round
            List<int> inputs = [.. newResults];
            newResults = [];
            foreach (var input in inputs)
            {
                foreach (var (method, operands) in Instructions)
                {
                    var output = method(input, operands);
                    if (!bankedResults.Contains(output))
                    {
                        bankedResults.Add(output);
                        newResults.Add(output);
                    }
                }
            }
            if (iteration == lastIteration)
            {
                return bankedResults;
            }
            else
            {
                return GetDistinctResults(bankedResults, newResults, ++iteration, lastIteration);
            }
        }
    }
}