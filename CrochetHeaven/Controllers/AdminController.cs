using System;
using System.Linq;
using System.Web.Mvc;
using CrochetHeaven.Models;

namespace CrochetHeaven.Controllers
{
    public class AdminController : Controller
    {
        private readonly CrochetHeavenDBCXT db = new CrochetHeavenDBCXT();

        public ActionResult Dashboard()
        {
            // Simulate basic queries (replace with actual queries)
            int totalUsers = db.Users.Count();
            int totalLessons = db.Lessons.Count();
            int totalEnrollments = db.UserLessons.Count();
            int totalPosts = db.ForumPosts.Count(); // assuming you have a forum posts table

            // ✅ Store the high-level stats in Session
            Session["TotalUsers"] = totalUsers;
            Session["TotalLessons"] = totalLessons;
            Session["TotalEnrollments"] = totalEnrollments;
            Session["TotalPosts"] = totalPosts;

            // ✅ Optional: aggregate monthly data for graphs
            Session["UserGrowth"] = db.Users
                .GroupBy(u => u.DateRegistered.Month)
                .Select(g => g.Count())
                .ToList();

            Session["LessonGrowth"] = db.Lessons
                .GroupBy(l => l.DateAdded.Month)
                .Select(g => g.Count())
                .ToList();

            Session["AttendanceData"] = new[] { totalEnrollments, db.UserLessons.Count(x => x.IsCompleted) };
            Session["ForumData"] = new[] { db.ForumPosts.Count(), db.Messages.Count()};

            return View();
        }


        [HttpGet]
        public JsonResult RefreshDashboardStats()
        {
            return Json(new
            {
                TotalUsers = db.Users.Count(),
                TotalLessons = db.Lessons.Count(),
                TotalEnrollments = db.UserLessons.Count(),
                TotalPosts = db.ForumPosts.Count()
            }, JsonRequestBehavior.AllowGet);
        }

        // ✅ View all Users
        public ActionResult Users()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View(db.Users.ToList());
        }

        // ✅ View all Lessons
        public ActionResult Lessons()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View(db.Lessons.ToList());
        }

        public ActionResult Attendance()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var attendance = db.UserLessons
                .Join(db.Users, ul => ul.UserID, u => u.UserID, (ul, u) => new { ul, u })
                .Join(db.Lessons, x => x.ul.LessonID, l => l.LessonID, (x, l) => new AttendanceViewModel
                {
                    FullName = x.u.FullName,           // ✅ real field from User
                    LessonTitle = l.Title,             // ✅ from Lesson
                    DateJoined = x.ul.DateJoined,      // ✅ from UserLesson
                    IsCompleted = x.ul.IsCompleted     // ✅ from UserLesson
                })
                .OrderBy(a => a.LessonTitle)
                .ToList();

            return View(attendance);
        }


        private bool IsAdmin()
        {
            return Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin";
        }
    }
}
