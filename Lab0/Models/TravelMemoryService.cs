namespace Lab0.Models;

// Nie używamy już tego pliku, ale zostawiłem. Zamiast tego używamy TravelDbService.cs
public class TravelMemoryService : ITravelService
{

    private Dictionary<int, Travel> _travels = new Dictionary<int, Travel>()
    {
        { 1, new Travel() { Id = 1, Name = "Wiosenna podróż do Tatr", StartDate = new DateOnly(2025, 5, 1), EndDate = new DateOnly(2025, 5, 7), StartPlace = "Kraków", EndPlace = "Zakopane", Participants = "Janek, Ania", TourGuide = "Marek" } },
        { 2, new Travel() { Id = 2, Name = "Letnia przygoda w Grecji", StartDate = new DateOnly(2025, 7, 15), EndDate = new DateOnly(2025, 7, 25), StartPlace = "Warszawa", EndPlace = "Ateny", Participants = "Katarzyna, Adam", TourGuide = "Julia" } }
    };


    private int _i = 2;

    public List<Travel> GetTravels()
    {
        return _travels.Values.ToList();
    }

    public void AddTravel(Travel travel)
    {
        _travels.Add(++_i, travel);
    }

    public bool UpdateTravel(Travel travel)
    {
        if (!_travels.ContainsKey(travel.Id))
        {
            return false;
        }
        _travels[travel.Id] = travel;
        return true;
    }

    public bool DeleteTravelById(int id)
    {
        if (_travels.ContainsKey(id))
        {
            _travels.Remove(id);
            return true;
        }
        return false;
    }


    public Travel? GetTravelById(int id)
    {
        if (_travels.ContainsKey(id))
        {
            return _travels[id];
        }
        return null;
    }

    public List<Agency> GetAgencies()
    {
        // Nie zwraca faktycznej listy, ale i tak nie używamy MemoryService, więc to nie ma znaczenia
        throw new NotImplementedException();
    }

    public IAsyncEnumerable<Travel> GetTravelsAsync(int page, int size)
    {
        throw new NotImplementedException();
    }

    public int GetTravelCount()
    {
        throw new NotImplementedException();
    }
}
