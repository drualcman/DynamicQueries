//namespace DynamicQueries.Library;
//public static class EndpointMapper
//{
//    public static IEndpointRouteBuilder UserDynamicQueriesEndpoints(this IEndpointRouteBuilder builder, string pattern = "/query")
//    {
//        builder.MapPost(pattern, async (QueryDto query, IExececuteQueryController controller) =>
//        {
//            IResult result;
//            var queryResult = await controller.HandleRequestAsync(query);
//            if(queryResult.Success)
//                result = TypedResults.Ok(queryResult.SuccessValue);
//            else
//                result = TypedResults.Problem(queryResult.ErrorMessage);
//            return result;
//        })
//        .Produces<IEnumerable<ExpandoObject>>(StatusCodes.Status200OK)
//        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);
//        return builder;
//    }
//}
