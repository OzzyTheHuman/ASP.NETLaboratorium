namespace Lab0.Models;

public interface ITravelService
{
    List<Travel> GetTravels();
    void AddTravel(Travel travel); 
    bool UpdateTravel(Travel travel);
    bool DeleteTravel(int id);
    
    Travel? GetTravelById(int id);
}