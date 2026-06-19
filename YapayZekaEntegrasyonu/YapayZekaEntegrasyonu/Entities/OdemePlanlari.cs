namespace YapayZekaEntegrasyonu.Entities
{
    public class OdemePlanlari
    {
        public int OdemePlanlariId { get; set; }
        public string Baslik { get; set; }
        public decimal Odeme { get; set; }
        public bool OneCikan { get; set; }
        public List<OdemePlanlari> OdemePlanlariItems { get; set; }
    }
}
