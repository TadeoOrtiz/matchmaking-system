using StackExchange.Redis;

public class MatchmakingWorker : BackgroundService
{
  private readonly IConnectionMultiplexer _redis;
  private const string QueueKey = "matchmaking_queue";

  public MatchmakingWorker(IConnectionMultiplexer redis)
  {
    _redis = redis;
  }

  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    while (!stoppingToken.IsCancellationRequested)
    {
      var db = _redis.GetDatabase();

      // 1. Intentamos sacar a los 2 jugadores con ELO más bajo (los primeros de la fila)
      var players = await db.SortedSetRangeByRankWithScoresAsync(QueueKey, 0, 1);

      if (players.Length >= 2)
      {
        var p1 = players[0];
        var p2 = players[1];

        // 2. Lógica simple de Gamedev: ¿Están en un rango aceptable? (ej. diferencia de 100)
        if (Math.Abs(p1.Score - p2.Score) <= 100)
        {
          Console.WriteLine($"¡MATCH ENCONTRADO! {p1.Element} vs {p2.Element}");

          // 3. Los sacamos de la cola para que no vuelvan a ser emparejados
          await db.SortedSetRemoveAsync(QueueKey, new[] { p1.Element, p2.Element });

          // TODO: Aquí usarás gRPC para avisarle al Server que les notifique
        }
      }

      // Esperamos un poco para no quemar la CPU (Polling)
      await Task.Delay(2000, stoppingToken);
    }
  }
}
