using System.Web.Mvc;
using System.Web.Routing;
using BharatShikshaTrustManagementSystem.Data;

namespace BharatShikshaTrustManagementSystem
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Initialize database and create tables if they don't exist
            DatabaseInitializer.InitializeDatabase();
        }
    }
}
