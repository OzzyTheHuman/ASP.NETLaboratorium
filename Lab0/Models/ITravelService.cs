namespace Lab0.Models;

public interface ITravelService
{
    List<Travel> GetTravels();
    void AddTravel(Travel travel); 
    bool UpdateTravel(Travel travel);
    bool DeleteTravelById(int id);
    Travel? GetTravelById(int id);
    List<Agency> GetAgencies();

    IAsyncEnumerable<Travel> GetTravelsAsync(int page, int size);
    int GetTravelCount();
}