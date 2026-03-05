using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyHotel.Application.Commands;
using MyHotel.Application.Decorators;
using MyHotel.Application.Facades;
using MyHotel.Application.Interfaces;
using MyHotel.Domain.Events;
using MyHotel.Domain.Factories;
using MyHotel.Domain.Prototypes;
using MyHotel.Domain.Repositories;
using MyHotel.Infrastructure.Adapters;
using MyHotel.Infrastructure.EventHandlers;
using MyHotel.Infrastructure.ExternalServices;
using MyHotel.Infrastructure.Persistence;
using MyHotel.Infrastructure.Proxies;
using MyHotel.Infrastructure.Repositories;
using MyHotel.Infrastructure.Services;

namespace MyHotel.Infrastructure;

/// <summary>
/// Расширение для регистрации всех сервисов Infrastructure + Application в DI.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, string connectionString, IConfiguration configuration)
    {
        // ── EF Core + PostgreSQL ──────────────────────────────
        services.AddDbContext<MyHotelDbContext>(options =>
            options.UseNpgsql(connectionString));

        // ── Repositories ──────────────────────────────────────
        services.AddScoped<IHotelRepository, EfHotelRepository>();
        services.AddScoped<IRoomRepository, EfRoomRepository>();
        services.AddScoped<IBookingRepository, EfBookingRepository>();
        services.AddScoped<ICustomerRepository, EfCustomerRepository>();
        services.AddScoped<IPaymentRepository, EfPaymentRepository>();
        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddScoped<IReviewRepository, EfReviewRepository>();

        // ── Auth ──────────────────────────────────────────────
        services.AddScoped<IAuthService, AuthService>();

        // ── Hotel Search ──────────────────────────────────────
        services.AddScoped<IHotelSearchService, HotelSearchService>();

        // ── Pricing (Strategy + Decorator chain) ──────────────
        //  PricingPipelineFactory.CreateDefault() строит цепочку:
        //    BasePricingService → Seasonal → Loyalty → Tax
        services.AddSingleton<IRoomPricingService>(_ =>
            PricingPipelineFactory.CreateDefault());

        // ── Payment (Adapter → FakeExternalPaymentProvider) ───
        services.AddSingleton<IExternalPaymentProvider, FakeExternalPaymentProvider>();
        services.AddSingleton<IPaymentGateway, ExternalPaymentAdapter>();

        // ── Availability (Real → Proxy/Cache) ─────────────────
        services.AddScoped<RoomAvailabilityService>();
        services.AddScoped<IRoomAvailabilityService>(sp =>
        {
            var real = sp.GetRequiredService<RoomAvailabilityService>();
            return new CachedRoomAvailabilityProxy(real);
        });

        // ── Observer (DomainEventDispatcher + Handler'ы) ──────
        services.AddSingleton<DomainEventDispatcher>(sp =>
        {
            var dispatcher = new DomainEventDispatcher();

            // Подписываем обработчики на события, которые они реализуют
            var email = new EmailNotificationHandler();
            var sms = new SmsNotificationHandler();
            var analytics = new AnalyticsHandler();
            var inventory = new InventoryUpdateHandler();

            // Email: Confirmed + Cancelled
            dispatcher.Subscribe<ReservationConfirmedEvent>(email);
            dispatcher.Subscribe<ReservationCancelledEvent>(email);

            // SMS: Confirmed + Cancelled
            dispatcher.Subscribe<ReservationConfirmedEvent>(sms);
            dispatcher.Subscribe<ReservationCancelledEvent>(sms);

            // Analytics: Created + Confirmed + Cancelled
            dispatcher.Subscribe<ReservationCreatedEvent>(analytics);
            dispatcher.Subscribe<ReservationConfirmedEvent>(analytics);
            dispatcher.Subscribe<ReservationCancelledEvent>(analytics);

            // Inventory: Confirmed + Cancelled
            dispatcher.Subscribe<ReservationConfirmedEvent>(inventory);
            dispatcher.Subscribe<ReservationCancelledEvent>(inventory);

            return dispatcher;
        });
        services.AddSingleton<IDomainEventPublisher>(sp =>
            sp.GetRequiredService<DomainEventDispatcher>());

        // ── Command Invoker ───────────────────────────────────
        services.AddScoped<BookingCommandInvoker>();

        // ── Facade ────────────────────────────────────────────
        services.AddScoped<BookingFacade>();

        // ── ПАТТЕРН: ABSTRACT FACTORY — фабрики комнат ────────
        //  Luxury и Budget фабрики создают согласованные семейства:
        //  Room + PricingPolicy + CancellationPolicy
        services.AddKeyedSingleton<IRoomFactory>("luxury", (_, _) => new LuxuryRoomFactory());
        services.AddKeyedSingleton<IRoomFactory>("budget", (_, _) => new BudgetRoomFactory());

        // ── ПАТТЕРН: PROTOTYPE — реестр прототипов бронирований ───
        services.AddSingleton<BookingPrototypeRegistry>();

        return services;
    }
}
