using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolCRUD.Data;
using SchoolCRUD.Models;
using System.Linq;

namespace SchoolCRUD.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _db;
        public StudentController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ================= INDEX =================
        public IActionResult Index()
        {
            var students = _db.Students
                .Include(s => s.Class)
                .ThenInclude(c => c.School)
                .Include(s => s.StudentSubjects)
                    .ThenInclude(ss => ss.Subject)
                .ToList();
            return View(students);
        }

        // ================= CREATE (GET) =================
        public IActionResult Create()
        {
            LoadClasses();
            LoadSubjects();
            return View();
        }

        // ================= CREATE (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student, int[]? selectedSubjects)
        {
            if (!ModelState.IsValid)
            {
                LoadClasses(student.ClassId);
                LoadSubjects(selectedSubjects);
                return View(student);
            }

            _db.Students.Add(student);
            _db.SaveChanges();

            // Add selected subjects
            if (selectedSubjects != null)
            {
                foreach (var subId in selectedSubjects)
                {
                    _db.StudentSubjects.Add(new StudentSubject
                    {
                        StudentId = student.Id,
                        SubjectId = subId
                    });
                }
                _db.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        // ================= EDIT (GET) =================
        public IActionResult Edit(int id)
        {
            var student = _db.Students
                .Include(s => s.StudentSubjects)
                .FirstOrDefault(s => s.Id == id);

            if (student == null) return NotFound();

            LoadClasses(student.ClassId);
            LoadSubjects(student.StudentSubjects?.Select(ss => ss.SubjectId).ToArray());

            return View(student);
        }

        // ================= EDIT (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student, int[]? selectedSubjects)
        {
            if (!ModelState.IsValid)
            {
                LoadClasses(student.ClassId);
                LoadSubjects(selectedSubjects);
                return View(student);
            }

            _db.Students.Update(student);

            // Update subjects
            var existingSubjects = _db.StudentSubjects.Where(ss => ss.StudentId == student.Id);
            _db.StudentSubjects.RemoveRange(existingSubjects);

            if (selectedSubjects != null)
            {
                foreach (var subId in selectedSubjects)
                {
                    _db.StudentSubjects.Add(new StudentSubject
                    {
                        StudentId = student.Id,
                        SubjectId = subId
                    });
                }
            }

            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE (GET) =================
        public IActionResult Delete(int id)
        {
            var student = _db.Students
                .Include(s => s.Class)
                .ThenInclude(c => c.School)
                .Include(s => s.StudentSubjects)
                    .ThenInclude(ss => ss.Subject)
                .FirstOrDefault(s => s.Id == id);

            if (student == null) return NotFound();
            return View(student);
        }

        // ================= DELETE (POST) =================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _db.Students.Find(id);
            if (student == null) return NotFound();

            // Remove student-subject links first
            var studentSubjects = _db.StudentSubjects.Where(ss => ss.StudentId == id);
            _db.StudentSubjects.RemoveRange(studentSubjects);

            _db.Students.Remove(student);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // ================= HELPERS =================
        private void LoadClasses(int selectedClassId = 0)
        {
            ViewBag.Classes = _db.Classes
                .Include(c => c.School)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name + " (" + c.School.Name + ")",
                    Selected = c.Id == selectedClassId
                }).ToList();
        }

        private void LoadSubjects(int[]? selectedSubjectIds = null)
        {
            ViewBag.Subjects = _db.Subjects
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name,
                    Selected = selectedSubjectIds != null && selectedSubjectIds.Contains(s.Id)
                }).ToList();
        }
    }
}
