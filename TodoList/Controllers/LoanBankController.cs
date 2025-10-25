using LoanHubAPI.Models;
using LoanHubAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoanHubAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanOffersController : ControllerBase
    {
        private readonly ILoanOfferService _service;

        public LoanOffersController(ILoanOfferService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<IEnumerable<LoanOffer>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<LoanOffer> GetById(int id)
        {
            var offer = _service.GetById(id);
            if (offer == null)
                return NotFound();
            return Ok(offer);
        }

        [HttpPost]
        public ActionResult<LoanOffer> Add(LoanOffer newOffer)
        {
            _service.Add(newOffer);
            return CreatedAtAction(nameof(GetById), new { id = newOffer.Id }, newOffer);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_service.Delete(id))
                return NotFound();
            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, LoanOffer updatedOffer)
        {
            if (id != updatedOffer.Id)
                return BadRequest("Id w ścieżce i obiekcie muszą być takie same.");

            var result = _service.Update(updatedOffer);
            if (!result)
                return NotFound();

            return NoContent();
        }

    }
}
