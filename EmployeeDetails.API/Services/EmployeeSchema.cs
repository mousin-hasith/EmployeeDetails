using EmployeeDetails.API.Entities;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace EmployeeDetails.API.Services
{
    public class EmployeeSchema : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (context.Type == typeof(Employee))
            {
                schema.Example = new OpenApiObject
                {
                    ["id"] = new OpenApiInteger(1),
                    ["name"] = new OpenApiString("John Doe"),
                    ["email"] = new OpenApiString("john.doe@example.com"),
                    ["phone"] = new OpenApiString("9876543210"),
                    ["department"] = new OpenApiString("Engineering")
                };
            }
        }
    }
}
