using PlaceRental.Reservations.Application.Models;
using PlaceRental.Reservations.Core.Repositories;

namespace PlaceRental.Reservations.Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _repository;
        public ReservationService(IReservationRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Add(AddReservationInputModel model)
        {
            var reservation = model.ToEntity();

            await _repository.Add(reservation);

            return reservation.Id;
        }

        public async Task<List<ReservationViewModel>> GetAllByUser(int userId)
        {
            var reservations = await _repository.GetAllByUser(userId);

            return reservations.Select(r => new ReservationViewModel(r)).ToList();
        }

        public async Task<ReservationDetailsViewModel> GetById(Guid id)
        {
            var reservation = await _repository.GetById(id);

            return new ReservationDetailsViewModel(reservation);
        }
    }

}
