namespace DynamicQueries.Library.Internals;
internal interface IExececuteQueryController
{
    Task<HandleRequestResult<IEnumerable<ExpandoObject>>> HandleRequestAsync(QueryDto queryDto);
}
