using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Models;

public class Travel
{
    [HiddenInput] // tego użytkownik nie zobaczy
    public int Id { get; set; }
    
    [Required]
    [StringLength(maximumLength: 200, MinimumLength = 3)]
    [Display(Name = "Tytuł wycieczki")]
    public string? Name { get; set; }
    [Required]
    [DataType(DataType.Date)]
    public DateOnly StartDate { get; set; }
    [Required]
    [DataType(DataType.Date)]
    public DateOnly EndDate { get; set; }
    [Required]
    public string StartPlace { get; set; }
    [Required]
    public string EndPlace { get; set; }
    // public List<string> Participants { get; set; } // to będzie rozbudowywane o związki
    
    public string Participants { get; set; }
    [Required]
    public string TourGuide { get; set; }
    
    // public Travel()
    // {
    //     Participants = new List<string>(); // Inicjalizacja listy uczestników
    // }
    
}