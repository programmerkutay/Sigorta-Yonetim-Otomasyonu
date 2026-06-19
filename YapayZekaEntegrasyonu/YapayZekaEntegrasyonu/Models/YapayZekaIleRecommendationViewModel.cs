namespace YapayZekaEntegrasyonu.Models
{
    public class YapayZekaIleRecommendationViewModel
    {
        public int? Yas { get; set; }
        public string? Occupation { get; set; }
        public string? Sehir { get; set; }
        public string? MaritalStatus { get; set; }
        public int? CocukSayisi { get; set; }
        public string? SeyahatSikligi { get; set; }
        public decimal? AylikKazanc { get; set; }
        public bool KronikHastalikVarMi { get; set; }
        public string? KronikHastalikDetayi { get; set; }
        public string? CoveragePriority { get; set; }

        public string? RecommendedPackage { get; set; }
        public string? SecondBestPackage { get; set; }
        public string? AnalysisText { get; set; }


        public string? onerilenPaket { get; set; }
        public string? ikinciSecenek { get; set; }
        public string? neden { get; set; }
    }
}

