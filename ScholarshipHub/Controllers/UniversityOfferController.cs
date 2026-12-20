using ScholarshipHub.Filters;
using ScholarshipHub.Models;
using ScholarshipHub.Repository;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ScholarshipHub.Controllers
{
    [RoleAuthorize(2)]
    public class UniversityOfferController : BaseController
    {
        ScholarshipHub.Repository.Repository<University> uniRepo = new ScholarshipHub.Repository.Repository<University>();
        ScholarshipHub.Repository.Repository<UniversityOffer> offerRepo = new ScholarshipHub.Repository.Repository<UniversityOffer>();

        private University CurrentUniversity()
        {
            var username = Session["Username"] as string;
            return uniRepo.GetAll().FirstOrDefault(u => u.username == username);
        }

        public ActionResult Index()
        {
            return RedirectToAction("Index", "University");
        }

        [HttpGet]
        public ActionResult Create()
        {
            var uni = CurrentUniversity();
            if (uni == null) return RedirectToAction("Login", "Login");
            ViewBag.UniversityName = uni.Name;
            return View(new UniversityOffer { StartDate = DateTime.Today, Deadline = DateTime.Today.AddMonths(1) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UniversityOffer offer)
        {
            var uni = CurrentUniversity();
            if (uni == null) return RedirectToAction("Login", "Login");
            ViewBag.UniversityName = uni.Name;

            KeepOnly("Title", "Description", "OfferedDegree", "Requirements", "Deadline", "StartDate");
            if (ModelState.IsValid && offer.Deadline < offer.StartDate)
            {
                ModelState.AddModelError("Deadline", "Deadline cannot be before the start date.");
            }
            if (!ModelState.IsValid)
            {
                return View(offer);
            }

            try
            {
                offer.id = 0;
                offer.UniversityId = uni.id;
                offerRepo.Insert(offer);

                TempData["success"] = "Scholarship offer published.";
                return RedirectToAction("Index", "University");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not save the offer. Please try again.");
                return View(offer);
            }
        }
    }
}
