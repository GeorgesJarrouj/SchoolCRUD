using Microsoft.AspNetCore.Mvc;
using SchoolCRUD.Data;
using SchoolCRUD.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace SchoolCRUD.Controllers
{
    public class SchoolController : Controller
    {
        private readonly ApplicationDbContext _db;

        public SchoolController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /School
        public IActionResult Index()
        {
            try
            {
                IEnumerable<School> objSchoolList = _db.Schools.ToList();
                return View(objSchoolList);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error loading schools: " + ex.Message);
                return View(new List<School>());
            }
        }

        // GET: /School/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /School/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(School obj)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(obj);

                _db.Schools.Add(obj);
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error creating school: " + ex.Message);
                return View(obj);
            }
        }

        // GET: /School/Edit/5
        public IActionResult Edit(int id)
        {
            try
            {
                var schoolFromDb = _db.Schools.Find(id);
                if (schoolFromDb == null)
                    return NotFound();

                return View(schoolFromDb);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error loading school: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /School/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(School obj)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(obj);

                var schoolFromDb = _db.Schools.Find(obj.Id);
                if (schoolFromDb == null)
                    return NotFound();

                schoolFromDb.Name = obj.Name;
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error updating school: " + ex.Message);
                return View(obj);
            }
        }

        // GET: /School/Delete/5
        public IActionResult Delete(int id)
        {
            try
            {
                var schoolFromDb = _db.Schools.Find(id);
                if (schoolFromDb == null)
                    return NotFound();

                return View(schoolFromDb);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error loading school: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /School/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePOST(int id)
        {
            try
            {
                var schoolFromDb = _db.Schools.Find(id);
                if (schoolFromDb == null)
                    return NotFound();

                _db.Schools.Remove(schoolFromDb);
                _db.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error deleting school: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
