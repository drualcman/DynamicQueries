namespace DynamicQueries.Library.Helpers.Metadata;
internal static class OrderKeywordsHelper
{
    public static Dictionary<string, string> GetOrderKeywords() =>
        new()
        {
            ["ascending"] = "asc",
            ["descending"] = "desc"
        };
}
