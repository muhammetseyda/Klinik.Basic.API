using FluentValidation;
using Klinik.Basic.API.Infarastructure.Persistence.Context;
using Klinik.Basic.API.Shared;
using Mapster;
using MapsterMapper;
using MediatR;

namespace Klinik.Basic.API.Features.Clinic.CreateClinic
{
    public class CreateClinicCommandHandler : IRequestHandler<CreateClinicCommand, ResultDto<CreateClinicResponse>>
    {
        private readonly AppDbcontext _context;
        private readonly IValidator<CreateClinicCommand> _validator;
        private readonly IMapper _mapper;

        public CreateClinicCommandHandler(AppDbcontext context, IValidator<CreateClinicCommand> validator, IMapper mapper)
        {
            _context = context;
            _validator = validator;
            _mapper = mapper;
        }

        public async Task<ResultDto<CreateClinicResponse>> Handle(CreateClinicCommand request, CancellationToken cancellationToken)
        {
            try
            {
                //validasyon
                var validate = await _validator.ValidateAsync(request);
                if (!validate.IsValid)
                {
                    return new ResultDto<CreateClinicResponse>
                    {
                        Success = false,
                        Error = "VALIDATION-ERROR",
                        Message =string.Join(',', validate.Errors.Select(x => x.ErrorMessage).ToList())
                    };
                }
                //mapping
                Domain.Entities.Clinic? clinic = _mapper.Map<CreateClinicCommand, Domain.Entities.Clinic>(request);

                //eklem islemini yapiyoruz
                await _context.Clinics.AddAsync(clinic);
                await _context.SaveChangesAsync();

                return new ResultDto<CreateClinicResponse>
                {
                    Success = true,
                    Data = new CreateClinicResponse(clinic.Id),
                    Message = "Klinik basarili bir sekilde olsutruldu."
                };

            }
            catch (Exception ex)
            {
                return new ResultDto<CreateClinicResponse>
                {
                    Success = false,
                    Error = "EXCEPTION",
                    Message = "Bir hata olsutu" + ex.Message
                };
            }
        }
    }
}
