namespace DynamicQueries.Library.Extentions;
internal static class ExpressionExtension
{
    // p.BasePrice > 100
    public static Expression MakePropertyFilterExpression(this ParameterExpression p, string propertyName, string operation, string value)
    {
        PropertyInfo property = p.Type.GetPropertyByName(propertyName);
        //p.BasePrice
        Expression left = Expression.Property(p, property);
        object typedValue = Convert.ChangeType(value, property.PropertyType);
        Expression right = Expression.Constant(typedValue, property.PropertyType);
        string operationType = operation.ToLowerInvariant();
        ExpressionType expressionType = operationType switch
        {
            "eq" or "==" => ExpressionType.Equal,
            "ne" or "!=" => ExpressionType.NotEqual,
            "gt" or ">" => ExpressionType.GreaterThan,
            "ge" or ">=" => ExpressionType.GreaterThanOrEqual,
            "lt" or "<" => ExpressionType.LessThan,
            "le" or "<=" => ExpressionType.LessThanOrEqual,
            "contains" when property.PropertyType == typeof(string) => ExpressionType.Call,
            _ => throw new NotSupportedException($"Operation '{operation}' is not supported.")
        };
        Expression result;
        if(expressionType == ExpressionType.Call)
        {
            var leftLower = Expression.Call(left, nameof(string.ToLowerInvariant), Type.EmptyTypes);
            var rightLower = Expression.Call(right, nameof(string.ToLowerInvariant), Type.EmptyTypes);
            result = Expression.Call(leftLower, nameof(string.Contains), Type.EmptyTypes, rightLower);
        }
        else
            result = Expression.MakeBinary(expressionType, left, right);
        return result;
    }

    public static Expression MakeJoinExpression(this Expression left, string joinWith, Expression right)
    {
        joinWith = joinWith?.ToUpperInvariant()?.Trim() ?? "AND";
        ExpressionType expressionType = joinWith switch
        {
            "AND" or "&&" => ExpressionType.AndAlso,
            "OR" or "||" => ExpressionType.OrElse,
            _ => throw new ArgumentException($"Unknow JoinWithNext value '{joinWith}.")
        };
        return Expression.MakeBinary(expressionType, left, right);
    }

    public static LambdaExpression MakeFuncLambdaExpression(this ParameterExpression p, Expression body, Type funcReturnType)
    {
        Type lambdaType = typeof(Func<,>).MakeGenericType(p.Type, funcReturnType);
        return Expression.Lambda(lambdaType, body, p);
    }
}
