namespace Microsoft.Extensions.DependencyInjection;
public static class DependencyInjection
{
    public static IServiceCollection AddDynamicQueryServices(this IServiceCollection services)
    {
        services.AddScoped<IExececuteQueryController, ExecuteQueryController>();
        services.AddScoped<IExecuteQueryInputPort, ExecuteQueryInteractor>();
        services.AddScoped<IGetMetadataController, GetMetadataController>();
        services.AddScoped<IGetMetadataInputPort, GetMetadataInteractor>();
        return services;
    }
}
