namespace DynamicQueries.Library.Helpers.Metadata;
internal static class OperatorsSupportHelper
{
    public static Dictionary<string, OperatorSupportDto> GetSupportedOperators() =>
        new()
        {
            ["string"] = new OperatorSupportDto(["==", "!=", "contains"], caseInsensitive: true),
            ["decimal"] = new OperatorSupportDto(["==", "!=", ">", ">=", "<", "<="]),
            ["int"] = new OperatorSupportDto(["==", "!=", ">", ">=", "<", "<="]),
            ["bool"] = new OperatorSupportDto(["==", "!="])
        };
}
