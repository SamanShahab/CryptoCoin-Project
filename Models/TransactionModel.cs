using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class TransactionModel
    {
        [Key]
        public int TId { get; set; }
        public string? BankName { get; set; }
        public string? AccountNumber { get; set; }
        public string? SenderAccountNumber { get; set; }
        public string? Reason { get; set; }
        public int Amount { get; set; }
        public int Code { get; set; }
        public DateTime Date { get; set; }
    }
}
