using System;
using System.Linq;
using System.Web.Mvc;
using CrochetHeaven.Models;

namespace CrochetHeaven.Controllers
{
    public class ForumController : Controller
    {
        private readonly CrochetHeavenDBCXT db = new CrochetHeavenDBCXT();

        // GET: Forum
        public ActionResult Index()
        {
            var posts = db.ForumPosts.OrderByDescending(p => p.DatePosted).ToList();
            return View(posts);
        }

        // GET: Forum/Create
        public ActionResult Create()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // POST: Forum/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ForumPost post)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                post.UserID = Convert.ToInt32(Session["UserID"]);
                post.DatePosted = DateTime.Now;
                db.ForumPosts.Add(post);
                db.SaveChanges();

                TempData["Success"] = "Post created successfully!";
                return RedirectToAction("Index");
            }

            return View(post);
        }

        // GET: Forum/Details/5
        public ActionResult Details(int id)
        {
            var post = db.ForumPosts.Find(id);
            if (post == null)
                return HttpNotFound();

            return View(post);
        }

        // POST: Forum/Like/5
        [HttpPost]
        public ActionResult Like(int id)
        {
            var post = db.ForumPosts.Find(id);
            if (post == null)
                return HttpNotFound();

            post.Likes++;
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
