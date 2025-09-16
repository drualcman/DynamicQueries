namespace DynamicQueries.Library.ValueObjects;
public class DataSourcePropertyInfo(string name, string description, Type type)
{
    public string Name => name;
    public string Description => description;
    public Type Type => type;
}
