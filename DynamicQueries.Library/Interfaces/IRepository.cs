namespace DynamicQueries.Library.Interfaces;
public interface IRepository
{
    DataSource GetDataSourceByName(string name);
    IEnumerable<DataSource> GetAllDataSources();
    Task<IEnumerable<object[]>> GetDataAsync(IQueryable<object[]> queriable);
}
