var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddScoped<IRepository, Repository>();
builder.Services.AddDynamicQueryServices();
builder.Services.AddWebApiDocumentator(options =>
{
    options.ApiName = "Dynamic Queries";
    options.Description = "Ejemplo de como hacer consultas";
    options.Version = "v1";
    options.DocsBaseUrl = "docs";
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseWebApiDocumentator();
app.UseDynamicQueriesEndpoints();
app.UseDynamicQueriesMetadataEndpoints();
//app.MapPost("/query", async (QueryDto query, IExececuteQueryController controller) =>
//{
//    IResult result;
//    var queryResult = await controller.HandleRequestAsync(query);
//    if(queryResult.Success)
//        result = TypedResults.Ok(queryResult.SuccessValue);
//    else
//        result = TypedResults.Problem(queryResult.ErrorMessage);
//    return result;
//})
//        .Produces<IEnumerable<ExpandoObject>>(StatusCodes.Status200OK)
//        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);
await app.RunAsync();
