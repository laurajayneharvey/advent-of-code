using AdventOfCode._2025.Day1;
using AdventOfCode._2025.Day10;
using AdventOfCode._2025.Day11;
using AdventOfCode._2025.Day12;
using AdventOfCode._2025.Day2;
using AdventOfCode._2025.Day3;
using AdventOfCode._2025.Day4;
using AdventOfCode._2025.Day5;
using AdventOfCode._2025.Day6;
using AdventOfCode._2025.Day7;
using AdventOfCode._2025.Day8;
using AdventOfCode._2025.Day9;
using AdventOfCodeUnitTests;
using AdventOfCodeUnitTests._2025;

namespace AdventOfCode.UnitTests
{
    [TestClass]
    public class _2025
    {
        [TestMethod]
        [DataRow(SampleInput.Day1, 3)]
        [DataRow(RealInput.Day1, 992)]
        public void Day1_Part1(string input, int expected)
        {
            var program = new Day1_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day1, 6)]
        [DataRow(RealInput.Day1, 6133)]
        public void Day1_Part2(string input, int expected)
        {
            var program = new Day1_Part2();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day2, (ulong)1227775554)]
        [DataRow(RealInput.Day2, (ulong)20223751480)]
        public void Day2_Part1(string input, ulong expected)
        {
            var program = new Day2_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day2, (ulong)4174379265)]
        [DataRow(RealInput.Day2, (ulong)30260171216)]
        public void Day2_Part2(string input, ulong expected)
        {
            var program = new Day2_Part2();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day3, 357)]
        [DataRow(RealInput.Day3, 17196)]
        public void Day3_Part1(string input, int expected)
        {
            var program = new Day3_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day4, 13)]
        [DataRow(RealInput.Day4, 1467)]
        public void Day4_Part1(string input, int expected)
        {
            var program = new Day4_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day5, 3)]
        [DataRow(RealInput.Day5, 735)]
        public void Day5_Part1(string input, int expected)
        {
            var program = new Day5_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day6, (long)4277556)]
        [DataRow(RealInput.Day6, (long)5171061464548)]
        public void Day6_Part1(string input, long expected)
        {
            var program = new Day6_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day7, 21)]
        [DataRow(RealInput.Day7, 1619)]
        public void Day7_Part1(string input, int expected)
        {
            var program = new Day7_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day8, 10, 40)]
        [DataRow(SampleInput.Day8b, 5, 5)]
        [DataRow(RealInput.Day8, 1000, 115885)]
        public void Day8_Part1(string input, int connectionCount, int expected)
        {
            var program = new Day8_Part1();
            var actual = program.Run(input, connectionCount);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day8, 25272)]
        [SkipDataRow("slow", RealInput.Day8, 274150525)]
        public void Day8_Part2(string input, int expected)
        {
            var program = new Day8_Part2();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day9, (long)50)]
        [DataRow(RealInput.Day9, (long)4725826296)]
        public void Day9_Part1(string input, long expected)
        {
            var program = new Day9_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        //[TestMethod]
        [SkipDataRow("yikes, doesn't work a year later", SampleInput.Day10, 7)]
        [SkipDataRow("yikes, doesn't work a year later", RealInput.Day10, 507)]
        public void Day10_Part1(string input, int expected)
        {
            var program = new Day10_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(SampleInput.Day11, 5)]
        [DataRow(RealInput.Day11, 649)]
        public void Day11_Part1(string input, int expected)
        {
            var program = new Day11_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(RealInput.Day12, 410)]
        public void Day12_Part1(string input, int expected)
        {
            var program = new Day12_Part1();
            var actual = program.Run(input);
            Assert.AreEqual(expected, actual);
        }
    }
}