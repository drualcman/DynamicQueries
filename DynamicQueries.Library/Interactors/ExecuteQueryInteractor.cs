namespace DynamicQueries.Library.Interactors;
internal class ExecuteQueryInteractor(IRepository repository) : IExecuteQueryInputPort
{
    public async Task<IEnumerable<ExpandoObject>> HandleQueryAsync(QueryDto queryDto)
    {
        await Task.Delay(1);
        IEnumerable<ExpandoObject> result = [];

        DataSource dataSource = repository.GetDataSourceByName(queryDto.DataSource);
        if(dataSource is not null)
        {
            /*
             * Pizza: Id, Name, BasePrice, ImageUrl
             * IQueriable<PizzaDto> query =
             * Pizzas.Select(
             *  p => new object[] { p.Name, p.BasePrice }
             * )    
             * IQueriable<PizzaDto> query =
             * Pizzas.Select(
             *  p => new [ p.Name, p.BasePrice ]
             * )
             */

            SeelctFieldsResult selectResult = dataSource
                .AddFilters(queryDto.Filters)
                .AddOrders(queryDto.Orders)
                .AddSelectedFields(queryDto.FieldNames);

            var data = await repository.GetDataAsync(selectResult.Queriable);
            result = data.ConvertToExpando(selectResult.Properties);
        }
        return result;
    }
}
