namespace YapayZekaEntegrasyonu.Entities
{
    public class Revenue
    {
        public int RevenueId { get; set; }
        public string NameSurname { get; set; }
        public decimal Miktar { get; set; }
        public DateTime ProcessDate { get; set; }
        public string Detay { get; set; }
    }
}
