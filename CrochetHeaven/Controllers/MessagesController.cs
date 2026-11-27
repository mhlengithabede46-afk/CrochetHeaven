using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using CrochetHeaven.Models;

namespace CrochetHeaven.Controllers
{
    public class MessagesController : Controller
    {
        private readonly CrochetHeavenDBCXT db = new CrochetHeavenDBCXT();

        // ✅ GET: Messages (Inbox)
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            string userId = Session["UserID"].ToString();

            // Get all users the current user has communicated with
            var chatPartnerIds = db.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .Select(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Distinct()
                .ToList();

            var users = db.Users
                .Where(u => chatPartnerIds.Contains(u.UserID.ToString()))
                .OrderBy(u => u.FullName)
                .ToList();

            ViewBag.CurrentUserName = Session["FullName"];
            return View(users);
        }

        // ✅ Alias route: /Messages/Inbox → Index
        public ActionResult Inbox()
        {
            return RedirectToAction("Index");
        }

        // ✅ GET: Messages/Create
        public ActionResult Create()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserID"]);

            var users = db.Users
                .Where(u => u.UserID != userId)
                .OrderBy(u => u.FullName)
                .ToList();

            ViewBag.Users = new SelectList(users, "UserID", "FullName");
            return View();
        }

        // ✅ POST: Messages/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(int receiverId, string content)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            string senderId = Session["UserID"].ToString();

            if (receiverId <= 0)
            {
                TempData["Error"] = "Please select a valid recipient.";
                return RedirectToAction("Create");
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Message cannot be empty.";
                return RedirectToAction("Create");
            }

            var message = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId.ToString(),
                MessageContent = content.Trim(),
                DateSent = DateTime.Now,
                IsRead = false
            };

            db.Messages.Add(message);
            db.SaveChanges();

            // Cache receiver info
            var receiver = db.Users.Find(receiverId);
            if (receiver != null)
            {
                Session["ReceiverID"] = receiverId.ToString();
                Session["ReceiverName"] = receiver.FullName;
            }

            TempData["Success"] = "Message sent successfully!";
            return RedirectToAction("Chat", new { userId = receiverId });
        }

        // ✅ GET: Messages/Chat/{userId}
        public ActionResult Chat(int? userId)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            string senderId = Session["UserID"].ToString();
            string receiverId = userId?.ToString() ?? (Session["ReceiverID"]?.ToString());

            if (string.IsNullOrEmpty(receiverId))
                return RedirectToAction("Index");

            // Fetch all messages between the two users
            var messages = db.Messages
                .Where(m =>
                    (m.SenderId == senderId && m.ReceiverId == receiverId) ||
                    (m.SenderId == receiverId && m.ReceiverId == senderId))
                .OrderBy(m => m.DateSent)
                .ToList();

            var receiver = db.Users.Find(Convert.ToInt32(receiverId));
            ViewBag.OtherUser = receiver?.FullName ?? "Unknown User";
            ViewBag.LoggedInUserId = senderId;
            ViewBag.ReceiverID = receiverId;

            // Store receiver info for session continuity
            Session["ReceiverID"] = receiverId;
            Session["ReceiverName"] = receiver?.FullName;

            return View(messages);
        }

        // ✅ POST: Messages/Send
        [HttpPost]
        public ActionResult Send(int receiverId, string content)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            string senderId = Session["UserID"].ToString();

            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Message cannot be empty.";
                return RedirectToAction("Chat", new { userId = receiverId });
            }

            var message = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId.ToString(),
                MessageContent = content.Trim(),
                DateSent = DateTime.Now,
                IsRead = false
            };

            db.Messages.Add(message);
            db.SaveChanges();

            return RedirectToAction("Chat", new { userId = receiverId });
        }

        // ✅ Dispose cleanup
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
