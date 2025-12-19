namespace PlaceRental.Reservations.Core.Entities
{
    public class Place
    {
        public Place(int id, string title, string fullAddres)
        {
            Id = id;
            Title = title;
            FullAddress = fullAddres;
        }

        public int Id { get; private set; }
        public string Title { get; private set; }
        public string FullAddress { get; private set; }
    }
}
