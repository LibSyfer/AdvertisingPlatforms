using AdvertisingPlatforms.API.Services;
using System.Collections.Concurrent;

namespace AdvertisingPlatforms.API
{
    public class AdPlatformStorageService
    {
        private readonly ConcurrentDictionary<string, HashSet<string>> _adsPlatformByLocation = new();

        public void Load(Stream stream)
        {
            using var reader = new StreamReader(stream);
            var newAdsDict = new Dictionary<string, HashSet<string>>();

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var platformLine = line.Split(':', 2);
                if (platformLine.Length < 2) continue;

                var platformName = platformLine[0].Trim();
                var locationsString = platformLine[1].Trim();

                var locations = locationsString.Split(",", StringSplitOptions.RemoveEmptyEntries);

                foreach (var location in locations)
                {
                    var normalizedLocation = LocationHelpers.NormalizeLocation(location);
                    if (string.IsNullOrEmpty(normalizedLocation)) continue;

                    if (!newAdsDict.TryGetValue(normalizedLocation, out var platforms))
                    {
                        platforms = new HashSet<string>();
                        newAdsDict[normalizedLocation] = platforms;
                    }
                    platforms.Add(platformName);
                }
            }

            _adsPlatformByLocation.Clear();
            foreach (var e in newAdsDict)
            {
                _adsPlatformByLocation[e.Key] = e.Value;
            }
        }

        public IEnumerable<string> Find(string location)
        {
            if (string.IsNullOrEmpty(location)) return Enumerable.Empty<string>();

            var normalizedLocation = LocationHelpers.NormalizeLocation(location);
            if (string.IsNullOrEmpty(location)) return Enumerable.Empty<string>();

            var prefixes = LocationHelpers.GetAllPrefixes(normalizedLocation);
            var resultPlatforms = new HashSet<string>();

            foreach (var prefix in prefixes)
            {
                if (_adsPlatformByLocation.TryGetValue(prefix, out var platforms))
                {
                    resultPlatforms.UnionWith(platforms);
                }
            }

            return resultPlatforms;
        }
    }
}
