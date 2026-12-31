using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace Fossing.Utilities.Tests
{
    public class CollectionTests
    {
        [Test]
        public void RotatingTurnOrderLeavesTheOriginalAvailableForUndo()
        {
            string[] order = { "player", "stone", "grass" };
            string[] next = ArrayRotateCopy.Rotate(order, -1);
            CollectionAssert.AreEqual(new[] { "stone", "grass", "player" }, next);
            CollectionAssert.AreEqual(new[] { "player", "stone", "grass" }, order);
            CollectionAssert.AreEqual(order, ArrayRotateCopy.Rotate(next, 1));
        }

        [Test]
        public void LargeOffsetsAndEmptyArraysNeedNoSpecialHandlingByCallers()
        {
            int[] order = { 1, 2, 3 };
            CollectionAssert.AreEqual(new[] { 3, 1, 2 }, ArrayRotateCopy.Rotate(order, int.MinValue));
            Assert.AreNotSame(order, ArrayRotateCopy.Rotate(order, 3));
            Assert.IsEmpty(ArrayRotateCopy.Rotate(new int[0], 1));
        }

        [Test]
        public void PartialLastPageDoesNotShareItsBufferWithEarlierPages()
        {
            var pages = BatchItems.Create(new[] { 1, 2, 3, 4, 5 }, 2);
            Assert.AreEqual(3, pages.Count);
            pages[0][0] = 99;
            CollectionAssert.AreEqual(new[] { 3, 4 }, pages[1]);
            CollectionAssert.AreEqual(new[] { 5 }, pages[2]);
        }

        [Test]
        public void DistinctItemsKeepTheirFirstPositionIncludingNull()
        {
            string[] values = { "lava", null, "grass", "lava", null };
            CollectionAssert.AreEqual(new[] { "lava", null, "grass" }, StableDistinct.Create(values));
        }

        [Test]
        public void ADecisiveMatchStopsEnumeration()
        {
            Assert.IsTrue(AnyMatch.Check(FirstOnly(), x => x == 42));
            Assert.IsFalse(AllMatch.Check(FirstOnly(), x => x < 0));
            Assert.AreEqual(0, FindIndex.Find(FirstOnly(), x => x == 42));
        }

        private static IEnumerable<int> FirstOnly()
        {
            yield return 42;
            throw new InvalidOperationException("Read past the first match.");
        }
    }
}
