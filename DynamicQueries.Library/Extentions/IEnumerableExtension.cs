namespace DynamicQueries.Library.Extentions;
internal static class IEnumerableExtension
{
    public static IEnumerable<ExpandoObject> ConvertToExpando(this IEnumerable<object[]> data, PropertyInfo[] properties)
    {
        List<ExpandoObject> result = new();
        foreach(var propertyValues in data)
        {
            IDictionary<string, object> expandoDic = new ExpandoObject();
            for(int i = 0; i < properties.Length; i++)
            {
                expandoDic[properties[i].Name] = propertyValues[i];
            }
            result.Add((ExpandoObject)expandoDic);
        }
        return result;
    }
}
