using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FootballClubAPI.Data;
using FootballClubAPI.Models;
using Microsoft.AspNetCore.Authorization;
using FootballClubAPI.Dto;

namespace FootballClubAPI.Controllers
{
    /// <summary>
    /// Контролер за управление на футболни мачове.
    /// Предоставя CRUD операции и търсене с филтри.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MatchController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MatchController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Връща списък с всички мачове.
        /// </summary>
        /// <returns>Списък с обекти от тип Match.</returns>
        // GET: api/match
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Match>>> GetMatches()
        {
            return await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .ToListAsync();
        }

        /// <summary>
        /// Връща мач по неговото ID.
        /// </summary>
        /// <param name="id">Уникален идентификатор на мача.</param>
        /// <returns>Обект от тип Match или NotFound, ако не съществува.</returns>
        /// <response code="200">Мачът е намерен успешно.</response>
        /// <response code="404">Мачът не е намерен.</response>
        // GET: api/match/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Match>> GetMatch(int id)
        {
            var match = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (match == null)
                return NotFound();

            return match;
        }

        /// <summary>
        /// Създава нов мач.
        /// </summary>
        /// <param name="dto">DTO с информация за мача.</param>
        /// <returns>Създаденият мач и статус 201.</returns>
        /// <response code="201">Мачът е създаден успешно.</response>
        /// <response code="400">Невалидни данни или несъществуващи отбори.</response>
        // POST: api/match
        [HttpPost]
        public async Task<ActionResult<Match>> CreateMatch([FromBody] CreateMatchDto dto)
        {
            if (dto.HomeTeamId == dto.AwayTeamId)
                return BadRequest("Home and Away teams must be different.");

            var homeExists = await _context.Teams.AnyAsync(t => t.Id == dto.HomeTeamId);
            var awayExists = await _context.Teams.AnyAsync(t => t.Id == dto.AwayTeamId);
            if (!homeExists || !awayExists)
                return BadRequest("One or both teams do not exist.");

            var match = new Match
            {
                HomeTeamId = dto.HomeTeamId,
                AwayTeamId = dto.AwayTeamId,
                Date = dto.Date,
                Stadium = dto.Stadium,
                HomeGoals = dto.HomeGoals,
                AwayGoals = dto.AwayGoals
            };

            _context.Matches.Add(match);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMatch), new { id = match.Id }, match);
        }

        /// <summary>
        /// Обновява информация за съществуващ мач.
        /// </summary>
        /// <param name="id">ID на мача.</param>
        /// <param name="dto">DTO с новите стойности.</param>
        /// <returns>Status 204 при успех или NotFound.</returns>
        /// <response code="204">Мачът е обновен успешно.</response>
        /// <response code="400">Несъществуващ отбор или невалидни данни.</response>
        /// <response code="404">Мачът не е намерен.</response>
        // PUT: api/match/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMatch(int id, [FromBody] UpdateMatchDto dto)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null)
                return NotFound();

            if (dto.HomeTeamId == dto.AwayTeamId)
                return BadRequest("Home and Away teams must be different.");

            var homeExists = await _context.Teams.AnyAsync(t => t.Id == dto.HomeTeamId);
            var awayExists = await _context.Teams.AnyAsync(t => t.Id == dto.AwayTeamId);
            if (!homeExists || !awayExists)
                return BadRequest("One or both teams do not exist.");

            match.Date = dto.Date;
            match.Stadium = dto.Stadium;
            match.HomeGoals = dto.HomeGoals;
            match.AwayGoals = dto.AwayGoals;
            match.HomeTeamId = dto.HomeTeamId;
            match.AwayTeamId = dto.AwayTeamId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Изтрива мач по неговото ID.
        /// </summary>
        /// <param name="id">ID на мача за изтриване.</param>
        /// <returns>Status 204 при успех или NotFound.</returns>
        /// <response code="204">Мачът е изтрит успешно.</response>
        /// <response code="404">Мачът не е намерен.</response>
        // DELETE: api/match/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatch(int id)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match == null)
                return NotFound();

            _context.Matches.Remove(match);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Търси мачове по стадион и брой голове на домакина, със сортиране и странициране.
        /// </summary>
        /// <param name="stadium">Име на стадиона (по избор).</param>
        /// <param name="homeGoals">Брой голове на домакина (по избор).</param>
        /// <param name="sortBy">Поле за сортиране (напр. date, stadium, homegoals, awaygoals).</param>
        /// <param name="ascending">Сортиране във възходящ ред (true) или низходящ (false).</param>
        /// <param name="page">Номер на страницата (>= 1).</param>
        /// <param name="pageSize">Брой елементи на страница (>= 1).</param>
        /// <returns>Резултат от търсенето със странициране и общ брой.</returns>
        /// <response code="200">Успешно извличане на резултатите.</response>
        /// <response code="400">Невалидни параметри за странициране.</response>
        // GET: api/match/search?stadium=StadiumName&homeGoals=2&sortBy=date&ascending=true&page=1&pageSize=10
        [HttpGet("search")]
        public async Task<ActionResult> SearchMatches(
    string? stadium,
    int? homeGoals,
    string sortBy = "date",
    bool ascending = true,
    int page = 1,
    int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page and PageSize must be greater than 0.");

            var query = _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(stadium))
                query = query.Where(m => m.Stadium.Contains(stadium));

            if (homeGoals.HasValue)
                query = query.Where(m => m.HomeGoals == homeGoals.Value);

            query = sortBy.ToLower() switch
            {
                "date" => ascending ? query.OrderBy(m => m.Date) : query.OrderByDescending(m => m.Date),
                "stadium" => ascending ? query.OrderBy(m => m.Stadium) : query.OrderByDescending(m => m.Stadium),
                "homegoals" => ascending ? query.OrderBy(m => m.HomeGoals) : query.OrderByDescending(m => m.HomeGoals),
                "awaygoals" => ascending ? query.OrderBy(m => m.AwayGoals) : query.OrderByDescending(m => m.AwayGoals),
                _ => query.OrderBy(m => m.Date) 
            };

            var totalItems = await query.CountAsync();
            var matches = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                totalItems,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalItems / pageSize),
                data = matches
            });
        }
    }
}