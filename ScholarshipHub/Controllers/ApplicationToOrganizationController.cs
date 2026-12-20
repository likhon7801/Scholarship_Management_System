using ScholarshipHub.Filters;
using ScholarshipHub.Interfaces;
using ScholarshipHub.Models;
using ScholarshipHub.Repository;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ScholarshipHub.Controllers
{
    [RoleAuthorize(3)]
    public class ApplicationToOrganizationController : BaseController
    {
        IApplicationToOrganizationRepository App = new ApplicationToOrganizationRepository();
        IOrganizationStudentRepository stRepo = new OrganizationStudentRepository();
        IOrganizationOfferRepository offRepo = new OrganizationOfferRepository();

        // Application status values: 0 = pending, 1 = approved, 2 = rejected.
        private ApplicationsToOrganization GetOwnApplication(int id)
        {
            var a = App.Get(id);
            if (a == null || a.OrganizationOffer == null || a.OrganizationOffer.organization_id != CurrentOrgId())
            {
                return null;
            }
            return a;
        }

        [HttpGet]
        public ActionResult StudentApplication()
        {
            var orgId = CurrentOrgId();
            return View(App.GetApp().Where(a => a.OrganizationOffer.organization_id == orgId).ToList());
        }

        [HttpGet]
        public ActionResult Index()
        {
            return RedirectToAction("StudentApplication");
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var orgId = CurrentOrgId();
            var applied = App.GetAll().Any(a => a.StudentId == id && a.OrganizationOffer.organization_id == orgId);
            if (!applied) return HttpNotFound();

            var student = stRepo.Get(id);
            if (student == null) return HttpNotFound();
            return View(student);
        }

        [HttpGet]
        public ActionResult Approve(int id)
        {
            var a = GetOwnApplication(id);
            if (a == null) return HttpNotFound();
            return View(a);
        }

        [HttpPost, ActionName("Approve")]
        [ValidateAntiForgeryToken]
        public ActionResult Approves(int id)
        {
            var a = GetOwnApplication(id);
            if (a == null) return HttpNotFound();

            if (a.AplicationStatus != 0)
            {
                TempData["error"] = "This application has already been processed.";
                return RedirectToAction("StudentApplication");
            }

            try
            {
                var offer = offRepo.Get(a.organizationsOfferID);
                int seats;
                if (!int.TryParse(offer.totalseat, out seats) || seats <= 0)
                {
                    TempData["error"] = "No seats are left for this offer.";
                    return RedirectToAction("Approve", new { id = id });
                }

                offer.totalseat = (seats - 1).ToString();
                offRepo.Update(offer);
                a.AplicationStatus = 1;
                App.Update(a);

                TempData["success"] = "Application approved.";
                return RedirectToAction("StudentApplication");
            }
            catch (Exception)
            {
                TempData["error"] = "Could not approve the application. Please try again.";
                return RedirectToAction("Approve", new { id = id });
            }
        }

        [HttpGet]
        public ActionResult Approvelist()
        {
            var orgId = CurrentOrgId();
            return View(App.GetApprove().Where(a => a.OrganizationOffer.organization_id == orgId).ToList());
        }

        [HttpGet]
        public ActionResult Reject(int id)
        {
            var a = GetOwnApplication(id);
            if (a == null) return HttpNotFound();
            return View(a);
        }

        [HttpPost, ActionName("Reject")]
        [ValidateAntiForgeryToken]
        public ActionResult Rejects(int id)
        {
            var a = GetOwnApplication(id);
            if (a == null) return HttpNotFound();

            if (a.AplicationStatus != 0)
            {
                TempData["error"] = "This application has already been processed.";
                return RedirectToAction("StudentApplication");
            }

            try
            {
                a.AplicationStatus = 2;
                App.Update(a);
                TempData["success"] = "Application rejected.";
                return RedirectToAction("StudentApplication");
            }
            catch (Exception)
            {
                TempData["error"] = "Could not reject the application. Please try again.";
                return RedirectToAction("Reject", new { id = id });
            }
        }
    }
}
