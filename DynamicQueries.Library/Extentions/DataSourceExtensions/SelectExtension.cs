namespace DynamicQueries.Library.Extentions.DataSourceExtensions;
internal static class SelectExtension
{
    /*
     * source
     * .Select(p => new object[] { p.Property1, p.Property2, ..., p.PropertyN})
     */

    public static SeelctFieldsResult AddSelectedFields(this DataSource dataSource, string[] fieldNames)
    {
        // primero obtener la p
        // p =>
        //ParameterExpression parameter = Expression.Parameter(dataSource.ElementType, "p");
        ParameterExpression parameter = dataSource.Parameter;
        PropertyInfo[] properties;
        if(fieldNames?.Length > 0)
            properties = fieldNames.Select(dataSource.GetPropertyInfo).Where(p => p is not null).ToArray();
        else
            properties = dataSource.GetPropertiesInfo();
        //{ p.Property1, p.Property2, ..., p.PropertyN}
        IEnumerable<UnaryExpression> bindings = properties.Select(p =>
        {
            MemberExpression propertyAccess = Expression.Property(parameter, p);
            UnaryExpression bindingExpression;
            if(p.PropertyType == typeof(double))
            {
                bindingExpression = Expression.Convert(propertyAccess, typeof(decimal));
                bindingExpression = Expression.Convert(bindingExpression, typeof(object));
            }
            else
                bindingExpression = Expression.Convert(propertyAccess, typeof(object));
            return bindingExpression;
        });
        //new object[] { p.Property1, p.Property2, ..., p.PropertyN}
        NewArrayExpression newArray = Expression.NewArrayInit(typeof(object), bindings);
        //Func<ElementType, object[]>
        Type lambdaType = typeof(Func<,>).MakeGenericType(dataSource.ElementType, typeof(object[]));
        //p => new object[] { p.Property1, p.Property2, ..., p.PropertyN}
        LambdaExpression lambda = Expression.Lambda(lambdaType, newArray, parameter);
        //.Select<T, V>
        MethodInfo selectMethod = QueriableHelper.GetSelectMethodInfo(dataSource.ElementType, typeof(object[]));

        //Queriable.Select<T, V>(p => new object[] { p.Property1, p.Property2, ..., p.PropertyN})
        IQueryable<object[]> queriableResult = (IQueryable<object[]>)selectMethod.Invoke(null, [dataSource.Queriable, lambda]);

        SeelctFieldsResult result = new();
        result.Properties = properties;

        return new SeelctFieldsResult
        {
            Queriable = queriableResult,
            Properties = properties
        };
    }
}
