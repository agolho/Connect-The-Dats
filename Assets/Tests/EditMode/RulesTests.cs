using System;
using System.Collections.Generic;
using ConnectTheDats.Core;
using NUnit.Framework;

namespace ConnectTheDats.Tests
{
    public class RulesTests
    {
        [TestCase(2, 2, 4)]
        [TestCase(2, 3, 4)]
        [TestCase(4, 4, 16)]
        [TestCase(8, 7, 32)]
        [TestCase(1 << 29, 5, MergeRules.MaxValue)]
        public void ResultValue(int value, int count, int expected)
        {
            Assert.AreEqual(expected, MergeRules.ResultValue(value, count));
        }

        [TestCase(2, 0)]
        [TestCase(4, 1)]
        [TestCase(1024, 9)]
        public void TierOf(int value, int expected)
        {
            Assert.AreEqual(expected, MergeRules.TierOf(value));
        }

        [TestCase(512, "512")]
        [TestCase(1024, "1K")]
        [TestCase(65536, "64K")]
        [TestCase(1 << 20, "1M")]
        public void Format(int value, string expected)
        {
            Assert.AreEqual(expected, MergeRules.Format(value));
        }

        [Test]
        public void SpawnTable_NeverReturnsZeroAndRespectsZeroWeights()
        {
            var table = new SpawnTable(new[] { 0f, 1f, 0f, 1f, 0f });
            var random = new Random(3);
            var seen = new HashSet<int>();
            for (var i = 0; i < 1000; i++) seen.Add(table.Next(random));
            CollectionAssert.AreEquivalent(new[] { 4, 16 }, seen);
        }

        [Test]
        public void SpawnTable_RejectsAllZeroWeights()
        {
            Assert.Throws<ArgumentException>(() => new SpawnTable(new[] { 0f, 0f }));
        }
    }
}
