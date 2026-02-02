using Microsoft.AspNetCore.SignalR;
using Matchmaking.Server.Services;
using Matchmaking.Shared;

namespace Matchmaking.Server.Hubs;

public class MatchHub : Hub
{
    private readonly QueueService _queueService;

    public MatchHub(QueueService queueService)
    {
        _queueService = queueService;
    }

    // Este método lo llama el cliente desde el juego
    public async Task JoinMatchmaking(int elo, string region)
    {
        // Usamos el ConnectionId directamente como string, sin parsear a GUID
        var playerId = Context.ConnectionId; 
        
        // Si tu modelo PlayerInfo pedía un Guid, cámbialo a string en Matchmaking.Shared
        var player = new PlayerInfo(playerId, elo, region);
    
        await _queueService.AddToQueueAsync(player);
        await Clients.Caller.SendAsync("OnQueueJoined", "Buscando oponente...");
    }
}