using Klinik.Basic.API.Shared;
using MediatR;

namespace Klinik.Basic.API.Features.Clinic.CreateClinic
{
    public class CreateClinicCommand : IRequest<ResultDto<CreateClinicResponse>>
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? FullAddress { get; set; }
        public string City { get; set; } = default!;
        public string Town { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
    }
}
