using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Lab0.Migrations;
using Microsoft.EntityFrameworkCore;
using Lab0.Models;

namespace Lab0.Controllers;

[ApiController]

public class ApiCompaniesController(AppDbContext context) : ControllerBase
{
    [HttpGet("/api/travel")]
    public List<Travel> GetTravels(string? startplace)
    {
        var query = context.Travels
            .Include(t => t.Agency)
            .AsQueryable();
        
        if (!string.IsNullOrEmpty(startplace))
        {
            query = query.Where(t => t.StartPlace.ToLower().Contains(startplace.ToLower()));
        }

        return query.ToList();
    }
}
