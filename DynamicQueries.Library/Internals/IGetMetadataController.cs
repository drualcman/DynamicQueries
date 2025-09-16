namespace DynamicQueries.Library.Internals;
internal interface IGetMetadataController
{
    Task<HandleRequestResult<SchemaMetadataDto>> HandleRequestAsync();
}
