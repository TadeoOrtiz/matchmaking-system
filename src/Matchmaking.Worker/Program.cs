using Matchmaking.Worker;
using StackExchange.Redis;

var builder = Host.CreateApplicationBuilder(args);

// Conectar a Redis
var redis = ConnectionMultiplexer.Connect("localhost:6379");
builder.Services.AddSingleton<IConnectionMultiplexer>(redis);

// Registrar el Worker
builder.Services.AddHostedService<MatchmakingWorker>();

var host = builder.Build();
host.Run();
