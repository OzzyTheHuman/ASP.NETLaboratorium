namespace Lab0.Models;

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

public class TravelDbService(AppDbContext context, ILogger<TravelDbService> logger) : ITravelService
{
    public List<Travel> GetTravels()
    {
        return context.Travels
            .Include(t => t.Agency)
            .ToList();
    }

    public void AddTravel(Travel travel)
    {
        context.Travels.Add(travel);
        context.SaveChanges();
    }

    public bool UpdateTravel(Travel travel)
    {
        try
        {
            context.Travels.Update(travel);
            context.SaveChanges();
        }
        catch (DbUpdateConcurrencyException e)
        {
            logger.LogError(e.Message);
            return false;
        }
        
        return true;
    }

    public bool DeleteTravelById(int id)
    {
        var deleted = context.Travels.Find(id);
        if (deleted == null)
        {
            return false;
        }

        context.Travels.Remove(deleted);
        context.SaveChanges();
        return true;
    }

    public Travel? GetTravelById(int id)
    {
        return context.Travels
            .Include(t => t.Agency)
            .FirstOrDefault(t => t.Id == id);
    }

    public List<Agency> GetAgencies()
    {
        return context.Agencies.ToList();
    }

    public IAsyncEnumerable<Travel> GetTravelsAsync(int page, int size)
    {
        return context.Travels
            .Include(t => t.Agency)
            .OrderBy(t => t.StartDate)
            .Skip((page - 1) * size)
            .Take(size)
            .AsAsyncEnumerable();
    }

    public int GetTravelCount()
    {
        return context.Travels.Count();
    }
}