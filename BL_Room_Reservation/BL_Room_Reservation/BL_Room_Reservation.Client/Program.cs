using BL_Room_Reservation.Client.Security;
using BL_Room_Reservation.Client.Services;
using BL_Room_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;


var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });


builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, PersistentClientAuthenticationStateProvider>();

builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<IAddressService, ClientAddressService>();

builder.Services.AddScoped<IAuthService, ClientAuthService>();
builder.Services.AddScoped<IUserService, ClientUserService>();
builder.Services.AddScoped<IRoleService, ClientRoleService>();

builder.Services.AddScoped<IRoomService, ClientRoomService>();
builder.Services.AddScoped<IEventService, ClientEventService>();
builder.Services.AddScoped<IReservationService, ClientReservationService>();
builder.Services.AddScoped<CartStateService>();


await builder.Build().RunAsync();
