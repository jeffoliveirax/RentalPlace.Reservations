using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using PlaceRental.Reservations.Application.Models;
using PlaceRental.Reservations.Application.Services;

namespace PlaceRental.Reservations.API.Controllers
{
    [ApiController]
    //[Route("api/v{v:apiVersion}/reservations")]
    [Route("api/reservations")]
    [ApiVersion(1)]
    [ApiVersion(2)]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationService _service;
        public ReservationsController(IReservationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Post(AddReservationInputModel model)
        {
            var result = await _service.Add(model);

            return CreatedAtAction(nameof(GetById), new { id = result }, model);
        }

        [HttpGet("{id}")]
        [MapToApiVersion(1)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetById(id);

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("{id}")]
        [MapToApiVersion(2)]
        public async Task<IActionResult> GetByIdV2(Guid id)
        {
            var result = await _service.GetById(id);

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllByUser(int userId)
        {
            var result = await _service.GetAllByUser(userId);

            return Ok(result);
        }
    }

}
