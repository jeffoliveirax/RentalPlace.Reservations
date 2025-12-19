using PlaceRental.Reservations.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Reservations.Application.Models
{
    public class AddReservationInputModel
    {
        public int IdUser { get; set; }
        public string FullName { get; set; }
        public int IdPlace { get; set; }
        public string Title { get; set; }
        public string FullAddress { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Reservation ToEntity()
            => new Reservation(new Customer(IdUser, FullName), new Place(IdPlace, Title, FullAddress), StartDate, EndDate, "");
    }
}
