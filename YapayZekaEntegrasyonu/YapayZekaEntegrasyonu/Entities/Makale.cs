using System.ComponentModel;

namespace YapayZekaEntegrasyonu.Entities
{
    public class Makale // article
    {
        public int MakaleId { get; set; }
        public string Baslik { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public string Icerik { get; set; }
        public string KapakImageUrl { get; set; }
        public string AnaKapakImageUrl { get; set; }
        public int KategoriId { get; set; }

        public Kategori Kategori { get; set; }
        public List<Comment> Comments { get; set; }

        public string? AppUserId { get; set; }
        public AppUser AppUser { get; set; }

        public string Status { get; set; } = "Onay Bekliyor";   
        public string Period { get; set; } = "Standart Yayın";  
    }
}