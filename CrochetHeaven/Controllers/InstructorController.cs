using System;
using System.Linq;
using System.Web.Mvc;
using CrochetHeaven.Models;
using System.Data.Entity;
using Newtonsoft.Json;

namespace CrochetHeaven.Controllers
{
    public class InstructorController : Controller
    {
        private readonly CrochetHeavenDBCXT db = new CrochetHeavenDBCXT();

        private bool IsInstructor()
        {
            return Session["UserRole"]?.ToString() == "Instructor";
        }
        [HttpGet]
        public ActionResult SeedTestData()
        {
            int instructorId = Convert.ToInt32(Session["UserID"]);
            if (!db.Lessons.Any(l => l.CreatedByID == instructorId))
            {
                for (int i = 1; i <= 3; i++)
                {
                    var lesson = new Lesson
                    {
                        Title = $"Crochet Basics Part {i}",
                        Description = "Sample crochet lesson for dashboard test",
                        CreatedByID = instructorId,
                        DateAdded = DateTime.Now.AddDays(-i * 7)
                    };
                    db.Lessons.Add(lesson);
                    db.SaveChanges();

                    // Add some students
                    for (int s = 1; s <= 5; s++)
                    {
                        db.UserLessons.Add(new UserLesson
                        {
                            LessonID = lesson.LessonID,
                            UserID = s, // assumes some users exist
                            IsCompleted = (s % 2 == 0),
                            DateJoined = DateTime.Now.AddDays(-s * 2),
                            DateCompleted = (s % 2 == 0) ? DateTime.Now.AddDays(-s) : (DateTime?)null
                        });
                    }

                    // Add live session
                    db.LiveLessonSessions.Add(new LiveLessonSession
                    {
                        LessonID = lesson.LessonID,
                        StreamUrl = "https://example.com/fake-stream",
                        IsLive = false,
                        ScheduledAt = DateTime.Now.AddDays(-3)
                    });
                }

                db.SaveChanges();
            }

            TempData["Success"] = "✅ Test data seeded successfully!";
            return RedirectToAction("Dashboard");
        }


        public ActionResult Dashboard()
        {
            // --- Basic Counts ---
            Session["TotalUsers"] = db.Users.Count();
            Session["TotalLessons"] = db.Lessons.Count();
            Session["TotalEnrollments"] = db.UserLessons.Count();
            Session["TotalSteps"] = db.LessonSteps.Count();
            Session["TotalMessages"] = db.Messages.Count();
            Session["TotalForumPosts"] = db.ForumPosts.Count();
            Session["TotalAttendances"] = db.LessonAttendances.Count();
            Session["TotalLiveSessions"] = db.LiveLessonSessions.Count();
            Session["TotalLiveAttendances"] = db.LiveLessonAttendances.Count();

            // --- Derived Metrics ---
            int totalEnrollments = (int)Session["TotalEnrollments"];
            int completedLessons = db.UserLessons.Count(u => u.IsCompleted);
            double avgCompletion = totalEnrollments > 0
                ? Math.Round((completedLessons / (double)totalEnrollments) * 100, 2)
                : 0;
            Session["AvgCompletionRate"] = avgCompletion;

            // --- Chart 1: Monthly Enrollments ---
            var monthlyEnrollments = db.UserLessons
                .Where(u => u.DateJoined != null)
                .GroupBy(u => new { u.DateJoined.Year, u.DateJoined.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count()
                })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToList();

            // --- Chart 2: Lesson Performance ---
            var performance = db.UserLessons
                .GroupBy(u => u.Lesson.Title)
                .Select(g => new
                {
                    Lesson = g.Key,
                    Enrolled = g.Count(),
                    Completed = g.Count(x => x.IsCompleted)
                })
                .ToList();

            // --- Serialize chart data to JSON for JS ---
            Session["MonthlyEnrollments"] = Newtonsoft.Json.JsonConvert.SerializeObject(monthlyEnrollments);
            Session["Performance"] = Newtonsoft.Json.JsonConvert.SerializeObject(performance);

            // --- Optional ViewBag values (for quick summary on dashboard) ---
            ViewBag.TotalUsers = Session["TotalUsers"];
            ViewBag.TotalLessons = Session["TotalLessons"];
            ViewBag.TotalEnrollments = Session["TotalEnrollments"];
            ViewBag.TotalSteps = Session["TotalSteps"];
            ViewBag.TotalMessages = Session["TotalMessages"];
            ViewBag.TotalForumPosts = Session["TotalForumPosts"];
            ViewBag.AvgCompletionRate = Session["AvgCompletionRate"];

            return View();
        }



        // ✅ CREATE, LESSONS, ATTENDANCE same as before...
        public ActionResult Lessons()
        {
            if (!IsInstructor())
                return RedirectToAction("Login", "Account");

            int instructorId = Convert.ToInt32(Session["UserID"]);
            var lessons = db.Lessons.Where(l => l.CreatedByID == instructorId).ToList();
            return View(lessons);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
