using System;
using NUnit.Framework;

namespace Fossing.Utilities.Tests
{
    public class RangeTests
    {
        [TestCase(-1, 3)]
        [TestCase(-9, 3)]
        [TestCase(4, 0)]
        [TestCase(6, 2)]
        public void SelectionWrapsInBothDirections(int index, int expected)
        {
            Assert.AreEqual(expected, WrapInt.Wrap(index, 0, 4));
        }

        [Test]
        public void FullWidthIntervalDoesNotOverflow()
        {
            Assert.AreEqual(int.MinValue, WrapInt.Wrap(int.MaxValue, int.MinValue, int.MaxValue));
            Assert.AreEqual(2147483648L, GreatestCommonDivisor.Compute(int.MinValue, 0));
        }

        [Test]
        public void PowerOfTwoMustFitInASignedInteger()
        {
            const int largest = 1 << 30;
            Assert.AreEqual(largest, NextPowerOfTwo.Compute(largest));
            Assert.Throws<OverflowException>(() => NextPowerOfTwo.Compute(largest + 1));
        }

        [Test]
        public void HealthBarClampsOverhealingAndNegativeHealth()
        {
            Assert.AreEqual(0.6, RemapDouble.Map(18, 0, 30, 0, 1), 1e-12);
            Assert.AreEqual(0, RemapDouble.Map(-2, 0, 30, 0, 1));
            Assert.AreEqual(1, RemapDouble.Map(32, 0, 30, 0, 1));
        }

        [Test]
        public void DescendingRangesKeepTheirEndpointOrder()
        {
            Assert.AreEqual(25, RemapDouble.Map(75, 100, 0, 0, 100));
            Assert.AreEqual(100, RemapDouble.Map(-1, 100, 0, 0, 100));
            Assert.AreEqual(0, RemapDouble.Map(101, 100, 0, 0, 100));
            Assert.AreEqual(75, RemapDouble.Map(25, 0, 100, 100, 0));
        }

        [Test]
        public void OppositeExtremesStillHaveAFiniteMidpoint()
        {
            const double limit = double.MaxValue;
            Assert.AreEqual(0.5, InverseLerpDouble.Compute(-limit, limit, 0));
            Assert.AreEqual(5, RemapDouble.Map(0, limit, -limit, 0, 10));
            Assert.AreEqual(0, LerpDouble.Interpolate(-limit, limit, 0.5));
        }

        [Test]
        public void RoundingKeepsDirectionWhenTheQuotientUnderflows()
        {
            Assert.AreEqual(-1e300, FloorToMultiple.Round(-1e-300, 1e300));
            Assert.AreEqual(1e300, CeilingToMultiple.Round(1e-300, 1e300));
            Assert.AreEqual(0, FloorToMultiple.Round(1e-300, 1e300));
            Assert.AreEqual(0, CeilingToMultiple.Round(-1e-300, 1e300));
        }

        [Test]
        public void InvalidTargetIsRejectedEvenWhenTheInputIsClamped()
        {
            var error = Assert.Throws<ArgumentOutOfRangeException>(
                () => RemapDouble.Map(-1, 0, 10, 0, double.NaN));
            Assert.AreEqual("targetEnd", error.ParamName);
        }

        [Test]
        public void EmptySourceRangeHasNoScale()
        {
            Assert.Throws<ArgumentException>(() => RemapDouble.Map(1, 1, 1, 0, 10));
            Assert.AreEqual(0, InverseLerpDouble.Compute(1, 1, 5));
        }
    }
}
