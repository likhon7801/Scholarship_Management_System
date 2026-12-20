using ScholarshipHub.Filters;
using ScholarshipHub.Helpers;
using ScholarshipHub.Interfaces;
using ScholarshipHub.Models;
using ScholarshipHub.Repository;
using System;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ScholarshipHub.Controllers
{
    public class UniversityController : BaseController
    {
        IUniversityRepository uniRepo = new UniversityRepository();
        IUserRepository userRepo = new UserRepository();

        [RoleAuthorize(2)]
        public ActionResult Index()
        {
            var username = Session["Username"] as string;
            var uni = uniRepo.GetAll().FirstOrDefault(u => u.username == username);
            if (uni == null)
            {
                Session.Clear();
                return RedirectToAction("Login", "Login");
            }
            return View(uni);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View(new University());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(University uni, HttpPostedFileBase ApprovalFile, string ConfirmPassword)
        {
            // ApprovalPath is filled in below from the uploaded file.
            KeepOnly("Name", "username", "password", "email", "Contact", "AddressLine", "Contry",
                     "City", "Zip", "Motto", "Mission", "Vision", "descripton");

            var fileError = FileHelper.Validate(ApprovalFile, "Approval document", true);
            if (fileError != null) ModelState.AddModelError("ApprovalFile", fileError);

            if (uni.password != ConfirmPassword)
                ModelState.AddModelError("ConfirmPassword", "Password and confirmation do not match.");

            if (!string.IsNullOrWhiteSpace(uni.username) && ModelState.IsValidField("username")
                && userRepo.UsernameExists(uni.username.Trim()))
                ModelState.AddModelError("username", "This username is already taken.");

            if (!ModelState.IsValid)
            {
                return View(uni);
            }

            try
            {
                uni.username = uni.username.Trim();
                var folder = Server.MapPath(ConfigurationManager.AppSettings["FilesPath"]);
                uni.ApprovalPath = FileHelper.Save(ApprovalFile, folder, uni.username + "-");

                uniRepo.Insert(uni);
                userRepo.Insert(new User
                {
                    Username = uni.username,
                    Password = uni.password,
                    Status = 2
                });

                TempData["success"] = "University account created. You can log in now.";
                return RedirectToAction("Login", "Login");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Registration failed. Please check your details and try again.");
                return View(uni);
            }
        }
    }
}
