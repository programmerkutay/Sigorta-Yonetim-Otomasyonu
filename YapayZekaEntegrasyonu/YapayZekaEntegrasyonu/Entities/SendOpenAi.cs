namespace YapayZekaEntegrasyonu.Entities
{
    public class SendOpenAi
    {
        public int SendOpenAiId { get; set; }
        public string MessageDetail { get; set; }
        public string AliciMail { get; set; }
        public string AliciAdSoyad { get; set; }
        public DateTime SendDate { get; set; }

    }
}
