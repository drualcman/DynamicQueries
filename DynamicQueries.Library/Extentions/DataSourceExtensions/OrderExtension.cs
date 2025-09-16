namespace DynamicQueries.Library.Extentions.DataSourceExtensions;
internal static class OrderExtension
{
    /*
     * source
     * .OrderBy|OrderByDescending(p => p.Property1)
     * .ThenBy|ThenByDescending(p => p.Property2)
     */
    public static DataSource AddOrders(this DataSource dataSource, OrderDto[] orderings)
    {
        DataSource result = dataSource;
        if(orderings?.Length > 0)
        {
            // p
            //ParameterExpression parameter = Expression.Parameter(dataSource.ElementType, "p");
            ParameterExpression parameter = dataSource.Parameter;
            for(int i = 0; i < orderings.Length; i++)
            {
                PropertyInfo property = dataSource.GetPropertyInfo(orderings[i].FieldName) ??
                    throw new ArgumentException($"Property '{orderings[i].FieldName}' not found.");
                //p.property
                MemberExpression propertyAccess = Expression.Property(parameter, property);
                //p => p.property
                LambdaExpression orderByLambda = Expression.Lambda(propertyAccess, parameter);

                bool isDescending = (orderings[i].OrderType ?? "").Equals("desc", StringComparison.OrdinalIgnoreCase);
                //OrderBy|OrderByDescending|ThenBy|ThenByDescending
                MethodInfo method = QueriableHelper.GetOrderMethodInfo(i, isDescending, dataSource.ElementType, property.PropertyType);
                //source
                // .OrderBy | OrderByDescending(p => p.Property1)
                // .ThenBy | ThenByDescending(p => p.Property2)
                result.Queriable = (IQueryable)method.Invoke(null, [result.Queriable, orderByLambda]);
            }
        }
        return result;
    }
}
