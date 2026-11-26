using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopsSite.Data;
using WorkshopsSite.Models;

namespace WorkshopsSite.Controllers
{
[Authorize]
public class ManageController(CatalogDB db) : Controller
{
    [HttpGet]
    public IActionResult Create(int? amount)
    {
        return View(new CreateWorkshopsViewModel
        {
            Workshops = [.. Enumerable.Range(0, amount ?? 1)
                          .Select(_ => new WorkshopInput())]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(CreateWorkshopsViewModel form, string? command)
    {
        if (command == "add")
        {
            ModelState.ClearValidationState(string.Empty);
            form.Workshops.Add(new WorkshopInput());
            return View(form);
        }

        if (form.Workshops.Count == 0)
        {
            ModelState.AddModelError(String.Empty, "Enter at least one workshop");
            form.Workshops.Add(new WorkshopInput());
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        foreach (var input in form.Workshops)
        {
            db.Workshops.Add(new Workshop
            {
                Title = input.Title.Trim(),
                Category = input.Category.Trim(),
                Date = input.Date!.Value,
                Room = input.Room.Trim(),
                Description = input.Description.Trim(),
                Level = input.Level.Trim(),
                DurationMinutes = input.DurationMinutes!.Value,
                SeatsLeft = input.SeatsLeft!.Value,
            });
        }

        db.SaveChanges();

        TempData["CreatedCount"] = form.Workshops.Count;

        return RedirectToAction("Index", "Workshops");
    }

    [HttpGet]
    public IActionResult Edit([FromRoute] int id)
    {
        var workshop = db.Workshops
            .AsNoTracking()
            .SingleOrDefault(w => w.Id == id);

        if (workshop is null)
        {
            return NotFound();
        }

        return View(new WorkshopInput
        {
            Title = workshop.Title,
            Category = workshop.Category,
            Date = workshop.Date,
            Room = workshop.Room,
            Description = workshop.Description,
            Level = workshop.Level,
            DurationMinutes = workshop.DurationMinutes,
            SeatsLeft = workshop.SeatsLeft
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit([FromRoute] int id, WorkshopInput input)
    {
        var workshop = db.Workshops.Find(id);
        if (workshop is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        workshop.Title = input.Title.Trim();
        workshop.Category = input.Category.Trim();
        workshop.Date = input.Date!.Value;
        workshop.Room = input.Room.Trim();
        workshop.Description = input.Description.Trim();
        workshop.Level = input.Level.Trim();
        workshop.DurationMinutes = input.DurationMinutes!.Value;
        workshop.SeatsLeft = input.SeatsLeft!.Value;

        db.SaveChanges();

        return RedirectToAction("Details", "Workshops", new { id });
    }
}
}