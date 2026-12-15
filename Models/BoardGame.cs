namespace BoardGameLibraryAPI.Models;

public class BoardGame
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public int MinPlayers { get; set; }
    public int MaxPlayers { get; set; }
    public int PlayingTime { get; set; }
    public int MinAge { get; set; }
    public bool IsAvailable { get; set; }
}