using System.Configuration;
using System.Web;

namespace SweetBakery.Models
{
    public static class VietQrHelper
    {
        public static string TaoUrl(decimal soTien, string noiDung)
        {
            string bankId = ConfigurationManager.AppSettings["VietQRBankId"] ?? "970422";
            string soTaiKhoan = ConfigurationManager.AppSettings["VietQRAccountNo"] ?? "0123456789";
            string tenTaiKhoan = ConfigurationManager.AppSettings["VietQRAccountName"] ?? "SWEET BAKERY";

            string url = "https://img.vietqr.io/image/" + bankId + "-" + soTaiKhoan + "-compact2.png";
            url += "?amount=" + ((long)soTien);
            url += "&addInfo=" + HttpUtility.UrlEncode(noiDung);
            url += "&accountName=" + HttpUtility.UrlEncode(tenTaiKhoan);
            return url;
        }

        public static string TenNganHang()
        {
            return ConfigurationManager.AppSettings["VietQRBankName"] ?? "MB Bank";
        }

        public static string SoTaiKhoan()
        {
            return ConfigurationManager.AppSettings["VietQRAccountNo"] ?? "0123456789";
        }
    }
}