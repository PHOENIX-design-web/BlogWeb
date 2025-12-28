using System.Text.RegularExpressions;

namespace BlogWeb.Helpers
{
    public static class RemoveHtmlTagHelper
    {
        public static string RemoveHtmlTag(string input)
        {
            return Regex.Replace(input,"<.*?>|&.*?;",string.Empty);
        }
    }
}
