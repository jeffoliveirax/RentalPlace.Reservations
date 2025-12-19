using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using PlaceRental.Reservations.Core.Repositories;
using PlaceRental.Reservations.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaceRental.Reservations.Infrastructure
{
    public static class InfrastructureModule
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services
                .AddMongo()
                .AddRepositories();

            return services;
        }

        private static IServiceCollection AddMongo(this IServiceCollection services)
        {
            BsonDefaults.GuidRepresentation = GuidRepresentation.Standard;
            BsonDefaults.GuidRepresentationMode = GuidRepresentationMode.V3;

            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

            services.AddSingleton(o =>
            {
                var config = o.GetRequiredService<IConfiguration>();
                var options = new MongoDbOptions();

                config.GetSection("Mongo").Bind(options);

                return options;
            });

            services.AddSingleton<IMongoClient>(o =>
            {
                var options = o.GetRequiredService<MongoDbOptions>();

                return new MongoClient(options.ConnectionString);
            });

            services.AddTransient(o =>
            {
                var options = o.GetRequiredService<MongoDbOptions>();
                var client = o.GetRequiredService<IMongoClient>();

                return client.GetDatabase(options.Database);
            });

            return services;
        }

        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IReservationRepository, ReservationRepository>();

            return services;
        }
    }
}
