using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Http; // For Web API
using CrochetHeaven.Models; // ✅ Add this to access your DB context

namespace CrochetHeaven
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();

            // === Register Web API routes ===
            GlobalConfiguration.Configure(WebApiConfig.Register);

            // === Existing MVC setup ===
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // === Auto-create default instructor on startup ===
            try
            {
                using (var db = new CrochetHeavenDBCXT())
                {
                    var instructor = db.Users.FirstOrDefault(u => u.Email == "instructor@crochet.com");
                    if (instructor == null)
                    {
                        instructor = new User
                        {
                            FullName = "System Instructor",
                            Email = "instructor@crochet.com",
                            Password = "teach123",
                            // = "Instructor",
                            //DateCreated = DateTime.Now
                        };
                        db.Users.Add(instructor);
                        db.SaveChanges();

                        System.Diagnostics.Debug.WriteLine("✅ Instructor user created successfully at startup.");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("ℹ️ Instructor user already exists.");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ Failed to seed instructor: " + ex.Message);
            }
        }
    }
}
