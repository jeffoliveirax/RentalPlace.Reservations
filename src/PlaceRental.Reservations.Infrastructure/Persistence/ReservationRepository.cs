using MongoDB.Driver;
using PlaceRental.Reservations.Core.Entities;
using PlaceRental.Reservations.Core.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Reservations.Infrastructure.Persistence
{
    internal class ReservationRepository : IReservationRepository
    {
        private readonly IMongoCollection<Reservation> _collection;
        public ReservationRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<Reservation>("reservations");
        }

        public async Task<Guid> Add(Reservation reservation)
        {
            await _collection.InsertOneAsync(reservation);

            return reservation.Id;
        }

        public async Task<List<Reservation>> GetAllByUser(int userId)
        {
            var result = await _collection.FindAsync(o => o.Customer.Id.Equals(userId));

            return result.ToList();
        }

        public async Task<Reservation> GetById(Guid id)
        {
            var result = await _collection.FindAsync(o => o.Id.Equals(id));

            return result.First();
        }

        public async Task HandlePlaceUpdatedAsync(int placeId, string newTitle)
        {
            var filter = Builders<Reservation>.Filter.Eq(r => r.Place.Id, placeId);

            var update = Builders<Reservation>.Update.Set(r => r.Place.Title, newTitle);

            await _collection.UpdateManyAsync(filter, update);
        }
    }
}
