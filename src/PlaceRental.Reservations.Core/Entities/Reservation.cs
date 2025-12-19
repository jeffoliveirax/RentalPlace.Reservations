using PlaceRental.Reservations.Core.Enums;

namespace PlaceRental.Reservations.Core.Entities
{
    public class Reservation
    {
        public Reservation(Customer customer, Place place, DateTime startDate, DateTime endDate, string comments)
        {
            Id = Guid.NewGuid();
            Customer = customer;
            Place = place;
            StartDate = startDate;
            EndDate = endDate;
            Comments = comments;

            Status = ReservationStatus.Active;
        }


        public Guid Id { get; private set; }
        public Customer Customer { get; private set; }
        public Place Place { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public ReservationStatus Status { get; private set; }
        public string Comments { get; private set; }
    }
}
