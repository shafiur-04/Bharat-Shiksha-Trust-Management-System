using System.Web.Mvc;
using System.Web.Routing;

namespace BharatShikshaTrustManagementSystem.Filters
{
    public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["AdminId"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Admin", action = "Login" }));
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
