namespace YapayZekaEntegrasyonu.Entities
{
    public class Kategori
    {
        public int KategoriId { get; set; }
        public string KategoriName { get; set; }
        public List<Makale> Makales{ get; set; }

    }
}
