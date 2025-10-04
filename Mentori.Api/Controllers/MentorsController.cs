using Mentori.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Mentori.Api.Controllers
{
    [Route("api/[controller]")] // localhost:5001/api/mentors
    [ApiController]
    public sealed class MentorsController(IMentorService service) : ControllerBase
    {
        // GET /api/mentors
        // GET /api/mentors?skill=csharp&sort=rating_desc&page=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetMentors(
            [FromQuery] string? skill,
            [FromQuery] string? domain,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? sort = null,
            CancellationToken ct = default)
        {
            var result = await service.GetMentorsAsync(skill, domain, minPrice, maxPrice, page, pageSize, sort, ct);
            return Ok(result);
        }

        // GET /api/mentors/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetMentorById([FromRoute] Guid id, CancellationToken ct)
        {
            var mentor = await service.GetMentorByIdAsync(id, ct);
            return mentor is null ? NotFound() : Ok(mentor);
        }
    }

}
