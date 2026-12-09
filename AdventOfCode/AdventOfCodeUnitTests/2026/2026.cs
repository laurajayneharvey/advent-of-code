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

        [TestMethod]
        [DataRow(SampleInput.Day3a, 1)]
        [DataRow(SampleInput.Day3b, 1)]
        [DataRow(SampleInput.Day3c, 1)]
        [DataRow(SampleInput.Day3d, 1)]
        [DataRow(SampleInput.Day3e, 2)]
        [DataRow(SampleInput.Day3f, 2)]
        [DataRow(SampleInput.Day3g, 2)]
        [DataRow(SampleInput.Day3h, 2)]
        [DataRow(SampleInput.Day3i, 5)]
        [DataRow(SampleInput.Day3j, 30)]
        [DataRow(RealInput.Day3, 405)]
        public void Day3_Part1(string input, int expected)
        {
            var program = new Day3();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day3a, 1)]
        [DataRow(SampleInput.Day3k, 1)]
        [DataRow(SampleInput.Day3l, 1)]
        [DataRow(SampleInput.Day3m, 1)]
        [DataRow(SampleInput.Day3n, 6)]
        [DataRow(SampleInput.Day3o, 6)]
        [DataRow(SampleInput.Day3p, 5)]
        [DataRow(SampleInput.Day3q, 196)]
        [DataRow(RealInput.Day3, 2433)]
        public void Day3_Part2(string input, int expected)
        {
            var program = new Day3();
            var actual = program.Run(input, true);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day4a, 16)]
        [DataRow(RealInput.Day4, 8122)]
        public void Day4_Part1(string input, int expected)
        {
            var program = new Day4();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day4b, 16)]
        [DataRow(RealInput.Day4, 1902)]
        public void Day4_Part2(string input, int expected)
        {
            var program = new Day4();
            var actual = program.Run(input, true);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day5, 4268)]
        [DataRow(RealInput.Day5, 26341)]
        public void Day5_Part1(string input, int expected)
        {
            var program = new Day5();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day6, 6)]
        [DataRow(SampleInput.Day6_mine, 6)]
        [DataRow(RealInput.Day6, 680)]
        public void Day6_Part1(string input, int expected)
        {
            var program = new Day6();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day7, "10185,13797")]
        [DataRow(RealInput.Day7, "17946,15472")]
        public void Day7_Part1(string input, string expected)
        {
            var program = new Day7();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }
    }
}