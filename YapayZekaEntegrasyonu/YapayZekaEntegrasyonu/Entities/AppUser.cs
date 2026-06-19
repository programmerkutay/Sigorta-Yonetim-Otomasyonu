using Microsoft.AspNetCore.Identity;

namespace YapayZekaEntegrasyonu.Entities
{
    public class AppUser : IdentityUser
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Aciklama { get; set; }
        public string ImageUrl { get; set; }

        public List<Comment> Comments { get; set; }
        public List<Makale> Makales { get; set; }
        public List<Policy> Policies { get; set; }

        public string? Education { get; set; }
        public string? Sehir { get; set; }
        public string? Title { get; set; }

    }
}
