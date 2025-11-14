using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class CheckAccessAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {

        var userName = context.HttpContext.Session.GetString("UserName");
        if (string.IsNullOrEmpty(userName))
        {
            context.Result = new RedirectToActionResult("Index", "Login", null);
        }

    }
}
