namespace YapayZekaEntegrasyonu.Entities
{
    public class Comment
    {
        public int CommentId { get; set; }
        public string CommentDetail { get; set; }
        public DateTime CommentDate { get; set; }

        public AppUser AppUser { get; set; }
        public string AppUserId { get; set; }

        public int MakaleId { get; set; }
        public Makale Makale { get; set; }
        public string? CommentStatus { get; set; }
    }
}
