using Matchmaking.Server.Hubs;
using Matchmaking.Server.Services;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar Redis (asumiendo localhost por docker-compose)
var redisConnection = ConnectionMultiplexer.Connect("localhost:6379");
builder.Services.AddSingleton<IConnectionMultiplexer>(redisConnection);

// 2. Inyectar nuestro servicio de cola
builder.Services.AddSingleton<QueueService>();

// 3. Agregar SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Endpoint del Hub
app.MapHub<MatchHub>("/matchhub");

app.Run();
