using System;
using System.Globalization;
using System.Threading;
using NUnit.Framework;

namespace Fossing.Utilities.Tests
{
    public class TextAndTimeTests
    {
        [Test]
        public void TextEditsKeepCombiningMarksAndSurrogatePairsIntact()
        {
            const string label = "e\u0301\U0001F600!";
            Assert.AreEqual("e\u0301\U0001F600", TruncateText.Truncate(label, 2));
            Assert.AreEqual("!\U0001F600e\u0301", ReverseText.Reverse(label));
        }

        [Test]
        public void PrintableAsciiHasDistinctLetterDigitAndSymbolRanges()
        {
            for (int code = 0; code <= 127; code++)
            {
                char value = (char)code;
                Assert.AreEqual(char.IsLetterOrDigit(value), IsAsciiAlphaNumeric.Check(value));
                Assert.AreEqual(char.IsPunctuation(value) || char.IsSymbol(value), IsAsciiPunctuation.Check(value));
            }
            Assert.IsFalse(IsAsciiLetter.Check('é'));
        }

        [Test]
        public void AFinalNewlineLeavesAnEmptyLine()
        {
            const string input = "a\r\nb\rc\n";
            CollectionAssert.AreEqual(new[] { "a", "b", "c", "" }, SplitLines.Split(input));
            Assert.AreEqual("a\nb\nc\n", NormalizeLineEndings.Normalize(input, "\n"));
            Assert.AreEqual("a\nb\nc", RemoveBlankLines.Remove(input));
        }

        [Test]
        public void SavedNumbersUseADecimalPointEvenInACommaLocale()
        {
            CultureInfo previous = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
                double value;
                Assert.IsTrue(TryParseInvariantDouble.TryParse("0.125", out value));
                Assert.AreEqual("12.5%", FormatPercentage.Format(value, 1));
                Assert.IsFalse(TryParseInvariantDouble.TryParse("0,125", out value));
                Assert.AreEqual(0, value);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = previous;
            }
        }

        [Test]
        public void TimersDoNotRollOverAfterOneDay()
        {
            var elapsed = new TimeSpan(1, 1, 4, 9);
            Assert.AreEqual("25:04:09", FormatHoursMinutesSeconds.Format(elapsed));
            Assert.AreEqual("1504:09", FormatMinutesSeconds.Format(elapsed));
            Assert.AreEqual("-256204778:48:05", FormatHoursMinutesSeconds.Format(TimeSpan.MinValue));
        }

        [Test]
        public void BackToBackAndEmptyWindowsDoNotOverlap()
        {
            var start = new DateTime(2024, 2, 29);
            var end = start.AddDays(1);
            Assert.IsFalse(DateRangesOverlap.Check(start, end, end, end.AddDays(1)));
            Assert.IsFalse(DateRangesOverlap.Check(start, end, start.AddHours(1), start.AddHours(1)));
            Assert.IsTrue(DateRangesOverlap.Check(start, end, end.AddTicks(-1), end.AddDays(1)));
        }

        [Test]
        public void EndOfMonthHandlesLeapDaysAndTheLastRepresentableDate()
        {
            var february = new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime end = EndOfMonth.Get(february);
            Assert.AreEqual(29, end.Day);
            Assert.AreEqual(DateTimeKind.Utc, end.Kind);
            Assert.AreEqual(february.AddMonths(1), end.AddTicks(1));
            Assert.AreEqual(DateTime.MaxValue, EndOfMonth.Get(DateTime.MaxValue));
        }
    }
}
