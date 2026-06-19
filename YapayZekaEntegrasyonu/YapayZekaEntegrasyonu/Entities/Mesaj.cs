namespace YapayZekaEntegrasyonu.Entities
{
    public class Mesaj
    {
        public int MesajId { get; set; }
        public string AdSoyad { get; set; }
        public string Konu { get; set; }
        public string Email { get; set; }
        public string MesajDetay { get; set; }
        public string? OncelikPriority { get; set; }
        public string? AiKategori { get; set; }
        public DateTime GonderiTarihi { get; set; }
        public bool OkunduBilgisi { get; set; }
    }
}

