using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Lab0.Models;

public class Agency
{
    [HiddenInput]
    public int Id { get; set; }

    [Required]
    [Display(Name = "Nazwa biura")]
    public string Name { get; set; }

    [Required]
    [Display(Name = "Email do kontaktu")]
    public string Email { get; set; }

    [Required]
    [Display(Name = "Slogan")]
    public string Slogan { get; set; }

    [JsonIgnore] 
    public ICollection<Travel> Travels { get; set; } 
}