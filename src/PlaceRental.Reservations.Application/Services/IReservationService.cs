using PlaceRental.Reservations.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Reservations.Application.Services
{
    public interface IReservationService
    {
        Task<Guid> Add(AddReservationInputModel model);
        Task<List<ReservationViewModel>> GetAllByUser(int userId);
        Task<ReservationDetailsViewModel> GetById(Guid id);
    }

}
