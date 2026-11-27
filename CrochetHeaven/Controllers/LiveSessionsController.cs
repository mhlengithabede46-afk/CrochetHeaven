using System;
using System.Linq;
using System.Web.Mvc;
using CrochetHeaven.Models;
using System.Data.Entity;

namespace CrochetHeaven.Controllers
{
    public class LiveSessionsController : Controller
    {
        private readonly CrochetHeavenDBCXT db = new CrochetHeavenDBCXT();

        // ===============================
        // 📜 View all live sessions (Instructor)
        // ===============================
        public ActionResult Index()
        {
            if ((string)Session["UserRole"] != "Instructor")
                return RedirectToAction("Login", "Account");

            int instructorId = Convert.ToInt32(Session["UserID"]);

            var sessions = db.LiveLessonSessions
                .Where(s => s.InstructorID == instructorId)
                .OrderByDescending(s => s.ScheduledAt)
                .Include(s => s.Lesson)
                .ToList();

            return View(sessions);
        }

        // ===============================
        // 🗓️ Schedule a new session
        // ===============================
        public ActionResult Create()
        {
            ViewBag.LessonList = new SelectList(db.Lessons, "LessonID", "Title");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LiveLessonSession session)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.LessonList = new SelectList(db.Lessons, "LessonID", "Title");
                return View(session);
            }

            session.InstructorID = Convert.ToInt32(Session["UserID"]);
            session.IsLive = false;
            session.ScheduledAt = session.ScheduledAt == default(DateTime)
                ? DateTime.Now.AddMinutes(5)
                : session.ScheduledAt;

            db.LiveLessonSessions.Add(session);
            db.SaveChanges();

            TempData["Success"] = "✅ Live lesson session scheduled successfully!";
            return RedirectToAction("Index");
        }

        // ===============================
        // ▶️ Start Live Jitsi Session
        // ===============================
        [HttpPost]
        public ActionResult Start(int id)
        {
            var session = db.LiveLessonSessions.Find(id);
            if (session == null)
                return HttpNotFound();

            // ✅ Create a new Jitsi meeting link
            string roomName = $"CrochetHeaven-Lesson-{session.LessonID}-{Guid.NewGuid().ToString("N").Substring(0, 6)}";
            string liveUrl = $"https://meet.jit.si/{roomName}";

            // ✅ Update session data
            session.StreamUrl = liveUrl;
            session.IsLive = true;
            session.ScheduledAt = DateTime.Now;
            db.SaveChanges();

            TempData["Success"] = "🎥 Live Jitsi session started successfully!";
            return RedirectToAction("JoinLiveSession", new { id = session.LiveLessonSessionID });
        }

        // ===============================
        // 🎥 Join a Live Session (embed)
        // ===============================
        public ActionResult JoinLiveSession(int id)
        {
            var session = db.LiveLessonSessions
                .Include("Lesson")
                .FirstOrDefault(s => s.LiveLessonSessionID == id);

            if (session == null)
                return HttpNotFound();

            ViewBag.RoomUrl = session.StreamUrl;
            ViewBag.LessonTitle = session.Lesson?.Title ?? "Live Crochet Lesson";

            return View("JoinLiveSession", session);
        }

        // ===============================
        // 🛑 End a Live Session
        // ===============================
        [HttpGet]
        public ActionResult End(int id)
        {
            var session = db.LiveLessonSessions.Find(id);
            if (session == null)
                return HttpNotFound();

            session.IsLive = false;
            session.EndedAt = DateTime.Now;
            db.SaveChanges();

            TempData["Success"] = "🛑 Live session ended successfully.";
            return RedirectToAction("Index");
        }
    }
}
