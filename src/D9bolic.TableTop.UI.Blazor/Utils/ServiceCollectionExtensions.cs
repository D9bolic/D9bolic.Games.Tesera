using System.Net.Http.Headers;
using BoardGamer.BoardGameGeek.BoardGameGeekXmlApi2;
using D9bolic.GameLibrary.Tesera.Client;
using D9bolic.TableTop.UI.Blazor.Services;
using D9bolic.TableTop.UI.Blazor.Services.Sync;
using MudBlazor.Services;
using Radzen;
using RestEase;

namespace D9bolic.TableTop.UI.Blazor.Utils
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection WithRenderingDependencies(this IServiceCollection services)
        {
            services.AddMudServices();
            services.AddScoped<DialogService>();
            services.AddScoped<NotificationService>();
            
            services.AddSingleton<IStateManager, StateManager>();
            
            services.AddScoped<ITeseraAuthorizationService, TeseraAuthorizationService>();
            services.AddScoped<ITeseraCredentials, TeseraCredentials>();
            services.AddScoped<ITeseraGamesService, TeseraGamesService>();
            services.AddScoped<ITeseraSettings, ITeseraSettingsImplementation>();
            
            services.AddScoped<ISyncService, SyncService>();
            services.AddScoped<IWebDriverProvider, WebDriverProvider>();
            
            services.AddScoped(_ => RestClient.For<ITeseraAccountClient>(
                new HttpClient { Timeout = TimeSpan.FromSeconds(15) }));
            services.AddScoped<ITeseraGameClient, TeseraGameClient>();

            services.AddScoped<ISyncService, SyncService>();
            
            BoardGameGeekXmlApi2ClientOptions customOptions = new BoardGameGeekXmlApi2ClientOptions {
                MaxRetries = 20,
                Delay = TimeSpan.FromSeconds(10)
            };
            services.AddScoped<IBoardGameGeekXmlApi2Client>(x => new BoardGameGeekXmlApi2Client(new HttpClient(), customOptions));
            services.AddScoped<IBoardGamesGeekSettings, IBoardGamesGeekSettingsImplementation>();
            
            return services;
        }
    }
}
