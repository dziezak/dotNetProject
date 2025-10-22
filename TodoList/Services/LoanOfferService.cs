using LoanHubAPI.Models;

namespace LoanHubAPI.Services
{
    public class LoanOfferService
    {
        private readonly List<LoanOffer> _offers = new()
        {
            new LoanOffer { Id = 1, BankName = "Bank Alfa", InterestRate = 5.6, MaxAmount = 20000, DurationMonths = 24, Commission = 1.5 },
            new LoanOffer { Id = 2, BankName = "KredytMax", InterestRate = 6.2, MaxAmount = 50000, DurationMonths = 36, Commission = 1.1 },
            new LoanOffer { Id = 3, BankName = "Finanza", InterestRate = 7.0, MaxAmount = 40000, DurationMonths = 48, Commission = 1.8 }
        };

        public IEnumerable<LoanOffer> GetAll() => _offers;

        public LoanOffer? GetById(int id) => _offers.FirstOrDefault(o => o.Id == id);

        public void Add(LoanOffer offer)
        {
            offer.Id = _offers.Max(o => o.Id) + 1;
            _offers.Add(offer);
        }

        public bool Delete(int id)
        {
            var offer = GetById(id);
            if (offer == null) return false;
            _offers.Remove(offer);
            return true;
        }
    }
}
