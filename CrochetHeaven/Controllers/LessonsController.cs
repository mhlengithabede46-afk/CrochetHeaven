using System;
using System.Linq;
using System.Web.Mvc;
using CrochetHeaven.Models;

namespace CrochetHeaven.Controllers
{
    public class LessonsController : Controller
    {
        private readonly CrochetHeavenDBCXT db = new CrochetHeavenDBCXT();

        // ================================================
        // 🔹 GET: /Lessons
        // ================================================
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserID"]);
            var user = db.Users.Find(userId);

            if (user == null)
                return RedirectToAction("Login", "Account");

            // Flag for view
            ViewBag.HasPaid = user.HasPaid;

            var lessons = db.Lessons.ToList();
            return View(lessons);
        }

        // ================================================
        // 🔴 USER JOINS LIVE LESSON SESSION
        // ================================================
        public ActionResult JoinLiveLesson()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserID"]);

            // 🔍 1️⃣ Get all lessons this user is enrolled in
            var enrolledLessonIds = db.UserLessons
                .Where(u => u.UserID == userId)
                .Select(u => u.LessonID)
                .ToList();

            if (!enrolledLessonIds.Any())
            {
                TempData["Error"] = "⚠ You are not enrolled in any lessons.";
                return RedirectToAction("MyLessons");
            }

            // 🔍 2️⃣ Find the first currently live session matching any of those lessons
            var session = db.LiveLessonSessions
                .Where(s => s.IsLive && enrolledLessonIds.Contains(s.LessonID))
                .OrderByDescending(s => s.ScheduledAt)
                .FirstOrDefault();

            if (session == null)
            {
                TempData["Error"] = "❌ There is no active live session for your enrolled lessons right now.";
                return RedirectToAction("MyLessons");
            }

            // 🧾 3️⃣ Log attendance if not already logged
            var existingAttendance = db.LiveLessonAttendances
                .FirstOrDefault(a => a.LiveLessonSessionID == session.LiveLessonSessionID && a.UserID == userId);

            if (existingAttendance == null)
            {
                db.LiveLessonAttendances.Add(new LiveLessonAttendance
                {
                    LiveLessonSessionID = session.LiveLessonSessionID,
                    UserID = userId,
                    JoinedAt = DateTime.Now
                });
                db.SaveChanges();
            }

            // 🚀 4️⃣ Redirect user to the active live meeting link (Jitsi / Google Meet / YouTube)
            return Redirect(session.StreamUrl);
        }



        [HttpPost]
        public JsonResult UpdateAttendance(int lessonId, double progress)
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserID"]);

                var attendance = db.LessonAttendances
                    .FirstOrDefault(a => a.LessonID == lessonId && a.UserID == userId);

                if (attendance == null)
                {
                    attendance = new LessonAttendance
                    {
                        LessonID = lessonId,
                        UserID = userId,
                        ProgressPercent = progress,
                        IsCompleted = progress >= 99,
                        LastUpdated = DateTime.Now
                    };
                    db.LessonAttendances.Add(attendance);
                }
                else
                {
                    attendance.ProgressPercent = progress;
                    attendance.IsCompleted = progress >= 99;
                    attendance.LastUpdated = DateTime.Now;
                }

                db.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult StartLesson(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserID"]);

            var lesson = db.Lessons.Find(id);
            if (lesson == null)
                return HttpNotFound();

            var steps = db.LessonSteps
                .Where(s => s.LessonID == lesson.LessonID)
                .OrderBy(s => s.StepOrder)
                .ToList();

            var completedSteps = db.UserLessonProgresses
                .Where(p => p.UserID == userId && p.IsCompleted)
                .Select(p => p.LessonStepID)
                .ToList();

            foreach (var s in steps)
                s.IsMandatory = completedSteps.Contains(s.LessonStepID);

            int total = steps.Count;
            int done = completedSteps.Count(s => steps.Any(x => x.LessonStepID == s));
            double progress = total > 0 ? (done * 100.0 / total) : 0;

            ViewBag.Lesson = lesson;
            ViewBag.Progress = progress;

            return View("StartLesson", steps);
        }
        [HttpPost]
        public JsonResult MarkLessonComplete(int lessonId)
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserID"]);

                var userLesson = db.UserLessons
                    .FirstOrDefault(ul => ul.UserID == userId && ul.LessonID == lessonId);

                if (userLesson == null)
                {
                    // If not enrolled, enroll automatically
                    userLesson = new UserLesson
                    {
                        UserID = userId,
                        LessonID = lessonId,
                        DateJoined = DateTime.Now
                    };
                    db.UserLessons.Add(userLesson);
                }

                userLesson.IsCompleted = true;
                userLesson.DateCompleted = DateTime.Now;
                db.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult CompleteStep(int stepId)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserID"]);
            var step = db.LessonSteps.Find(stepId);
            if (step == null) return HttpNotFound();

            var existing = db.UserLessonProgresses.FirstOrDefault(p => p.UserID == userId && p.LessonStepID == stepId);
            if (existing == null)
            {
                db.UserLessonProgresses.Add(new UserLessonProgress
                {
                    UserID = userId,
                    LessonStepID = stepId,
                    IsCompleted = true,
                    CompletedAt = DateTime.Now
                });
                db.SaveChanges();
            }

            // check if all steps are complete
            var totalSteps = db.LessonSteps.Count(s => s.LessonID == step.LessonID);
            var done = db.UserLessonProgresses.Count(p => p.UserID == userId && p.IsCompleted &&
                db.LessonSteps.Any(s => s.LessonStepID == p.LessonStepID && s.LessonID == step.LessonID));

            if (done == totalSteps)
            {
                var userLesson = db.UserLessons.FirstOrDefault(u => u.UserID == userId && u.LessonID == step.LessonID);
                if (userLesson != null)
                {
                    userLesson.IsCompleted = true;
                    userLesson.DateCompleted = DateTime.Now;
                    db.SaveChanges();
                }
            }

            return RedirectToAction("StartLesson", new { id = step.LessonID });
        }

        // ================================================
        // 🔹 GET: /Lessons/Details/5
        // ================================================
        public ActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Index"); // or show a friendly error page

            var lesson = db.Lessons.Find(id);
            if (lesson == null)
                return HttpNotFound();

            return View(lesson);
        }


        // ================================================
        // 🔹 GET: /Lessons/Enroll/5
        // ================================================
        // GET: Lessons/Enroll/5
        // GET: Lessons/Enroll/5
        public ActionResult Enroll(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserID"]);
            var lesson = db.Lessons.Find(id);
            if (lesson == null)
                return HttpNotFound();

            // Check if already enrolled
            var existing = db.UserLessons.FirstOrDefault(u => u.UserID == userId && u.LessonID == id);
            if (existing == null)
            {
                db.UserLessons.Add(new UserLesson
                {
                    UserID = userId,
                    LessonID = id,
                    DateJoined = DateTime.Now,
                    IsCompleted = false
                });
                db.SaveChanges();
            }

            TempData["Success"] = $"You’ve successfully enrolled in {lesson.Title}!";
            return RedirectToAction("MyLessons");
        }



        // ================================================
        // 🔹 GET: /Lessons/MyLessons
        // GET: Lessons/MyLessons
        public ActionResult MyLessons()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserID"]);

            // Join UserLessons with Lessons
            var myLessons = db.UserLessons
                .Where(ul => ul.UserID == userId)
                .Select(ul => ul.Lesson)
                .ToList();

            return View(myLessons);
        }


        // ================================================
        // 🔹 GET: /Lessons/ReviewLesson/5
        // Displays all static steps (1–5) of the lesson
        // ================================================
        public ActionResult ReviewLesson2(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            var lesson = db.Lessons.Find(id);
            if (lesson == null)
                return HttpNotFound();

            // Build a list of existing static steps dynamically
            var steps = new[]
            {
        new { Order = 1, Title = lesson.Step1Title, Description = lesson.Step1Description },
        new { Order = 2, Title = lesson.Step2Title, Description = lesson.Step2Description },
        new { Order = 3, Title = lesson.Step3Title, Description = lesson.Step3Description },
        new { Order = 4, Title = lesson.Step4Title, Description = lesson.Step4Description },
        new { Order = 5, Title = lesson.Step5Title, Description = lesson.Step5Description },
    }
            .Where(s => !string.IsNullOrWhiteSpace(s.Title))
            .Select(s => new LessonStep
            {
                StepOrder = s.Order,
                StepTitle = s.Title,
                StepDescription = s.Description
            })
            .ToList();

            // 🧮 Calculate dummy progress (if you haven’t added UserLessonProgress yet)
            int totalSteps = steps.Count;
            int completedSteps = 0; // Replace later with actual DB tracking
            double progress = totalSteps > 0 ? (completedSteps * 100.0 / totalSteps) : 0;

            // 🎯 Pass data to view
            ViewBag.Lesson = lesson;
            ViewBag.LessonTitle = lesson.Title;
            ViewBag.LessonDescription = lesson.Description;
            ViewBag.VideoUrl = lesson.VideoUrl;
            ViewBag.Progress = progress;

            return View(steps);
        }
        // POST: Lessons/MarkStepComplete
        [HttpPost]
        public ActionResult MarkStepComplete(int stepId)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserID"]);

            var existing = db.UserLessonProgresses
                .FirstOrDefault(p => p.UserID == userId && p.LessonStepID == stepId);

            if (existing == null)
            {
                db.UserLessonProgresses.Add(new UserLessonProgress
                {
                    UserID = userId,
                    LessonStepID = stepId,
                    IsCompleted = true,
                    CompletedAt = DateTime.Now
                });
                db.SaveChanges();
            }

            var lessonId = db.LessonSteps
                .Where(s => s.LessonStepID == stepId)
                .Select(s => s.LessonID)
                .FirstOrDefault();

            return RedirectToAction("ReviewLesson2", new { id = lessonId });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
