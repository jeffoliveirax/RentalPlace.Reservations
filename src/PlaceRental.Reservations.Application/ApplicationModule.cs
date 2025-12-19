using Microsoft.Extensions.DependencyInjection;
using PlaceRental.Reservations.Application.Services;

namespace PlaceRental.Reservations.Application
{
    public static class ApplicationModule
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IReservationService, ReservationService>();

            return services;
        }
    }

}
