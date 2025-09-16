namespace DynamicQueries.Entities.Dtos.Queries;
public class QueryDto(string dataSource, string[] fieldNames, FilterDto[] filters, OrderDto[] orders)
{
    public string DataSource => dataSource;
    public string[] FieldNames => fieldNames;
    public FilterDto[] Filters => filters;
    public OrderDto[] Orders => orders;
}
