using ScholarshipHub.Filters;
using ScholarshipHub.Interfaces;
using ScholarshipHub.Models;
using ScholarshipHub.Repository;
using System;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace ScholarshipHub.Controllers
{
    [RoleAuthorize(3)]
    public class OrganisationOfferController : BaseController
    {
        IOrganizationOfferRepository Orgoffer = new OrganizationOfferRepository();

        private static readonly string[] OfferFields =
            { "title", "degree", "startdate", "deadline", "percentage", "universityName", "totalseat" };

        // Returns the offer only if it belongs to the logged-in organisation.
        private OrganizationOffer GetOwnOffer(int id)
        {
            var offer = Orgoffer.Get(id);
            if (offer == null || offer.organization_id != CurrentOrgId())
            {
                return null;
            }
            return offer;
        }

        private void CheckDates(OrganizationOffer offer)
        {
            DateTime start, end;
            var ok1 = DateTime.TryParseExact(offer.startdate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out start);
            var ok2 = DateTime.TryParseExact(offer.deadline, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out end);

            if (!string.IsNullOrEmpty(offer.startdate) && !ok1)
                ModelState.AddModelError("startdate", "Enter a valid start date.");
            if (!string.IsNullOrEmpty(offer.deadline) && !ok2)
                ModelState.AddModelError("deadline", "Enter a valid deadline.");
            if (ok1 && ok2 && end < start)
                ModelState.AddModelError("deadline", "Deadline cannot be before the start date.");
        }

        [HttpGet]
        public ActionResult Index()
        {
            return RedirectToAction("Offerlist");
        }

        [HttpGet]
        public ActionResult Offer()
        {
            return View(new OrganizationOffer());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Offer(OrganizationOffer offer)
        {
            KeepOnly(OfferFields);
            CheckDates(offer);
            if (!ModelState.IsValid)
            {
                return View(offer);
            }

            try
            {
                offer.id = 0;
                offer.organization_id = CurrentOrgId();
                Orgoffer.Insert(offer);

                TempData["success"] = "Scholarship offer created.";
                return RedirectToAction("Offerlist");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not save the offer. Please try again.");
                return View(offer);
            }
        }

        [HttpGet]
        public ActionResult Offerlist()
        {
            var orgId = CurrentOrgId();
            return View(Orgoffer.GetAll().Where(o => o.organization_id == orgId).ToList());
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var offer = GetOwnOffer(id);
            if (offer == null) return HttpNotFound();
            return View(offer);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var offer = GetOwnOffer(id);
            if (offer == null) return HttpNotFound();
            return View(offer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(OrganizationOffer offer)
        {
            KeepOnly(OfferFields);
            CheckDates(offer);

            var current = GetOwnOffer(offer.id);
            if (current == null) return HttpNotFound();

            if (!ModelState.IsValid)
            {
                return View(offer);
            }

            try
            {
                current.title = offer.title;
                current.degree = offer.degree;
                current.startdate = offer.startdate;
                current.deadline = offer.deadline;
                current.percentage = offer.percentage;
                current.universityName = offer.universityName;
                current.totalseat = offer.totalseat;
                Orgoffer.Update(current);

                TempData["success"] = "Offer updated.";
                return RedirectToAction("Details", new { id = current.id });
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not save the changes. Please try again.");
                return View(offer);
            }
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var offer = GetOwnOffer(id);
            if (offer == null) return HttpNotFound();
            return View(offer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmDelete(int id)
        {
            var offer = GetOwnOffer(id);
            if (offer == null) return HttpNotFound();

            try
            {
                Orgoffer.Delete(id);
                TempData["success"] = "Offer deleted.";
                return RedirectToAction("Offerlist");
            }
            catch (Exception)
            {
                TempData["error"] = "This offer cannot be deleted because students have already applied to it.";
                return RedirectToAction("Delete", new { id = id });
            }
        }
    }
}
