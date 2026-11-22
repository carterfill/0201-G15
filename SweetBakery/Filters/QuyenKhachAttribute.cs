using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace SweetBakery.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class QuyenKhachAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.Session["MaNguoiDung"] == null)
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