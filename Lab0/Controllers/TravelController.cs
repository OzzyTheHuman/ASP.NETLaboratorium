using Lab0.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Controllers;

public class TravelController : Controller
{
    //tworzymy słownik, on pokaże nam liste utworzonych obiektów
    private static Dictionary<int, Travel> _travels = new Dictionary<int, Travel>();
    private static int _i = 0;
    public IActionResult Index()
    {
        return View(_travels.Values.ToList());//jak jest na żółto to nie ma tego widoku (create new index with layout)
    }

    [HttpGet] // wyświetlenie formularza
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost] // odbiór danych i zapisanie do bazy -- tutaj będzie przycisk
    public IActionResult Create(Travel model) //wcześniej było (string model) ale teraz zmieniamy na faktyczny model w tym przypadku (Travel model)
    {
        if (!ModelState.IsValid) // jeżeli są nie poprawne to wracamy do formularza
        {
            return View(model);
            
        }
        // zapisanie obiektu
        model.Id = ++_i;
        _travels.Add(_i, model);
        
        return RedirectToAction("Index"); // jeżeli są poprawne przejdź do listy obiektów
    }
    
}