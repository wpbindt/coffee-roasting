using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CoffeeRoasting.Server;

public static class RequiresTenantExtensions
{
    public static RouteHandlerBuilder RequiresTenant<TTenant>(this RouteHandlerBuilder builder)
    {
        return builder.AddOpenApiOperationTransformer((operation, _, _) =>
        {
            operation.Parameters ??= [];
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = TenantHeader.Name,
                In = ParameterLocation.Header,
                Required = true,
                Schema = SchemaFor(typeof(TTenant)),
            });

            return Task.CompletedTask;
        });
    }

    private static OpenApiSchema SchemaFor(Type tenant)
    {
        if (tenant == typeof(Guid))
        {
            return new OpenApiSchema { Type = JsonSchemaType.String, Format = "uuid" };
        }

        if (tenant == typeof(int))
        {
            return new OpenApiSchema { Type = JsonSchemaType.Integer, Format = "int32" };
        }

        return new OpenApiSchema { Type = JsonSchemaType.String };
    }
}
