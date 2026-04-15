using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FootballClubAPI.Data;
using FootballClubAPI.Models;
using Microsoft.AspNetCore.Authorization;
using FootballClubAPI.Dto;

namespace FootballClubAPI.Controllers
{
    /// <summary>
    /// Контролер за управление на футболни отбори.
    /// Предоставя CRUD операции и търсене с филтри.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TeamController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TeamController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Връща списък с всички отбори.
        /// </summary>
        /// <returns>Списък с обекти от тип Team.</returns>
        // GET: api/team
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Team>>> GetTeams()
        {
            var teams = await _context.Teams.ToListAsync();
            return Ok(teams);
        }

        /// <summary>
        /// Връща отбор по неговото ID.
        /// </summary>
        /// <param name="id">Уникален идентификатор на отбора.</param>
        /// <returns>Отбор или NotFound, ако не съществува.</returns>
        // GET: api/team/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Team>> GetTeam(int id)
        {
            var team = await _context.Teams.FindAsync(id);

            if (team == null)
                return NotFound();

            return Ok(team);
        }

        /// <summary>
        /// Създава нов отбор.
        /// </summary>
        /// <param name="dto">DTO с информация за новия отбор.</param>
        /// <returns>Създаденият отбор и статус 201.</returns>
        // POST: api/team
        [HttpPost]
        public async Task<ActionResult<Team>> CreateTeam([FromBody] CreateTeamDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var team = new Team
            {
                Name = dto.Name,
                AgeGroup = dto.AgeGroup,
                CoachName = dto.CoachName,
                Country = dto.Country,
                Founded = dto.Founded,
                Budget = dto.Budget
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTeam), new { id = team.Id }, team);
        }

        /// <summary>
        /// Обновява съществуващ отбор по ID.
        /// </summary>
        /// <param name="id">ID на отбора за обновяване.</param>
        /// <param name="dto">DTO с новите стойности.</param>
        /// <returns>Status 204 при успех или NotFound.</returns>
        // PUT: api/team/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeam(int id, [FromBody] UpdateTeamDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingTeam = await _context.Teams.FindAsync(id);
            if (existingTeam == null)
                return NotFound();

            existingTeam.Name = dto.Name;
            existingTeam.AgeGroup = dto.AgeGroup;
            existingTeam.CoachName = dto.CoachName;
            existingTeam.Country = dto.Country;
            existingTeam.Founded = dto.Founded;
            existingTeam.Budget = dto.Budget;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, "Error updating the team due to concurrency issue.");
            }

            return NoContent();
        }

        /// <summary>
        /// Изтрива отбор по неговото ID.
        /// </summary>
        /// <param name="id">ID на отбора за изтриване.</param>
        /// <returns>Status 204 при успех или NotFound.</returns>
        // DELETE: api/team/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team == null)
                return NotFound();

            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Търси отбори по име и държава, със сортиране и странициране.
        /// </summary>
        /// <param name="name">Име на отбора (по избор).</param>
        /// <param name="country">Държава на отбора (по избор).</param>
        /// <param name="sortBy">Поле за сортиране (напр. name, country, budget).</param>
        /// <param name="ascending">Сортиране във възходящ ред (true) или низходящ (false).</param>
        /// <param name="page">Номер на страницата (>= 1).</param>
        /// <param name="pageSize">Брой елементи на страница (>= 1).</param>
        /// <returns>Резултат от търсенето със странициране и общ брой.</returns>
        // GET: api/team/search
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Team>>> SearchTeams(
            string? name,
            string? country,
            string? sortBy = "name",
            bool ascending = true,
            int page = 1,
            int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page and PageSize must be greater than 0.");

            var query = _context.Teams.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(t => t.Name.Contains(name));

            if (!string.IsNullOrWhiteSpace(country))
                query = query.Where(t => t.Country.Contains(country));

            query = sortBy.ToLower() switch
            {
                "name" => ascending ? query.OrderBy(t => t.Name) : query.OrderByDescending(t => t.Name),
                "country" => ascending ? query.OrderBy(t => t.Country) : query.OrderByDescending(t => t.Country),
                "budget" => ascending ? query.OrderBy(t => t.Budget) : query.OrderByDescending(t => t.Budget),
                _ => query.OrderBy(t => t.Name)
            };

            var totalItems = await query.CountAsync();
            var teams = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                totalItems,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalItems / pageSize),
                data = teams
            });
        }
    }
}