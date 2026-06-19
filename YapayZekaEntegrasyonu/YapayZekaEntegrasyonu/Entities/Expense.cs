namespace YapayZekaEntegrasyonu.Entities
{
    public class Expense
    {
        public int ExpenseId { get; set; }
        public string NameSurname { get; set; }
        public string Detay { get; set; }
        public decimal Miktar { get; set; }
        public DateTime ExpenseDate { get; set; }
    }
}
