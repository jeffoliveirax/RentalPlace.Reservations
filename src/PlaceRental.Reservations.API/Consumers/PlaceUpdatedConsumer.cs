
using Newtonsoft.Json;
using PlaceRental.Reservations.API.Consumers.Models;
using PlaceRental.Reservations.Core.Repositories;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Runtime.InteropServices;
using System.Text;

namespace PlaceRental.Reservations.API.Consumers
{
    public class PlaceUpdatedConsumer : IHostedService
    {
        private readonly IModel _channel;

        const string PLACE_UPDATED_QUEUE = "place-updated";

        public IServiceProvider Provider { get; }

        public PlaceUpdatedConsumer(IServiceProvider provider)
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost"
            };

            var connection = factory.CreateConnection("consumer-reservation-placeupdated");

            _channel = connection.CreateModel();

            Provider = provider;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            var consumer = new EventingBasicConsumer(_channel);

            consumer.Received += async (sender, eventArgs) =>
            {
                var contentArray = eventArgs.Body.ToArray();
                var contentString = Encoding.UTF8.GetString(contentArray);

                var @event = JsonConvert.DeserializeObject<PlaceUpdated>(contentString);

                Console.WriteLine($"Message Received: {contentString}");

                using (var scope = Provider.CreateScope())
                {
                    var repository = scope.ServiceProvider.GetRequiredService<IReservationRepository>();

                    await repository.HandlePlaceUpdatedAsync(@event.Id, @event.Title);
                }

                _channel.BasicAck(eventArgs.DeliveryTag, false);
            };

            _channel.BasicConsume(PLACE_UPDATED_QUEUE, false, consumer);


            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
