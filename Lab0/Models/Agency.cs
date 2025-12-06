namespace Lab0.Models;

public class Agency
{ 
    
    public int Id { get; set; } 
    public string Name { get; set; } 
    public string Email { get; set; }
    public ICollection<Travel> Travels { get; set; } 
}