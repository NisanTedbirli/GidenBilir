using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Perspektif.API.Data;
using Perspektif.API.DTOs;

namespace Perspektif.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LookupsController(AppDbContext db) : ControllerBase
{
    [HttpGet("nationalities")]
    public async Task<IActionResult> Nationalities() =>
        Ok(await db.Nationalities
            .OrderBy(n => n.Name)
            .Select(n => new LookupDto(n.Id, n.Name, n.FlagEmoji))
            .ToListAsync());

    [HttpGet("countries")]
    public async Task<IActionResult> Countries() =>
        Ok(await db.Countries
            .OrderBy(c => c.Name)
            .Select(c => new LookupDto(c.Id, c.Name, c.FlagEmoji))
            .ToListAsync());

    [HttpGet("categories")]
    public async Task<IActionResult> Categories() =>
        Ok(await db.Categories
            .OrderBy(c => c.Id)
            .Select(c => new LookupDto(c.Id, c.Name, c.Icon))
            .ToListAsync());
}
