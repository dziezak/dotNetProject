using LoanHubAPI.Models;
using LoanHubAPI.Repositories;

namespace LoanHubAPI.Services
{
    public class LoanOfferService : ILoanOfferService
    {
        private readonly ILoanOfferRepository _repository;

        public LoanOfferService(ILoanOfferRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<LoanOffer> GetAll() => _repository.GetAll();
        public LoanOffer? GetById(int id) => _repository.GetById(id);
        public void Add(LoanOffer offer) => _repository.Add(offer);
        public bool Update(LoanOffer offer) => _repository.Update(offer);
        public bool Delete(int id) => _repository.Delete(id);
    }
}
