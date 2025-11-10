using DogsHouseService.Models.QueryParameters;

namespace DogsHouseService.Tests.UnitTests
{
    public class PaginationParamsTests
    {
        private const int MaxPageSize = 50;
        private const int DefaultPageSize = 10;
        private const int DefaultPageNumber = 1;


        [Fact]
        public void PageSize_WhenNotSet_ReturnsDefaultValue()
        {
            var parameters = new PaginationParams();

            Assert.Equal(DefaultPageSize, parameters.PageSize);
        }

        [Fact]
        public void PageNumber_WhenNotSet_ReturnsDefaultValue()
        {
            var parameters = new PaginationParams();

            Assert.Equal(DefaultPageNumber, parameters.PageNumber);
        }

        [Fact]
        public void PageSize_WhenSetBelowMax_SetsValueCorrectly()
        {
            var parameters = new PaginationParams();
            int testValue = 20;

            parameters.PageSize = testValue;

            Assert.Equal(testValue, parameters.PageSize);
        }

        [Fact]
        public void PageSize_WhenSetAboveMax_ClampsToMaxPageSize()
        {
            var parameters = new PaginationParams();
            int testValue = 100;

            parameters.PageSize = testValue;

            Assert.Equal(MaxPageSize, parameters.PageSize);
        }

        [Fact]
        public void PageSize_WhenSetToMax_SetsValueCorrectly()
        {
            var parameters = new PaginationParams();

            parameters.PageSize = MaxPageSize;

            Assert.Equal(MaxPageSize, parameters.PageSize);
        }
    }
}
