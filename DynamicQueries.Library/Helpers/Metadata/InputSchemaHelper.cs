namespace DynamicQueries.Library.Helpers.Metadata;
internal static class InputSchemaHelper
{
    public static object GetInputSchema() => new
    {
        type = "object",
        properties = new
        {
            dataSource = new
            {
                type = "object",
                description = "Nombre de la fuente de datos a consultar"
            },
            fieldsName = new
            {
                type = "array",
                items = new { type = "string" },
                description = "Campos a seleccionar (opcional)"
            },
            filters = new
            {
                type = "array",
                items = new
                {
                    type = "object",
                    properties = new
                    {
                        fieldName = new
                        {
                            type = "string",
                            description = "Campo sobre el cual se aplicara el filtro."
                        },
                        operation = new
                        {
                            type = "string",
                            @enum = new[]
                            {
                                ">", ">=", "<", "<=", "==", "!=", "contains"
                            },
                            description = "Operadores disponibles."
                        },
                        value = new
                        {
                            type = "string",
                            description = "Valor del filtro a aplicar."
                        },
                        joinWithNext = new
                        {
                            type = "string",
                            @enum = new[] { "and", "or" },
                            description = "Valor opciones para unir el siguiente filtro."
                        }
                    },
                    required = new[] { "fieldName", "operation", "value" }
                },
                description = "Filtros de la consulta.",
            },
            orders = new
            {
                type = "array",
                items = new
                {
                    type = "object",
                    propperties = new
                    {
                        fieldName = new
                        {
                            type = "string",
                            description = "Campo sobre el cual se ordenara."
                        },
                        orderType = new
                        {
                            type = "string",
                            @enum = new[] { "asc", "desc" },
                            description = "Direccion del ordenamiento (ascendente o descendente)."
                        }
                    },
                    required = new[] { "fieldName" }
                },
                description = "Campos sobre los cuales se aplica el ordenadmiento"
            }
        },
        required = new[] { "dataSource" }
    };
}
