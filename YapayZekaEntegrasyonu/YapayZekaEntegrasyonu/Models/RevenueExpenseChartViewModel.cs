namespace YapayZekaEntegrasyonu.Models
{
    public class RevenueExpenseChartViewModel
    {
        public List<string> Aylars { get; set; }
        public List<decimal> revenueTotals { get; set; }
        public List<decimal> expenseTotals { get; set; }
    }
}
