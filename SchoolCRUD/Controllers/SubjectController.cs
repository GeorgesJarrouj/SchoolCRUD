using Microsoft.AspNetCore.Mvc;
using SchoolCRUD.Data;
using SchoolCRUD.Models;
using System.Linq;

namespace SchoolCRUD.Controllers
{
    public class SubjectController : Controller
    {
        private readonly ApplicationDbContext _db;
        public SubjectController(ApplicationDbContext db)
        {
            _db = db;
        }

        // INDEX
        public IActionResult Index()
        {
            var subjects = _db.Subjects.ToList();
            return View(subjects);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Subject subject)
        {
            if (!ModelState.IsValid) return View(subject);

            _db.Subjects.Add(subject);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var subject = _db.Subjects.Find(id);
            if (subject == null) return NotFound();
            return View(subject);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Subject subject)
        {
            if (!ModelState.IsValid) return View(subject);

            _db.Subjects.Update(subject);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // DELETE GET
        public IActionResult Delete(int id)
        {
            var subject = _db.Subjects.Find(id);
            if (subject == null) return NotFound();
            return View(subject);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var subject = _db.Subjects.Find(id);
            if (subject == null) return NotFound();

            _db.Subjects.Remove(subject);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
