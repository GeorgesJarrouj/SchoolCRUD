using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolCRUD.Data;
using SchoolCRUD.Models;

namespace SchoolCRUD.Controllers
{
    public class ClassController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ClassController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= INDEX =================
        public IActionResult Index()
        {
            var classes = _db.Classes
                             .Include(c => c.School)
                             .ToList();

            return View(classes);
        }

        // ================= CREATE (GET) =================
        public IActionResult Create()
        {
            ViewBag.SchoolList = _db.Schools
                .Select(s => new SelectListItem
                {
                    Text = s.Name,
                    Value = s.Id.ToString()
                }).ToList();

            return View();
        }

        // ================= CREATE (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Class obj)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.SchoolList = _db.Schools
                    .Select(s => new SelectListItem
                    {
                        Text = s.Name,
                        Value = s.Id.ToString()
                    }).ToList();

                return View(obj);
            }

            _db.Classes.Add(obj);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // ================= EDIT (GET) =================
        public IActionResult Edit(int id)
        {
            var obj = _db.Classes.Find(id);
            if (obj == null) return NotFound();

            ViewBag.Schools = _db.Schools.ToList();

            return View(obj);
        }

        // ================= EDIT (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Class obj)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Schools = _db.Schools.ToList();
                return View(obj);
            }

            _db.Classes.Update(obj);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE (GET) =================
        public IActionResult Delete(int id)
        {
            try
            {
                var classFromDb = _db.Classes
                                     .Include(c => c.School)
                                     .FirstOrDefault(c => c.Id == id);

                if (classFromDb == null)
                    return NotFound();

                return View(classFromDb);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error loading class: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }

        // ================= DELETE (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePOST(int id)
        {
            try
            {
                var classFromDb = _db.Classes.Find(id);
                if (classFromDb == null)
                    return NotFound();

                _db.Classes.Remove(classFromDb);
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error deleting class: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
