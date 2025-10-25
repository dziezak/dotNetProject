using LoanHubAPI.Models;

namespace LoanHubAPI.Repositories
{
    public interface ILoanOfferRepository
    {
        IEnumerable<LoanOffer> GetAll();
        LoanOffer? GetById(int id);
        void Add(LoanOffer offer);
        bool Update(LoanOffer offer);
        bool Delete(int id);
    }
}
