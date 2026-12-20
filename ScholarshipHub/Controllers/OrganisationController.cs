using ScholarshipHub.Filters;
using ScholarshipHub.Helpers;
using ScholarshipHub.Interfaces;
using ScholarshipHub.Models;
using ScholarshipHub.Repository;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ScholarshipHub.Controllers
{
    [RoleAuthorize(3)]
    public class OrganisationController : BaseController
    {
        IOrganisationRepository OrgRepo = new OrganisationRepository();
        IApplicationToOrganizationRepository appRepo = new ApplicationToOrganizationRepository();
        IOrganizationOfferRepository offerRepo = new OrganizationOfferRepository();

        private string Username
        {
            get { return Session["Username"] as string; }
        }

        [HttpGet]
        public ActionResult Index()
        {
            var org = OrgRepo.GetOrganisation(Username);
            if (org == null)
            {
                Session.Clear();
                return RedirectToAction("Login", "Login");
            }

            Session["Name"] = org.Name;
            Session["OrgID"] = org.id;
            Session["Email"] = org.Email;

            ViewBag.OfferCount = offerRepo.GetAll().Count(o => o.organization_id == org.id);
            ViewBag.PendingCount = appRepo.GetApp().Count(a => a.OrganizationOffer.organization_id == org.id);
            ViewBag.ApprovedCount = appRepo.GetApprove().Count(a => a.OrganizationOffer.organization_id == org.id);
            return View(org);
        }

        [HttpGet]
        public ActionResult Profile()
        {
            return View(OrgRepo.GetOrganisation(Username));
        }

        // ---------- Personal information ----------
        [HttpGet]
        public ActionResult Personal()
        {
            return View(OrgRepo.GetOrganisation(Username));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Personal(Organisation org)
        {
            KeepOnly("Name", "Email", "Contact", "Description");
            if (!ModelState.IsValid)
            {
                return View(org);
            }

            try
            {
                var current = OrgRepo.GetOrganisation(Username);
                current.Name = org.Name.Trim();
                current.Email = org.Email.Trim();
                current.Contact = org.Contact.Trim();
                current.Description = org.Description;
                OrgRepo.UpdatePersonal(current);

                Session["Name"] = current.Name;
                Session["Email"] = current.Email;
                TempData["success"] = "Personal information updated.";
                return RedirectToAction("Profile");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not save your changes. Please try again.");
                return View(org);
            }
        }

        // ---------- Address ----------
        [HttpGet]
        public ActionResult Address()
        {
            return View(OrgRepo.GetOrganisation(Username));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Address(Organisation org)
        {
            KeepOnly("AddressLine", "City", "Postal", "Country");
            if (!ModelState.IsValid)
            {
                return View(org);
            }

            try
            {
                var current = OrgRepo.GetOrganisation(Username);
                current.AddressLine = org.AddressLine.Trim();
                current.City = org.City.Trim();
                current.Postal = org.Postal.Trim();
                current.Country = org.Country.Trim();
                OrgRepo.UpdatePersonal(current);

                TempData["success"] = "Address updated.";
                return RedirectToAction("Profile");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not save your changes. Please try again.");
                return View(org);
            }
        }

        // ---------- Attachments ----------
        [HttpGet]
        public ActionResult Attachment()
        {
            return View(OrgRepo.GetOrganisation(Username));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Attachment(Organisation org)
        {
            KeepOnly("ApprovalFile", "InformationFile");
            var current = OrgRepo.GetOrganisation(Username);

            var approvalError = FileHelper.Validate(org.ApprovalFile, "Government approval file", false);
            var infoError = FileHelper.Validate(org.InformationFile, "Background information file", false);
            if (approvalError != null) ModelState.AddModelError("ApprovalFile", approvalError);
            if (infoError != null) ModelState.AddModelError("InformationFile", infoError);

            var hasApproval = org.ApprovalFile != null && org.ApprovalFile.ContentLength > 0;
            var hasInfo = org.InformationFile != null && org.InformationFile.ContentLength > 0;
            if (!hasApproval && !hasInfo && ModelState.IsValid)
            {
                ModelState.AddModelError("", "Choose at least one file to upload.");
            }

            if (!ModelState.IsValid)
            {
                return View(current);
            }

            try
            {
                if (hasApproval)
                {
                    current.ApprovalPath = FileHelper.Save(org.ApprovalFile, Server.MapPath("~/Organization/Approval/"), null);
                }
                if (hasInfo)
                {
                    current.Information = FileHelper.Save(org.InformationFile, Server.MapPath("~/Organization/Information/"), null);
                }
                OrgRepo.UpdatePersonal(current);

                TempData["success"] = "Attachments updated.";
                return RedirectToAction("Profile");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not upload the files. Please try again.");
                return View(current);
            }
        }

        // ---------- Password ----------
        [HttpGet]
        public ActionResult Password()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Password(string CurrentPassword, string NewPassword, string ConfirmPassword)
        {
            if (string.IsNullOrEmpty(CurrentPassword))
                ModelState.AddModelError("CurrentPassword", "Enter your current password.");

            if (string.IsNullOrEmpty(NewPassword))
                ModelState.AddModelError("NewPassword", "Enter a new password.");
            else if (NewPassword.Length < 6 || NewPassword.Length > 50)
                ModelState.AddModelError("NewPassword", "Password must be 6 to 50 characters.");

            if (NewPassword != ConfirmPassword)
                ModelState.AddModelError("ConfirmPassword", "The new password and confirmation do not match.");

            var current = OrgRepo.GetOrganisation(Username);
            if (ModelState.IsValid && current.Password != CurrentPassword)
                ModelState.AddModelError("CurrentPassword", "Current password is incorrect.");

            if (!ModelState.IsValid)
            {
                return View();
            }

            try
            {
                // The login table keeps its own copy of the password.
                var userRepo = new UserRepository();
                var login = userRepo.GetUser(new User { Username = current.Username, Password = current.Password });

                current.Password = NewPassword;
                OrgRepo.UpdatePersonal(current);

                if (login != null)
                {
                    login.Password = NewPassword;
                    userRepo.Update(login);
                }

                TempData["success"] = "Password changed.";
                return RedirectToAction("Profile");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not change the password. Please try again.");
                return View();
            }
        }
    }
}
