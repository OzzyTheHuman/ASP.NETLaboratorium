using Lab0.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Controllers;

public class TravelController(ITravelService service) : Controller
{
    //tworzymy słownik, on pokaże nam liste utworzonych obiektów
    private static Dictionary<int, Travel> _travels = new Dictionary<int, Travel>()
    {
        { 1, new Travel() { Id = 1, Name = "Wiosenna podróż do Tatr", StartDate = new DateOnly(2025, 5, 1), EndDate = new DateOnly(2025, 5, 7), StartPlace = "Kraków", EndPlace = "Zakopane", Participants = "Janek, Ania", TourGuide = "Marek" } },
        { 2, new Travel() { Id = 2, Name = "Letnia przygoda w Grecji", StartDate = new DateOnly(2025, 7, 15), EndDate = new DateOnly(2025, 7, 25), StartPlace = "Warszawa", EndPlace = "Ateny", Participants = "Katarzyna, Adam", TourGuide = "Julia" } }
    };
    

private static int _i = 2;
    public IActionResult Index()
    {
        return View(service.GetTravels());//jak jest na żółto to nie ma tego widoku (create new index with layout)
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
        service.AddTravel(model);
        return RedirectToAction("Index"); // jeżeli są poprawne przejdź do listy obiektów
    }

    // tutaj obsługujemy exception, to z tąd trafia rządanie z url
    [HttpGet]
    public IActionResult Details(int id)
    {
        var travel = service.GetTravelById(id);
        if (travel is not null)
        {
            return View(travel);
        }
        else
        {
            return NotFound();
        }
        /*
        if (_travels.ContainsKey(id))
        {
            return View(_travels[id]);
        }
        else
        {
            return NotFound();
        }
        */
    }
    
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var travel = service.GetTravelById(id);

        if (travel is not null)
        {
            return View(travel);
        }
        else
        {
            return NotFound();
        }
        /*
        if (_travels.ContainsKey(id))
        {
            return View(_travels[id]);
        }
        else
        {
            return NotFound();
        }
        */
    }

    
    [HttpPost]
    public IActionResult Edit(Travel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        // aktualizacja obiektu
        service.UpdateTravel(model);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var travel = service.GetTravelById(id);

        if (travel is not null)
        {
            return View(travel);
        }
        else
        {
            return NotFound();
        }
        /*
        if (_travels.ContainsKey(id))
        {
            return View(_travels[id]);
        }
        else
        {
            return NotFound();
        }
        */
    }
    
    [HttpPost]
    public IActionResult DeleteConfirm(int id)
    {
        service.DeleteTravel(id);
        return RedirectToAction("Index");
        /*
         /tutaj nie sprawdzamy czy istnieje obiekt
        _travels.Remove(id);
        return RedirectToAction("Index");
         */

    }
}