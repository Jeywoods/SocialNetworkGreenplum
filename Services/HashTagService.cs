using System.Text.RegularExpressions;

namespace GreenswampSite.Services
{
    public interface IHashtagService
    {
        List<string> ExtractHashtags(string content);
        string ContentWithHashtagLinks(string content);
    }

    public class HashtagService : IHashtagService
    {
        public List<string> ExtractHashtags(string content)
        {
            if (string.IsNullOrEmpty(content))
                return new List<string>();

            var regex = new Regex(@"#\w+");
            return regex.Matches(content)
                .Cast<Match>()
                .Select(m => m.Value.TrimStart('#'))
                .Distinct()
                .ToList();
        }

        public string ContentWithHashtagLinks(string content)
        {
            if (string.IsNullOrEmpty(content))
                return content;

            return Regex.Replace(content, @"#(\w+)",
                "<a href='/ponds/$1' class='text-swamp-500 hover:text-swamp-700 font-medium'>#$1</a>");
        }
    }
}