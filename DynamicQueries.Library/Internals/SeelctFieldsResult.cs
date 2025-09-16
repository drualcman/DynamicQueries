namespace DynamicQueries.Library.Internals;
internal class SeelctFieldsResult
{
    public PropertyInfo[] Properties { get; set; }
    public IQueryable<object[]> Queriable { get; set; }
}
