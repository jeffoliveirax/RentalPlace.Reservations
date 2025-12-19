namespace PlaceRental.Reservations.Core.Entities
{
    public class Customer
    {
        public Customer(int id, string fullName)
        {
            Id = id;
            FullName = fullName;
        }

        public int Id { get; private set; }
        public string FullName { get; private set; }
    }
}
