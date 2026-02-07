using Mapster;

namespace Klinik.Basic.API.Features.Clinic.CreateClinic
{
    public static class CreateClinicMapping 
    {
        public static TypeAdapterConfig Register()
        {
            var config = new TypeAdapterConfig();
            config.NewConfig<CreateClinicCommand, Domain.Entities.Clinic>();
            //config.NewConfig<CreateClinicCommand, Domain.Entities.Clinic>()
            //    .Map(dest => dest.UserId, src => src.UserId)
            //    .Map(dest => dest.Name, src => src.Name)
            //    .Map(dest => dest.Description, src => src.Description)
            //    .Map(dest => dest.FullAddress, src => src.FullAddress)
            //    .Map(dest => dest.City, src => src.City)
            //    .Map(dest => dest.Town, src => src.Town)
            //    .Map(dest => dest.PhoneNumber, src => src.PhoneNumber)
            //    .Map(dest => dest.Email, src => src.Email);

            return config;
        }
    }
}
