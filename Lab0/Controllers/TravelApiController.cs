using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Lab0.Migrations;
using Lab0.Models;

namespace Lab0.Controllers;

[ApiController]

public class ApiCompaniesController(AppDbContext context) : ControllerBase
{
    [HttpGet("/api/travel")]
    public List<Travel> GetTravels(string startplace)
    {
        return context.Travels
            .Where(t => t.StartPlace.ToLower().Contains(startplace.ToLower()))
            .ToList();
    }
}
