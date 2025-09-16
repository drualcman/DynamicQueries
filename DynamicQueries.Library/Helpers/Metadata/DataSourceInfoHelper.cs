namespace DynamicQueries.Library.Helpers.Metadata;
internal static class DataSourceInfoHelper
{
    public static List<DataSourceInfoDto> GetDataSourcesInfo(IRepository repository)
    {
        var dataSources = repository.GetAllDataSources();
        var dataSourcesMetada = new List<DataSourceInfoDto>();
        foreach (var dataSource in dataSources)
        {
            dataSourcesMetada.Add(
                new DataSourceInfoDto(dataSource.Name,
                dataSource.Description,
                [.. dataSource.Properties
                    .Select(p => new FieldInfoDto(p.Name, p.Type.Name, p.Description))]
                )
            );
        }
        return dataSourcesMetada;
    }
}
