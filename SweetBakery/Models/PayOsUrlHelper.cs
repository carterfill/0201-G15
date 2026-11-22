using System.Configuration;
using System.Web;
using System.Web.Mvc;

namespace SweetBakery.Models
{
    public static class PayOsUrlHelper
    {
        public static string LayGocUrl(HttpRequestBase request)
        {
            string cauHinh = ConfigurationManager.AppSettings["PayOsPublicBaseUrl"];
            if (!string.IsNullOrWhiteSpace(cauHinh))
            {
                return cauHinh.Trim().TrimEnd('/');
            }
            return request.Url.GetLeftPart(System.UriPartial.Authority);
        }

        public static string TaoReturnUrl(UrlHelper url, HttpRequestBase request, int maDonHang)
        {
            return LayGocUrl(request) + url.Action("Return", "PayOs", new { maDonHang = maDonHang });
        }

        public static string TaoCancelUrl(UrlHelper url, HttpRequestBase request, int maDonHang)
        {
            return LayGocUrl(request) + url.Action("Cancel", "PayOs", new { maDonHang = maDonHang });
        }

        public static string TaoWebhookUrl(UrlHelper url, HttpRequestBase request)
        {
            return LayGocUrl(request) + url.Action("Webhook", "PayOs");
        }
    }
}