using System;
using System.Security.Cryptography;
using System.Text;

namespace SweetBakery.Models
{
    public static class BaoMat
    {
        private const int SoLanBam = 100000;

        public static string BamMatKhau(string matKhau)
        {
            byte[] salt = new byte[16];
            using (var boTaoSoNgauNhien = RandomNumberGenerator.Create())
            {
                boTaoSoNgauNhien.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(matKhau, salt, SoLanBam, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);
                return "pbkdf2$" + SoLanBam + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
            }
        }

        public static bool KiemTraMatKhau(string matKhau, string matKhauDaLuu)
        {
            if (string.IsNullOrEmpty(matKhauDaLuu))
            {
                return false;
            }

            // Tài khoản cũ trong script SQL dùng SHA256, vẫn đăng nhập được.
            if (!matKhauDaLuu.StartsWith("pbkdf2$"))
            {
                return BamMatKhauSha256(matKhau) == matKhauDaLuu;
            }

            string[] phan = matKhauDaLuu.Split('$');
            if (phan.Length != 4)
            {
                return false;
            }

            int soLan;
            if (!int.TryParse(phan[1], out soLan))
            {
                return false;
            }

            byte[] salt;
            byte[] hashDaLuu;
            try
            {
                salt = Convert.FromBase64String(phan[2]);
                hashDaLuu = Convert.FromBase64String(phan[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(matKhau, salt, soLan, HashAlgorithmName.SHA256))
            {
                byte[] hashTinh = pbkdf2.GetBytes(hashDaLuu.Length);
                int khacNhau = 0;
                for (int i = 0; i < hashTinh.Length; i++)
                {
                    khacNhau |= hashTinh[i] ^ hashDaLuu[i];
                }
                return khacNhau == 0;
            }
        }

        private static string BamMatKhauSha256(string matKhau)
        {
            using (var sha = SHA256.Create())
            {
                byte[] duLieu = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhau));
                var sb = new StringBuilder();
                for (int i = 0; i < duLieu.Length; i++)
                {
                    sb.Append(duLieu[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}