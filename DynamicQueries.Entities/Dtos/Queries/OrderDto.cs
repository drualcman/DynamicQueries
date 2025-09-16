namespace DynamicQueries.Entities.Dtos.Queries;
// order by baseprice
// order by baseprice desc
public class OrderDto(string fieldName, string orderType)
{
    public string FieldName => fieldName;
    public string OrderType => orderType;
}
