using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AnimalsApp.Data;
using AnimalsApp.Models;

namespace AnimalsApp.Controllers
{
    public class AnimalsController : Controller
    {
        private readonly AnimalsContext _db;

        public AnimalsController(AnimalsContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var animals = await _db.Animals
                .Include(a => a.Species)
                .OrderBy(a => a.Name)
                .ToListAsync();

            return View(animals);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.SpeciesList = await _db.Species
                .OrderBy(s => s.Name)
                .ToListAsync();

            return View(new Animal());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Animal model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SpeciesList = await _db.Species
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                return View(model);
            }

            _db.Animals.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var animal = await _db.Animals.FindAsync(id);
            if (animal == null)
                return NotFound();

            ViewBag.SpeciesList = await _db.Species
                .OrderBy(s => s.Name)
                .ToListAsync();

            return View(animal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Animal model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.SpeciesList = await _db.Species
                    .OrderBy(s => s.Name)
                    .ToListAsync();
                return View(model);
            }

            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var animal = await _db.Animals
                .Include(a => a.Species)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)
                return NotFound();

            return View(animal);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var animal = await _db.Animals.FindAsync(id);
            if (animal == null)
                return NotFound();

            _db.Animals.Remove(animal);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var animal = await _db.Animals
                .Include(a => a.Species)
                .Include(a => a.Images)
                .Include(a => a.Facts)
                .Include(a => a.Sources)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)
                return NotFound();

            return View(animal);
        }



    }
}
