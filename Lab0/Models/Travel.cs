using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Lab0.Models;

public class Travel
{
    [HiddenInput] // tego użytkownik nie zobaczy
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Proszę podać tytuł wycieczki")] // TODO: dolozyc na reszcie
    [StringLength(maximumLength: 200, MinimumLength = 3)]
    [Display(Name = "Tytuł wycieczki")]
    public string? Name { get; set; }
    
    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Data rozpoczęcia")]
    public DateOnly StartDate { get; set; }
    
    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Data zakończenia")]
    public DateOnly EndDate { get; set; }
    
    [Required]
    [Display(Name = "Miejsce startu")]
    public string StartPlace { get; set; }
    
    [Required]
    [Display(Name = "Cel wycieczki")]
    public string EndPlace { get; set; }
    
    [Required]
    [Display(Name = "Uczestnicy wycieczki")]
    public string Participants { get; set; }
    
    [Required]
    [Display(Name = "Przewodnik wycieczki")]
    public string TourGuide { get; set; }
    
    [Required]
    [Display(Name = "Biuro podróży")]
    public int AgencyId { get; set; }
    
    [ValidateNever]
    [Display(Name = "Biuro podróży")]
    public Agency Agency { get; set; }

    [NotMapped]
    [ValidateNever]
    public List<SelectListItem> AgenciesList { get; set; } 
}