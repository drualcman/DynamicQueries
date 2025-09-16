using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace DynamicQueries.Library;
public static class EndpointMapper
{
    public static IEndpointRouteBuilder UseDynamicQueriesEndpoints(this IEndpointRouteBuilder builder, string pattern = "/query")
    {
        builder.MapPost(pattern, async (QueryDto query, IExececuteQueryController controller) =>
        {
            IResult result;
            var queryResult = await controller.HandleRequestAsync(query);
            if (queryResult.Success)
                result = TypedResults.Ok(queryResult.SuccessValue);
            else
                result = TypedResults.Problem(queryResult.ErrorMessage);
            return result;
        })
        .Produces<IEnumerable<ExpandoObject>>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);
        return builder;
    }

    public static IEndpointRouteBuilder UseDynamicQueriesMetadataEndpoints(this IEndpointRouteBuilder builder, string pattern = "/metadata")
    {
        builder.MapGet(pattern, async (IGetMetadataController controller) =>
        {
            IResult result;
            var queryResult = await controller.HandleRequestAsync();
            if (queryResult.Success)
                result = TypedResults.Ok(queryResult.SuccessValue);
            else
                result = TypedResults.Problem(queryResult.ErrorMessage);
            return result;
        })
        .Produces<SchemaMetadataDto>(StatusCodes.Status200OK)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);
        return builder;
    }
}
