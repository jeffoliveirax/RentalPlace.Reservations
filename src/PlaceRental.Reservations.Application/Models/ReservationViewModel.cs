using PlaceRental.Reservations.Core.Entities;

namespace PlaceRental.Reservations.Application.Models
{
    public class ReservationViewModel
    {
        public ReservationViewModel(Reservation reservation)
        {
            Place = reservation.Place.Title;
            StartDate = reservation.StartDate;
            EndDate = reservation.EndDate;
        }

        public string Place { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
    }


}
