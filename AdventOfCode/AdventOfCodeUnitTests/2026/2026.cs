using AdventOfCode._2026;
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

        [TestMethod]
        [DataRow(SampleInput.Day2a, 16)]
        [DataRow(SampleInput.Day2b, 11)]
        [DataRow(SampleInput.Day2c, 30)]
        [DataRow(SampleInput.Day2d, 35)]
        [DataRow(RealInput.Day2, 3714)]
        public void Day2_Part1(string input, int expected)
        {
            var program = new Day2();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day2e, 32)]
        [DataRow(SampleInput.Day2f, 33)]
        [DataRow(SampleInput.Day2g, 55)]
        [DataRow(SampleInput.Day2h, 103)]
        [DataRow(RealInput.Day2, 6097)]
        public void Day2_Part2(string input, int expected)
        {
            var program = new Day2();
            var actual = program.Run(input, true);
            Assert.AreEqual(expected, actual);
        }
    }
}