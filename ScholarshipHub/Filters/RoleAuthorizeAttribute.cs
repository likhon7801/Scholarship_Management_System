using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ScholarshipHub.Filters
{
    // Allows only logged-in users with the given role (User.Status).
    // 0 = admin, 1 = student, 2 = university, 3 = organisation
    public class RoleAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly int requiredRole;

        public RoleAuthorizeAttribute(int role)
        {
            requiredRole = role;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var username = httpContext.Session["Username"];
            var role = httpContext.Session["Role"];
            return username != null && role != null && (int)role == requiredRole;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Controller.TempData["error"] = "Please log in to continue.";
            filterContext.Result = new RedirectToRouteResult(
                new RouteValueDictionary(new { controller = "Login", action = "Login" }));
        }
    }
}
