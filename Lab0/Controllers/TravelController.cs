using Lab0.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab0.Controllers;

public class TravelController(ITravelService service) : Controller
{
    private static int _i = 2;
    public IActionResult Index()
    {
        return View(service.GetTravels());//jak jest na żółto, to nie ma tego widoku (create new index with layout)
    }

    [HttpGet] // wyświetlenie formularza
    public IActionResult Create()
    {
        var agencies = service.GetAgencies();
        ViewBag.AgencyId = new SelectList(agencies, "Id", "Name");
        return View();
    }
    
    [HttpPost] // odbiór danych i zapisanie do bazy - tutaj będzie przycisk
    public IActionResult Create(Travel model) //wcześniej było (string model) ale teraz zmieniamy na faktyczny model w tym przypadku (Travel model)
    {
        if (!ModelState.IsValid) // jeżeli są niepoprawne to wracamy do formularza
        {
            var agencies = service.GetAgencies();
            ViewBag.AgencyId = new SelectList(agencies, "Id", "Name");
            
            return View(model);
        }
        // zapisanie obiektu
        service.AddTravel(model);
        return RedirectToAction("Index"); // jeżeli są poprawne przejdź do listy obiektów
    }

    // tutaj obsługujemy exception, to z tąd trafia żądanie z url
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
    }
    
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var travel = service.GetTravelById(id);

        if (travel is not null)
        {
            var agencies = service.GetAgencies();
            ViewBag.AgencyId = new SelectList(agencies, "Id", "Name", travel.AgencyId);
            return View(travel);
        }
        else
        {
            return NotFound();
        }
    }

    
    [HttpPost]
    public IActionResult Edit(Travel model)
    {
        if (!ModelState.IsValid)
        {
            var agencies = service.GetAgencies();
            ViewBag.AgencyId = new SelectList(agencies, "Id", "Name", model.AgencyId);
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
    }
    
    [HttpPost]
    public IActionResult DeleteConfirm(int id)
    {
        service.DeleteTravelById(id);
        return RedirectToAction("Index");
    }
}