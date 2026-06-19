namespace YapayZekaEntegrasyonu.Models
{
    public class ArticleListViewModel
    {
        public int ArticleId { get; set; }
        public string Title { get; set; }
        public string Kategori { get; set; }
        public string Author { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ImageUrl { get; set; }
        public string Icerik { get; set; }
        public int CommentCount { get; set; }
    }
}
