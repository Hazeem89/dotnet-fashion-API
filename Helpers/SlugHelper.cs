using System.Text;
using System.Text.RegularExpressions;

namespace FreakyFashion.Helpers
{
    public static class SlugHelper
    {
        public static string GenerateSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Convert to lowercase
            text = text.ToLowerInvariant();

            // Remove special characters and accents
            text = RemoveAccents(text);

            // Replace spaces and underscores with hyphens
            text = Regex.Replace(text, @"[\s_]+", "-");

            // Remove invalid characters (keep only alphanumeric and hyphens)
            text = Regex.Replace(text, @"[^a-z0-9\-]", "");

            // Remove duplicate hyphens
            text = Regex.Replace(text, @"-+", "-");

            // Trim hyphens from start and end
            text = text.Trim('-');

            return text;
        }

        private static string RemoveAccents(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}


//**Usage Examples: **
//-"Black T-Shirt" ? "black-t-shirt"
//- "Men's Clothing!!!" ? "mens-clothing"
//- "T-Shirts" ? "t-shirts"

