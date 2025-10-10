using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using GameTracker.Common.Interfaces;

namespace GameTrackerWeb.Controllers
{
    public class BaseController : Controller
    {
        protected readonly ILoggingService _loggingService;

        public BaseController(ILoggingService loggingService)
        {
            _loggingService = loggingService;
        }

        protected bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetString("UserId") != null;
        }

        protected int? GetCurrentUserId()
        {
            var userIdString = HttpContext.Session.GetString("UserId");
            if (int.TryParse(userIdString, out int userId))
            {
                return userId;
            }
            return null;
        }

        protected string? GetCurrentUsername()
        {
            return HttpContext.Session.GetString("Username");
        }

        protected string? GetCurrentUserRole()
        {
            return HttpContext.Session.GetString("UserRole");
        }

        protected bool IsCurrentUserAdmin()
        {
            return GetCurrentUserRole() == "Admin";
        }

        protected bool IsCurrentUserRegularUser()
        {
            return GetCurrentUserRole() == "User";
        }

        protected void SetUserSession(int userId, string username, string role)
        {
            HttpContext.Session.SetString("UserId", userId.ToString());
            HttpContext.Session.SetString("Username", username);
            HttpContext.Session.SetString("UserRole", role); 
        }

        protected void ClearUserSession()
        {
            HttpContext.Session.Remove("UserId");
            HttpContext.Session.Remove("Username");
            HttpContext.Session.Remove("UserRole"); 
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            ViewBag.IsLoggedIn = IsUserLoggedIn();
            ViewBag.CurrentUsername = GetCurrentUsername();
            ViewBag.CurrentUserRole = GetCurrentUserRole(); 
            ViewBag.IsAdmin = IsCurrentUserAdmin(); 
            ViewBag.IsUser = IsCurrentUserRegularUser(); 

            base.OnActionExecuting(context);
        }
    }

    public class RequireLoginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            if (session.GetString("UserId") == null)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
            base.OnActionExecuting(context);
        }
    }

    public class RequireAdminAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var userId = session.GetString("UserId");
            var userRole = session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            if (userRole != "Admin")
            {
                var controller = context.Controller as Controller;
                controller?.TempData.Add("ErrorMessage", "Nemate ovlasti za pristup toj stranici.");
                context.Result = new RedirectToActionResult("Index", "Home", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}