using System;
using AWE.BLL;
using Xunit;

namespace AWE.BLL.Tests
{
    /// <summary>
    /// Unit tests for ReportsBLL class.
    /// Tests date validation and report logic.
    /// </summary>
    public class ReportsBLLTests
    {
        private readonly ReportsBLL _reportsBll = new ReportsBLL();

        #region ValidateDateRange Tests - Equivalence Partitioning

        [Fact]
        public void ValidateDateRange_WithValidRange_ReturnsTrue()
        {
            // Arrange - Valid partition: from < to < today
            DateTime from = DateTime.Now.AddDays(-30);
            DateTime to = DateTime.Now.AddDays(-1);

            // Act
            bool result = _reportsBll.ValidateDateRange(from, to);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void ValidateDateRange_WithSameDay_ReturnsTrue()
        {
            // Arrange - BVA: from = to (boundary)
            DateTime sameDay = DateTime.Now.Date;

            // Act
            bool result = _reportsBll.ValidateDateRange(sameDay, sameDay);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void ValidateDateRange_WithFromAfterTo_ReturnsFalse()
        {
            // Arrange - Invalid partition: from > to
            DateTime from = DateTime.Now;
            DateTime to = DateTime.Now.AddDays(-10);

            // Act
            bool result = _reportsBll.ValidateDateRange(from, to);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void ValidateDateRange_WithFutureEndDate_ReturnsFalse()
        {
            // Arrange - Invalid partition: to > today + 1
            DateTime from = DateTime.Now.AddDays(-10);
            DateTime to = DateTime.Now.AddDays(10);

            // Act
            bool result = _reportsBll.ValidateDateRange(from, to);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void ValidateDateRange_WithTodayAsEndDate_ReturnsTrue()
        {
            // Arrange - BVA: to = today (boundary)
            DateTime from = DateTime.Now.AddDays(-7);
            DateTime to = DateTime.Now;

            // Act
            bool result = _reportsBll.ValidateDateRange(from, to);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void ValidateDateRange_WithTomorrowAsEndDate_ReturnsTrue()
        {
            // Arrange - BVA: to = tomorrow (just within valid range)
            DateTime from = DateTime.Now.AddDays(-7);
            DateTime to = DateTime.Now.AddDays(1);

            // Act
            bool result = _reportsBll.ValidateDateRange(from, to);

            // Assert
            Assert.True(result);
        }

        #endregion

        #region Boundary Value Analysis for Date Ranges

        [Fact]
        public void ValidateDateRange_WithMinDate_ReturnsTrue()
        {
            // Arrange - BVA: Very old date
            DateTime from = new DateTime(2020, 1, 1);
            DateTime to = DateTime.Now;

            // Act
            bool result = _reportsBll.ValidateDateRange(from, to);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void ValidateDateRange_WithOneDayRange_ReturnsTrue()
        {
            // Arrange - BVA: Minimum valid range (1 day)
            DateTime from = DateTime.Now.AddDays(-1);
            DateTime to = DateTime.Now;

            // Act
            bool result = _reportsBll.ValidateDateRange(from, to);

            // Assert
            Assert.True(result);
        }

        #endregion
    }
}
