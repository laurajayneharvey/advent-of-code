using AdventOfCode._2026.Day1;
using AdventOfCodeUnitTests._2026;

namespace AdventOfCode.UnitTests
{
    [TestClass]
    public class _2026
    {
        [TestMethod]
        [DataRow(SampleInput.Day1, 186276)]
        [DataRow(RealInput.Day1, 165807936)]
        public void Day1_Part1(string input, int expected)
        {
            var program = new Day1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day1, 193050)]
        [DataRow(RealInput.Day1, 302342992)]
        public void Day1_Part2(string input, int expected)
        {
            var program = new Day1();
            var actual = program.Run(input, true);
            Assert.AreEqual(expected, actual);
        }
    }
}