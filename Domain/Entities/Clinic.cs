using Klinik.Basic.API.Domin.Common;
using System.Numerics;

namespace Klinik.Basic.API.Domain.Entities
{
    public class Clinic : BaseEntity
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? FullAddress { get; set; }
        public string City { get; set; } = default!;
        public string Town { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? InstagramUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? TikTokUrl { get; set; }
        public string? YoutubeUrl { get; set; }
        public string? WhatsAppUrl { get; set; }
        public string? LogoUrl { get; set; }
        public string? BannerImageUrl { get; set; }
        public int? Theme { get; set; }
        public string? GoogleMapsLink { get; set; }
        //public ClinicType ClinicType { get; set; }
        //public List<OpeningTime?> OpeningTimes { get; set; } = new();
        //public List<GalleryItem?> GalleryItems { get; set; } = new();
        //public List<Doctor>? Doctors { get; set; }
    }
}
