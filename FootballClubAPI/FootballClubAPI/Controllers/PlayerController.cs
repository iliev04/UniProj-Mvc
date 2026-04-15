using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FootballClubAPI.Data;
using FootballClubAPI.Models;
using Microsoft.AspNetCore.Authorization;
using FootballClubAPI.Dto;

namespace FootballClubAPI.Controllers
{
    /// <summary>
    /// Контролер за управление на футболисти.
    /// Предоставя CRUD операции и търсене с филтри.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PlayerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PlayerController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Връща списък с всички футболисти.
        /// </summary>
        /// <returns>Списък с обекти от тип Player.</returns>
        // GET: api/player
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Player>>> GetPlayers()
        {
            var players = await _context.Players.Include(p => p.Team).ToListAsync();
            return Ok(players);
        }

        /// <summary>
        /// Връща футболист по неговото ID.
        /// </summary>
        /// <param name="id">Уникален идентификатор на футболиста.</param>
        /// <returns>Обект от тип Player или NotFound, ако не съществува.</returns>
        /// <response code="200">Футболистът е намерен успешно.</response>
        /// <response code="404">Футболистът не е намерен.</response>
        // GET: api/player/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Player>> GetPlayer(int id)
        {
            var player = await _context.Players.Include(p => p.Team)
                                               .FirstOrDefaultAsync(p => p.Id == id);

            if (player == null)
                return NotFound();

            return Ok(player);
        }

        /// <summary>
        /// Създава нов футболист.
        /// </summary>
        /// <param name="dto">DTO с информация за футболиста.</param>
        /// <returns>Създаденият футболист и статус 201.</returns>
        /// <response code="201">Футболистът е създаден успешно.</response>
        /// <response code="400">Невалидни данни или несъществуващ отбор.</response>
        // POST: api/player
        [HttpPost]
        public async Task<ActionResult<Player>> CreatePlayer([FromBody] CreatePlayerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var team = await _context.Teams.FindAsync(dto.TeamId);
            if (team == null)
                return BadRequest($"Team with ID {dto.TeamId} does not exist.");

            var player = new Player
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                BirthDate = dto.BirthDate,
                Position = dto.Position,
                JerseyNumber = dto.JerseyNumber,
                MarketValue = dto.MarketValue,
                TeamId = dto.TeamId
            };

            _context.Players.Add(player);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPlayer), new { id = player.Id }, player);
        }

        /// <summary>
        /// Обновява информация за съществуващ футболист.
        /// </summary>
        /// <param name="id">ID на футболиста.</param>
        /// <param name="dto">DTO с новите стойности.</param>
        /// <returns>Status 204 при успех или NotFound.</returns>
        /// <response code="204">Футболистът е обновен успешно.</response>
        /// <response code="400">Несъществуващ отбор или невалидни данни.</response>
        /// <response code="404">Футболистът не е намерен.</response>
        // PUT: api/player/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlayer(int id, [FromBody] UpdatePlayerDto dto)
        {
            var player = await _context.Players.FindAsync(id);
            if (player == null)
                return NotFound();

            var team = await _context.Teams.FindAsync(dto.TeamId);
            if (team == null)
                return BadRequest($"Team with ID {dto.TeamId} does not exist.");

            player.FirstName = dto.FirstName;
            player.LastName = dto.LastName;
            player.BirthDate = dto.BirthDate;
            player.Position = dto.Position;
            player.JerseyNumber = dto.JerseyNumber;
            player.MarketValue = dto.MarketValue;
            player.TeamId = dto.TeamId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Изтрива футболист по неговото ID.
        /// </summary>
        /// <param name="id">ID на футболиста за изтриване.</param>
        /// <returns>Status 204 при успех или NotFound.</returns>
        /// <response code="204">Футболистът е изтрит успешно.</response>
        /// <response code="404">Футболистът не е намерен.</response>
        // DELETE: api/player/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayer(int id)
        {
            var player = await _context.Players.FindAsync(id);
            if (player == null)
                return NotFound();

            _context.Players.Remove(player);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Търси футболисти по позиция и номер, със сортиране и странициране.
        /// </summary>
        /// <param name="position">Позиция на играча (по избор).</param>
        /// <param name="jerseyNumber">Номер на фланелката (по избор).</param>
        /// <param name="sortBy">Поле за сортиране (напр. firstname, lastname, marketvalue).</param>
        /// <param name="ascending">Сортиране във възходящ ред (true) или низходящ (false).</param>
        /// <param name="page">Номер на страницата (>= 1).</param>
        /// <param name="pageSize">Брой елементи на страница (>= 1).</param>
        /// <returns>Резултат от търсенето със странициране и общ брой.</returns>
        /// <response code="200">Успешно извличане на резултатите.</response>
        /// <response code="400">Невалидни параметри за странициране.</response>
        // GET: api/player/search?name=Ivan&position=Midfielder
        [HttpGet("search")]
        public async Task<ActionResult> SearchPlayers(
    string? position,
    int? jerseyNumber,
    string sortBy = "FirstName",
    bool ascending = true,
    int page = 1,
    int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page and PageSize must be greater than 0.");

            var query = _context.Players.Include(p => p.Team).AsQueryable();

            if (!string.IsNullOrWhiteSpace(position))
                query = query.Where(p => p.Position.Contains(position));

            if (jerseyNumber.HasValue)
                query = query.Where(p => p.JerseyNumber == jerseyNumber.Value);

            query = sortBy.ToLower() switch
            {
                "firstname" => ascending ? query.OrderBy(p => p.FirstName) : query.OrderByDescending(p => p.FirstName),
                "lastname" => ascending ? query.OrderBy(p => p.LastName) : query.OrderByDescending(p => p.LastName),
                "marketvalue" => ascending ? query.OrderBy(p => p.MarketValue) : query.OrderByDescending(p => p.MarketValue),
                "jerseynumber" => ascending ? query.OrderBy(p => p.JerseyNumber) : query.OrderByDescending(p => p.JerseyNumber),
                _ => query.OrderBy(p => p.FirstName)
            };

            var totalItems = await query.CountAsync();
            var players = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                totalItems,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalItems / pageSize),
                data = players
            });
        }
    }
}