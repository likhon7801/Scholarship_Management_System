using ScholarshipHub.Interfaces;
using ScholarshipHub.Models;
using ScholarshipHub.Repository;
using System.Web.Mvc;

namespace ScholarshipHub.Controllers
{
    public class LoginController : BaseController
    {
        IUserRepository userRepo = new UserRepository();

        public ActionResult Index()
        {
            return RedirectToAction("Login");
        }

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["Role"] != null)
            {
                return RedirectToDashboard((int)Session["Role"]);
            }
            return View(new User());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(User u)
        {
            KeepOnly("Username", "Password");
            if (!ModelState.IsValid)
            {
                return View(u);
            }

            u.Username = u.Username.Trim();
            var user = userRepo.GetUser(u);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(new User { Username = u.Username });
            }

            Session.Clear();
            Session["Username"] = user.Username;
            Session["Role"] = user.Status;
            return RedirectToDashboard(user.Status);
        }

        [HttpGet]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public ActionResult RegistrationChoice()
        {
            return View();
        }

        private ActionResult RedirectToDashboard(int status)
        {
            if (status == 3)
            {
                return RedirectToAction("Index", "Organisation");
            }
            if (status == 2)
            {
                return RedirectToAction("Index", "University");
            }

            // Admin (0) and student (1) dashboards are not built yet.
            Session.Clear();
            TempData["error"] = "The dashboard for this account type is not available yet.";
            return RedirectToAction("Login");
        }
    }
}
