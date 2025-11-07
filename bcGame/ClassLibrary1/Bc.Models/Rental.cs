namespace Bc.Models
{
    public class Rental
    {
        public int RentalID { get; set; }

        
        public int CustomerID { get; set; }
        public int StaffID { get; set; }
        public int GameStockID { get; set; }
        public int PaymentMethodID { get; set; }

        public DateTime RentalDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalCost { get; set; }
        public decimal LateFee { get; set; }

        
        public Customer? Customer { get; set; } = null!;
        public Staff? Staff { get; set; } = null!;
        public GameStock? GameStock { get; set; } = null!;
        public PaymentMethod? PaymentMethod { get; set; } = null!;
    }
}
