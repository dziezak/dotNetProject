namespace LoanHubAPI.Models
{
    public class LoanOffer
    {
        public int Id { get; set; }
        public string BankName { get; set; } = string.Empty;
        public double InterestRate { get; set; }
        public int MaxAmount { get; set; }
        public int DurationMonths { get; set; }
        public double Commission { get; set; }


    }
}
