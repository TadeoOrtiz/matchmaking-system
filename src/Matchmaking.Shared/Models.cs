namespace Matchmaking.Shared;

public record PlayerInfo(string PlayerId, int Elo, string Region);

public record MatchFound(Guid MatchId, Guid OpponentId);
