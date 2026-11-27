using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CrochetHeaven.Models;
using CrochetHeaven.Models.ViewModels;

namespace CrochetHeaven.Controllers
{
    public class InstructorLessonsController : Controller
    {
        private readonly CrochetHeavenDBCXT db = new CrochetHeavenDBCXT();

        // =============================
        // 🔒 Utility: Instructor Check
        // =============================
        private bool IsInstructor()
        {
            return Session["UserRole"] != null && Session["UserRole"].ToString() == "Instructor";
        }

        // =============================
        // 📋 LESSON MANAGEMENT
        // =============================

        public ActionResult Index()
        {
            if (!IsInstructor())
                return RedirectToAction("Login", "Account");

            var lessons = db.Lessons.ToList();
            return View(lessons);
        }

        // CREATE LESSON
        public ActionResult Create()
        {
            if (!IsInstructor())
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Lesson lesson,
            HttpPostedFileBase ThumbnailImage,
            HttpPostedFileBase VideoFile,
            IEnumerable<HttpPostedFileBase> Step1Image,
            IEnumerable<HttpPostedFileBase> Step2Image,
            IEnumerable<HttpPostedFileBase> Step3Image,
            IEnumerable<HttpPostedFileBase> Step4Image,
            IEnumerable<HttpPostedFileBase> Step5Image)
        {
            if (!IsInstructor())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(lesson);

            try
            {
                // Basic Info
                lesson.CreatedByID = Convert.ToInt32(Session["UserID"] ?? 1);
                lesson.DateAdded = DateTime.Now;

                // Thumbnail Upload
                if (ThumbnailImage != null && ThumbnailImage.ContentLength > 0)
                {
                    string imgPath = Server.MapPath("~/Uploads/Thumbnails/");
                    System.IO.Directory.CreateDirectory(imgPath);
                    string fileName = Guid.NewGuid() + System.IO.Path.GetExtension(ThumbnailImage.FileName);
                    string fullPath = System.IO.Path.Combine(imgPath, fileName);
                    ThumbnailImage.SaveAs(fullPath);
                    lesson.Description = "/Uploads/Thumbnails/" + fileName;
                }

                // Video Upload
                if (VideoFile != null && VideoFile.ContentLength > 0)
                {
                    try
                    {
                        string videoDir = Server.MapPath("~/Uploads/Videos/");
                        System.IO.Directory.CreateDirectory(videoDir);

                        string ext = System.IO.Path.GetExtension(VideoFile.FileName);
                        string fileName = Guid.NewGuid().ToString("N") + ext;
                        string fullPath = System.IO.Path.Combine(videoDir, fileName);

                        // Save video to server
                        VideoFile.SaveAs(fullPath);

                        // ✅ Use a clean relative URL so it works in production & IIS
                        lesson.VideoUrl = Url.Content("~/Uploads/Videos/" + fileName);
                    }
                    catch (Exception ex)
                    {
                        // Log the error but don’t crash the lesson creation
                        System.Diagnostics.Debug.WriteLine("Video upload failed: " + ex.Message);
                        TempData["Warning"] = "⚠ Video upload failed, but the lesson was saved.";
                    }
                }


                // Save Lesson
                db.Lessons.Add(lesson);
                db.SaveChanges();

                // Steps
                var stepList = new List<LessonStep>();
                void AddStep(int order, string title, string desc, string group, HttpPostedFileBase image)
                {
                    if (!string.IsNullOrWhiteSpace(title))
                    {
                        var step = new LessonStep
                        {
                            LessonID = lesson.LessonID,
                            StepOrder = order,
                            StepTitle = title,
                            StepDescription = desc,
                            StepGroup = group,
                            DateAdded = DateTime.Now
                        };

                        if (image != null && image.ContentLength > 0)
                        {
                            string path = Server.MapPath("~/Uploads/Steps/");
                            System.IO.Directory.CreateDirectory(path);
                            string stepFileName = Guid.NewGuid() + System.IO.Path.GetExtension(image.FileName);
                            string fullStepPath = System.IO.Path.Combine(path, stepFileName);
                            image.SaveAs(fullStepPath);
                            step.ImageUrl = "/Uploads/Steps/" + stepFileName;
                        }

                        stepList.Add(step);
                    }
                }

                AddStep(1, lesson.Step1Title, lesson.Step1Description, "Part 1", Step1Image?.FirstOrDefault());
                AddStep(2, lesson.Step2Title, lesson.Step2Description, "Part 2", Step2Image?.FirstOrDefault());
                AddStep(3, lesson.Step3Title, lesson.Step3Description, "Part 3", Step3Image?.FirstOrDefault());
                AddStep(4, lesson.Step4Title, lesson.Step4Description, "Part 4", Step4Image?.FirstOrDefault());
                AddStep(5, lesson.Step5Title, lesson.Step5Description, "Part 5", Step5Image?.FirstOrDefault());

                if (stepList.Any())
                {
                    db.LessonSteps.AddRange(stepList);
                    db.SaveChanges();
                }

                TempData["Success"] = "✅ Lesson created successfully!";
                return RedirectToAction("Dashboard", "Instructor");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "❌ Error saving lesson: " + ex.Message;
                return View(lesson);
            }
        }

        // EDIT LESSON
        public ActionResult Edit(int id)
        {
            if (!IsInstructor())
                return RedirectToAction("Login", "Account");

            var lesson = db.Lessons.Find(id);
            if (lesson == null)
                return HttpNotFound();

            return View(lesson);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Lesson lesson)
        {
            if (!IsInstructor())
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                db.Entry(lesson).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Lesson updated successfully!";
                return RedirectToAction("Index");
            }

            return View(lesson);
        }

        // DELETE LESSON
        public ActionResult Delete(int id)
        {
            if (!IsInstructor())
                return RedirectToAction("Login", "Account");

            var lesson = db.Lessons.Find(id);
            if (lesson == null)
                return HttpNotFound();

            return View(lesson);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (!IsInstructor())
                return RedirectToAction("Login", "Account");

            var lesson = db.Lessons.Find(id);
            db.Lessons.Remove(lesson);
            db.SaveChanges();

            TempData["Success"] = "Lesson deleted successfully!";
            return RedirectToAction("Index");
        }

        // =============================
        // 📊 ATTENDANCE
        // =============================
        public ActionResult Attendance(int id)
        {
            var lesson = db.Lessons.Find(id);
            if (lesson == null)
                return HttpNotFound();

            var attendees = (from ul in db.UserLessons
                             join u in db.Users on ul.UserID equals u.UserID
                             where ul.LessonID == id
                             select new CrochetHeaven.Models.ViewModels.AttendanceViewModel
                             {
                                 FullName = u.FullName,
                                 Email = u.Email,
                                 EnrolledOn = ul.DateJoined,
                                 IsCompleted = ul.IsCompleted
                             }).ToList();

            ViewBag.LessonTitle = lesson.Title;
            return View(attendees);
        }

        // =============================
        // 🎥 LIVE LESSON MANAGEMENT (Jitsi Only)
        // =============================

        public ActionResult ManageLiveLessons()
        {
            if (!IsInstructor())
                return RedirectToAction("Login", "Account");

            var sessions = db.LiveLessonSessions.Include("Lesson")
                .OrderByDescending(s => s.ScheduledAt).ToList();

            return View(sessions);
        }

        [HttpPost]
        public ActionResult Start(int id)
        {
            var session = db.LiveLessonSessions.Find(id);
            if (session == null)
                return HttpNotFound();

            // ✅ Generate unique Jitsi room URL
            string roomName = $"CrochetHeaven-{session.LessonID}-{Guid.NewGuid().ToString("N").Substring(0, 6)}";
            string liveUrl = $"https://meet.jit.si/{roomName}";

            // ✅ Save session data
            session.StreamUrl = liveUrl;
            session.IsLive = true;
            session.ScheduledAt = DateTime.Now;
            db.SaveChanges();

            TempData["Success"] = "🎥 Live Jitsi session started successfully!";
            return Redirect(liveUrl); // Open Jitsi room immediately
        }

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
            return RedirectToAction("Index", "LiveSessions");
        }
    }
}
