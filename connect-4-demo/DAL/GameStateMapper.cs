using System.Text.Json;
using BusinessLogicLayer;

namespace DAL;

public static class GameStateMapper
{
    public static GameStateData ToData(Guid id, GameState domain, string gameName)
    {
        
        string gameType = GetVersusString(domain.GameConfig.Player1Type, domain.GameConfig.Player2Type);
        domain.GameType = gameType;
        var snapshotsJson = JsonSerializer.Serialize(domain.BoardSnapshots);

        var data = new GameStateData
        {
            Id = id,
            CreatedAt = domain.CreatedAt,
            GameConfigId = domain.GameConfig.Id,
            GameConfig = domain.GameConfig,
            Player1Name = domain.Player1Name,
            Player2Name = domain.Player2Name,
            GameName = gameName,
            GameType = domain.GameType,
            LastMoveBy = domain.LastMoveBy,
            IsFinished = domain.IsFinished,
            Winner = domain.Winner,

            BoardSnapShotsJson = snapshotsJson
        };
        
        return data;
    }
    
    public static string GetVersusString(EPlayerType p1, EPlayerType p2) =>
        $"{GetPlayerStringRepresentation(p1)} vs {GetPlayerStringRepresentation(p2)}";
    
    private static string GetPlayerStringRepresentation(EPlayerType playerType)
        => playerType switch
        {
            EPlayerType.Ai => "Ai",
            EPlayerType.Human => "Human",
            _ => "?"
        };

    public static GameState ToDomain(GameStateData data, int? moveCount = null)
    {
        var snapshots = JsonSerializer.
                            Deserialize<List<ECellState[][]>>(data.BoardSnapShotsJson)
                       ?? new List<ECellState[][]>();

        if (moveCount != null && snapshots.Count > 0)
        {
            var takeCount = Math.Min(moveCount.Value + 1, snapshots.Count);
            snapshots = snapshots.Take(takeCount).ToList();
        }

        var board = snapshots.Count > 0
            ? JsonArrayHelper.ToGameboard(snapshots[^1])
            : CreateEmptyBoard(data.GameConfig);

        var game = new GameState(data.GameConfig, board)
        {
            CreatedAt = data.CreatedAt,
            GameType = data.GameType,
            LastMoveBy = data.LastMoveBy,
            IsFinished = data.IsFinished,
            Winner = data.Winner,
            BoardSnapshots = snapshots
        };

        return game;
    }

    private static ECellState[,] CreateEmptyBoard(GameConfig config)
    {
        var board = new ECellState[config.BoardWidth, config.BoardHeight];
        for (var x = 0; x < config.BoardWidth; x++)
        for (var y = 0; y < config.BoardHeight; y++)
            board[x, y] = ECellState.Empty;

        return board;
    }
}