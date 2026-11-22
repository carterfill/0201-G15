using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace SweetBakery.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class QuyenAdminAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["VaiTro"] as string != "admin")
            {
                string returnUrl = filterContext.HttpContext.Request.RawUrl;
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    controller = "TaiKhoan",
                    action = "DangNhap",
                    returnUrl = returnUrl
                }));
            }
        }
    }
}