namespace DynamicQueries.Library.Controllers;
internal class ExecuteQueryController(IExecuteQueryInputPort inputPort) : IExececuteQueryController
{
    public async Task<HandleRequestResult<IEnumerable<ExpandoObject>>> HandleRequestAsync(QueryDto queryDto)
    {
        HandleRequestResult<IEnumerable<ExpandoObject>> result;
        try
        {
            var data = await inputPort.HandleQueryAsync(queryDto);
            result = new HandleRequestResult<IEnumerable<ExpandoObject>>(data);
        }
        catch(Exception ex)
        {
            result = new HandleRequestResult<IEnumerable<ExpandoObject>>(ex.Message);
        }
        return result;
    }
}