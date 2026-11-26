using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopsSite.Data;
using WorkshopsSite.Models;

namespace WorkshopsSite.Controllers
{
public class WorkshopsController(CatalogDB db) : Controller
{
    [HttpGet]
    public IActionResult Index(string? category)
    {
        var catalogue = db.Workshops.AsNoTracking();
        var totalCount = catalogue.Count();
        var categories = catalogue.Select(workshop => workshop.Category).Distinct().OrderBy(name => name).ToList();

        var matching = catalogue;

        if (!string.IsNullOrEmpty(category))
        {
            matching = matching.Where(workshop => workshop.Category == category);
        }

        var workshops = matching.OrderBy(workshop => workshop.Date).ThenBy(workshop => workshop.Id).ToList();

        return View(new CatalogViewModel(workshops, categories, category, totalCount));
    }

    [HttpGet]
    public IActionResult Details([FromRoute] int id)
    {
        var workshop = db.Workshops
            .AsNoTracking()
            .SingleOrDefault(w => w.Id == id);

        if (workshop is null)
        {
            return NotFound();
        }

        return View(workshop);
    }
}
}