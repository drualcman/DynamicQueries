namespace DynamicQueries.Entities.Dtos.Metadata;
public class SchemaMetadataDto(
    Dictionary<string, OperatorSupportDto> operatorSupport,
    Dictionary<string, string> orderKeywords,
    List<DataSourceInfoDto> dataSources,
    object inputSchema)
{
    public Dictionary<string, OperatorSupportDto> OperatorSupport => operatorSupport;
    public Dictionary<string, string> OrderKeywords => orderKeywords;
    public List<DataSourceInfoDto> DataSources => dataSources;
    public object InputSchema => inputSchema;

}
