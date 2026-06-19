namespace YapayZekaEntegrasyonu.Entities
{
    public class OdemePlanlariItem
    {
        public int OdemePlanlariItemId { get; set; }
        public string  Baslik { get; set; }
        public int OdemePlanlariId { get; set; }
        public OdemePlanlari OdemePlanlari { get; set; }
    }
}
