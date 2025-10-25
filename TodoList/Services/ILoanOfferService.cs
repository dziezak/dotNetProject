using LoanHubAPI.Models;

namespace LoanHubAPI.Services
{
    public interface ILoanOfferService
    {
        IEnumerable<LoanOffer> GetAll();
        LoanOffer? GetById(int id);
        void Add(LoanOffer offer);
        bool Update(LoanOffer updatedOffer);
        bool Delete(int id);
    }
}
