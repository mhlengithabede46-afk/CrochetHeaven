using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CrochetHeaven.Models;

namespace CrochetHeaven.Controllers
{
    public class UsersController : Controller
    {
        private CrochetHeavenDBCXT db = new CrochetHeavenDBCXT();

        // GET: Users
        public ActionResult Index()
        {
            return View(db.Users.ToList());
        }
        public ActionResult GetUserLessons()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            var lessons = db.UserLessons
                .Where(u => u.UserID == userId)
                .Select(u => new
                {
                    u.Lesson.LessonID,
                    u.Lesson.Title
                })
                .ToList();

            return Json(lessons, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Dashboard()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserID"]);

            // 🔹 Get the last enrolled lesson
            var lastLesson = db.UserLessons
                .Where(u => u.UserID == userId)
                .OrderByDescending(u => u.DateJoined)
                .Select(u => u.Lesson)
                .FirstOrDefault();

            ViewBag.LastLesson = lastLesson;
            ViewBag.FullName = Session["FullName"]?.ToString() ?? "User";

            // 🔹 Get all lesson IDs the user is enrolled in
            var enrolledLessonIds = db.UserLessons
                .Where(u => u.UserID == userId)
                .Select(u => u.LessonID)
                .ToList();

            // 🔹 Fetch currently live sessions for those lessons
            var activeSessions = db.LiveLessonSessions
                .Where(s => s.IsLive && enrolledLessonIds.Contains(s.LessonID))
                .ToList();

            // Pass active sessions to the view
            return View(activeSessions);
        }




        // GET: Users/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }
        public ActionResult ReviewLesson(int? lessonId)
        {
            if (lessonId == null)
                return RedirectToAction("MyLessons");

            // ✅ Get the current user
            int userId = Convert.ToInt32(Session["UserID"]);

            // ✅ Fetch lesson
            var lesson = db.Lessons.Find(lessonId);
            if (lesson == null)
                return HttpNotFound();

            // ✅ Get lesson steps (ordered)
            var steps = db.LessonSteps
                .Where(s => s.LessonID == lesson.LessonID)
                .OrderBy(s => s.StepOrder)
                .ToList();

            // ✅ Extract step IDs first (so EF can handle Contains)
            var stepIds = steps.Select(s => s.LessonStepID).ToList();

            // ✅ Get user's progress for this lesson
            var progressRecords = db.UserLessonProgresses
                .Where(p => p.UserID == userId && stepIds.Contains(p.LessonID))
                .ToList();

            // ✅ Mark completed steps
            foreach (var step in steps)
            {
                step.IsMandatory = progressRecords.Any(p => p.LessonStepID == step.LessonStepID && p.IsCompleted);
            }

            // ✅ Calculate progress
            int totalSteps = steps.Count;
            int completedSteps = progressRecords.Count(p => p.IsCompleted);
            double progress = totalSteps > 0 ? (completedSteps * 100.0 / totalSteps) : 0;

            // ✅ Pass data to the view
            ViewBag.LessonTitle = lesson.Title;
            ViewBag.LessonDescription = lesson.Description;
            ViewBag.Progress = Math.Round(progress, 1);

            return View(steps);
        }




        public ActionResult MarkStepComplete(int stepId)
        {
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

            var lessonId = db.LessonSteps.Find(stepId)?.LessonID;
            return RedirectToAction("ReviewLesson", new { lessonId });
        }

        // GET: Users/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "UserID,FullName,Email,Password,PhoneNumber,Location,DateRegistered,AttendedLessons,CompletedLessons,ForumPosts,RatingsGiven")] User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(user);
        }
        // GET: User/Register
        public ActionResult Register()
        {
            return View() ;
        }

        // POST: User/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User user)
        {
            if (!ModelState.IsValid) return View(user);

            if (db.Users.Any(u => u.Email == user.Email))
            {
                ViewBag.Error = "Email already registered.";
                return View(user);
            }

            db.Users.Add(user);
            db.SaveChanges();

            TempData["Success"] = "Registration successful. You can now log in.";
            return RedirectToAction("Login", "Account");
        }
        [HttpPost]
        public ActionResult JoinLiveLesson()
        {
            int userId = Convert.ToInt32(Session["UserID"]);

            // 🔹 Get the user’s active enrolled lesson
            var enrolledLessonIds = db.UserLessons
                .Where(u => u.UserID == userId)
                .Select(u => u.LessonID)
                .ToList();

            if (!enrolledLessonIds.Any())
            {
                TempData["Error"] = "⚠ You’re not enrolled in any lessons.";
                return RedirectToAction("Dashboard", "Users");
            }

            // 🔹 Find any currently live session that matches an enrolled lesson
            var liveSession = db.LiveLessonSessions
                .Where(s => s.IsLive && enrolledLessonIds.Contains(s.LessonID))
                .OrderByDescending(s => s.ScheduledAt)
                .FirstOrDefault();

            if (liveSession == null)
            {
                TempData["Error"] = "⚠ There are no active live sessions for your enrolled lessons right now.";
                return RedirectToAction("Dashboard", "Users");
            }

            // ✅ Go directly to the live session (Jitsi, Google, YouTube, etc.)
            return Redirect(liveSession.StreamUrl);
        }



        public ActionResult MyLessons()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserID"]);

            var userLessons = (from ul in db.UserLessons
                               join l in db.Lessons on ul.LessonID equals l.LessonID
                               where ul.UserID == userId
                               select new LessonProgressViewModel
                               {
                                   LessonID = l.LessonID,
                                   Title = l.Title,
                                   DifficultyLevel = l.DifficultyLevel,
                                   Description = l.Description,
                                   IsCompleted = ul.IsCompleted,
                                   DateCompleted = ul.DateCompleted
                               }).ToList();

            return View(userLessons);
        }

        [HttpPost]
        public ActionResult MarkLessonCompleted(int lessonId)
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            var userLesson = db.UserLessons.FirstOrDefault(ul => ul.UserID == userId && ul.LessonID == lessonId);

            if (userLesson != null)
            {
                userLesson.IsCompleted = true;
                userLesson.DateCompleted = DateTime.Now;
                db.SaveChanges();
                TempData["Message"] = "Lesson marked as completed!";
            }

            return RedirectToAction("MyLessons");
        }


        // GET: Users/Dashboard
        

        // GET: Users/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // POST: Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "UserID,FullName,Email,Password,PhoneNumber,Location,DateRegistered,AttendedLessons,CompletedLessons,ForumPosts,RatingsGiven")] User user)
        {
            if (ModelState.IsValid)
            {
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(user);
        }

        // GET: Users/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            User user = db.Users.Find(id);
            db.Users.Remove(user);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
