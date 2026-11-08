using CoffeeRoasting.Backend.Infrastructure;
using Microsoft.OpenApi;

namespace CoffeeRoasting.Backend.Api;

public static class RequiresRoasterExtensions
{
    public static TBuilder RequiresRoaster<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder =>
        builder.AddOpenApiOperationTransformer((operation, _, _) =>
        {
            operation.Parameters ??= [];
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = RoasterFromRequestHeader.Header,
                In = ParameterLocation.Header,
                Required = true,
                Schema = new OpenApiSchema { Type = JsonSchemaType.Integer, Format = "int32" },
            });

            return Task.CompletedTask;
        });
}
