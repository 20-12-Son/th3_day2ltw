using Microsoft.AspNetCore.Mvc;
using th3_day2ltw.Data;
using th3_day2ltw.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace th3_day2ltw.Controllers
{
   

    public class LearnerController : Controller
    {
        // them 2 action
        public IActionResult Create()
        {
            var majors = new List<SelectListItem>();
            foreach (var major in db.Majors)
            {
                majors.Add(new SelectListItem
                {
                    Value = major.MajorId.ToString(),
                    Text = major.MajorName
                });
            }
            ViewBag.Majors = majors;
            ViewBag.MajorId = new SelectList(db.Majors, "MajorId", "MajorName");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("FirstMidName,LastName,MajorID,EnrollmentDate")] Learner learner)
        {
            if (ModelState.IsValid)
            {
                db.Learners.Add(learner);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MajorId = new SelectList(db.Majors, "MajorId", "MajorName");
            return View();
        }
        private SchoolContext db;
        public LearnerController(SchoolContext context)
        {
            db = context;
        }
        public IActionResult Index(int? mid)
        {
            if (mid == null)
            {
                var learners = db.Learners
                                 .Include(l => l.Major)  // Bắt buộc Include để load Major
                                 .ToList();
                return View(learners);
            }
            else
            {
                var learners = db.Learners
                                 .Where(l => l.MajorId == mid)
                                 .Include(l => l.Major)  // Bắt buộc Include để load Major
                                 .ToList();
                return View(learners);
            }
            }
        public IActionResult Edit(int id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var learner = db.Learners.Find(id);
            if (learner == null)
            {
                return NotFound();
            }

            ViewBag.MajorID = new SelectList(db.Majors, "MajorID", "MajorName", learner.MajorId);
            return View(learner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id,[Bind( "LearnerID,FirstMidName,LastName,MajorID,EnrollmentDate")] Learner learner)
        {
            if (id != learner.LearnerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    db.Update(learner);
                    db.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LearnerExists(learner.LearnerId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MajorID = new SelectList(db.Majors, "MajorID", "MajorName", learner.MajorId);
            return View(learner);
        }
        private bool LearnerExists(int id)
        {
             return db.Learners.Any(e => e.LearnerId == id);
        }
        public IActionResult Delete(int id)
        {
            if (id == null) // db.Learners == null
            {
                return NotFound();
            }

            var learner = db.Learners.Include(l => l.Major)
                                     .Include(l => l.Enrollments)
                                     .FirstOrDefault(m => m.LearnerId == id);

            if (learner == null)
            {
                return NotFound();
            }

            if (learner.Enrollments.Count() > 0)
            {
                // return Content("This learner has some enrollments, can't delete");
                // Giả sử logic là chỉ không cho xóa nếu có Enrollments
                ViewData["ErrorMessage"] = "This learner has some enrollments, can't delete";
            }

            return View(learner);
        }

        // [POST: Learner/Delete/5]
        // [HttpPost, ActionName("Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (db.Learners == null)
            {
                // return Problem("Entity set 'Learners' is null.");
                return NotFound(); // Hoặc xử lý lỗi theo cách khác
            }

            var learner = db.Learners.Find(id);
            if (learner != null)
            {
                db.Learners.Remove(learner);
            }

            db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

       public IActionResult LearnerByMajor(int mid)
        {
            var learners = db.Learners
                             .Where(l => l.MajorId == mid)
                             .Include(l => l.Major)  // Bắt buộc Include để load Major
                             .ToList();
            return PartialView("LearnerTable", learners);
        }
    }
}

