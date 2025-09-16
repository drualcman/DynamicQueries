namespace DynamicQueries.Library.Helpers;
internal static class QueriableHelper
{
    public static MethodInfo GetSelectMethodInfo(Type elementType, Type returnType) =>
        typeof(Queryable)
        .GetMethods()
        .First(m => m.Name == "Select" && m.GetParameters().Length == 2)
        .MakeGenericMethod(elementType, returnType);

    public static MethodInfo GetWhereMethodInfo(Type elementType) =>
        typeof(Queryable)
        .GetMethods()
        .First(m => m.Name == "Where" && m.GetParameters().Length == 2 &&
                    m.GetParameters()[1].ParameterType.IsGenericType &&
                    m.GetParameters()[1].ParameterType.GetGenericTypeDefinition() == typeof(Expression<>))
        .MakeGenericMethod(elementType);

    public static MethodInfo GetOrderMethodInfo(int index, bool isDescending, Type elementType, Type propertyType)
    {
        string methodName = index == 0 ?
            isDescending ? "OrderByDescending" : "OrderBy" :
            isDescending ? "ThenByDescending" : "ThenBy";

        var method = typeof(Queryable)
            .GetMethods()
            .Where(m => m.Name.Equals(methodName, StringComparison.OrdinalIgnoreCase) &&
                        m.GetParameters().Length == 2)
            .Single()
            .MakeGenericMethod(elementType, propertyType);
        return method;
    }
}
