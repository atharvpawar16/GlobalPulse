namespace GlobalPulse.Api.Services;

/// <summary>Pure text helpers used to turn a feed item into an event. No I/O, easy to test.</summary>
public static class EventClassifier
{
    public static string ClassifyCategory(string feedCategory, string title)
    {
        var t = title.ToLowerInvariant();
        if (t.Contains("earthquake") || t.Contains("flood") || t.Contains("wildfire") ||
            t.Contains("hurricane") || t.Contains("tsunami") || feedCategory == "disaster")
            return "disaster";
        if (ContainsWord(t, "war") || t.Contains("attack") || t.Contains("missile") ||
            t.Contains("troops") || t.Contains("conflict") || t.Contains("killed"))
            return "conflict";
        if (t.Contains("cyber") || t.Contains("hack") || t.Contains("breach") || t.Contains("ransomware"))
            return "cyber";
        if (t.Contains("election") || t.Contains("sanction") || t.Contains("president") ||
            t.Contains("parliament") || t.Contains("treaty"))
            return "political";
        return "news";
    }

    public static int GuessSeverity(string title)
    {
        var t = title.ToLowerInvariant();
        if (t.Contains("catastrophic") || t.Contains("mass casualt") || t.Contains("nuclear"))
            return 5;
        if (t.Contains("killed") || t.Contains("dead") || t.Contains("major") || t.Contains("critical"))
            return 4;
        if (t.Contains("attack") || t.Contains("explosion") || t.Contains("crisis"))
            return 3;
        if (t.Contains("warning") || t.Contains("alert") || t.Contains("protest"))
            return 2;
        return 1;
    }

    public static string StripHtml(string html)
    {
        if (string.IsNullOrEmpty(html)) return string.Empty;

        // Drop script/style elements with their contents first: their text is code,
        // not prose, and used to end up inside stored summaries.
        var withoutBlocks = System.Text.RegularExpressions.Regex.Replace(
            html,
            @"<(script|style)\b[^>]*>.*?</\1\s*>",
            " ",
            System.Text.RegularExpressions.RegexOptions.Singleline |
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        // Singleline so a tag broken across lines (RSS descriptions often carry those)
        // is still matched; the old pattern stopped at the newline and leaked markup.
        var withoutTags = System.Text.RegularExpressions.Regex.Replace(
            withoutBlocks, "<[^>]*>", " ", System.Text.RegularExpressions.RegexOptions.Singleline);

        // Feeds escape punctuation; summaries should read "Fish & chips", not "Fish &amp; chips".
        var decoded = System.Net.WebUtility.HtmlDecode(withoutTags);

        // Tags became spaces, so collapse the runs they leave behind.
        return System.Text.RegularExpressions.Regex.Replace(decoded, @"\s+", " ").Trim();
    }

    // "war" must not match inside words like "ransomware" or "software".
    private static bool ContainsWord(string text, string word) =>
        System.Text.RegularExpressions.Regex.IsMatch(text, $@"\b{word}\b");

    public static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];

    // Simple country name extractor from text
    private static readonly string[] _countries = {
        "Afghanistan","Albania","Algeria","Angola","Argentina","Australia","Austria",
        "Bangladesh","Belarus","Belgium","Bolivia","Brazil","Bulgaria","Cambodia",
        "Canada","Chile","China","Colombia","Croatia","Cuba","Czech Republic",
        "Denmark","Egypt","Ethiopia","Finland","France","Germany","Ghana","Greece",
        "Hungary","India","Indonesia","Iran","Iraq","Ireland","Israel","Italy",
        "Japan","Jordan","Kazakhstan","Kenya","Lebanon","Libya","Malaysia","Mexico",
        "Morocco","Myanmar","Netherlands","Nigeria","North Korea","Norway","Pakistan",
        "Palestine","Peru","Philippines","Poland","Portugal","Romania","Russia",
        "Saudi Arabia","Serbia","Somalia","South Africa","South Korea","Spain",
        "Sudan","Sweden","Switzerland","Syria","Taiwan","Thailand","Turkey",
        "Ukraine","United Kingdom","United States","USA","UK","Venezuela","Vietnam",
        "Yemen","Zimbabwe"
    };

    public static string? ExtractCountry(string text)
    {
        foreach (var c in _countries)
            if (text.Contains(c, StringComparison.OrdinalIgnoreCase)) return c;
        return null;
    }
}
