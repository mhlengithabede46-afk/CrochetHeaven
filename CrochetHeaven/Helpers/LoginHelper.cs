using System.Web;
using CrochetHeaven.Models;

namespace CrochetHeaven.Helpers
{
    public static class LoginHelper
    {
        public static int? CurrentUserID
        {
            get => HttpContext.Current.Session["UserID"] as int?;
        }

        public static string CurrentUserName
        {
            get => HttpContext.Current.Session["FullName"] as string;
        }

        public static string CurrentUserRole
        {
            get => HttpContext.Current.Session["UserRole"] as string;
        }

        public static bool IsLoggedIn
        {
            get => HttpContext.Current.Session["UserID"] != null;
        }
    }
}
