using System.Text;

namespace AdvertisingPlatforms.API.Services
{
    public static class LocationHelpers
    {
        public static IEnumerable<string> GetAllPrefixes(string location)
        {
            var locationParts = location.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var sb = new StringBuilder();
            sb.Append('/');

            yield return sb.ToString();

            foreach (var locationPart in locationParts)
            {
                sb.Append(locationPart);
                yield return sb.ToString();

                sb.Append('/');
            }
        }

        public static string NormalizeLocation(string location)
        {
            if (string.IsNullOrWhiteSpace(location)) return "";

            var normalized = location.Trim().Replace("//", "/");
            if (!normalized.StartsWith('/'))
            {
                normalized = "/" + normalized;
            }
            if (normalized.EndsWith('/') && normalized.Length > 1)
            {
                normalized = normalized.TrimEnd('/');
            }

            return normalized;
        }
    }
}
