namespace DynamicQueries.Library.Extentions.DataSourceExtensions;
internal static class WhereExtension
{
    /*
     * source
     * .Where(
     *  p=> p.FilterProperty1 condition value [&& ||],
     *      p.FilterProperty2 condition value
     * )
     */
    public static DataSource AddFilters(this DataSource dataSource, FilterDto[] filters)
    {
        DataSource result = dataSource;

        if(filters?.Length > 0)
        {
            //p                                                    
            //ParameterExpression parameter = Expression.Parameter(dataSource.ElementType, "p");
            ParameterExpression parameter = dataSource.Parameter;
            Expression filterExpressions = null;
            int filtersCount = filters.Length;
            for(int i = 0; i < filtersCount; i++)
            {

                Expression filterExpression = parameter
                    .MakePropertyFilterExpression(filters[i].FieldName, filters[i].Operation, filters[i].Value);
                if(i == 0)
                {
                    filterExpressions = filterExpression;
                }
                else
                {
                    filterExpressions = filterExpressions.MakeJoinExpression(filters[i - 1].JoinWithNext, filterExpression);
                }
            }
            //p=> p.FilterProperty1 condition value [&& ||]
            //p=> filterExpressions
            //Expression.Lambda<Func<T, bool>>(p=> filterExpressions)
            LambdaExpression lambda = parameter.MakeFuncLambdaExpression(filterExpressions, typeof(bool));
            MethodInfo whereMethod = QueriableHelper.GetWhereMethodInfo(dataSource.ElementType);
            result.Queriable = (IQueryable)whereMethod.Invoke(null, [dataSource.Queriable, lambda]);
        }

        return result;
    }
}
