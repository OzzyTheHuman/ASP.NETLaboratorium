using Lab0.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab0.Controllers;

[Authorize]
public class TravelController(ITravelService service) : Controller
{
    private static int _i = 2;

    [AllowAnonymous]
    public IActionResult Index(int page = 1, int size = 10)
    {
        int totalItems = service.GetTravelCount();
        var pagingList = PagingListAsync<Travel>.Create(
            (p, s) => service.GetTravelsAsync(p, s),
            totalItems,
            page,
            size
        );

        return View(pagingList); //jak jest na żółto, to nie ma tego widoku (create new index with layout)
    }

    [HttpGet] // wyświetlenie formularza
    public IActionResult Create()
    {
        var model = new Travel();
        //model.AgenciesList = GetAgenciesSelectList();
        return View(model);
    }
    
    [HttpPost] // odbiór danych i zapisanie do bazy - tutaj będzie przycisk
    public IActionResult Create(Travel model) //wcześniej było (string model) ale teraz zmieniamy na faktyczny model w tym przypadku (Travel model)
    {
        if (!ModelState.IsValid) // jeżeli są niepoprawne to wracamy do formularza
        {
            model.AgenciesList = GetAgenciesSelectList();
            return View(model);
        }
        // zapisanie obiektu
        service.AddTravel(model);
        return RedirectToAction("Index");
    }

    // tutaj obsługujemy exception, to z tąd trafia żądanie z url
    [HttpGet]
    [AllowAnonymous]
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

    [Authorize(Roles = "admin")] 
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var travel = service.GetTravelById(id);

        if (travel is not null)
        {
            travel.AgenciesList = GetAgenciesSelectList();
            return View(travel);
        }
        else
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "admin")] 
    [HttpPost]
    public IActionResult Edit(Travel model)
    {
        if (!ModelState.IsValid)
        {
            model.AgenciesList = GetAgenciesSelectList();
            return View(model);
        }
        // aktualizacja obiektu
        service.UpdateTravel(model);
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "admin")]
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

    [Authorize(Roles = "admin")] 
    [HttpPost]
    public IActionResult DeleteConfirm(int id)
    {
        service.DeleteTravelById(id);
        return RedirectToAction("Index");
    }

    private List<SelectListItem> GetAgenciesSelectList()
    {
        var agencies = service.GetAgencies();
        return agencies
            .Select(a => new SelectListItem()
            {
                Value = a.Id.ToString(),
                Text = a.Name
            })
            .ToList();
    }
}