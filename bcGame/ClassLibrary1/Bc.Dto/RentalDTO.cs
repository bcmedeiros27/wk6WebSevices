namespace Bc.Dto
{
    public class RentalDTO
    {
        public int RentalID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public int StaffID { get; set; }
        public string StaffName { get; set; } = string.Empty;

        public int GameStockID { get; set; }
        public string TitleName { get; set; } = string.Empty;
        public string PlatformName { get; set; } = string.Empty;

        public int PaymentMethodID { get; set; }
        public string PaymentMethodName { get; set; } = string.Empty;

        public DateTime RentalDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal TotalCost { get; set; }
        public decimal LateFee { get; set; }
    }
}
