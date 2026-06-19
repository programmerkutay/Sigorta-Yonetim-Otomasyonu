using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Context
{
    public class AIContext : IdentityDbContext<AppUser>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;initial catalog=YapayZekaEntegrasyonuDb;integrated security=true; trust server certificate=true");
        }
        public DbSet<Hakkinda> Hakkimdakilers { get; set; } // s takisinin mantik cercevesine cogulda degil kullanim amacinda kullandim
        public DbSet<HakkimdaMaddeleri> HakkimdakiMaddelers { get; set; } //context sinifi oldugunu daha rahat anlamak icin
        public DbSet<Makale> Makalelers { get; set; }
        public DbSet<Kategori> Kategorilers { get; set; }
        public DbSet<IletisimBilgileri> IletisimBilgileris { get; set; }
        public DbSet<Mesaj> Mesajlars { get; set; }
        public DbSet<OdemePlanlari> OdemePlanlaris { get; set; }
        public DbSet<Hizmetler> Hizmetlers { get; set; }
        public DbSet<Kaydirak> Kaydiraks { get; set; }
        public DbSet<TanitimVideosu> TanitimVideos { get; set; }
        public DbSet<Yorumlar> Yorumlars { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<OdemePlanlariItem> OdemePlanlariItems { get; set; }
        public DbSet<Galeri> Galeris { get; set; }
        public DbSet<SendOpenAi> SendOpenAis { get; set; }
        public DbSet<Revenue> Revenues { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Policy> Policies { get; set; }

    }
}
