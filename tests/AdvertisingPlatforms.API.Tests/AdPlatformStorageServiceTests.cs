namespace AdvertisingPlatforms.API.Tests
{
    public class AdPlatformStorageServiceTests
    {
        private readonly AdPlatformStorageService _service;

        public AdPlatformStorageServiceTests()
        {
            _service = new AdPlatformStorageService();
        }
        private Stream CreateStreamFromString(string content)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(content);
            writer.Flush();
            stream.Position = 0;
            return stream;
        }

        [Fact]
        public void LoadDataFromStream_ValidData_LoadsCorrectly()
        {
            // Arrange
            var content = @"Яндекс.Директ:/ru
Ревдинский рабочий:/ru/svrd/revda,/ru/svrd/pervik
Газета уральских москвичей:/ru/msk,/ru/permobl,/ru/chelobl";

            // Act
            _service.Load(CreateStreamFromString(content));
            var resultRu = _service.Find("/ru");
            var resultRevda = _service.Find("/ru/svrd/revda");

            // Assert
            Assert.Contains("Яндекс.Директ", resultRu);
            Assert.Single(resultRu);
            Assert.Contains("Яндекс.Директ", resultRevda);
            Assert.Contains("Ревдинский рабочий", resultRevda);
            Assert.Equal(2, resultRevda.Count());
        }

        [Fact]
        public void FindAdsForLocation_LocationWithMultiplePrefixes_ReturnsAllMatches()
        {
            // Arrange
            var content = @"Яндекс.Директ:/ru
Крутая реклама:/ru/svrd
Ревдинский рабочий:/ru/svrd/revda";
            _service.Load(CreateStreamFromString(content));

            // Act
            var result = _service.Find("/ru/svrd/revda");

            // Assert
            Assert.Equal(3, result.Count());
            Assert.Contains("Яндекс.Директ", result);
            Assert.Contains("Крутая реклама", result);
            Assert.Contains("Ревдинский рабочий", result);
        }

        [Fact]
        public void FindAdsForLocation_NonExistentLocation_ReturnsEmpty()
        {
            // Arrange
            var content = @"Яндекс.Директ:/ru";
            _service.Load(CreateStreamFromString(content));

            // Act
            var result = _service.Find("/non/existent");

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void LoadDataFromStream_InvalidLines_SkipsThem()
        {
            // Arrange
            var content = @"InvalidLineWithoutColon
Яндекс.Директ:/ru
AnotherInvalidLine
Ревдинский рабочий:/ru/svrd";

            // Act & Assert (should not throw)
            var exception = Record.Exception(() =>
                _service.Load(CreateStreamFromString(content)));

            Assert.Null(exception);
        }

        [Fact]
        public void FindAdsForLocation_EmptyLocation_ReturnsEmpty()
        {
            // Act
            var result = _service.Find("");

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void LoadDataFromStream_EmptyFile_DoesNotThrow()
        {
            // Arrange
            var content = "";

            // Act & Assert
            var exception = Record.Exception(() =>
                _service.Load(CreateStreamFromString(content)));

            Assert.Null(exception);
        }
    }
}
