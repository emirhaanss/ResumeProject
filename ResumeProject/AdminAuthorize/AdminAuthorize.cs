using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class AdminAuthorize : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        
        var hasAllowAnonymous = context.ActionDescriptor.EndpointMetadata
            .Any(em => em.GetType() == typeof(AllowAnonymousAttribute));

        
        if (hasAllowAnonymous)
        {
            return;
        }

       
        var user = context.HttpContext.Session.GetString("LoginUser");

        if (string.IsNullOrEmpty(user))
        {
           
            context.Result = new RedirectToActionResult("Login", "Login", null);
        }
    }
}