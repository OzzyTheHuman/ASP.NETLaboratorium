using Microsoft.AspNetCore.Mvc;
using Lab0.Migrations;
using Microsoft.EntityFrameworkCore;
using Lab0.Models;
namespace Lab0.Controllers;

[ApiController]
public class AgencyApiController(AppDbContext context) : ControllerBase
{
    [HttpGet("/api/agencies")]
    public List<Agency> GetAllAgencies()
    {
        return context.Agencies.ToList();
    }
}