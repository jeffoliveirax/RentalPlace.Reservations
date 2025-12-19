using PlaceRental.Reservations.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Reservations.Core.Repositories
{
    public interface IReservationRepository
    {
        Task<Guid> Add(Reservation reservation);
        Task<List<Reservation>> GetAllByUser(int userId);
        Task<Reservation> GetById(Guid id);
        Task HandlePlaceUpdatedAsync(int placeId, string newTitle);
    }
}
