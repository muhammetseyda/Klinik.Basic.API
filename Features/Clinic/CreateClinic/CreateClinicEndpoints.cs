using Carter;
using MediatR;

namespace Klinik.Basic.API.Features.Clinic.CreateClinic
{
    public class CreateClinicEndpoints : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/clinic/create", async (CreateClinicCommand cmd, ISender sender) =>
            {
                var result = await sender.Send(cmd);
                if (result.Success)
                {
                    return Results.Ok(result);
                }
                else
                {
                    return Results.BadRequest(result);
                }
            }).WithDisplayName("ClinicCreate");
        }
    }
}
