using AdvertisingPlatforms.API.Services;

namespace AdvertisingPlatforms.API.Tests
{
    public class LocationHelpersTests
    {
        [Theory]
        [InlineData("/ru/svrd/revda", new[] { "/", "/ru", "/ru/svrd", "/ru/svrd/revda" })]
        [InlineData("/ru", new[] { "/", "/ru" })]
        [InlineData("/", new[] { "/" })]
        public void GetAllPrefixes_VariousPaths_ReturnsCorrectPrefixes(string input, string[] expected)
        {
            // Act
            var result = LocationHelpers.GetAllPrefixes(input);

            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("ru", "/ru")]
        [InlineData("/ru/", "/ru")]
        [InlineData("//ru//svrd//", "/ru/svrd")]
        [InlineData("/", "/")]
        [InlineData("", "")]
        [InlineData(null, "")]
        public void NormalizeLocation_VariousInputs_ReturnsNormalized(string input, string expected)
        {
            // Act
            var result = LocationHelpers.NormalizeLocation(input);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
