namespace DynamicQueries.Library.Interactors;
internal class GetMetadataInteractor(IRepository repository) : IGetMetadataInputPort
{
    public SchemaMetadataDto GetMetadataSourcesMetadata() =>
        new SchemaMetadataDto(
            OperatorsSupportHelper.GetSupportedOperators(),
            OrderKeywordsHelper.GetOrderKeywords(),
            DataSourceInfoHelper.GetDataSourcesInfo(repository),
            InputSchemaHelper.GetInputSchema());
}
