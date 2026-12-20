using ScholarshipHub.Repository;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ScholarshipHub.Controllers
{
    public abstract class BaseController : Controller
    {
        // The model binder validates every property of the model type, even ones the
        // form does not post. This keeps only the errors for the listed fields.
        protected void KeepOnly(params string[] keys)
        {
            foreach (var key in ModelState.Keys.ToList())
            {
                if (!keys.Contains(key, StringComparer.OrdinalIgnoreCase))
                {
                    ModelState.Remove(key);
                }
            }
        }

        // Id of the logged-in organisation (loads it into the session if needed).
        protected int CurrentOrgId()
        {
            LoadOrganisationSession();
            object id = Session["OrgID"];
            return id == null ? 0 : (int)id;
        }

        protected string CurrentEmail()
        {
            LoadOrganisationSession();
            return Session["Email"] as string;
        }

        private void LoadOrganisationSession()
        {
            if (Session["OrgID"] != null && Session["Email"] != null)
            {
                return;
            }

            var username = Session["Username"] as string;
            if (username == null)
            {
                return;
            }

            var org = new OrganisationRepository().GetOrganisation(username);
            if (org != null)
            {
                Session["OrgID"] = org.id;
                Session["Name"] = org.Name;
                Session["Email"] = org.Email;
            }
        }
    }
}
