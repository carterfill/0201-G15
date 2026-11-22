using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SweetBakery.Models
{
    public class PayOsKetQua
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; }
        public string CheckoutUrl { get; set; }
        public string QrCode { get; set; }
        public string PaymentLinkId { get; set; }
        public string TrangThai { get; set; }
        public long Amount { get; set; }
        public long AmountPaid { get; set; }
        public string Reference { get; set; }
        public bool DaThanhToan { get; set; }
    }

    public class PayOsWebhookKetQua
    {
        public bool HopLe { get; set; }
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; }
        public long OrderCode { get; set; }
        public long Amount { get; set; }
        public string Reference { get; set; }
        public string PaymentLinkId { get; set; }
    }

    public static class PayOsHelper
    {
        public static bool DaBat()
        {
            bool bat;
            if (!bool.TryParse(LayCauHinh("PayOsEnabled"), out bat) || !bat)
            {
                return false;
            }

            return !string.IsNullOrEmpty(LayCauHinh("PayOsClientId"))
                && !string.IsNullOrEmpty(LayCauHinh("PayOsApiKey"))
                && !string.IsNullOrEmpty(LayCauHinh("PayOsChecksumKey"));
        }

        // Mỗi lần tạo link dùng một orderCode mới để tránh trùng khi khách thanh toán lại.
        public static long TaoOrderCode(int maDonHang)
        {
            long miliGiay = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
            return miliGiay * 100 + (maDonHang % 100);
        }

        public static async Task<PayOsKetQua> TaoLinkThanhToanAsync(DonHang donHang, long orderCode, string returnUrl, string cancelUrl)
        {
            var ketQua = new PayOsKetQua();
            try
            {
                if (!DaBat())
                {
                    ketQua.ThongBao = "PayOS chưa được cấu hình.";
                    return ketQua;
                }
                if (donHang == null || donHang.TongTien <= 0)
                {
                    ketQua.ThongBao = "Đơn hàng không có số tiền hợp lệ.";
                    return ketQua;
                }

                long amount = (long)Math.Round(donHang.TongTien, 0);
                string description = CatNgan("SB" + donHang.MaDonHang, 9);
                string signature = TaoChuKyTaoLink(amount, cancelUrl, description, orderCode, returnUrl);

                var body = new
                {
                    orderCode = orderCode,
                    amount = amount,
                    description = description,
                    returnUrl = returnUrl,
                    cancelUrl = cancelUrl,
                    signature = signature
                };

                string json = await GoiApiAsync(HttpMethod.Post, "/v2/payment-requests", body);
                var root = JObject.Parse(json);
                if (root["code"] == null || root["code"].ToString() != "00")
                {
                    ketQua.ThongBao = root["desc"] != null ? root["desc"].ToString() : "PayOS từ chối tạo link thanh toán.";
                    return ketQua;
                }

                var data = root["data"] as JObject;
                if (data == null)
                {
                    ketQua.ThongBao = "PayOS không trả về dữ liệu link thanh toán.";
                    return ketQua;
                }

                ketQua.CheckoutUrl = data["checkoutUrl"] != null ? data["checkoutUrl"].ToString() : null;
                ketQua.QrCode = data["qrCode"] != null ? data["qrCode"].ToString() : null;
                ketQua.PaymentLinkId = data["paymentLinkId"] != null ? data["paymentLinkId"].ToString() : null;
                ketQua.TrangThai = data["status"] != null ? data["status"].ToString() : null;
                ketQua.ThanhCong = !string.IsNullOrEmpty(ketQua.CheckoutUrl);
                ketQua.ThongBao = ketQua.ThanhCong ? "Tạo link thanh toán PayOS thành công." : "PayOS không trả về checkoutUrl.";
                return ketQua;
            }
            catch (Exception ex)
            {
                ketQua.ThongBao = "Không gọi được PayOS: " + ex.Message;
                return ketQua;
            }
        }

        public static async Task<PayOsKetQua> LayTrangThaiAsync(long orderCode)
        {
            var ketQua = new PayOsKetQua();
            try
            {
                if (!DaBat())
                {
                    ketQua.ThongBao = "PayOS chưa được cấu hình.";
                    return ketQua;
                }

                string path = "/v2/payment-requests/" + orderCode.ToString(CultureInfo.InvariantCulture);
                string json = await GoiApiAsync(HttpMethod.Get, path, null);
                var root = JObject.Parse(json);
                if (root["code"] == null || root["code"].ToString() != "00")
                {
                    ketQua.ThongBao = root["desc"] != null ? root["desc"].ToString() : "Không lấy được trạng thái thanh toán.";
                    return ketQua;
                }

                var data = root["data"] as JObject;
                if (data == null)
                {
                    ketQua.ThongBao = "PayOS không trả về dữ liệu thanh toán.";
                    return ketQua;
                }

                ketQua.TrangThai = data["status"] != null ? data["status"].ToString() : "";
                ketQua.Amount = data["amount"] != null ? data["amount"].Value<long>() : 0;
                ketQua.AmountPaid = data["amountPaid"] != null ? data["amountPaid"].Value<long>() : 0;
                ketQua.PaymentLinkId = data["paymentLinkId"] != null ? data["paymentLinkId"].ToString() : null;
                ketQua.DaThanhToan = ketQua.TrangThai == "PAID"
                    || (ketQua.Amount > 0 && ketQua.AmountPaid >= ketQua.Amount);

                var giaoDich = data["transactions"];
                if (giaoDich is JArray && giaoDich.HasValues)
                {
                    ketQua.Reference = giaoDich[0]["reference"] != null ? giaoDich[0]["reference"].ToString() : null;
                }
                else if (giaoDich is JObject)
                {
                    ketQua.Reference = giaoDich["reference"] != null ? giaoDich["reference"].ToString() : null;
                }

                ketQua.ThanhCong = true;
                ketQua.ThongBao = ketQua.DaThanhToan ? "Đơn hàng đã được thanh toán." : "Đơn hàng chưa thanh toán.";
                return ketQua;
            }
            catch (Exception ex)
            {
                ketQua.ThongBao = "Không kiểm tra được PayOS: " + ex.Message;
                return ketQua;
            }
        }

        public static async Task<PayOsKetQua> HuyLinkAsync(long orderCode, string lyDo)
        {
            var ketQua = new PayOsKetQua();
            try
            {
                if (!DaBat())
                {
                    ketQua.ThongBao = "PayOS chưa được cấu hình.";
                    return ketQua;
                }

                string path = "/v2/payment-requests/" + orderCode.ToString(CultureInfo.InvariantCulture) + "/cancel";
                string json = await GoiApiAsync(HttpMethod.Post, path, new { cancellationReason = lyDo });
                var root = JObject.Parse(json);
                ketQua.ThanhCong = root["code"] != null && root["code"].ToString() == "00";
                ketQua.ThongBao = ketQua.ThanhCong
                    ? "Đã hủy link thanh toán PayOS."
                    : (root["desc"] != null ? root["desc"].ToString() : "Không hủy được link PayOS.");
                return ketQua;
            }
            catch (Exception ex)
            {
                ketQua.ThongBao = "Không hủy được link PayOS: " + ex.Message;
                return ketQua;
            }
        }

        public static async Task<PayOsKetQua> XacNhanWebhookAsync(string webhookUrl)
        {
            var ketQua = new PayOsKetQua();
            try
            {
                if (!DaBat())
                {
                    ketQua.ThongBao = "PayOS chưa được cấu hình.";
                    return ketQua;
                }
                if (string.IsNullOrEmpty(webhookUrl))
                {
                    ketQua.ThongBao = "Chưa có URL webhook.";
                    return ketQua;
                }

                string json = await GoiApiAsync(HttpMethod.Post, "/confirm-webhook", new { webhookUrl = webhookUrl });
                var root = JObject.Parse(json);
                ketQua.ThanhCong = root["code"] != null && root["code"].ToString() == "00";
                ketQua.ThongBao = ketQua.ThanhCong
                    ? "Đã đăng ký webhook PayOS thành công."
                    : (root["desc"] != null ? root["desc"].ToString() : "PayOS không xác nhận được webhook.");
                return ketQua;
            }
            catch (Exception ex)
            {
                ketQua.ThongBao = "Không đăng ký được webhook: " + ex.Message;
                return ketQua;
            }
        }

        // PayOS ký trên object "data" của webhook, không ký toàn bộ payload.
        public static PayOsWebhookKetQua XuLyWebhook(string rawBody)
        {
            var ketQua = new PayOsWebhookKetQua();
            try
            {
                var root = JObject.Parse(rawBody);
                var data = root["data"] as JObject;
                string signature = root["signature"] != null ? root["signature"].ToString() : null;

                if (data == null || string.IsNullOrEmpty(signature))
                {
                    ketQua.ThongBao = "Webhook thiếu data hoặc signature.";
                    return ketQua;
                }

                string chuKyTinh = TaoChuKyWebhook(data);
                if (!SoSanhChuKy(chuKyTinh, signature))
                {
                    ketQua.ThongBao = "Chữ ký webhook không hợp lệ.";
                    return ketQua;
                }

                ketQua.HopLe = true;
                ketQua.ThanhCong = (root.Value<bool?>("success") ?? false)
                    && (root["code"] != null && root["code"].ToString() == "00");
                ketQua.OrderCode = data["orderCode"] != null ? data["orderCode"].Value<long>() : 0;
                ketQua.Amount = data["amount"] != null ? data["amount"].Value<long>() : 0;
                ketQua.Reference = data["reference"] != null ? data["reference"].ToString() : null;
                ketQua.PaymentLinkId = data["paymentLinkId"] != null ? data["paymentLinkId"].ToString() : null;
                ketQua.ThongBao = ketQua.ThanhCong ? "Webhook thanh toán thành công." : "Webhook báo giao dịch chưa thành công.";
                return ketQua;
            }
            catch (Exception ex)
            {
                ketQua.ThongBao = "Webhook không hợp lệ: " + ex.Message;
                return ketQua;
            }
        }

        public static bool DanhDauDaThanhToan(ShopDbContext db, DonHang donHang, long amount, string reference, string paymentLinkId)
        {
            if (donHang == null)
            {
                return false;
            }
            if (donHang.TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan
                || donHang.TrangThaiThanhToan == TrangThaiThanhToan.DaHoanTien)
            {
                return true;
            }

            long soTienDon = (long)Math.Round(donHang.TongTien, 0);
            if (amount != soTienDon)
            {
                return false;
            }

            donHang.TrangThaiThanhToan = TrangThaiThanhToan.DaThanhToan;
            donHang.ThoiGianThanhToan = DateTime.Now;
            if (!string.IsNullOrEmpty(reference))
            {
                donHang.PayOsReference = reference;
            }
            if (!string.IsNullOrEmpty(paymentLinkId))
            {
                donHang.PaymentLinkId = paymentLinkId;
            }
            db.SaveChanges();
            return true;
        }

        private static string TaoChuKyTaoLink(long amount, string cancelUrl, string description, long orderCode, string returnUrl)
        {
            string data = "amount=" + amount.ToString(CultureInfo.InvariantCulture)
                + "&cancelUrl=" + (cancelUrl ?? "")
                + "&description=" + (description ?? "")
                + "&orderCode=" + orderCode.ToString(CultureInfo.InvariantCulture)
                + "&returnUrl=" + (returnUrl ?? "");
            return TaoHmacSha256(data);
        }

        private static string TaoChuKyWebhook(JObject data)
        {
            var phan = new List<string>();
            foreach (var prop in data.Properties().OrderBy(p => p.Name, StringComparer.Ordinal))
            {
                string giaTri = "";
                var token = prop.Value;

                if (token.Type != JTokenType.Null && token.Type != JTokenType.Undefined)
                {
                    if (token.Type == JTokenType.Boolean)
                    {
                        giaTri = (bool)token ? "true" : "false";
                    }
                    else if (token.Type == JTokenType.Object || token.Type == JTokenType.Array)
                    {
                        giaTri = JsonConvert.SerializeObject(token, Formatting.None);
                    }
                    else
                    {
                        giaTri = Convert.ToString(((JValue)token).Value, CultureInfo.InvariantCulture);
                    }
                }

                phan.Add(prop.Name + "=" + giaTri);
            }

            return TaoHmacSha256(string.Join("&", phan));
        }

        private static string TaoHmacSha256(string data)
        {
            string key = LayCauHinh("PayOsChecksumKey");
            if (string.IsNullOrEmpty(key))
            {
                return "";
            }

            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                var sb = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    sb.Append(hash[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private static bool SoSanhChuKy(string chuKyTinh, string chuKyPayOs)
        {
            if (string.IsNullOrEmpty(chuKyTinh) || string.IsNullOrEmpty(chuKyPayOs)
                || chuKyTinh.Length != chuKyPayOs.Length)
            {
                return false;
            }

            int khacNhau = 0;
            for (int i = 0; i < chuKyTinh.Length; i++)
            {
                khacNhau |= char.ToLowerInvariant(chuKyTinh[i]) ^ char.ToLowerInvariant(chuKyPayOs[i]);
            }
            return khacNhau == 0;
        }

        private static async Task<string> GoiApiAsync(HttpMethod method, string path, object body)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            string baseUrl = LayCauHinh("PayOsBaseUrl");
            if (string.IsNullOrEmpty(baseUrl))
            {
                baseUrl = "https://api-merchant.payos.vn";
            }

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Add("x-client-id", LayCauHinh("PayOsClientId"));
                client.DefaultRequestHeaders.Add("x-api-key", LayCauHinh("PayOsApiKey"));

                using (var request = new HttpRequestMessage(method, baseUrl.TrimEnd('/') + path))
                {
                    if (body != null)
                    {
                        string json = JsonConvert.SerializeObject(body);
                        request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    }

                    using (var response = await client.SendAsync(request))
                    {
                        return await response.Content.ReadAsStringAsync();
                    }
                }
            }
        }

        private static string LayCauHinh(string key)
        {
            string giaTri = ConfigurationManager.AppSettings[key];
            return giaTri == null ? "" : giaTri.Trim();
        }

        private static string CatNgan(string giaTri, int doDaiToiDa)
        {
            if (string.IsNullOrEmpty(giaTri) || giaTri.Length <= doDaiToiDa)
            {
                return giaTri;
            }
            return giaTri.Substring(0, doDaiToiDa);
        }
    }
}