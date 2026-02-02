using StackExchange.Redis;
using Matchmaking.Shared;

namespace Matchmaking.Server.Services;

public class QueueService
{
    private readonly IConnectionMultiplexer _redis;
    private const string QueueKey = "matchmaking_queue";

    public QueueService(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task AddToQueueAsync(PlayerInfo player)
    {
        var db = _redis.GetDatabase();
        
        // ZADD: Agrega al jugador usando su ELO como puntaje.
        // Esto ordena automáticamente la lista por habilidad.
        await db.SortedSetAddAsync(QueueKey, player.PlayerId.ToString(), player.Elo);
        
        // Opcional: Guardar info extra del jugador en un Hash separado si la necesitas luego
        // await db.HashSetAsync($"player:{player.PlayerId}", ...);
        
        Console.WriteLine($"[Redis] Jugador {player.PlayerId} (ELO: {player.Elo}) agregado a la cola.");
    }
}