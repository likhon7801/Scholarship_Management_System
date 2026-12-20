using ScholarshipHub.Helpers;
using ScholarshipHub.Interfaces;
using ScholarshipHub.Models;
using ScholarshipHub.Repository;
using System;
using System.Web.Mvc;

namespace ScholarshipHub.Controllers
{
    public class RegistrationController : BaseController
    {
        IOrganisationRepository OrgRepo = new OrganisationRepository();
        IUserRepository userRepo = new UserRepository();

        [HttpGet]
        public ActionResult OrganizationRegistration()
        {
            return View(new Organisation());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OrganizationRegistration(Organisation org, string ConfirmPassword)
        {
            // ApprovalPath / Information are filled in below from the uploaded files.
            KeepOnly("Name", "Username", "Password", "AddressLine", "City", "Postal",
                     "Country", "Email", "Contact", "Description", "ApprovalFile", "InformationFile");

            var approvalError = FileHelper.Validate(org.ApprovalFile, "Government approval file", true);
            var infoError = FileHelper.Validate(org.InformationFile, "Background information file", true);
            if (approvalError != null) ModelState.AddModelError("ApprovalFile", approvalError);
            if (infoError != null) ModelState.AddModelError("InformationFile", infoError);

            if (org.Password != ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Password and confirmation do not match.");
            }

            if (!string.IsNullOrWhiteSpace(org.Username) && ModelState.IsValidField("Username")
                && userRepo.UsernameExists(org.Username.Trim()))
            {
                ModelState.AddModelError("Username", "This username is already taken.");
            }

            if (!ModelState.IsValid)
            {
                return View(org);
            }

            try
            {
                org.Name = org.Name.Trim();
                org.Username = org.Username.Trim();
                org.Email = org.Email.Trim();
                org.ApprovalPath = FileHelper.Save(org.ApprovalFile, Server.MapPath("~/Organization/Approval/"), null);
                org.Information = FileHelper.Save(org.InformationFile, Server.MapPath("~/Organization/Information/"), null);

                OrgRepo.Insert(org);
                userRepo.Insert(new User
                {
                    Username = org.Username,
                    Password = org.Password,
                    Status = 3
                });

                TempData["success"] = "Account created. You can log in now.";
                return RedirectToAction("Login", "Login");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Registration failed. Please check your details and try again.");
                return View(org);
            }
        }

        [HttpGet]
        public ActionResult Login()
        {
            return RedirectToAction("Login", "Login");
        }
    }
}
