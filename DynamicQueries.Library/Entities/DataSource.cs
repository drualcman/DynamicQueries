namespace DynamicQueries.Library.Entities;
// IQueriable<Pizza>: "pizzas", "", typeoff(Pizza), context.Pizzas (asumiendo que es EF)
public class DataSource(string name, string description, Type elementType, IQueryable queriable, DataSourcePropertyInfo[] properties)
{
    public string Name => name;
    public string Description => description;
    public Type ElementType => elementType;
    public IQueryable Queriable { get; set; } = queriable;
    public DataSourcePropertyInfo[] Properties => properties;
    public ParameterExpression Parameter => Expression.Parameter(elementType, "p");

    public PropertyInfo GetPropertyInfo(string name) =>
        ElementType.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

    public PropertyInfo[] GetPropertiesInfo() =>
        [.. Properties.Select(p => GetPropertyInfo(p.Name))];
}
