namespace DynamicQueries.Library.Controllers;
internal class GetMetadataController(IGetMetadataInputPort inputPort) : IGetMetadataController
{
    public Task<HandleRequestResult<SchemaMetadataDto>> HandleRequestAsync()
    {
        HandleRequestResult<SchemaMetadataDto> result;

        try
        {
            var data = inputPort.GetMetadataSourcesMetadata();
            result = new HandleRequestResult<SchemaMetadataDto>(data);
        }
        catch (Exception ex)
        {
            result = new(ex.Message);
        }
        return Task.FromResult(result);
    }
}
