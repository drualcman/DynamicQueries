namespace DynamicQueries.Library.Extentions;
internal static class TypeExtensions
{
    public static PropertyInfo GetPropertyByName(this Type type, string name)
    {
        PropertyInfo property = type.GetProperties()
            .FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        if(property == null)
            throw new ArgumentException($"Property '{name}' not found.");
        return property;
    }
}
