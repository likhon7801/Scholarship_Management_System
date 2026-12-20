using System.Web.Mvc;

namespace ScholarshipHub.Controllers
{
    public class LogoutController : Controller
    {
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Login");
        }
    }
}
