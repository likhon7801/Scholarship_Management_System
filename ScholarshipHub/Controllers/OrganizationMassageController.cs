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
    public class OrganizationMassageController : BaseController
    {
        IOrgMessegeRepository massRepo = new OrgMessegeRepository();

        // A message may be opened by its sender or its recipient only.
        private Messege GetVisible(int id, bool inbox)
        {
            var m = massRepo.Get(id);
            var email = CurrentEmail();
            if (m == null || email == null) return null;
            var allowed = inbox ? m.ToUser == email : m.FromUser == email;
            return allowed ? m : null;
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Compose()
        {
            return View(new Messege());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Compose(Messege messege)
        {
            return Send(messege, "Compose", "SentEmail");
        }

        [HttpGet]
        public ActionResult ViewEmail()
        {
            var email = CurrentEmail();
            return View(massRepo.GetMessege(email).OrderByDescending(m => m.id).ToList());
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var m = GetVisible(id, true);
            if (m == null) return HttpNotFound();
            return View(m);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var m = GetVisible(id, true);
            if (m == null) return HttpNotFound();
            return View(m);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult confirmDelete(int id)
        {
            if (GetVisible(id, true) == null) return HttpNotFound();
            try
            {
                massRepo.Delete(id);
                TempData["success"] = "Message deleted.";
                return RedirectToAction("ViewEmail");
            }
            catch (Exception)
            {
                TempData["error"] = "Could not delete the message.";
                return RedirectToAction("Delete", new { id = id });
            }
        }

        [HttpGet]
        public ActionResult Reply(int id)
        {
            var original = GetVisible(id, true);
            if (original == null) return HttpNotFound();

            var subject = original.Subject ?? "";
            if (!subject.StartsWith("Re:", StringComparison.OrdinalIgnoreCase))
            {
                subject = "Re: " + subject;
            }
            if (subject.Length > 50) subject = subject.Substring(0, 50);

            return View(new Messege { ToUser = original.FromUser, Subject = subject });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reply(Messege messege)
        {
            return Send(messege, "Reply", "ViewEmail");
        }

        [HttpGet]
        public ActionResult SentEmail()
        {
            var email = CurrentEmail();
            return View(massRepo.GetMessegeset(email).OrderByDescending(m => m.id).ToList());
        }

        [HttpGet]
        public ActionResult DetailsSent(int id)
        {
            var m = GetVisible(id, false);
            if (m == null) return HttpNotFound();
            return View(m);
        }

        [HttpGet]
        public ActionResult DeleteSent(int id)
        {
            var m = GetVisible(id, false);
            if (m == null) return HttpNotFound();
            return View(m);
        }

        [HttpPost, ActionName("DeleteSent")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteSents(int id)
        {
            if (GetVisible(id, false) == null) return HttpNotFound();
            try
            {
                massRepo.Delete(id);
                TempData["success"] = "Message deleted.";
                return RedirectToAction("SentEmail");
            }
            catch (Exception)
            {
                TempData["error"] = "Could not delete the message.";
                return RedirectToAction("DeleteSent", new { id = id });
            }
        }

        private ActionResult Send(Messege messege, string viewName, string successAction)
        {
            KeepOnly("ToUser", "Subject", "Body");
            if (!ModelState.IsValid)
            {
                return View(viewName, messege);
            }

            try
            {
                messege.id = 0;
                messege.FromUser = CurrentEmail();   // never trust a sender sent by the browser
                messege.ToUser = messege.ToUser.Trim();
                massRepo.Insert(messege);

                TempData["success"] = "Message sent.";
                return RedirectToAction(successAction);
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Could not send the message. Please try again.");
                return View(viewName, messege);
            }
        }
    }
}
