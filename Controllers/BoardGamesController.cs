
using BoardGameLibraryAPI.Data;
using BoardGameLibraryAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoardGameLibraryAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BoardGamesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BoardGamesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/boardgames
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BoardGame>>> GetBoardGames()
    {
        return await _context.BoardGames.OrderBy(g => g.Title).ToListAsync();
    }

    // GET: api/boardgames/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BoardGame>> GetBoardGame(int id)
    {
        var boardGame = await _context.BoardGames.FindAsync(id);

        if (boardGame == null)
        {
            return NotFound();
        }

        return boardGame;
    }

    // GET: api/boardgames/players/4
    [HttpGet("players/{count:int}")]
    public async Task<ActionResult<IEnumerable<BoardGame>>> GetBoardGamesForPlayers(int count)
    {
        return await _context.BoardGames
            .Where(g => g.IsAvailable && g.MinPlayers <= count && count <= g.MaxPlayers)
            .OrderBy(g => g.PlayingTime)
            .ThenBy(g => g.Title)
            .ToListAsync();
    }

    // POST: api/boardgames
    [HttpPost]
    public async Task<ActionResult<BoardGame>> PostBoardGame(CreateBoardGameDTO dto)
    {
        var boardGame = new BoardGame
        {
            Title = dto.Title,
            Publisher = dto.Publisher,
            MinPlayers = dto.MinPlayers,
            MaxPlayers = dto.MaxPlayers,
            PlayingTime = dto.PlayingTime,
            MinAge = dto.MinAge,
            IsAvailable = true
        };

        _context.BoardGames.Add(boardGame);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBoardGame), new { id = boardGame.Id }, boardGame);
    }

    // PUT: api/boardgames/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutBoardGame(int id, UpdateBoardGameDTO dto)
    {
        var boardGame = await _context.BoardGames.FindAsync(id);

        if (boardGame == null)
        {
            return NotFound();
        }

        boardGame.Title = dto.Title;
        boardGame.Publisher = dto.Publisher;
        boardGame.MinPlayers = dto.MinPlayers;
        boardGame.MaxPlayers = dto.MaxPlayers;
        boardGame.PlayingTime = dto.PlayingTime;
        boardGame.MinAge = dto.MinAge;
        boardGame.IsAvailable = dto.IsAvailable;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/boardgames/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBoardGame(int id)
    {
        var boardGame = await _context.BoardGames.FindAsync(id);

        if (boardGame == null)
        {
            return NotFound();
        }

        _context.BoardGames.Remove(boardGame);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
