using System.ComponentModel.DataAnnotations;

namespace BoardGameLibraryAPI.Models;

public class UpdateBoardGameDTO
{
    [Required]
    [StringLength(80)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Publisher { get; set; } = string.Empty;

    [Range(1, 10)]
    public int MinPlayers { get; set; }

    [Range(1, 20)]
    public int MaxPlayers { get; set; }

    [Range(5, 300)]
    public int PlayingTime { get; set; }

    [Range(3, 18)]
    public int MinAge { get; set; }

    public bool IsAvailable { get; set; }
}