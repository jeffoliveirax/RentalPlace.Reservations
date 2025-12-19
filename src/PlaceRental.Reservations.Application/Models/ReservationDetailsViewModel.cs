using PlaceRental.Reservations.Core.Entities;

namespace PlaceRental.Reservations.Application.Models
{
    public class ReservationDetailsViewModel
    {
        public ReservationDetailsViewModel(Reservation reservation)
        {
            PlaceTitle = reservation.Place.Title;
            FullAddress = reservation.Place.FullAddress;
            CustomerName = reservation.Customer.FullName;
            StartDate = reservation.StartDate;
            EndDate = reservation.EndDate;
        }

        public string PlaceTitle { get; private set; }
        public string FullAddress { get; private set; }
        public string CustomerName { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
    }


}
