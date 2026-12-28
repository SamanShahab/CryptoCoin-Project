namespace WebApplication1.Models
{
    public class DataViewModel
    {
        public UsersModel user { get; set; }
        public List<TransactionModel> trans { get; set; }
        public List<UsersModel>? users { get; set; }
    }
}
